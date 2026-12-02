using Catfood.Shapefile;
using ForestCadastralRatio;
using GeoAPI.CoordinateSystems;
using GeoAPI.Geometries;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic.FileIO;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using ProjNet.CoordinateSystems;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml;
using TestShapeFile;
using Envelope = NetTopologySuite.Geometries.Envelope;

namespace Cadastral.Dao.ImportFile
{
    public class ImportFileDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ImportFileDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public String ImportShpFileToDB(string target)
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;
            string state = string.Empty;
            string shpFilename = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFilePath")["Path"];
            shpFilename += target + "\\" + target + ".shp";

            if (!File.Exists(shpFilename))
            {
                baseDao.WriteLog(shpFilename + "找不到檔案");
                return "File Not Found.";
            }

            try
            {
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                String dbfFilename = Path.ChangeExtension(shpFilename, ".dbf");
                String cpgFilename = Path.ChangeExtension(shpFilename, ".cpg");
                String prjFilename = Path.ChangeExtension(shpFilename, ".prj");

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                }
                DBFReader dbfReader = new DBFReader(dbfFilename, Encoding.UTF8, bIsUTF8);
                // 讀出全部的屬性
                DataTable _attribute = dbfReader.ReadToDataTable();

                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog(target + "讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性
                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);

                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;
                    // 要
                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                String strSQL = @"
                    INSERT INTO [FC_MAIN_DATA] 
                    ( 
                        [VALID_VER], [COUNTY_CODE], [TOWN_CODE], [UNIT_CODE], [PM_NO], [PC_NO]
                        , [SC_NO], [SC_CODE], [SC_NO_EXT], [LAND_CODE], [LAND_NO], [REG_DATE], [REG_CODE]
                        , [REG_AREA], [ZONING], [LC_LASS], [AL_VALUE], [AL_PRICE], [BUILDDATE]
                    )
                    VALUES
                    (
                        @VALID_VER, @COUNTY_CODE, @TOWN_CODE, @UNIT_CODE, @PM_NO, @PC_NO
                        , @SC_NO, @SC_CODE, @SC_NO_EXT, @LAND_CODE, @LAND_NO, @REG_DATE, @REG_CODE
                        , @REG_AREA, @ZONING, @LC_LASS, @AL_VALUE, @AL_PRICE, @BUILDDATE
                    )
                    INSERT INTO [FC_GEO_DATA] 
                    ( 
                        [FC_ID], [SHAPE84], [SHAPE97], [EPSG], [REPLACETIME]
                    )
                    VALUES
                    (
                        (SELECT MAX([SID]) FROM FC_MAIN_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null
                    )
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    // FC_MAIN_DATA
                    param.Add("@VALID_VER", 1); //暫時用1
                    param.Add("@COUNTY_CODE", feature.Attributes["縣市碼"].ToString());
                    param.Add("@TOWN_CODE", feature.Attributes["鄉鎮碼"].ToString());
                    param.Add("@UNIT_CODE", feature.Attributes["事所碼"].ToString());
                    param.Add("@PM_NO", feature.Attributes["宗地母"].ToString());
                    param.Add("@PC_NO", feature.Attributes["宗地子"].ToString());
                    param.Add("@SC_NO", feature.Attributes["段碼"].ToString());
                    param.Add("@SC_CODE", feature.Attributes["小段碼"].ToString());
                    param.Add("@SC_NO_EXT", feature.Attributes["段延碼"].ToString());
                    param.Add("@LAND_CODE", feature.Attributes["段號"].ToString());
                    param.Add("@LAND_NO", feature.Attributes["地號"].ToString());

                    // 登日期不足長度7時 補0
                    string logdate = feature.Attributes["登日期"].ToString();
                    logdate = logdate.PadLeft(7, '0');
                    param.Add("@REG_DATE", logdate);

                    param.Add("@REG_CODE", feature.Attributes["登因碼"].ToString());
                    // param.Add("@LC_CODE", feature.Attributes["地目碼"].ToString());
                    // param.Add("@LG_CODE", feature.Attributes["等則碼"].ToString());
                    param.Add("@REG_AREA", feature.Attributes["登面積"].ToString());
                    param.Add("@ZONING", feature.Attributes["使分碼"].ToString());
                    param.Add("@LC_LASS", feature.Attributes["使類碼"].ToString());
                    param.Add("@AL_VALUE", feature.Attributes["公告值"].ToString());
                    param.Add("@AL_PRICE", feature.Attributes["公告價"].ToString());

                    var twCulture = new System.Globalization.CultureInfo("zh-TW", true);
                    twCulture.DateTimeFormat.Calendar = new System.Globalization.TaiwanCalendar();

                    try
                    {
                        //民國字串這邊要將字串補到8個字元，才能執行轉換
                        var dateString = feature.Attributes["轉檔日"].ToString();
                        dateString = dateString.PadLeft(8, '0');
                        var date = DateTime.ParseExact(dateString, "yMMdd", twCulture);

                        param.Add("@BUILDDATE", date);
                    }
                    catch
                    {
                        param.Add("@BUILDDATE", (object)DBNull.Value);
                    }

                    // FC_GEO_DATA
                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    param.Add("@EPSG", feature.Geometry.SRID);
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));

                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    Geometry geometry97 = CoordinateTransform.ProjectGeomtryTo3826(wgs84);
                    String str97 = geometry97.AsText(); // 由 AsText() 方法得到 WKT 字串
                    param.Add("@SHAPE97", str97.Replace("Z", ""));

                    param.Add("@XMIN97", geometry97.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", geometry97.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", geometry97.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", geometry97.EnvelopeInternal.MaxY);

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }

                    idx++;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            nowTime = System.DateTime.Now;
            TimeSpan ts = nowTime.Subtract(startTime);
            baseDao.WriteLog("寫完資料庫總共花費" + ts.TotalSeconds + "秒");

            return state;
        }
        public class FeatureComparer : IComparer
        {
            public int Compare(object a, object b)
            {
                Feature pa = a as Feature;
                Feature pb = b as Feature;
                if (pa == pb) return 0;
                if (pa == null) return -1;
                if (pb == null) return 1;
                if (pa.Attributes["DIST"] == null || pb.Attributes["DIST"] == null) return 0;
                if (pa.Attributes["WKNG"] == null || pb.Attributes["WKNG"] == null) return 0;
                if (pa.Attributes["CMPT"] == null || pb.Attributes["CMPT"] == null) return 0;
                if (pa.Attributes["DIST"].ToString() == "NULL" || pb.Attributes["DIST"].ToString() == "NULL") return 0;
                if (pa.Attributes["WKNG"].ToString() == "NULL" || pb.Attributes["WKNG"].ToString() == "NULL") return 0;
                if (pa.Attributes["CMPT"].ToString() == "NULL" || pb.Attributes["CMPT"].ToString() == "NULL") return 0;
                if (pa.Attributes["DIST"].ToString() == "" || pb.Attributes["DIST"].ToString() == "") return 0;
                if (pa.Attributes["WKNG"].ToString() == "" || pb.Attributes["WKNG"].ToString() == "") return 0;
                if (pa.Attributes["CMPT"].ToString() == "" || pb.Attributes["CMPT"].ToString() == "") return 0;

                int dista = Int32.Parse(pa.Attributes["DIST"].ToString());
                int distb = Int32.Parse(pb.Attributes["DIST"].ToString());

                int wknga = Int32.Parse(pa.Attributes["WKNG"].ToString());
                int wkngb = Int32.Parse(pb.Attributes["WKNG"].ToString());

                int cmpta = Int32.Parse(pa.Attributes["CMPT"].ToString());
                int cmptb = Int32.Parse(pb.Attributes["CMPT"].ToString());

                int distcompare = dista.CompareTo(distb);
                int wkngcompare = wknga.CompareTo(wkngb);
                int cmptcompare = cmpta.CompareTo(cmptb);

                return distcompare == 0 ? (wkngcompare == 0 ? cmptcompare : wkngcompare) : distcompare;
            }
        }
        public String ImportType1ToDB(string target)
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;
            string state = string.Empty;
            string shpFilename = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFilePath")["Type1Path"];

            if (!File.Exists(shpFilename))
            {
                baseDao.WriteLog(shpFilename + "找不到檔案");
                return "File Not Found.";
            }

            try
            {
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                String dbfFilename = Path.ChangeExtension(shpFilename, ".dbf");
                String cpgFilename = Path.ChangeExtension(shpFilename, ".cpg");
                String prjFilename = Path.ChangeExtension(shpFilename, ".prj");

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                }
                DBFReader dbfReader = new DBFReader(dbfFilename, Encoding.UTF8, bIsUTF8);
                // 讀出全部的屬性
                DataTable _attribute = dbfReader.ReadToDataTable();

                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog(target + "讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性
                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);

                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;
                    // 要
                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                features.Sort(new FeatureComparer());

                if (features.Count == 0)
                    return "FM_FOREST 沒有可匯入的資料。";

                using var connection = new SqlConnection(ConnectionString);
                connection.Open();
                using var transaction = connection.BeginTransaction();
                using (var prepare = new SqlCommand("CREATE TABLE #ImportedForest (FM_ID bigint NOT NULL PRIMARY KEY);", connection, transaction))
                    prepare.ExecuteNonQuery();

                using var insert = new SqlCommand(@"                    INSERT INTO [FM_FORESTRY_DATA]
                    (
                        [WKNG], [CMPT], [DIST], [AREA_HA], [EDITION], [UPDATETIME], [YEAR]
                    )
                    OUTPUT INSERTED.[SID] INTO #ImportedForest ([FM_ID])
                    VALUES
                    (
                        @WKNG, @CMPT, @DIST, @AREA_HA, @EDITION, null, @YEAR
                    )
                    INSERT INTO [FM_GEO_DATA] 
                    (
                        [TYPE_ID], [FM_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        1, CONVERT(bigint, SCOPE_IDENTITY()), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null, null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    )
                ", connection, transaction) { CommandTimeout = 300 };
                int idx = 0;
                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    // FM_FORESTRY_DATA
                    /*param.Add("@WKNG", feature.Attributes["WKNG"].ToString());
                    param.Add("@CMPT", feature.Attributes["CMPT"].ToString());
                    param.Add("@DIST", feature.Attributes["DIST"].ToString());
                    param.Add("@AREA_HA", feature.Attributes["Area_ha"].ToString());
                    param.Add("@EDITION", feature.Attributes["Edition"].ToString());*/

                    param.Add("@YEAR", "11511");
                    param.Add("@WKNG", feature.Attributes["WKNG"].ToString());
                    param.Add("@CMPT", feature.Attributes["CMPT"].ToString());
                    param.Add("@DIST", feature.Attributes["DIST"].ToString().PadLeft(2, '0'));
                    param.Add("@AREA_HA", DBNull.Value);
                    param.Add("@EDITION", DBNull.Value);


                    // FM_GEO_DATA
                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    param.Add("@EPSG", feature.Geometry.SRID);
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));

                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    Geometry geometry97 = CoordinateTransform.ProjectGeomtryTo3826(wgs84);
                    String str97 = geometry97.AsText(); // 由 AsText() 方法得到 WKT 字串
                    param.Add("@SHAPE97", str97.Replace("Z", ""));

                    param.Add("@XMIN97", geometry97.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", geometry97.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", geometry97.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", geometry97.EnvelopeInternal.MaxY);

                    insert.Parameters.Clear();
                    foreach (var value in param)
                        insert.Parameters.AddWithValue(value.Key, value.Value);
                    insert.ExecuteNonQuery();

                    if ((idx + 1) % 10000 == 0 || idx + 1 == features.Count)
                        baseDao.WriteLog($"FM_FOREST 已寫入 {idx + 1} 筆，等待提交。");
                    idx++;
                }

                baseDao.WriteLog($"開始 FM 地籍化，本次匯入 {features.Count} 筆。");
                long relations = InsertForestCadastralRelations(connection, transaction);
                transaction.Commit();
                baseDao.WriteLog($"FM_FOREST 匯入與地籍化已提交，新增 {relations} 筆地籍關聯。");
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
                state = "FM_FOREST 匯入或地籍化失敗，請查看伺服器紀錄。";
            }

            nowTime = System.DateTime.Now;
            TimeSpan ts = nowTime.Subtract(startTime);
            baseDao.WriteLog("寫完資料庫總共花費" + ts.TotalSeconds + "秒");

            return state;
        }

        private static long InsertForestCadastralRelations(SqlConnection connection, SqlTransaction transaction)
        {
            using var command = new SqlCommand(@"
                ;WITH intersections AS
                (
                    SELECT land.[FC_ID], forest.[FM_ID],
                        land.[SHAPE97].STBuffer(0.0000001).STIntersection(forest.[SHAPE97]).STArea()
                            / NULLIF(land.[SHAPE97].STArea(), 0) AS [FC_RATIO]
                    FROM #ImportedForest AS imported
                    INNER JOIN [FM_GEO_DATA] AS forest
                        ON forest.[FM_ID] = imported.[FM_ID] AND forest.[TYPE_ID] = 1
                    INNER JOIN [FC_GEO_DATA] AS land ON NOT
                    (
                        land.[XMIN97] > forest.[XMAX97] OR land.[XMAX97] < forest.[XMIN97]
                        OR land.[YMIN97] > forest.[YMAX97] OR land.[YMAX97] < forest.[YMIN97]
                    )
                    AND land.[SHAPE97].STIntersects(forest.[SHAPE97]) = 1
                    WHERE EXISTS (SELECT 1 FROM [FC_VALID_LAND] AS active WHERE active.[SID] = land.[FC_ID])
                ),
                relations AS
                (
                    SELECT [FC_ID], [FM_ID], MAX([FC_RATIO]) AS [FC_RATIO]
                    FROM intersections WHERE [FC_RATIO] >= 0.011
                    GROUP BY [FC_ID], [FM_ID]
                )
                INSERT INTO [FCM_CONNECTION] ([FC_ID], [FM_TYPE], [FM_ID], [FC_RATIO], [UPDATETIME])
                SELECT r.[FC_ID], 1, r.[FM_ID], r.[FC_RATIO], GETDATE()
                FROM relations AS r
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM [FCM_CONNECTION] AS existing WITH (UPDLOCK, HOLDLOCK)
                    WHERE existing.[FC_ID] = r.[FC_ID] AND existing.[FM_TYPE] = 1
                        AND existing.[FM_ID] = r.[FM_ID]
                );
                SELECT ROWCOUNT_BIG();", connection, transaction) { CommandTimeout = 3600 };
            return (long)command.ExecuteScalar();
        }

        public class FeatureComparer2 : IComparer
        {
            public int Compare(object a, object b)
            {
                Feature pa = a as Feature;
                Feature pb = b as Feature;
                if (pa == pb) return 0;
                if (pa == null) return -1;
                if (pb == null) return 1;

                int pfida = Int32.Parse(pa.Attributes["PF_ID"].ToString());
                int pfidb = Int32.Parse(pb.Attributes["PF_ID"].ToString());

                int pfidcompare = pfida.CompareTo(pfidb);

                return pfidcompare;
            }
        }

        public String ImportType2ToDB(string target)
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;
            string state = string.Empty;
            string shpFilename = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFilePath")["Type2Path"];

            if (!File.Exists(shpFilename))
            {
                baseDao.WriteLog(shpFilename + "找不到檔案");
                return "File Not Found.";
            }

            try
            {
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                String dbfFilename = Path.ChangeExtension(shpFilename, ".dbf");
                String cpgFilename = Path.ChangeExtension(shpFilename, ".cpg");
                String prjFilename = Path.ChangeExtension(shpFilename, ".prj");

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                }
                DBFReader dbfReader = new DBFReader(dbfFilename, Encoding.UTF8, bIsUTF8);
                // 讀出全部的屬性
                DataTable _attribute = dbfReader.ReadToDataTable();

                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog(target + "讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性
                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);
                    
                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;

                    // 要
                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                features.Sort(new FeatureComparer2());

                String strSQL = @"
                    INSERT INTO [FM_PROTECTION_DATA] 
                    ( 
                        [PF_ID], [CNAME], [DIST], [AREA_HA], [EDITION], [UPDATETIME]
                    )
                    VALUES
                    (
                        @PF_ID, @CNAME, @DIST, @AREA_HA, null, null
                    );
                    INSERT INTO [FM_GEO_DATA] 
                    ( 
                        [TYPE_ID], [FM_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        2, (SELECT MAX([SID]) FROM FM_PROTECTION_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null, null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    );
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                foreach (Feature feature in features)
                {
                    String tSQL = strSQL;
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    // FM_PROTECTION_DATA
                    param.Add("@PF_ID", feature.Attributes["PF_ID"].ToString());
                    param.Add("@AREA_HA", feature.Attributes["Area_ha"].ToString());
                    param.Add("@DIST", feature.Attributes["Dist"].ToString());
                    param.Add("@CNAME", feature.Attributes["CNAME"].ToString());

                    string[] pftypes = feature.Attributes["C_PFTYPE"].ToString().Split(',');
                    for (int i = 0; i < pftypes.Length; i++)
                    {
                        if (pftypes[i] == "") continue;

                        string iSQL = string.Format(@"
                            INSERT INTO [FM_PROTECTION_TYPE]
                            (
                                [FM_ID], [PID]
                            )
                            VALUES
                            (
                                (SELECT MAX([SID]) FROM FM_PROTECTION_DATA), '{0}'
                            );
                        ", pftypes[i]);

                        tSQL += iSQL;
                    }

                    // FM_GEO_DATA
                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    param.Add("@EPSG", feature.Geometry.SRID);
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));
                    param.Add("@SHAPE97", strWKT.Replace("Z", ""));

                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    param.Add("@XMIN97", feature.Geometry.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", feature.Geometry.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", feature.Geometry.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", feature.Geometry.EnvelopeInternal.MaxY);

                    paramList.Add(param);

                    //每1筆處理一次
                    baseDao.ExcuteByTransaction(tSQL, paramList.ToArray());
                    paramList = new List<Dictionary<String, Object>>();

                    if (idx % 10000 == 0 || (idx + 1) == features.Count)
                        baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");

                    idx++;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            nowTime = System.DateTime.Now;
            TimeSpan ts = nowTime.Subtract(startTime);
            baseDao.WriteLog("寫完資料庫總共花費" + ts.TotalSeconds + "秒");

            return state;
        }
        public String ImportType3ToDB(string target)
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;
            string state = string.Empty;
            string shpFilename = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFilePath")["Type3Path"];

            if (!File.Exists(shpFilename))
            {
                baseDao.WriteLog(shpFilename + "找不到檔案");
                return "File Not Found.";
            }

            try
            {
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                String dbfFilename = Path.ChangeExtension(shpFilename, ".dbf");
                String cpgFilename = Path.ChangeExtension(shpFilename, ".cpg");
                String prjFilename = Path.ChangeExtension(shpFilename, ".prj");

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                }

                DBFReader dbfReader = new DBFReader(dbfFilename, Encoding.UTF8, bIsUTF8);
                // 讀出全部的屬性
                DataTable _attribute = dbfReader.ReadToDataTable();

                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog(target + "讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性
                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);

                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;
                    // 要
                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                String strSQL = @"
                    INSERT INTO [FM_RECREATION_DATA] 
                    ( 
                        [NAME], [NAME_EN], [DIST], [MANAGER], [PUBLISH], [AREA_HA], [EDITION], [UPDATETIME]
                    )
                    VALUES
                    (
                        @NAME, @NAME_EN, @DIST, @MANAGER, @PUBLISH, @AREA_HA, @EDITION, null
                    )
                    INSERT INTO [FM_GEO_DATA] 
                    ( 
                        [TYPE_ID], [FM_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        3, (SELECT MAX([SID]) FROM FM_RECREATION_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null, null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    )
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    // FM_RECREATION_DATA
                    param.Add("@NAME", feature.Attributes["NAME"].ToString());
                    param.Add("@NAME_EN", feature.Attributes["ENAME"].ToString());
                    param.Add("@DIST", feature.Attributes["C_DIST"].ToString());
                    param.Add("@MANAGER", feature.Attributes["Manager"].ToString());
                    param.Add("@PUBLISH", feature.Attributes["Publish"].ToString());
                    param.Add("@AREA_HA", feature.Attributes["Area_ha"].ToString());
                    param.Add("@EDITION", feature.Attributes["Edition"].ToString());

                    // FM_GEO_DATA
                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    param.Add("@EPSG", feature.Geometry.SRID);
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));
                    param.Add("@SHAPE97", strWKT.Replace("Z", ""));

                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    param.Add("@XMIN97", feature.Geometry.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", feature.Geometry.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", feature.Geometry.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", feature.Geometry.EnvelopeInternal.MaxY);

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }
                    idx++;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            nowTime = System.DateTime.Now;
            TimeSpan ts = nowTime.Subtract(startTime);
            baseDao.WriteLog("寫完資料庫總共花費" + ts.TotalSeconds + "秒");

            return state;
        }
        public String ImportType4ToDB(string target)
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;
            string state = string.Empty;
            string shpFilename = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFilePath")["Type4Path"];

            if (!File.Exists(shpFilename))
            {
                baseDao.WriteLog(shpFilename + "找不到檔案");
                return "File Not Found.";
            }

            try
            {
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                String dbfFilename = Path.ChangeExtension(shpFilename, ".dbf");
                String cpgFilename = Path.ChangeExtension(shpFilename, ".cpg");
                String prjFilename = Path.ChangeExtension(shpFilename, ".prj");

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                }
                DBFReader dbfReader = new DBFReader(dbfFilename, Encoding.UTF8, bIsUTF8);
                // 讀出全部的屬性
                DataTable _attribute = dbfReader.ReadToDataTable();

                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog(target + "讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性
                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);

                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;
                    // 要
                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                String strSQL = @"
                    INSERT INTO [FM_RESEARCH_DATA] 
                    ( 
                        [NAME], [MANAGER], [NOTE], [AREA_HA], [EDITION], [UPDATETIME]
                    )
                    VALUES
                    (
                        @NAME, @MANAGER, @NOTE, @AREA_HA, null, null
                    )
                    INSERT INTO [FM_GEO_DATA] 
                    ( 
                        [TYPE_ID], [FM_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        4, (SELECT MAX([SID]) FROM FM_RESEARCH_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null, null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    )
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    // FM_RECREATION_DATA
                    param.Add("@NAME", feature.Attributes["NAME"].ToString());
                    param.Add("@MANAGER", feature.Attributes["MANAGER"].ToString());
                    param.Add("@NOTE", feature.Attributes["NOTE"].ToString());
                    param.Add("@AREA_HA", feature.Attributes["AREA_HA"].ToString());
                    // param.Add("@EDITION", feature.Attributes["Edition"].ToString());


                    // FM_GEO_DATA
                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    param.Add("@EPSG", feature.Geometry.SRID);
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));
                    param.Add("@SHAPE97", strWKT.Replace("Z", ""));

                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    param.Add("@XMIN97", feature.Geometry.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", feature.Geometry.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", feature.Geometry.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", feature.Geometry.EnvelopeInternal.MaxY);

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }
                    idx++;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            nowTime = System.DateTime.Now;
            TimeSpan ts = nowTime.Subtract(startTime);
            baseDao.WriteLog("寫完資料庫總共花費" + ts.TotalSeconds + "秒");

            return state;
        }

        public String ImportTypeFWToDB(string target)
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;
            string state = string.Empty;
            string shpFilename = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFilePath")["TypeFWPath"];

            if (!File.Exists(shpFilename))
            {
                baseDao.WriteLog(shpFilename + "找不到檔案");
                return "File Not Found.";
            }

            try
            {
                DataTable disttable = GetDistTable();

                // 因讀取編碼有問題暫作出DIC來對應名稱
                /* Dictionary<string, string> dicofdata = new Dictionary<string, string>();
                dicofdata.Add("1", "無");
                dicofdata.Add("2", "無");
                dicofdata.Add("3", "無");
                dicofdata.Add("4", "無");
                dicofdata.Add("5", "三峽");
                dicofdata.Add("6", "大武");
                dicofdata.Add("7", "關仔嶺");
                dicofdata.Add("8", "大湖");
                dicofdata.Add("9", "大溪");
                dicofdata.Add("10", "大溪");
                dicofdata.Add("11", "丹大");
                dicofdata.Add("12", "丹大、竹山");
                dicofdata.Add("13", "六龜");
                dicofdata.Add("14", "太平山");
                dicofdata.Add("15", "水里");
                dicofdata.Add("16", "冬山");
                dicofdata.Add("17", "台中");
                dicofdata.Add("18", "台中、水里");
                dicofdata.Add("19", "台中、埔里");
                dicofdata.Add("20", "台北");
                dicofdata.Add("21", "台北、礁溪");
                dicofdata.Add("22", "玉井");
                dicofdata.Add("23", "玉里");
                dicofdata.Add("24", "成功");
                dicofdata.Add("25", "竹山");
                dicofdata.Add("26", "竹東");
                dicofdata.Add("27", "知本");
                dicofdata.Add("28", "阿里山");
                dicofdata.Add("29", "南華");
                dicofdata.Add("30", "南澳");
                dicofdata.Add("31", "恆春");
                dicofdata.Add("32", "埔里");
                dicofdata.Add("33", "埔里、水里、丹大");
                dicofdata.Add("34", "烏來");
                dicofdata.Add("35", "梨山");
                dicofdata.Add("36", "署直轄");
                dicofdata.Add("37", "新城");
                dicofdata.Add("38", "萬榮");
                dicofdata.Add("39", "旗山");
                dicofdata.Add("40", "潮州");
                dicofdata.Add("41", "潮州、恆春");
                dicofdata.Add("42", "鞍馬山");
                dicofdata.Add("43", "奮起湖");
                dicofdata.Add("44", "礁溪");
                dicofdata.Add("45", "雙崎");
                dicofdata.Add("46", "關山");
                dicofdata.Add("47", "麗陽");
                dicofdata.Add("48", "觸口"); */

                /* Dictionary<string, string> dicofdata2 = new Dictionary<string, string>();
                dicofdata2.Add("1", "台東");
                dicofdata2.Add("2", "屏東");
                dicofdata2.Add("3", "嘉義");
                dicofdata2.Add("4", "羅東");
                dicofdata2.Add("5", "新竹");
                dicofdata2.Add("6", "台東");
                dicofdata2.Add("7", "嘉義");
                dicofdata2.Add("8", "新竹");
                dicofdata2.Add("9", "羅東");
                dicofdata2.Add("10", "新竹");
                dicofdata2.Add("11", "南投");
                dicofdata2.Add("12", "南投");
                dicofdata2.Add("13", "屏東");
                dicofdata2.Add("14", "羅東");
                dicofdata2.Add("15", "南投");
                dicofdata2.Add("16", "羅東");
                dicofdata2.Add("17", "南投");
                dicofdata2.Add("18", "南投");
                dicofdata2.Add("19", "南投");
                dicofdata2.Add("20", "羅東");
                dicofdata2.Add("21", "羅東");
                dicofdata2.Add("22", "嘉義");
                dicofdata2.Add("23", "花蓮");
                dicofdata2.Add("24", "台東");
                dicofdata2.Add("25", "南投");
                dicofdata2.Add("26", "新竹");
                dicofdata2.Add("27", "台東");
                dicofdata2.Add("28", "嘉義");
                dicofdata2.Add("29", "花蓮");
                dicofdata2.Add("30", "羅東");
                dicofdata2.Add("31", "屏東");
                dicofdata2.Add("32", "南投");
                dicofdata2.Add("33", "南投");
                dicofdata2.Add("34", "新竹");
                dicofdata2.Add("35", "東勢");
                dicofdata2.Add("36", "嘉義");
                dicofdata2.Add("37", "花蓮");
                dicofdata2.Add("38", "花蓮");
                dicofdata2.Add("39", "屏東");
                dicofdata2.Add("40", "屏東");
                dicofdata2.Add("41", "屏東");
                dicofdata2.Add("42", "東勢");
                dicofdata2.Add("43", "嘉義");
                dicofdata2.Add("44", "羅東");
                dicofdata2.Add("45", "東勢");
                dicofdata2.Add("46", "台東");
                dicofdata2.Add("47", "東勢");
                dicofdata2.Add("48", "嘉義"); */

                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                String dbfFilename = Path.ChangeExtension(shpFilename, ".dbf");
                String cpgFilename = Path.ChangeExtension(shpFilename, ".cpg");
                String prjFilename = Path.ChangeExtension(shpFilename, ".prj");

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                }
                DBFReader dbfReader = new DBFReader(dbfFilename, Encoding.UTF8, bIsUTF8);
                // 讀出全部的屬性
                DataTable _attribute = dbfReader.ReadToDataTable();

                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog(target + "讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性

                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);

                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;
                    // 要
                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                String strSQL = @"
                    INSERT INTO [FW_MAIN_DATA] 
                    ( 
                        [NAME], [DIST], [EDITION], [UPDATETIME]
                    )
                    VALUES
                    (
                        @NAME, @DIST, null, null
                    )
                    INSERT INTO [FW_GEO_DATA] 
                    ( 
                        [FW_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        (SELECT MAX([SID]) FROM FW_MAIN_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null, null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    )
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    // FM_RECREATION_DATA
                    param.Add("@NAME", feature.Attributes["STATION"].ToString());
                    // string idxs = feature.Attributes["WID"].ToString();
                    // string station = dicofdata[idxs];
                    // param.Add("@NAME", station);

                    // 取得DIST編碼
                    String DistName = feature.Attributes["DIST"].ToString();
                    // String DistName = dicofdata2[idxs];

                    if (DistName == "宜蘭")
                        DistName = "羅東";
                    else if (DistName == "台中")
                        DistName = "東勢";

                    String DistCode = disttable.Select("NAME like '%" + DistName + "%'")[0]["DID"].ToString();
                    param.Add("@DIST", DistCode);

                    // FM_GEO_DATA
                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    Geometry epsg3825 = CoordinateTransform.ProjectGeomtryTo3825(wgs84);
                    String str3825 = epsg3825.AsText();
                    
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));
                    
                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    string WID = feature.Attributes["WID"].ToString();
                    if (WID == "48" || WID == "49")
                    {
                        param.Add("@EPSG", "3825");
                        param.Add("@SHAPE97", str3825.Replace("Z", ""));
                        param.Add("@XMIN97", epsg3825.EnvelopeInternal.MinX);
                        param.Add("@XMAX97", epsg3825.EnvelopeInternal.MaxX);
                        param.Add("@YMIN97", epsg3825.EnvelopeInternal.MinY);
                        param.Add("@YMAX97", epsg3825.EnvelopeInternal.MaxY);
                    }
                    else
                    {
                        param.Add("@EPSG", feature.Geometry.SRID);
                        param.Add("@SHAPE97", strWKT.Replace("Z", ""));
                        param.Add("@XMIN97", feature.Geometry.EnvelopeInternal.MinX);
                        param.Add("@XMAX97", feature.Geometry.EnvelopeInternal.MaxX);
                        param.Add("@YMIN97", feature.Geometry.EnvelopeInternal.MinY);
                        param.Add("@YMAX97", feature.Geometry.EnvelopeInternal.MaxY);
                    }

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }
                    idx++;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            nowTime = System.DateTime.Now;
            TimeSpan ts = nowTime.Subtract(startTime);
            baseDao.WriteLog("寫完資料庫總共花費" + ts.TotalSeconds + "秒");

            return state;
        }
        public String ImportTypeMUToDB(string target)
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;
            string state = string.Empty;
            string shpFilename = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFilePath")["TypeMUPath"];

            if (!File.Exists(shpFilename))
            {
                baseDao.WriteLog(shpFilename + "找不到檔案");
                return "File Not Found.";
            }

            try
            {
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                String dbfFilename = Path.ChangeExtension(shpFilename, ".dbf");
                String cpgFilename = Path.ChangeExtension(shpFilename, ".cpg");
                String prjFilename = Path.ChangeExtension(shpFilename, ".prj");

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                }
                DBFReader dbfReader = new DBFReader(dbfFilename, Encoding.UTF8, bIsUTF8);
                // 讀出全部的屬性
                DataTable _attribute = dbfReader.ReadToDataTable();

                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog(target + "讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性

                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);

                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;
                    // 要
                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                String strSQL = @"
                    INSERT INTO [MGT_Unit]
                    ( 
                        [MU_Boundary]
                    )
                    VALUES
                    (
                        geometry::STGeomFromText(@SHAPE97, 3826).MakeValid()
                    )
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    param.Add("@SHAPE97", strWKT.Replace("Z", ""));

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }
                    idx++;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            nowTime = System.DateTime.Now;
            TimeSpan ts = nowTime.Subtract(startTime);
            baseDao.WriteLog("寫完資料庫總共花費" + ts.TotalSeconds + "秒");

            return state;
        }
        public class FeatureComparer3 : IComparer
        {
            public int Compare(object a, object b)
            {
                Feature pa = a as Feature;
                Feature pb = b as Feature;
                if (pa == pb) return 0;
                if (pa == null) return -1;
                if (pb == null) return 1;

                //int dista = Int32.Parse(pa.Attributes["DIST"].ToString());
                //int distb = Int32.Parse(pb.Attributes["DIST"].ToString());

                int wknga = Int32.Parse(pa.Attributes["WKNG"].ToString());
                int wkngb = Int32.Parse(pb.Attributes["WKNG"].ToString());

                //int distcompare = dista.CompareTo(distb);
                int wkngcompare = wknga.CompareTo(wkngb);

                //return distcompare == 0 ? wkngcompare : distcompare;

                return wkngcompare;
            }
        }
        public String ImprotTypeFFToDB(string target)
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;
            string state = string.Empty;
            string shpFilename = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFilePath")["TypeFFPath"];

            if (!File.Exists(shpFilename))
            {
                baseDao.WriteLog(shpFilename + "找不到檔案");
                return "File Not Found.";
            }

            try
            {
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                String dbfFilename = Path.ChangeExtension(shpFilename, ".dbf");
                String cpgFilename = Path.ChangeExtension(shpFilename, ".cpg");
                String prjFilename = Path.ChangeExtension(shpFilename, ".prj");

                Int32 nSRID = 3826;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                }
                DBFReader dbfReader = new DBFReader(dbfFilename, Encoding.UTF8, bIsUTF8);
                // 讀出全部的屬性
                DataTable _attribute = dbfReader.ReadToDataTable();

                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog(target + "讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性

                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);

                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;
                    // 要
                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);

                    nCurrentIdx++;
                }

                features.Sort(new FeatureComparer3());

                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                String strSQL = @"
                    INSERT INTO [FM_WKNG_DATA] 
                    ( 
                        [WKNG], [DIST], [YEAR], [AREA_HA], [EDITION], [UPDATETIME]
                    )
                    VALUES
                    (
                        @WKNG, @DIST, @YEAR, null, null, GETDATE()
                    )
                    INSERT INTO [FM_WKNG_GEO_DATA] 
                    ( 
                        [TYPE_ID], [FF_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        @TYPE_ID, (SELECT MAX([SID]) FROM FM_WKNG_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, GETDATE(), null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    )
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    param.Add("@TYPE_ID", 1);

                    param.Add("@WKNG", feature.Attributes["WKNG"].ToString());
                    param.Add("@DIST", feature.Attributes["DIST"].ToString());
                    param.Add("@YEAR", "114");

                    // FF_GEO_DATA
                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    Geometry epsg3825 = CoordinateTransform.ProjectGeomtryTo3826(wgs84);
                    String str3825 = epsg3825.AsText();

                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));

                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    param.Add("@EPSG", feature.Geometry.SRID);
                    param.Add("@SHAPE97", strWKT.Replace("Z", ""));
                    param.Add("@XMIN97", feature.Geometry.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", feature.Geometry.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", feature.Geometry.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", feature.Geometry.EnvelopeInternal.MaxY);

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }
                    idx++;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            nowTime = System.DateTime.Now;
            TimeSpan ts = nowTime.Subtract(startTime);
            baseDao.WriteLog("寫完資料庫總共花費" + ts.TotalSeconds + "秒");

            return state;
        }

        public DataTable GetDistTable()
        {
            DataTable dt = new DataTable();

            try
            {
                String strSQL = @"
                    SELECT * FROM [FM_C_DIST]
                ";
                dt = baseDao.getDataTable(strSQL);
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return dt;
        }

        static double ConvertBytesToMegabytes(long bytes)
        {
            return (bytes / 1024f) / 1024f;
        }

        public List<PortFiles.ItemFileState> getShpFileList()
        {
            string shpFloder = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
            string[] fileEntries = Directory.GetFiles(shpFloder, "*.shp");

            List<PortFiles.ItemFileState> list = new List<PortFiles.ItemFileState>();

            for (int i = 0; i < fileEntries.Length; i++)
            {
                PortFiles.ItemFileState item = new PortFiles.ItemFileState();
                item.No = i + 1;
                item.Name = Path.GetFileName(fileEntries[i]);

                System.IO.FileInfo files = new System.IO.FileInfo(fileEntries[i]);
                long length = files.Length;
                item.MegaByte = ConvertBytesToMegabytes(length);

                String dbfFilename = Path.ChangeExtension(fileEntries[i], ".dbf");
                String cpgFilename = Path.ChangeExtension(fileEntries[i], ".cpg");
                String prjFilename = Path.ChangeExtension(fileEntries[i], ".prj");

                if (!File.Exists(dbfFilename) || !File.Exists(cpgFilename) || !File.Exists(prjFilename))
                    item.Completeness = false;
                else
                    item.Completeness = true;

                item.LastWriteTime = files.LastWriteTime;

                list.Add(item);
            }

            return list;
        }
        public PortFiles.YearMonth GetNewestYearMonth()
        {
            PortFiles.YearMonth data = new PortFiles.YearMonth();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM FCT_VERSION WHERE CREATETIME=(SELECT MAX(CREATETIME) FROM FCT_VERSION);
                ");

                DataTable dt = baseDao.getDataTable(strSQL);

                if (dt.Rows.Count > 0)
                {
                    data.Sid = dt.Rows[0]["SID"].ToString();
                    data.Year = dt.Rows[0]["YEAR"].ToString();
                    data.Month = dt.Rows[0]["MONTH"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<PortFiles.ItemExportVersion> GetExportVersionList(PortFiles.YearMonth _post)
        {
            List<PortFiles.ItemExportVersion> datalist = new List<PortFiles.ItemExportVersion>();

            string strSQL = string.Empty;
            strSQL = string.Format(@"
                SELECT * FROM FCT_UPLOAD_DETAIL
                LEFT JOIN FC_C_COUNTY ON FCT_UPLOAD_DETAIL.CITY = FC_C_COUNTY.COUNTY
                LEFT JOIN US_ACCOUNT ON US_ACCOUNT.SID = FCT_UPLOAD_DETAIL.USER_ID
                WHERE VER_ID=@VER_ID
            ");

            List<SqlParameter> p = new List<SqlParameter>();
            p.Add(new SqlParameter("@VER_ID", _post.Sid));

            DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

            foreach (DataRow r in dt.Rows)
            {
                PortFiles.ItemExportVersion tmp = new PortFiles.ItemExportVersion();

                tmp.VersionId = r["VER_ID"].ToString();
                tmp.FileName = r["FILENAME"].ToString();
                tmp.CityName = r["COUNTY_C"].ToString();
                tmp.Amount = r["AMOUNT"].ToString();
                tmp.UserName = r["NAME"].ToString();
                tmp.ExecutionTime = (DateTime)r["RECORDTIME"];

                datalist.Add(tmp);
            }

            return datalist;
        }
        //解析SHPFILE
        public List<Feature> ParsingFiles(string FileName)
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;
            string state = string.Empty;
            string shpFilename = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"] + FileName;
            List<Feature> features = new List<Feature>();

            if (!File.Exists(shpFilename))
            {
                return features;
            }

            try
            {
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                String dbfFilename = Path.ChangeExtension(shpFilename, ".dbf");
                String cpgFilename = Path.ChangeExtension(shpFilename, ".cpg");
                String prjFilename = Path.ChangeExtension(shpFilename, ".prj");

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                }
                DBFReader dbfReader = new DBFReader(dbfFilename, Encoding.UTF8, bIsUTF8);
                // 讀出全部的屬性
                DataTable _attribute = dbfReader.ReadToDataTable();

                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog("讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性
                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);

                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;

                    geometry.SRID = nSRID;
                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);
                    
                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return features;
        }
        public PortFiles.ItemPrasingFile ParsingShpfile(PortFiles.PostTargetCity _post)
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;

            PortFiles.ItemPrasingFile data = new PortFiles.ItemPrasingFile();
            List<Feature> shplist = ParsingFiles(_post.Filename);

            if (shplist.Count > 0)
            {
                Dictionary<string, PortFiles.DicObject> TstringDic = GetTStringTable(shplist[0].Attributes["縣市碼"].ToString());
                var twCulture = new System.Globalization.CultureInfo("zh-TW", true);
                twCulture.DateTimeFormat.Calendar = new System.Globalization.TaiwanCalendar();

                List<PortFiles.CompareList> clist = new List<PortFiles.CompareList>();
                int cidx = 1;

                DateTime compareTime = System.DateTime.Now;
                foreach (Feature feature in shplist)
                {
                    string cdate = "";
                    try
                    {
                        //民國字串這邊要將字串補到8個字元，才能執行轉換
                        var dateString = feature.Attributes["轉檔日"].ToString();
                        dateString = dateString.PadLeft(8, '0');
                        DateTime date = DateTime.ParseExact(dateString, "yMMdd", twCulture);
                        cdate = date.ToString("yyyy-MM-dd HH:mm:ss.fffffff");
                    }
                    catch
                    {
                        cdate = "";
                    }

                    // 用段號當KEY
                    string key = feature.Attributes["段號"].ToString();

                    // 登日期不足長度7時 補0
                    string logdate = feature.Attributes["登日期"].ToString();
                    logdate = logdate.PadLeft(7, '0');

                    string tstring = feature.Attributes["縣市碼"] + ";" + feature.Attributes["鄉鎮碼"] + ";" + feature.Attributes["事所碼"] + ";" + feature.Attributes["宗地母"] + ";" + feature.Attributes["宗地子"] + ";" +
                                feature.Attributes["段碼"] + ";" + feature.Attributes["小段碼"] + ";" + feature.Attributes["段延碼"] + ";" + feature.Attributes["段號"] + ";" +
                                feature.Attributes["地號"] + ";" + logdate + ";" + feature.Attributes["登因碼"] + ";" +
                                feature.Attributes["登面積"] + ";" + feature.Attributes["使分碼"] + ";" + feature.Attributes["使類碼"] + ";" +
                                feature.Attributes["公告值"] + ";" + feature.Attributes["公告價"] + ";" + cdate;

                    PortFiles.DicObject dstring = null;
                    bool hasvalue = TstringDic.TryGetValue(key, out dstring);
                    
                    if (hasvalue == true) // 有在資料庫找到資料
                    {
                        string tmpstr = TstringDic[key].TString;
                        if (tstring != tmpstr) //異動
                        {
                            PortFiles.CompareList tmp = new PortFiles.CompareList();
                            tmp.No = cidx++;
                            tmp.CityCode = feature.Attributes["縣市碼"].ToString();
                            tmp.TownCode = feature.Attributes["鄉鎮碼"].ToString();
                            tmp.UnitCode = feature.Attributes["事所碼"].ToString();
                            tmp.PmNo = feature.Attributes["宗地母"].ToString();
                            tmp.PcNo = feature.Attributes["宗地子"].ToString();
                            tmp.ScNo = feature.Attributes["段碼"].ToString();
                            tmp.ScCode = feature.Attributes["小段碼"].ToString();
                            tmp.ScNoExt = feature.Attributes["段延碼"].ToString();
                            tmp.LandCode = feature.Attributes["段號"].ToString();
                            tmp.LandNo = feature.Attributes["地號"].ToString();
                            tmp.RegDate = feature.Attributes["登日期"].ToString();
                            tmp.RegCode = feature.Attributes["登因碼"].ToString();
                            // tmp.LcCode = feature.Attributes["地目碼"].ToString();
                            // tmp.LgCode = feature.Attributes["等則碼"].ToString();
                            tmp.RegArea = feature.Attributes["登面積"].ToString();
                            tmp.Zoning = feature.Attributes["使分碼"].ToString();
                            tmp.LcLass = feature.Attributes["使類碼"].ToString();
                            tmp.AlValue = feature.Attributes["公告值"].ToString();
                            tmp.AlPrice = feature.Attributes["公告價"].ToString();
                            tmp.BuildDate = feature.Attributes["轉檔日"].ToString();
                            tmp.CityName = feature.Attributes["縣市"].ToString();
                            tmp.TownName = feature.Attributes["鄉鎮"].ToString();
                            tmp.LandName = feature.Attributes["段"].ToString();

                            Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                            String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                            String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                            tmp.Epsg = feature.Geometry.SRID;
                            tmp.WktString84 = strWGS84;
                            tmp.WktString97 = strWKT;

                            tmp.State = "資料異動";

                            clist.Add(tmp);
                        }
                        else //資料一樣沒異動
                        {
                            
                        }
                        TstringDic[key].HasSearch = true; //如果有被找到 在資料庫Dictionary 標示true代表他有被找到 (未被找到當作刪除)
                    }
                    else // 沒有在資料庫找到資料
                    {
                        PortFiles.CompareList tmp = new PortFiles.CompareList();
                        tmp.No = cidx++;
                        tmp.CityCode = feature.Attributes["縣市碼"].ToString();
                        tmp.TownCode = feature.Attributes["鄉鎮碼"].ToString();
                        tmp.UnitCode = feature.Attributes["事所碼"].ToString();
                        tmp.PmNo = feature.Attributes["宗地母"].ToString();
                        tmp.PcNo = feature.Attributes["宗地子"].ToString();
                        tmp.ScNo = feature.Attributes["段碼"].ToString();
                        tmp.ScCode = feature.Attributes["小段碼"].ToString();
                        tmp.ScNoExt = feature.Attributes["段延碼"].ToString();
                        tmp.LandCode = feature.Attributes["段號"].ToString();
                        tmp.LandNo = feature.Attributes["地號"].ToString();
                        tmp.RegDate = feature.Attributes["登日期"].ToString();
                        tmp.RegCode = feature.Attributes["登因碼"].ToString();
                        // tmp.LcCode = feature.Attributes["地目碼"].ToString();
                        // tmp.LgCode = feature.Attributes["等則碼"].ToString();
                        tmp.RegArea = feature.Attributes["登面積"].ToString();
                        tmp.Zoning = feature.Attributes["使分碼"].ToString();
                        tmp.LcLass = feature.Attributes["使類碼"].ToString();
                        tmp.AlValue = feature.Attributes["公告值"].ToString();
                        tmp.AlPrice = feature.Attributes["公告價"].ToString();
                        tmp.BuildDate = feature.Attributes["轉檔日"].ToString();
                        tmp.CityName = feature.Attributes["縣市"].ToString();
                        tmp.TownName = feature.Attributes["鄉鎮"].ToString();
                        tmp.LandName = feature.Attributes["段"].ToString();

                        Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                        String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                        String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串
                        tmp.Epsg = feature.Geometry.SRID;
                        tmp.WktString84 = strWGS84;
                        tmp.WktString97 = strWKT;

                        tmp.State = "地籍新增";

                        clist.Add(tmp);
                    }
                }

                // 檢查需要刪除的部分
                foreach (var d in TstringDic)
                {
                    if (d.Value.HasSearch == false)
                    {
                        PortFiles.CompareList tmp = new PortFiles.CompareList();
                        tmp.No = cidx++;
                        tmp.CityCode = d.Value.CityCode;
                        tmp.TownCode = d.Value.TownCode;
                        tmp.UnitCode = d.Value.UnitCode;
                        tmp.PmNo = d.Value.PmNo;
                        tmp.PcNo = d.Value.PcNo;
                        tmp.ScNo = d.Value.ScNo;
                        tmp.ScCode = d.Value.ScCode;
                        tmp.ScNoExt = d.Value.ScNoExt;
                        tmp.LandCode = d.Value.LandCode;
                        tmp.LandNo = d.Value.LandNo;
                        tmp.RegDate = d.Value.RegDate;
                        tmp.RegCode = d.Value.RegCode;
                        // tmp.LcCode = d.Value.LcCode;
                        // tmp.LgCode = d.Value.LgCode;
                        tmp.RegArea = d.Value.RegArea;
                        tmp.Zoning = d.Value.Zoning;
                        tmp.LcLass = d.Value.LcLass;
                        tmp.AlValue = d.Value.AlValue;
                        tmp.AlPrice = d.Value.AlPrice;
                        tmp.BuildDate = d.Value.BuildDate;
                        tmp.CityName = d.Value.CityName;
                        tmp.TownName = d.Value.TownName;
                        tmp.LandName = d.Value.LandName;
                        tmp.Epsg = d.Value.Epsg;
                        tmp.WktString84 = d.Value.Wkt84String;
                        tmp.WktString97 = d.Value.Wkt97String;

                        tmp.State = "地籍刪除";

                        clist.Add(tmp);
                    }
                }

                nowTime = System.DateTime.Now;
                TimeSpan tss2 = nowTime.Subtract(compareTime);
                baseDao.WriteLog("比較部分花費" + tss2.TotalSeconds + "秒");
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog("全部總共花費" + tss.TotalSeconds + "秒");

                string cityname = _post.Filename.Split('.')[0];
                data.City = cityname;
                data.NewVersionNum = shplist.Count;
                data.OldVersionNum = TstringDic.Count;
                data.CompareLists = clist;
                data.SpentTime = Math.Round(tss.TotalSeconds, 0).ToString();
            }

            return data;
        }
        public Dictionary<string, PortFiles.DicObject> GetTStringTable(string citycode)
        {
            string strSQL = @"
                SELECT ma.*
                    ,(ma.[COUNTY_CODE] + ';' +
                    ma.[TOWN_CODE] + ';' +
                    ma.[UNIT_CODE] + ';' +
                    ma.[PM_NO] + ';' +
                    ma.[PC_NO] + ';' +
                    ma.[SC_NO] + ';' +
                    ma.[SC_CODE] + ';' +
                    ma.[SC_NO_EXT] + ';' +
                    ma.[LAND_CODE] + ';' +
                    ma.[LAND_NO] + ';' +
                    ma.[REG_DATE] + ';' +
                    ma.[REG_CODE] + ';' +
                    ma.[REG_AREA] + ';' +
                    ma.[ZONING] + ';' +
                    ma.[LC_LASS] + ';' +
                    ma.[AL_VALUE] + ';' +
                    ma.[AL_PRICE] + ';' +
                    ISNULL(convert(nvarchar,ma.[BUILDDATE]), '')) AS TString
                    ,fc.[COUNTY_C]
                    ,ft.[TOWN_C]
                    ,fs.[SEC_C]
                    ,fg.SHAPE84.STAsText() as wkt84String
                    ,fg.SHAPE97.STAsText() as wkt97String
                    ,fg.EPSG
                    FROM FC_MAIN_DATA as ma
                    LEFT JOIN FC_C_COUNTY as fc on fc.[COUNTY] = ma.[COUNTY_CODE]
                    LEFT JOIN FC_C_TOWN as ft on ft.[TOWN] = (ma.[UNIT_CODE] + ma.[TOWN_CODE])
                    LEFT JOIN FC_C_SEC_CODE as fs on ((fs.[SEC] = ma.[SC_NO]) and fs.[UNIT] = (ma.[UNIT_CODE] + ma.[TOWN_CODE]))
                    LEFT JOIN FC_GEO_DATA as fg on (fg.FC_ID=ma.SID)
                  WHERE ma.[COUNTY_CODE]=@COUNTY_CODE;
                ";

            List<SqlParameter> p = new List<SqlParameter>();
            p.Add(new SqlParameter("@COUNTY_CODE", citycode));

            DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());
            Dictionary<string, PortFiles.DicObject> dictionary = new Dictionary<string, PortFiles.DicObject>();

            foreach (DataRow r in dt.Rows)
            {
                PortFiles.DicObject obj = new PortFiles.DicObject();
                obj.TString = r["TString"].ToString();
                obj.HasSearch = false;

                obj.CityCode = r["COUNTY_CODE"].ToString();
                obj.TownCode = r["TOWN_CODE"].ToString();
                obj.UnitCode = r["UNIT_CODE"].ToString();
                obj.PmNo = r["PM_NO"].ToString();
                obj.PcNo = r["PC_NO"].ToString();
                obj.ScNo = r["SC_NO"].ToString();
                obj.ScCode = r["SC_CODE"].ToString();
                obj.ScNoExt = r["SC_NO_EXT"].ToString();
                obj.LandCode = r["LAND_CODE"].ToString();
                obj.LandNo = r["LAND_NO"].ToString();
                obj.RegDate = r["REG_DATE"].ToString();
                obj.RegCode = r["REG_CODE"].ToString();
                // obj.LcCode = r["LC_CODE"].ToString();
                // obj.LgCode = r["LG_CODE"].ToString();
                obj.RegArea = r["REG_AREA"].ToString();
                obj.Zoning = r["ZONING"].ToString();
                obj.LcLass = r["LC_LASS"].ToString();
                obj.AlValue = r["AL_VALUE"].ToString();
                obj.AlPrice = r["AL_PRICE"].ToString();
                obj.BuildDate = r["BUILDDATE"].ToString();
                obj.CityName = r["COUNTY_C"].ToString();
                obj.TownName = r["TOWN_C"].ToString();
                obj.LandName = r["SEC_C"].ToString();
                obj.Wkt84String = r["wkt84String"].ToString();
                obj.Wkt97String = r["wkt97String"].ToString();
                obj.Epsg = Int32.Parse(r["EPSG"].ToString());

                dictionary.Add(r["LAND_CODE"].ToString(), obj);
            }

            return dictionary;
        }
        public void UpdateVersionCompare(PortFiles.ItemPrasingFile _post)
        {
            List<PortFiles.CompareList> clist = _post.CompareLists;
            List<PortFiles.CompareList> InsertList = new List<PortFiles.CompareList>();
            List<PortFiles.CompareList> UpdateList = new List<PortFiles.CompareList>();
            List<PortFiles.CompareList> DeleteList = new List<PortFiles.CompareList>();

            foreach (PortFiles.CompareList pl in clist)
            {
                if (pl.State == "地籍新增")
                    InsertList.Add(pl);
                else if (pl.State == "地籍刪除")
                    DeleteList.Add(pl);
                else if (pl.State == "資料異動")
                    UpdateList.Add(pl);
            }

            // 新增
            InsertVersionDataToDB(InsertList);
            // 刪除(注意刪除資料從資料庫來)
            DeleteVersionDataToDB(DeleteList);
            // 資料變更
            UpdateVersionDataToDB(UpdateList);

            // 最後變更所有目標版次(剩餘沒變更的要變更版次)
        }
        // 將新增的資料丟進 (MAIN/GEO)
        public void InsertVersionDataToDB(List<PortFiles.CompareList> list)
        {
            // Insert語法
            String strSQL = @"
                INSERT INTO [FC_MAIN_DATA] 
                ( 
                    [VALID_VER], [COUNTY_CODE], [TOWN_CODE], [UNIT_CODE], [PM_NO], [PC_NO]
                    , [SC_NO], [SC_CODE], [SC_NO_EXT], [LAND_CODE], [LAND_NO], [REG_DATE], [REG_CODE]
                    , [REG_AREA], [ZONING], [LC_LASS], [AL_VALUE], [AL_PRICE], [BUILDDATE]
                )
                VALUES
                (
                    @VALID_VER, @COUNTY_CODE, @TOWN_CODE, @UNIT_CODE, @PM_NO, @PC_NO
                    , @SC_NO, @SC_CODE, @SC_NO_EXT, @LAND_CODE, @LAND_NO, @REG_DATE, @REG_CODE
                    , @REG_AREA, @ZONING, @LC_LASS, @AL_VALUE, @AL_PRICE, @BUILDDATE
                );
                INSERT INTO [FC_GEO_DATA] 
                ( 
                    [FC_ID], [SHAPE84], [SHAPE97], [EPSG], [REPLACETIME], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                )
                VALUES
                (
                    (SELECT MAX([SID]) FROM FC_MAIN_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                );
            ";

            List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
            int idx = 0;
            foreach (PortFiles.CompareList f in list)
            {
                Dictionary<String, Object> param = new Dictionary<String, Object>();

                param.Add("@VALID_VER", 1); //暫時用1
                param.Add("@COUNTY_CODE", f.CityCode);
                param.Add("@TOWN_CODE", f.TownCode);
                param.Add("@UNIT_CODE", f.UnitCode);
                param.Add("@PM_NO", f.PmNo);
                param.Add("@PC_NO", f.PcNo);
                param.Add("@SC_NO", f.ScNo);
                param.Add("@SC_CODE", f.ScCode);
                param.Add("@SC_NO_EXT", f.ScNoExt);
                param.Add("@LAND_CODE", f.LandCode);
                param.Add("@LAND_NO", f.LandNo);

                // 登日期不足長度7時 補0
                string logdate = f.RegDate;
                logdate = logdate.PadLeft(7, '0');
                param.Add("@REG_DATE", logdate);

                param.Add("@REG_CODE", f.RegCode);
                param.Add("@REG_AREA", f.RegArea);
                param.Add("@ZONING", f.Zoning);
                param.Add("@LC_LASS", f.LcLass);
                param.Add("@AL_VALUE", f.AlValue);
                param.Add("@AL_PRICE", f.AlPrice);

                var twCulture = new System.Globalization.CultureInfo("zh-TW", true);
                twCulture.DateTimeFormat.Calendar = new System.Globalization.TaiwanCalendar();
                try
                {
                    //民國字串這邊要將字串補到8個字元，才能執行轉換
                    var dateString = f.BuildDate;
                    dateString = dateString.PadLeft(8, '0');
                    var date = DateTime.ParseExact(dateString, "yMMdd", twCulture);

                    param.Add("@BUILDDATE", date);
                }
                catch
                {
                    param.Add("@BUILDDATE", (object)DBNull.Value);
                }

                param.Add("@EPSG", f.Epsg);
                param.Add("@SHAPE84", f.WktString84);
                param.Add("@SHAPE97", f.WktString97);

                paramList.Add(param);

                //每100筆處理一次
                if ((idx != 0 && idx % 100 == 0) || (idx + 1) == list.Count)
                {
                    baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                    paramList = new List<Dictionary<String, Object>>();
                }
                idx++;
            }
        }
        // 將刪除的資料丟進HISTORY (MAIN/GEO) 並刪除原資料
        public void DeleteVersionDataToDB(List<PortFiles.CompareList> list)
        {
            // Delete語法
            String strSQL = @"
                INSERT INTO [FC_HISTORY_MAIN] 
                ( 
                    [VALID_VER], [COUNTY_CODE], [TOWN_CODE], [UNIT_CODE], [PM_NO], [PC_NO]
                    , [SC_NO], [SC_CODE], [SC_NO_EXT], [LAND_CODE], [LAND_NO], [REG_DATE], [REG_CODE]
                    , [REG_AREA], [ZONING], [LC_LASS], [AL_VALUE], [AL_PRICE], [BUILDDATE]
                )
                VALUES
                (
                    @VALID_VER, @COUNTY_CODE, @TOWN_CODE, @UNIT_CODE, @PM_NO, @PC_NO
                    , @SC_NO, @SC_CODE, @SC_NO_EXT, @LAND_CODE, @LAND_NO, @REG_DATE, @REG_CODE
                    , @REG_AREA, @ZONING, @LC_LASS, @AL_VALUE, @AL_PRICE, @BUILDDATE
                );
                INSERT INTO [FC_HISTORY_GEO] 
                ( 
                    [FC_ID], [SHAPE84], [SHAPE97], [EPSG], [REPLACETIME]
                )
                VALUES
                (
                    (SELECT MAX([SID]) FROM FC_HISTORY_MAIN), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null
                );
                DELETE FROM FC_MAIN_DATA WHERE LAND_CODE=@LAND_CODE;
            ";

            List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
            int idx = 0;
            foreach (PortFiles.CompareList f in list)
            {
                Dictionary<String, Object> param = new Dictionary<String, Object>();

                param.Add("@VALID_VER", 1); //暫時用1
                param.Add("@COUNTY_CODE", f.CityCode);
                param.Add("@TOWN_CODE", f.TownCode);
                param.Add("@UNIT_CODE", f.UnitCode);
                param.Add("@PM_NO", f.PmNo);
                param.Add("@PC_NO", f.PcNo);
                param.Add("@SC_NO", f.ScNo);
                param.Add("@SC_CODE", f.ScCode);
                param.Add("@SC_NO_EXT", f.ScNoExt);
                param.Add("@LAND_CODE", f.LandCode);
                param.Add("@LAND_NO", f.LandNo);

                // 登日期不足長度7時 補0
                string logdate = f.RegDate;
                logdate = logdate.PadLeft(7, '0');
                param.Add("@REG_DATE", logdate);

                param.Add("@REG_CODE", f.RegCode);
                // param.Add("@LC_CODE", f.LcCode);
                // param.Add("@LG_CODE", f.LgCode);
                param.Add("@REG_AREA", f.RegArea);
                param.Add("@ZONING", f.Zoning);
                param.Add("@LC_LASS", f.LcLass);
                param.Add("@AL_VALUE", f.AlValue);
                param.Add("@AL_PRICE", f.AlPrice);

                var twCulture = new System.Globalization.CultureInfo("zh-TW", true);
                twCulture.DateTimeFormat.Calendar = new System.Globalization.TaiwanCalendar();
                try
                {
                    //民國字串這邊要將字串補到8個字元，才能執行轉換
                    var dateString = f.BuildDate;
                    dateString = dateString.PadLeft(8, '0');
                    var date = DateTime.ParseExact(dateString, "yMMdd", twCulture);

                    param.Add("@BUILDDATE", date);
                }
                catch
                {
                    param.Add("@BUILDDATE", (object)DBNull.Value);
                }

                param.Add("@EPSG", f.Epsg);
                param.Add("@SHAPE84", f.WktString84);
                param.Add("@SHAPE97", f.WktString97);

                paramList.Add(param);

                //每100筆處理一次
                if ((idx != 0 && idx % 100 == 0) || (idx + 1) == list.Count)
                {
                    baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                    paramList = new List<Dictionary<String, Object>>();
                }
                idx++;
            }
        }
        // 變更資料(MAIN/GEO) 且 REG不同才需要變更 否則更改版次
        public void UpdateVersionDataToDB(List<PortFiles.CompareList> list)
        {
            // Update語法
            String strSQL = @"
                INSERT INTO FC_HISTORY_MAIN 
                (
	                [VALID_VER], [COUNTY_CODE], [TOWN_CODE], [UNIT_CODE], [PM_NO], [PC_NO]
	                , [SC_NO], [SC_CODE], [SC_NO_EXT], [LAND_CODE], [LAND_NO], [REG_DATE], [REG_CODE]
	                , [REG_AREA], [ZONING], [LC_LASS], [AL_VALUE], [AL_PRICE], [BUILDDATE]
                ) 
                SELECT
	                [VALID_VER], [COUNTY_CODE], [TOWN_CODE], [UNIT_CODE], [PM_NO], [PC_NO]
	                , [SC_NO], [SC_CODE], [SC_NO_EXT], [LAND_CODE], [LAND_NO], [REG_DATE], [REG_CODE]
	                , [REG_AREA], [ZONING], [LC_LASS], [AL_VALUE], [AL_PRICE], [BUILDDATE]
                FROM FC_MAIN_DATA WHERE LAND_CODE=@LAND_CODE;
                UPDATE FC_MAIN_DATA
                SET [VALID_VER]=@VALID_VER, [COUNTY_CODE]=@COUNTY_CODE, [TOWN_CODE]=@TOWN_CODE, [UNIT_CODE]=@UNIT_CODE, [PM_NO]=@PM_NO, [PC_NO]=@PC_NO
	                , [SC_NO]=@SC_NO, [SC_CODE]=@SC_CODE, [SC_NO_EXT]=@SC_NO_EXT, [LAND_CODE]=@LAND_CODE, [LAND_NO]=@LAND_NO, [REG_DATE]=@REG_DATE, [REG_CODE]=@REG_CODE
	                , [REG_AREA]=@REG_AREA, [ZONING]=@ZONING, [LC_LASS]=@LC_LASS, [AL_VALUE]=@AL_VALUE, [AL_PRICE]=@AL_PRICE, [BUILDDATE]=@BUILDDATE
                WHERE LAND_CODE=@LAND_CODE;
                INSERT INTO [FC_HISTORY_GEO] 
                (
                    [FC_ID], [SHAPE84], [SHAPE97], [EPSG], [REPLACETIME]
                )
                SELECT
                    (SELECT MAX([SID]) FROM FC_HISTORY_MAIN), [SHAPE84], [SHAPE97], [EPSG], [REPLACETIME]
                FROM FC_GEO_DATA WHERE [FC_ID]=(SELECT [SID] FROM FC_MAIN_DATA WHERE LAND_CODE=@LAND_CODE);
                UPDATE FC_GEO_DATA
                SET [SHAPE84]=@SHAPE84, [SHAPE97]=@SHAPE97, [EPSG]=@EPSG
                WHERE [FC_ID]=(SELECT [SID] FROM FC_MAIN_DATA WHERE LAND_CODE=@LAND_CODE);
            ";

            List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
            int idx = 0;
            foreach (PortFiles.CompareList f in list)
            {
                Dictionary<String, Object> param = new Dictionary<String, Object>();

                param.Add("@VALID_VER", 1); //暫時用1
                param.Add("@COUNTY_CODE", f.CityCode);
                param.Add("@TOWN_CODE", f.TownCode);
                param.Add("@UNIT_CODE", f.UnitCode);
                param.Add("@PM_NO", f.PmNo);
                param.Add("@PC_NO", f.PcNo);
                param.Add("@SC_NO", f.ScNo);
                param.Add("@SC_CODE", f.ScCode);
                param.Add("@SC_NO_EXT", f.ScNoExt);
                param.Add("@LAND_CODE", f.LandCode);
                param.Add("@LAND_NO", f.LandNo);

                // 登日期不足長度7時 補0
                string logdate = f.RegDate;
                logdate = logdate.PadLeft(7, '0');
                param.Add("@REG_DATE", logdate);

                param.Add("@REG_CODE", f.RegCode);
                // param.Add("@LC_CODE", f.LcCode);
                // param.Add("@LG_CODE", f.LgCode);
                param.Add("@REG_AREA", f.RegArea);
                param.Add("@ZONING", f.Zoning);
                param.Add("@LC_LASS", f.LcLass);
                param.Add("@AL_VALUE", f.AlValue);
                param.Add("@AL_PRICE", f.AlPrice);

                var twCulture = new System.Globalization.CultureInfo("zh-TW", true);
                twCulture.DateTimeFormat.Calendar = new System.Globalization.TaiwanCalendar();
                try
                {
                    //民國字串這邊要將字串補到8個字元，才能執行轉換
                    var dateString = f.BuildDate;
                    dateString = dateString.PadLeft(8, '0');
                    var date = DateTime.ParseExact(dateString, "yMMdd", twCulture);

                    param.Add("@BUILDDATE", date);
                }
                catch
                {
                    param.Add("@BUILDDATE", (object)DBNull.Value);
                }

                param.Add("@EPSG", f.Epsg);
                param.Add("@SHAPE84", f.WktString84);
                param.Add("@SHAPE97", f.WktString97);

                paramList.Add(param);

                //每100筆處理一次
                if ((idx != 0 && idx % 100 == 0) || (idx + 1) == list.Count)
                {
                    baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                    paramList = new List<Dictionary<String, Object>>();
                }
                idx++;
            }
        }
        public string OwnerDataVersion(string year, string month, string source)
        {
            string SID = "-1";

            string strSQL = string.Empty;
            strSQL = string.Format(@"
                SELECT * FROM [FC_OWNER_VALID]
                WHERE [YEAR]=@YEAR AND [MONTH]=@MONTH AND [SOURCE]=@SOURCE
            ");

            List<SqlParameter> param = new List<SqlParameter>();
            param.Add(new SqlParameter("@YEAR", year));
            param.Add(new SqlParameter("@MONTH", month));
            param.Add(new SqlParameter("@SOURCE", source));

            DataTable data = baseDao.getDataTable(strSQL, param.ToArray());

            if (data.Rows.Count > 0)
            {
                // 找到SID 回傳用這個SID
                SID = data.Rows[0]["SID"].ToString();
            }
            else
            {
                // 沒有找到 新增一筆進FC_VALID
                strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO [FC_OWNER_VALID] 
                    (
                        [SOURCE], [YEAR], [MONTH], [NAME], [CREATE_USER], [CREATE_TIME]
                    )
                    VALUES
                    (
                        @SOURCE, @YEAR, @MONTH, @NAME, '1', GETDATE()
                    );
                ");

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                Dictionary<String, Object> param2 = new Dictionary<String, Object>();

                string nm = year + month.PadLeft(2, '0');

                param2.Add("@SOURCE", source);
                param2.Add("@YEAR", year);
                param2.Add("@MONTH", month);
                param2.Add("@NAME", nm);
                paramList.Add(param2);

                long trans = baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());

                // 新增成功
                if (trans != -1)
                {
                    string tSQL = string.Format(@"
                        SELECT MAX(SID) as msid FROM [FC_VALID]
                    ");

                    List<SqlParameter> param3 = new List<SqlParameter>();

                    DataTable data2 = baseDao.getDataTable(tSQL, param3.ToArray());

                    if (data2.Rows.Count > 0)
                    {
                        SID = data2.Rows[0]["msid"].ToString();
                    }
                }
            }

            return SID;
        }
        public void ImportOwnerDataToDB(String FileName)
        {
            DateTime time = DateTime.Now;

            string csvPath = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("CsvFilePath")["BLand"] + FileName;

            if (!File.Exists(csvPath))
            {
                baseDao.WriteLog(csvPath + "找不到檔案");
                return;
            }

            DataTable data = GetDataTabletFromCSVFile(csvPath);

            DateTime nowTime = System.DateTime.Now;
            TimeSpan tss = nowTime.Subtract(time);
            baseDao.WriteLog(FileName + "讀取總共花費" + tss.TotalSeconds + "秒");

            String strSQL = @"
                INSERT INTO [FC_OWNER_DATA]
                (
                    VALID_VER, LANDCODE, REG_ORDER, NAME, MANAGER, TYPE, SCOPE, RATIO_M, RATIO_S, UPDATETIME, OWN, SOURCE, COUNTY_CODE, TOWN_CODE, SC_NO
                )
                VALUES
                (
                    @VALID_VER, (SELECT DISTINCT [UNIT_CODE] FROM [FC_C_SEC_CODE_NOREPEAT] WHERE [COUNTY] = @COUNTY AND [TOWN] = @TOWN AND [SEC] = @SEC AND [ABANDON] is null) + @LAND_NO + @SC_CODE, 
                    @REG_ORDER, @NAME, @MANAGER, @TYPE, @SCOPE, @RATIO_M, @RATIO_S, @UPDATETIME, @OWN, 2, @COUNTY_CODE, @TOWN_CODE, @SC_NO
                );
            ";

            List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
            int idx = 0;
            foreach (DataRow r in data.Rows)
            {
                Dictionary<String, Object> param = new Dictionary<String, Object>();

                param.Add("@VALID_VER", (object)DBNull.Value);
                param.Add("@COUNTY", r["縣市"].ToString());
                param.Add("@TOWN", r["鄉鎮"].ToString());
                param.Add("@SEC", r["段小段"].ToString());
                param.Add("@LAND_NO", r["段小段"].ToString());
                param.Add("@SC_CODE", r["地號"].ToString());
                param.Add("@REG_ORDER", r["登記次序"].ToString() == "null" ? (object)DBNull.Value : r["登記次序"].ToString());
                param.Add("@NAME", r["姓名"].ToString() == "null" ? (object)DBNull.Value : r["姓名"].ToString());
                param.Add("@MANAGER", r["姓名2"].ToString() == "null" ? (object)DBNull.Value : r["姓名2"].ToString());
                param.Add("@TYPE", r["類別"].ToString() == "null" ? (object)DBNull.Value : r["類別"].ToString());
                param.Add("@SCOPE", r["權利範圍類別"].ToString() == "null" ? (object)DBNull.Value : r["權利範圍類別"].ToString());

                param.Add("@COUNTY_CODE", r["縣市代號"].ToString());
                param.Add("@TOWN_CODE", r["鄉鎮市區代號"].ToString());
                param.Add("@SC_NO", r["段小段代號"].ToString());

                string Ration_M = r["權利範圍分母"].ToString() == "null" ? "0" : r["權利範圍分母"].ToString();
                Int64 RM = 0;
                bool RMParse = Int64.TryParse(r["權利範圍分母"].ToString(), out RM);
                param.Add("@RATIO_M", RM);

                string Ration_S = r["權利範圍分子"].ToString() == "null" ? "0" : r["權利範圍分子"].ToString();
                Int64 RS = 0;
                bool RSParse = Int64.TryParse(r["權利範圍分子"].ToString(), out RS);

                param.Add("@RATIO_S", RS);
                param.Add("@UPDATETIME", time);
                param.Add("@OWN", r["公私別"].ToString() == "null" ? (object)DBNull.Value : r["公私別"].ToString() == "公" ? 1 : 0);

                paramList.Add(param);

                //每50筆處理一次
                if ((idx != 0 && idx % 50 == 0) || (idx + 1) == data.Rows.Count)
                {
                    baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                    paramList = new List<Dictionary<String, Object>>();

                    if (idx % 10000 == 0 || (idx + 1) == data.Rows.Count)
                        baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                }
                idx++;
            }
            nowTime = System.DateTime.Now;
            tss = nowTime.Subtract(time);
            baseDao.WriteLog(FileName + "寫入總共花費" + tss.TotalSeconds + "秒");
        }
        // XML OWNER DATA
        public void ImportOwnerDataToDB2()
        {
            DateTime time = DateTime.Now;
            DateTime tmptime = DateTime.Now;

            // 取得OWNER版本
            String ver = OwnerDataVersion("112", "07", "1");

            string csvPath = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("CsvFilePath")["CLand"];

            string[] files = Directory.GetFiles(csvPath);

            for (int i = 0; i < files.Length; i++)
            {
                DateTime nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(time);
                baseDao.WriteLog(files[i] + "讀取總共花費" + tss.TotalSeconds + "秒");

                XmlDocument doc = new XmlDocument();
                //從指定的字串載入XML文件
                doc.Load(files[i]);

                XmlNodeList nodes1 = doc.SelectNodes("Lands/國有/土地標示部");
                XmlNodeList nodes2 = doc.SelectNodes("Lands/省市有/土地標示部");
                XmlNodeList nodes3 = doc.SelectNodes("Lands/縣市有/土地標示部");
                XmlNodeList nodes4 = doc.SelectNodes("Lands/鄉鎮市有/土地標示部");

                String strSQL = @"
                    DECLARE @CON nvarchar(MAX);
                    SET @CON = (SELECT [COUNTY] FROM [FC_C_COUNTY] WHERE [COUNTY_C]=@COUNTY);
                    DECLARE @TON nvarchar(MAX);
                    SET @TON = (SELECT [TOWN] FROM [FC_C_TOWN] WHERE [TOWN_C]=@TOWN AND [COUNTY]=@CON);
                    INSERT INTO [FC_OWNER_DATA]
                    (
                        VALID_VER, COUNTY_CODE, TOWN_CODE, SC_NO, LANDCODE, REG_ORDER, NAME, MANAGER, TYPE, SCOPE, RATIO_M, RATIO_S, UPDATETIME, OWN, SOURCE
                    )
                    VALUES
                    (
                        @VALID_VER, @CON, @TON, @SEC,(SELECT DISTINCT [UNIT_CODE] FROM [FC_C_SEC_CODE_NOREPEAT] WHERE [COUNTY] = @CON AND [TOWN] = @TON AND [SEC] = @SEC) + @LAND_NO + @SC_CODE, 
                        @REG_ORDER, @NAME, @MANAGER, @TYPE, @SCOPE, @RATIO_M, @RATIO_S, @UPDATETIME, @OWN, 1
                    );
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                for (int j = 0; j < nodes1.Count; j++)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    XmlNode r = nodes1[j];
                    XmlNode rn = r.SelectSingleNode("所有權人");

                    param.Add("@VALID_VER", ver);
                    param.Add("@COUNTY", r["縣市"].InnerText);
                    param.Add("@TOWN", r["鄉鎮市區"].InnerText);
                    param.Add("@SEC", r["段代碼"].InnerText);
                    param.Add("@LAND_NO", r["段代碼"].InnerText);
                    param.Add("@SC_CODE", r["地號"].InnerText);

                    param.Add("@REG_ORDER", rn["登記次序"].InnerText == "" ? (object)DBNull.Value : rn["登記次序"].InnerText);
                    param.Add("@NAME", rn["所有權人名稱"].InnerText == "" ? (object)DBNull.Value : rn["所有權人名稱"].InnerText);
                    param.Add("@MANAGER", rn["管理者名稱"].InnerText == "" ? (object)DBNull.Value : rn["管理者名稱"].InnerText);
                    param.Add("@TYPE", rn["所有權人類別"].InnerText == "" ? (object)DBNull.Value : rn["所有權人類別"].InnerText);
                    param.Add("@SCOPE", rn["權利範圍類別"].InnerText == "" ? (object)DBNull.Value : rn["權利範圍類別"].InnerText);

                    string Ration_M = rn["權利範圍持分分母"].InnerText == "" ? "0" : rn["權利範圍持分分母"].InnerText;
                    Int64 RM = 0;
                    bool RMParse = Int64.TryParse(rn["權利範圍持分分母"].InnerText, out RM);
                    param.Add("@RATIO_M", RM);

                    string Ration_S = rn["權利範圍持分分子"].InnerText == "" ? "0" : rn["權利範圍持分分子"].InnerText;
                    Int64 RS = 0;
                    bool RSParse = Int64.TryParse(rn["權利範圍持分分子"].InnerText, out RS);

                    param.Add("@RATIO_S", RS);
                    param.Add("@UPDATETIME", tmptime);

                    string owntype = rn["所有權人類別"].InnerText;
                    if (owntype == "國有")
                        param.Add("@OWN", "1");
                    else
                        param.Add("@OWN", "2");

                    paramList.Add(param);

                    //每50筆處理一次
                    if ((j != 0 && j % 50 == 0) || (j + 1) == nodes1.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (j + 1) == nodes1.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }
                    idx++;
                }

                paramList = new List<Dictionary<String, Object>>();
                for (int j = 0; j < nodes2.Count; j++)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    XmlNode r = nodes2[j];
                    XmlNode rn = r.SelectSingleNode("所有權人");

                    param.Add("@VALID_VER", ver);
                    param.Add("@COUNTY", r["縣市"].InnerText);
                    param.Add("@TOWN", r["鄉鎮市區"].InnerText);
                    param.Add("@SEC", r["段代碼"].InnerText);
                    param.Add("@LAND_NO", r["段代碼"].InnerText);
                    param.Add("@SC_CODE", r["地號"].InnerText);
                    param.Add("@REG_ORDER", rn["登記次序"].InnerText == "" ? (object)DBNull.Value : rn["登記次序"].InnerText);
                    param.Add("@NAME", rn["所有權人名稱"].InnerText == "" ? (object)DBNull.Value : rn["所有權人名稱"].InnerText);
                    param.Add("@MANAGER", rn["管理者名稱"].InnerText == "" ? (object)DBNull.Value : rn["管理者名稱"].InnerText);
                    param.Add("@TYPE", rn["所有權人類別"].InnerText == "" ? (object)DBNull.Value : rn["所有權人類別"].InnerText);
                    param.Add("@SCOPE", rn["權利範圍類別"].InnerText == "" ? (object)DBNull.Value : rn["權利範圍類別"].InnerText);

                    string Ration_M = rn["權利範圍持分分母"].InnerText == "" ? "0" : rn["權利範圍持分分母"].InnerText;
                    Int64 RM = 0;
                    bool RMParse = Int64.TryParse(rn["權利範圍持分分母"].InnerText, out RM);
                    param.Add("@RATIO_M", RM);

                    string Ration_S = rn["權利範圍持分分子"].InnerText == "" ? "0" : rn["權利範圍持分分子"].InnerText;
                    Int64 RS = 0;
                    bool RSParse = Int64.TryParse(rn["權利範圍持分分子"].InnerText, out RS);

                    param.Add("@RATIO_S", RS);
                    param.Add("@UPDATETIME", tmptime);

                    string owntype = rn["所有權人類別"].InnerText;
                    if (owntype == "國有")
                        param.Add("@OWN", "1");
                    else
                        param.Add("@OWN", "2");

                    paramList.Add(param);

                    //每50筆處理一次
                    if ((j != 0 && j % 50 == 0) || (j + 1) == nodes2.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (j + 1) == nodes2.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }
                    idx++;
                }

                paramList = new List<Dictionary<String, Object>>();
                for (int j = 0; j < nodes3.Count; j++)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    XmlNode r = nodes3[j];
                    XmlNode rn = r.SelectSingleNode("所有權人");

                    param.Add("@VALID_VER", ver);
                    param.Add("@COUNTY", r["縣市"].InnerText);
                    param.Add("@TOWN", r["鄉鎮市區"].InnerText);
                    param.Add("@SEC", r["段代碼"].InnerText);
                    param.Add("@LAND_NO", r["段代碼"].InnerText);
                    param.Add("@SC_CODE", r["地號"].InnerText);
                    param.Add("@REG_ORDER", rn["登記次序"].InnerText == "" ? (object)DBNull.Value : rn["登記次序"].InnerText);
                    param.Add("@NAME", rn["所有權人名稱"].InnerText == "" ? (object)DBNull.Value : rn["所有權人名稱"].InnerText);
                    param.Add("@MANAGER", rn["管理者名稱"].InnerText == "" ? (object)DBNull.Value : rn["管理者名稱"].InnerText);
                    param.Add("@TYPE", rn["所有權人類別"].InnerText == "" ? (object)DBNull.Value : rn["所有權人類別"].InnerText);
                    param.Add("@SCOPE", rn["權利範圍類別"].InnerText == "" ? (object)DBNull.Value : rn["權利範圍類別"].InnerText);

                    string Ration_M = rn["權利範圍持分分母"].InnerText == "" ? "0" : rn["權利範圍持分分母"].InnerText;
                    Int64 RM = 0;
                    bool RMParse = Int64.TryParse(rn["權利範圍持分分母"].InnerText, out RM);
                    param.Add("@RATIO_M", RM);

                    string Ration_S = rn["權利範圍持分分子"].InnerText == "" ? "0" : rn["權利範圍持分分子"].InnerText;
                    Int64 RS = 0;
                    bool RSParse = Int64.TryParse(rn["權利範圍持分分子"].InnerText, out RS);

                    param.Add("@RATIO_S", RS);
                    param.Add("@UPDATETIME", tmptime);

                    string owntype = rn["所有權人類別"].InnerText;
                    if (owntype == "國有")
                        param.Add("@OWN", "1");
                    else
                        param.Add("@OWN", "2");

                    paramList.Add(param);

                    //每50筆處理一次
                    if ((j != 0 && j % 50 == 0) || (j + 1) == nodes3.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (j + 1) == nodes3.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }
                    idx++;
                }

                paramList = new List<Dictionary<String, Object>>();
                for (int j = 0; j < nodes4.Count; j++)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    XmlNode r = nodes4[j];
                    XmlNode rn = r.SelectSingleNode("所有權人");

                    param.Add("@VALID_VER", ver);
                    param.Add("@COUNTY", r["縣市"].InnerText);
                    param.Add("@TOWN", r["鄉鎮市區"].InnerText);
                    param.Add("@SEC", r["段代碼"].InnerText);
                    param.Add("@LAND_NO", r["段代碼"].InnerText);
                    param.Add("@SC_CODE", r["地號"].InnerText);
                    param.Add("@REG_ORDER", rn["登記次序"].InnerText == "" ? (object)DBNull.Value : rn["登記次序"].InnerText);
                    param.Add("@NAME", rn["所有權人名稱"].InnerText == "" ? (object)DBNull.Value : rn["所有權人名稱"].InnerText);
                    param.Add("@MANAGER", rn["管理者名稱"].InnerText == "" ? (object)DBNull.Value : rn["管理者名稱"].InnerText);
                    param.Add("@TYPE", rn["所有權人類別"].InnerText == "" ? (object)DBNull.Value : rn["所有權人類別"].InnerText);
                    param.Add("@SCOPE", rn["權利範圍類別"].InnerText == "" ? (object)DBNull.Value : rn["權利範圍類別"].InnerText);

                    string Ration_M = rn["權利範圍持分分母"].InnerText == "" ? "0" : rn["權利範圍持分分母"].InnerText;
                    Int64 RM = 0;
                    bool RMParse = Int64.TryParse(rn["權利範圍持分分母"].InnerText, out RM);
                    param.Add("@RATIO_M", RM);

                    string Ration_S = rn["權利範圍持分分子"].InnerText == "" ? "0" : rn["權利範圍持分分子"].InnerText;
                    Int64 RS = 0;
                    bool RSParse = Int64.TryParse(rn["權利範圍持分分子"].InnerText, out RS);

                    param.Add("@RATIO_S", RS);
                    param.Add("@UPDATETIME", tmptime);

                    string owntype = rn["所有權人類別"].InnerText;
                    if (owntype == "國有")
                        param.Add("@OWN", "1");
                    else
                        param.Add("@OWN", "2");

                    paramList.Add(param);

                    //每50筆處理一次
                    if ((j != 0 && j % 50 == 0) || (j + 1) == nodes4.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (j + 1) == nodes4.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }
                    idx++;
                }

                nowTime = System.DateTime.Now;
                tss = nowTime.Subtract(time);
                baseDao.WriteLog(files[i] + "寫入總共花費" + tss.TotalSeconds + "秒");
            }
        }
        public void ImportOwnerDataToDB3(String FileName)
        {
            DateTime time = DateTime.Now;
            // bool trans = DateTime.TryParse("2022/10/1", out time);

            string csvPath = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("CsvFilePath")["BLand"] + FileName;

            if (!File.Exists(csvPath))
            {
                baseDao.WriteLog(csvPath + "找不到檔案");
                return;
            }

            string source = "2";
            DataTable data = GetDataTabletFromCSVFile(csvPath);

            DateTime nowTime = System.DateTime.Now;
            TimeSpan tss = nowTime.Subtract(time);
            baseDao.WriteLog(FileName + "讀取總共花費" + tss.TotalSeconds + "秒");

            String strSQL = String.Format(@"
IF (SELECT COUNT(*) FROM [FC_C_SEC_CODE] WHERE [COUNTY] = @COUNTY AND [SEC] = @SEC AND [ABANDON] = 0) > 0
BEGIN
INSERT INTO [FC_OWNER_DATA]
                (
                    VALID_VER, LANDCODE, REG_ORDER, NAME, MANAGER, TYPE, SCOPE, RATIO_M, RATIO_S, UPDATETIME, OWN, SOURCE
                )
                VALUES
                (
                    @VALID_VER,(SELECT DISTINCT TOP (1) SUBSTRING([UNIT],1,2) FROM [FC_C_SEC_CODE] WHERE [COUNTY] = @COUNTY AND [SEC] = @SEC AND [ABANDON] = 0) + @LAND_NO + @SC_CODE, @REG_ORDER, @NAME, @MANAGER, @TYPE, @SCOPE, @RATIO_M, @RATIO_S, @UPDATETIME, @OWN, {0}
                );
END
ELSE
BEGIN
INSERT INTO [FC_OWNER_DATA]
                (
                    VALID_VER, LANDCODE, REG_ORDER, NAME, MANAGER, TYPE, SCOPE, RATIO_M, RATIO_S, UPDATETIME, OWN, SOURCE
                )
                VALUES
                (
                    @VALID_VER, NULL, @REG_ORDER, @NAME, @MANAGER, @TYPE, @SCOPE, @RATIO_M, @RATIO_S, @UPDATETIME, @OWN, {0}
                );
END
            ", source);

            List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
            int idx = 0;
            foreach (DataRow r in data.Rows)
            {
                Dictionary<String, Object> param = new Dictionary<String, Object>();

                string sccode = r["地建號"].ToString().Replace("-", "");
                string landno = r["段小段代號"].ToString().PadLeft(4, '0');

                param.Add("@VALID_VER", 26);
                param.Add("@COUNTY", r["縣市代號"].ToString());
                param.Add("@SEC", landno);
                param.Add("@LAND_NO", landno);
                param.Add("@SC_CODE", sccode);
                param.Add("@REG_ORDER", (object)DBNull.Value);
                param.Add("@NAME", r["所有權人姓名"].ToString() == "null" ? (object)DBNull.Value : r["所有權人姓名"].ToString());
                param.Add("@MANAGER", r["管理者姓名"].ToString() == "null" ? (object)DBNull.Value : r["管理者姓名"].ToString());
                param.Add("@SCOPE", r["權利範圍類別"].ToString() == "null" ? (object)DBNull.Value : r["權利範圍類別"].ToString());

                string Ration_M = r["權利分母"].ToString() == "null" ? "0" : r["權利分母"].ToString();
                Int64 RM = 0;
                bool RMParse = Int64.TryParse(r["權利分母"].ToString(), out RM);
                param.Add("@RATIO_M", RM);

                string Ration_S = r["權利分子"].ToString() == "null" ? "0" : r["權利分子"].ToString();
                Int64 RS = 0;
                bool RSParse = Int64.TryParse(r["權利分子"].ToString(), out RS);
                param.Add("@RATIO_S", RS);

                param.Add("@UPDATETIME", time);
                
                param.Add("@TYPE", "國有");
                param.Add("@OWN", "1");

                // 地建別為土地才做事
                if (r["地建別"].ToString() == "土地")
                    paramList.Add(param);

                //每50筆處理一次
                if ((idx != 0 && idx % 50 == 0) || (idx + 1) == data.Rows.Count)
                {
                    baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                    paramList = new List<Dictionary<String, Object>>();

                    if (idx % 10000 == 0 || (idx + 1) == data.Rows.Count)
                        baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                }
                idx++;
            }
            nowTime = System.DateTime.Now;
            tss = nowTime.Subtract(time);
            baseDao.WriteLog(FileName + "寫入總共花費" + tss.TotalSeconds + "秒");

            String tpSQL = String.Format(@" 
DROP TABLE  [FC_OWNER_NOREPEAT_TEMP]

SELECT [SID]
      ,[SOURCE]
      ,[LANDCODE]
      ,[REG_ORDER]
      ,[NAME]
      ,[MANAGER]
      ,[TYPE]
      ,[OWN]
      ,[SCOPE]
      ,[RATIO_M]
      ,[RATIO_S]
      ,[VALID_VER]
      ,[DLIST_ID]
      ,[UPDATETIME]
	  INTO [FC_OWNER_NOREPEAT_TEMP]
 FROM [FC_OWNER_NOREPEAT]
 GO
 
CREATE NONCLUSTERED INDEX [LANDCODE_INDEX] ON [dbo].[FC_OWNER_NOREPEAT_TEMP]
(
	[LANDCODE] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
CREATE NONCLUSTERED INDEX [MANAGER_INDEX] ON [dbo].[FC_OWNER_NOREPEAT_TEMP]
(
	[MANAGER] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
CREATE NONCLUSTERED INDEX [TYPE_INDEX] ON [dbo].[FC_OWNER_NOREPEAT_TEMP]
(
	[TYPE] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
                ");

            List<Dictionary<String, Object>> plist = new List<Dictionary<String, Object>>();
            baseDao.getExecuteNonQuery(tpSQL, plist.ToArray());

            // TEMP 84
            tempTableRefresh("84", "FC_NOW_LAND_TEMP_84", "FC_NOW_LAND");
            // TEMP 97
            tempTableRefresh("97", "FC_NOW_LAND_TEMP_97", "FC_NOW_LAND");
            // TEMP OLD 97
            tempTableRefresh("97", "FC_OLD_LAND_TEMP_97", "FC_OLD_LAND");

            String uSQL = String.Format(@"
UPDATE [FCM_FORESTRY_ORIGIN]
SET REMOVED_OWNER_VER = (SELECT MAX([SID])
                         FROM [FC_OWNER_VALID]
                         WHERE SOURCE = 2)
WHERE  [LAND_CODE] NOT IN (
                SELECT  [LANDCODE]    
                FROM [FC_OWNER_DATA]
                WHERE [VALID_VER] =  (SELECT MAX([SID])
                                      FROM [FC_OWNER_VALID]
                                      WHERE SOURCE = 2)
                                      AND [LANDCODE] IS NOT NULL) 
                AND (MANAGER LIKE '%林業及自然保育署%' OR MANAGER LIKE '%林務局%')
                AND REMOVED_OWNER_VER IS NULL
                ");

            List<Dictionary<String, Object>> plist2 = new List<Dictionary<String, Object>>();

            baseDao.getExecuteNonQuery(uSQL, plist2.ToArray());
        }
        public bool tempTableRefresh(string type, string target, string source)
        {
            bool state = false;

            String strSQL = String.Empty;

            // 清空TEMP
            strSQL = String.Format(@"
                TRUNCATE TABLE {0}
            ", target);
            baseDao.getExecuteNonQuery(strSQL);

            List<Dictionary<String, Object>> param = new List<Dictionary<String, Object>>();

            String[] county = new String[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

            foreach (String c in county)
            {
                if (type == "97")
                {
                    if (target == "FC_OLD_LAND_TEMP_97")
                    {
                        strSQL = String.Format(@"
                                INSERT INTO {0} (
                                    [SID],[CREATE_VALID_VER],[DESTROY_VALID_VER],[CHECKED_VALID_VER],[COUNTY_CODE],[TOWN_CODE],[UNIT_CODE],[PM_NO],[PC_NO],[SC_NO],[SC_CODE],[SC_NO_EXT],[LAND_CODE],[LAND_NUMBER],[REG_DATE],[REG_CODE],[LC_CODE]
                                    ,[LG_CODE],[REG_AREA],[ZONING],[LC_LASS],[AL_VALUE],[AL_PRICE],[BUILDDATE],[COUNTY_C],[TOWN_C],[UNIT_C],[SEC_C],[SEC_C_SUB],[REG_C],[ZONING_C],[LC_LASS_C],[O_NAME],[MANAGER]
                                    ,[OWN],[SOURCE],[SOURCE_NAME],[O_VER],[VER],[SHAPE97],[RATIO_S],[RATIO_M])
                                SELECT [SID],[CREATE_VALID_VER],[DESTROY_VALID_VER],[CHECKED_VALID_VER],[COUNTY_CODE],[TOWN_CODE],[UNIT_CODE],[PM_NO],[PC_NO],[SC_NO],[SC_CODE],[SC_NO_EXT],[LAND_CODE],[LAND_NUMBER],[REG_DATE],[REG_CODE],[LC_CODE]
                                    ,[LG_CODE],[REG_AREA],[ZONING],[LC_LASS],[AL_VALUE],[AL_PRICE],[BUILDDATE],[COUNTY_C],[TOWN_C],[UNIT_C],[SEC_C],[SEC_C_SUB],[REG_C],[ZONING_C],[LC_LASS_C],[O_NAME],[MANAGER]
                                    ,[OWN],[SOURCE],[SOURCE_NAME],[O_VER],[VER],[SHAPE97],[RATIO_S],[RATIO_M]
                                FROM {1}
                                WHERE [COUNTY_CODE] IN ('{2}') 
                            ", target, source, c);
                    }
                    else
                    {
                        strSQL = String.Format(@"
                                INSERT INTO {0} (
                                    [SID],[CREATE_VALID_VER],[DESTROY_VALID_VER],[CHECKED_VALID_VER],[COUNTY_CODE],[TOWN_CODE],[UNIT_CODE],[PM_NO],[PC_NO],[SC_NO],[SC_CODE],[SC_NO_EXT],[LAND_CODE],[LAND_NUMBER],[REG_DATE],[REG_CODE],[LC_CODE]
                                    ,[LG_CODE],[REG_AREA],[ZONING],[LC_LASS],[AL_VALUE],[AL_PRICE],[BUILDDATE],[COUNTY_C],[TOWN_C],[UNIT_C],[SEC_C],[SEC_C_SUB],[REG_C],[ZONING_C],[LC_LASS_C],[O_NAME],[MANAGER]
                                    ,[OWN],[SOURCE],[SOURCE_NAME],[O_VER],[VER],[SHAPE97],[RATIO_S],[RATIO_M])
                                SELECT [SID,[CREATE_VALID_VER],[DESTROY_VALID_VER],[CHECKED_VALID_VER]],[COUNTY_CODE],[TOWN_CODE],[UNIT_CODE],[PM_NO],[PC_NO],[SC_NO],[SC_CODE],[SC_NO_EXT],[LAND_CODE],[LAND_NUMBER],[REG_DATE],[REG_CODE],[LC_CODE]
                                    ,[LG_CODE],[REG_AREA],[ZONING],[LC_LASS],[AL_VALUE],[AL_PRICE],[BUILDDATE],[COUNTY_C],[TOWN_C],[UNIT_C],[SEC_C],[SEC_C_SUB],[REG_C],[ZONING_C],[LC_LASS_C],[O_NAME],[MANAGER]
                                    ,[OWN],[SOURCE],[SOURCE_NAME],[O_VER],[VER],[SHAPE97],[RATIO_S],[RATIO_M]
                                FROM {1}
                                WHERE [COUNTY_CODE] IN ('{2}') 
                            ", target, source, c);
                    }
                }
                else
                {
                    strSQL = String.Format(@"
                            INSERT INTO {0} (
                                [SID],[COUNTY_CODE],[TOWN_CODE],[UNIT_CODE],[PM_NO],[PC_NO],[SC_NO],[SC_CODE],[SC_NO_EXT],[LAND_CODE],[LAND_NUMBER],[REG_DATE],[REG_CODE],[LC_CODE]
                                ,[LG_CODE],[REG_AREA],[ZONING],[LC_LASS],[AL_VALUE],[AL_PRICE],[BUILDDATE],[COUNTY_C],[TOWN_C],[UNIT_C],[SEC_C],[SEC_C_SUB],[REG_C],[ZONING_C],[LC_LASS_C],[O_NAME],[MANAGER]
                                ,[OWN],[SOURCE],[SOURCE_NAME],[O_VER],[VER],[SHAPE84],[RATIO_S],[RATIO_M])
                            SELECT [SID],[COUNTY_CODE],[TOWN_CODE],[UNIT_CODE],[PM_NO],[PC_NO],[SC_NO],[SC_CODE],[SC_NO_EXT],[LAND_CODE],[LAND_NUMBER],[REG_DATE],[REG_CODE],[LC_CODE]
                                ,[LG_CODE],[REG_AREA],[ZONING],[LC_LASS],[AL_VALUE],[AL_PRICE],[BUILDDATE],[COUNTY_C],[TOWN_C],[UNIT_C],[SEC_C],[SEC_C_SUB],[REG_C],[ZONING_C],[LC_LASS_C],[O_NAME],[MANAGER]
                                ,[OWN],[SOURCE],[SOURCE_NAME],[O_VER],[VER],[SHAPE84],[RATIO_S],[RATIO_M]
                            FROM {1}
                            WHERE [COUNTY_CODE] IN ('{2}') 
                        ", target, source, c);
                }

                long trans = baseDao.getExecuteNonQuery(strSQL, param.ToArray());

                if (trans > 0)
                    WriteLog("處理完COUNTY: " + c);
            }

            return state;
        }

        //CSV TXT讀檔轉TABLE
        private DataTable GetDataTabletFromCSVFile(string _path)
        {
            DataTable csvData = new DataTable();
            int nowidx = 1;
            try
            {
                System.Text.Encoding code = System.Text.Encoding.UTF8;

                using (TextFieldParser csvReader = new TextFieldParser(_path, code))
                {
                    csvReader.SetDelimiters(new string[] { "," });
                    csvReader.HasFieldsEnclosedInQuotes = true;

                    string[] colFields = csvReader.ReadFields(); 
                    foreach (string column in colFields)
                    {
                        DataColumn datecolumn = new DataColumn(column);
                        datecolumn.AllowDBNull = true;
                        csvData.Columns.Add(datecolumn);
                    }
                    
                    while (!csvReader.EndOfData)
                    {
                        string[] fieldData = csvReader.ReadFields();

                        if (fieldData.Length > colFields.Length)
                        {
                            baseDao.WriteLog("錯誤的資料:" + csvReader.ReadLine());
                            nowidx++;
                            continue;
                        }

                        for (int i = 0; i < fieldData.Length; i++)
                        {
                            if (fieldData[i] == "")
                            {
                                fieldData[i] = null;
                            }
                        }
                        csvData.Rows.Add(fieldData);
                        nowidx++;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            return csvData;
        }
        public void SetSecCodeAbandon()
        {
            try
            {
                string strSQL = @"
                    SELECT * FROM [FC_C_SEC_CODE]
                ";
                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    string tSQL = @"
                        SELECT TOP 1 1 FROM [FC_MAIN_DATA] WHERE [UNIT_CODE] = @UNIT_CODE AND [SC_NO]=@SC_NO
                    ";

                    string unitcode = r["UNIT"].ToString();
                    unitcode = unitcode.Substring(0, 2);

                    List<SqlParameter> p = new List<SqlParameter>();
                    p.Add(new SqlParameter("@UNIT_CODE", unitcode));
                    p.Add(new SqlParameter("@SC_NO", r["SEC"].ToString()));

                    DataTable t = baseDao.getDataTable(tSQL, p.ToArray());

                    if (t.Rows.Count == 0 || t.Rows[0]["Column1"].ToString() == "0")
                    {
                        string uSQL = @"
                            UPDATE [FC_C_SEC_CODE]
                            SET [ABANDON] = 1
                            WHERE [SID]=@SID
                        ";

                        List<SqlParameter> p2 = new List<SqlParameter>();
                        p2.Add(new SqlParameter("@SID", r["SID"].ToString()));

                        int q = baseDao.getExecuteNonQuery(uSQL, p2.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }
        }
        public void Export_ForestryOwnShape()
        {
            try
            {
                string strSQL = @"
                    SELECT [SID], [COUNTY_CODE], [LAND_CODE], [MANAGER], [SHAPE97].STAsText() as WKT
                    FROM [EXPORT_ForestryOwn_2021] 
                ";
                DataTable dt = baseDao.getDataTable(strSQL);

                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                List<Feature> features = new List<Feature>();

                foreach (DataRow r in dt.Rows)
                {
                    var geometry = wktReader.Read(r["WKT"].ToString());
                    IPolygon geomPolygon = geometry as IPolygon;

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("SID", r["SID"].ToString());
                    attributesTable.Add("COUNTY_CODE", r["COUNTY_CODE"].ToString());
                    attributesTable.Add("LAND_CODE", r["LAND_CODE"].ToString());
                    attributesTable.Add("MANAGER", r["MANAGER"].ToString());

                    var feature = new Feature(geometry, attributesTable);

                    features.Add(feature);
                }

                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, guid);
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                var shapeFileName = Path.Combine(shapeFilePath, name);
                var shapeFilePrjName = Path.Combine(shapeFilePath, $"{name}.prj");
                var shapeFileCpgName = Path.Combine(shapeFilePath, $"{name}.cpg");

                // Create the shapefile
                var outGeomFactory = GeometryFactory.Default;
                var writer = new ShapefileDataWriter(shapeFileName, outGeomFactory, Encoding.UTF8);
                var outDbaseHeader = ShapefileDataWriter.GetHeader(features[0], features.Count, Encoding.UTF8);
                writer.Header = outDbaseHeader;
                writer.Write(features);

                // Create the projection file
                using (var streamWriter = new StreamWriter(shapeFilePrjName))
                {
                    streamWriter.Write(@"PROJCS[""TWD_1997_TM_Taiwan"",GEOGCS[""GCS_TWD_1997"",DATUM[""D_TWD_1997"",SPHEROID[""GRS_1980"",6378137.0,298.257222101]],PRIMEM[""Greenwich"",0.0],UNIT[""Degree"",0.0174532925199433]],PROJECTION[""Transverse_Mercator""],PARAMETER[""False_Easting"",250000.0],PARAMETER[""False_Northing"",0.0],PARAMETER[""Central_Meridian"",121.0],PARAMETER[""Scale_Factor"",0.9999],PARAMETER[""Latitude_Of_Origin"",0.0],UNIT[""Meter"",1.0]]");
                };
                using (var streamWriter = new StreamWriter(shapeFileCpgName))
                {
                    streamWriter.Write(@"UTF-8");
                };

                //ZipCompression
                string startPath = shapeFileFloder;
                string zipPath = path + "/" + guid + ".zip";

                System.IO.Compression.ZipFile.CreateFromDirectory(startPath, zipPath);
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }
        }
        public void Export_ForestLandShape()
        {
            try
            {
                string strSQL = @"
                    SELECT [SID], [LAND_CODE], [COUNTY_CODE], [OWN], [TYPE1], [TYPE2], [TYPE3], [SHAPE97].STAsText() as WKT
                    FROM [EXPORT_ForestLand_2021] 
                ";
                DataTable dt = baseDao.getDataTable(strSQL);

                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                List<Feature> features = new List<Feature>();

                foreach (DataRow r in dt.Rows)
                {
                    var geometry = wktReader.Read(r["WKT"].ToString());
                    IPolygon geomPolygon = geometry as IPolygon;

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("SID", r["SID"].ToString());
                    attributesTable.Add("LAND_CODE", r["LAND_CODE"].ToString());
                    attributesTable.Add("COUNTY_CODE", r["COUNTY_CODE"].ToString());
                    attributesTable.Add("OWN", r["OWN"].ToString());
                    attributesTable.Add("TYPE1", r["TYPE1"].ToString());
                    attributesTable.Add("TYPE2", r["TYPE2"].ToString());
                    attributesTable.Add("TYPE3", r["TYPE3"].ToString());

                    var feature = new Feature(geometry, attributesTable);

                    features.Add(feature);
                }

                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, guid);
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                var shapeFileName = Path.Combine(shapeFilePath, name);
                var shapeFilePrjName = Path.Combine(shapeFilePath, $"{name}.prj");
                var shapeFileCpgName = Path.Combine(shapeFilePath, $"{name}.cpg");

                // Create the shapefile
                var outGeomFactory = GeometryFactory.Default;
                var writer = new ShapefileDataWriter(shapeFileName, outGeomFactory, Encoding.UTF8);
                var outDbaseHeader = ShapefileDataWriter.GetHeader(features[0], features.Count, Encoding.UTF8);
                writer.Header = outDbaseHeader;
                writer.Write(features);

                // Create the projection file
                using (var streamWriter = new StreamWriter(shapeFilePrjName))
                {
                    streamWriter.Write(@"PROJCS[""TWD_1997_TM_Taiwan"",GEOGCS[""GCS_TWD_1997"",DATUM[""D_TWD_1997"",SPHEROID[""GRS_1980"",6378137.0,298.257222101]],PRIMEM[""Greenwich"",0.0],UNIT[""Degree"",0.0174532925199433]],PROJECTION[""Transverse_Mercator""],PARAMETER[""False_Easting"",250000.0],PARAMETER[""False_Northing"",0.0],PARAMETER[""Central_Meridian"",121.0],PARAMETER[""Scale_Factor"",0.9999],PARAMETER[""Latitude_Of_Origin"",0.0],UNIT[""Meter"",1.0]]");
                };
                using (var streamWriter = new StreamWriter(shapeFileCpgName))
                {
                    streamWriter.Write(@"UTF-8");
                };

                //ZipCompression
                string startPath = shapeFileFloder;
                string zipPath = path + "/" + guid + ".zip";

                System.IO.Compression.ZipFile.CreateFromDirectory(startPath, zipPath);
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }
        }
        public void Export_WKNG17()
        {
            try
            {
                string strSQL = @"
                    SELECT [SID], [COUNTY_CODE], [TOWN_CODE], [LAND_CODE], [REG_AREA], [NAME], [MANAGER], [OWN], [FC_RATIO], [SHAPE97].STAsText() as WKT
                    FROM [WKNG17_ALL] 
                ";
                DataTable dt = baseDao.getDataTable(strSQL);

                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                List<Feature> features = new List<Feature>();

                foreach (DataRow r in dt.Rows)
                {
                    var geometry = wktReader.Read(r["WKT"].ToString());
                    IPolygon geomPolygon = geometry as IPolygon;

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("SID", r["SID"].ToString());
                    attributesTable.Add("COUNTY_CODE", r["COUNTY_CODE"].ToString());
                    attributesTable.Add("TOWN_CODE", r["TOWN_CODE"].ToString());
                    attributesTable.Add("LAND_CODE", r["LAND_CODE"].ToString());
                    attributesTable.Add("REG_AREA", r["REG_AREA"].ToString());
                    attributesTable.Add("NAME", r["NAME"].ToString());
                    attributesTable.Add("MANAGER", r["MANAGER"].ToString());
                    attributesTable.Add("OWN", r["OWN"].ToString());
                    attributesTable.Add("FC_RATIO", r["FC_RATIO"].ToString());

                    var feature = new Feature(geometry, attributesTable);

                    features.Add(feature);
                }

                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, guid);
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                var shapeFileName = Path.Combine(shapeFilePath, name);
                var shapeFilePrjName = Path.Combine(shapeFilePath, $"{name}.prj");
                var shapeFileCpgName = Path.Combine(shapeFilePath, $"{name}.cpg");

                // Create the shapefile
                var outGeomFactory = GeometryFactory.Default;
                var writer = new ShapefileDataWriter(shapeFileName, outGeomFactory, Encoding.UTF8);
                var outDbaseHeader = ShapefileDataWriter.GetHeader(features[0], features.Count, Encoding.UTF8);
                writer.Header = outDbaseHeader;
                writer.Write(features);

                // Create the projection file
                using (var streamWriter = new StreamWriter(shapeFilePrjName))
                {
                    streamWriter.Write(@"PROJCS[""TWD_1997_TM_Taiwan"",GEOGCS[""GCS_TWD_1997"",DATUM[""D_TWD_1997"",SPHEROID[""GRS_1980"",6378137.0,298.257222101]],PRIMEM[""Greenwich"",0.0],UNIT[""Degree"",0.0174532925199433]],PROJECTION[""Transverse_Mercator""],PARAMETER[""False_Easting"",250000.0],PARAMETER[""False_Northing"",0.0],PARAMETER[""Central_Meridian"",121.0],PARAMETER[""Scale_Factor"",0.9999],PARAMETER[""Latitude_Of_Origin"",0.0],UNIT[""Meter"",1.0]]");
                };
                using (var streamWriter = new StreamWriter(shapeFileCpgName))
                {
                    streamWriter.Write(@"UTF-8");
                };

                //ZipCompression
                string startPath = shapeFileFloder;
                string zipPath = path + "/" + guid + ".zip";

                System.IO.Compression.ZipFile.CreateFromDirectory(startPath, zipPath);
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }
        }
        public void Export_LAND_PROTECTION()
        {
            try
            {
                string strSQL = @"
                    SELECT [SID], [LAND_CODE], [PF_ID], [DIST], [RATIO], [SHAPE97].STAsText() as WKT
                    FROM [LAND_PROTECTION] 
                ";
                DataTable dt = baseDao.getDataTable(strSQL);

                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                List<Feature> features = new List<Feature>();

                foreach (DataRow r in dt.Rows)
                {
                    var geometry = wktReader.Read(r["WKT"].ToString());
                    IPolygon geomPolygon = geometry as IPolygon;

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("SID", r["SID"].ToString());
                    attributesTable.Add("LAND_CODE", r["LAND_CODE"].ToString());
                    attributesTable.Add("PF_ID", r["PF_ID"].ToString());
                    attributesTable.Add("DIST", r["DIST"].ToString());
                    attributesTable.Add("RATIO", r["RATIO"].ToString());

                    var feature = new Feature(geometry, attributesTable);

                    features.Add(feature);
                }

                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, guid);
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                var shapeFileName = Path.Combine(shapeFilePath, name);
                var shapeFilePrjName = Path.Combine(shapeFilePath, $"{name}.prj");
                var shapeFileCpgName = Path.Combine(shapeFilePath, $"{name}.cpg");

                // Create the shapefile
                var outGeomFactory = GeometryFactory.Default;
                var writer = new ShapefileDataWriter(shapeFileName, outGeomFactory, Encoding.UTF8);
                var outDbaseHeader = ShapefileDataWriter.GetHeader(features[0], features.Count, Encoding.UTF8);
                writer.Header = outDbaseHeader;
                writer.Write(features);

                // Create the projection file
                using (var streamWriter = new StreamWriter(shapeFilePrjName))
                {
                    streamWriter.Write(@"PROJCS[""TWD_1997_TM_Taiwan"",GEOGCS[""GCS_TWD_1997"",DATUM[""D_TWD_1997"",SPHEROID[""GRS_1980"",6378137.0,298.257222101]],PRIMEM[""Greenwich"",0.0],UNIT[""Degree"",0.0174532925199433]],PROJECTION[""Transverse_Mercator""],PARAMETER[""False_Easting"",250000.0],PARAMETER[""False_Northing"",0.0],PARAMETER[""Central_Meridian"",121.0],PARAMETER[""Scale_Factor"",0.9999],PARAMETER[""Latitude_Of_Origin"",0.0],UNIT[""Meter"",1.0]]");
                };
                using (var streamWriter = new StreamWriter(shapeFileCpgName))
                {
                    streamWriter.Write(@"UTF-8");
                };

                //ZipCompression
                string startPath = shapeFileFloder;
                string zipPath = path + "/" + guid + ".zip";

                System.IO.Compression.ZipFile.CreateFromDirectory(startPath, zipPath);
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }
        }
        public PortFiles.CheckBackOtherData CheckOtherDataFile(PortFiles.OtherData _postData, string out_path)
        {
            PortFiles.CheckBackOtherData data = new PortFiles.CheckBackOtherData();
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;

            try
            {
                string target_path = out_path + "\\ShpZipTmp";
                if (!Directory.Exists(target_path))
                {
                    //建立資料夾
                    Directory.CreateDirectory(target_path);
                }
                // 暫存到目的地
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                Guid gid = Guid.NewGuid(); // 處理的GUID
                string in_path = $"Files\\Temp\\" + gid + "\\";
                var path = Path.Combine(out_path, in_path);
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                foreach (var file in _postData.files)
                {
                    if (file.Length > 0)
                    {
                        string ftype = Path.GetExtension(file.FileName);
                        if (ftype == ".shp" || ftype == ".prj" || ftype == ".dbf")
                        {
                            string filename = file.FileName;
                            filename = Path.GetFileName(file.FileName);
                            string[] checkf = filename.Split('\\');

                            if (checkf.Length > 1)
                            {
                                filename = checkf[checkf.Length - 1];
                            }

                            string myUniqueFileName = string.Format(filename);

                            using (var stream = new FileStream(Path.Combine(path, myUniqueFileName), FileMode.Create))
                            {
                                file.CopyTo(stream);
                            };
                        }
                    }
                }

                // 打開 ZIP 文件
                DirectoryInfo di = new DirectoryInfo(path);

                string shpFilename = "";
                string dbfFilename = "";
                string cpgFilename = "";
                string prjFilename = "";

                foreach (FileInfo r in di.GetFiles())
                {
                    if (r.Extension == ".shp")
                    {
                        shpFilename = r.FullName;
                    }
                    else if (r.Extension == ".dbf")
                    {
                        dbfFilename = r.FullName;
                    }
                    else if (r.Extension == ".cpg")
                    {
                        cpgFilename = r.FullName;
                    }
                    else if (r.Extension == ".prj")
                    {
                        prjFilename = r.FullName;
                    }
                }

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                Encoding dbfcode = Encoding.UTF8;

                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                    else
                    {
                        dbfcode = Encoding.GetEncoding(950);
                    }
                }
                else
                {
                    bool isbig5 = IsBig5Encoding(dbfFilename);
                    if (isbig5 == false)
                    {
                        bIsUTF8 = true;
                    }
                    else
                    {
                        dbfcode = Encoding.GetEncoding(950);
                    }
                }

                DBFReader dbfReader = new DBFReader(dbfFilename, dbfcode, bIsUTF8);
                // 讀出屬性DATA
                DataTable _data = dbfReader.ReadToDataTable();
                
                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog("otherdata讀取總共花費" + tss.TotalSeconds + "秒");
                
                dbfReader.Dispose();

                //筆數
                data.DataCount = _data.Rows.Count;

                // 處理欄位
                List<string> attrs = new List<string>();
                foreach (DataColumn c in _data.Columns)
                {
                    attrs.Add(c.ColumnName);
                }
                data.Cols = attrs;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public static bool IsBig5Encoding(byte[] bytes)
        {
            Encoding big5 = Encoding.GetEncoding(950);
            //將byte[]轉為string再轉回byte[]看位元數是否有變
            int sq = Math.Abs(bytes.Length - big5.GetByteCount(big5.GetString(bytes)));

            /*bool isbig5 = bytes.Length ==
                big5.GetByteCount(big5.GetString(bytes)); */
            bool isbig5 = false;

            if (sq <= 3)
                isbig5 = true;

            return isbig5;
        }
        //偵測檔案否為BIG5編碼
        public static bool IsBig5Encoding(string file)
        {
            if (!File.Exists(file)) return false;
            return IsBig5Encoding(File.ReadAllBytes(file));
        }
        public int UploadOtherDataFile(PortFiles.OtherData _postData, string out_path, string version)
        {
            int state = -1;

            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;

            try
            {
                string target_path = out_path + "\\ShpZipTmp";
                if (!Directory.Exists(target_path))
                {
                    //建立資料夾
                    Directory.CreateDirectory(target_path);
                }
                // 暫存到目的地
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                Guid gid = Guid.NewGuid(); // 處理的GUID
                string in_path = $"Files\\Temp\\" + gid + "\\";
                var path = Path.Combine(out_path, in_path);
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                foreach (var file in _postData.files)
                {
                    if (file.Length > 0)
                    {
                        string ftype = Path.GetExtension(file.FileName);
                        if (ftype == ".shp" || ftype == ".prj" || ftype == ".dbf")
                        {
                            string filename = file.FileName;
                            filename = Path.GetFileName(file.FileName);
                            string[] checkf = filename.Split('\\');

                            if (checkf.Length > 1)
                            {
                                filename = checkf[checkf.Length - 1];
                            }

                            string myUniqueFileName = string.Format(filename);

                            using (var stream = new FileStream(Path.Combine(path, myUniqueFileName), FileMode.Create))
                            {
                                file.CopyTo(stream);
                            };
                        }
                    }
                }

                DirectoryInfo di = new DirectoryInfo(path);

                string shpFilename = "";
                string dbfFilename = "";
                string cpgFilename = "";
                string prjFilename = "";

                foreach (FileInfo r in di.GetFiles())
                {
                    if (r.Extension == ".shp")
                    {
                        shpFilename = r.FullName;
                    }
                    else if (r.Extension == ".dbf")
                    {
                        dbfFilename = r.FullName;
                    }
                    else if (r.Extension == ".cpg")
                    {
                        cpgFilename = r.FullName;
                    }
                    else if (r.Extension == ".prj")
                    {
                        prjFilename = r.FullName;
                    }
                }

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                Encoding dbfcode = Encoding.UTF8;

                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                    else
                    {
                        dbfcode = Encoding.GetEncoding(950);
                    }
                }
                else
                {
                    bool isbig5 = IsBig5Encoding(dbfFilename);
                    if (isbig5 == false)
                    {
                        bIsUTF8 = true;
                    }
                    else
                    {
                        dbfcode = Encoding.GetEncoding(950);
                    }
                }

                DBFReader dbfReader = new DBFReader(dbfFilename, dbfcode, bIsUTF8);
                // 讀出屬性DATA
                DataTable _attribute = dbfReader.ReadToDataTable();
                
                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog("test讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性
                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);

                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;
                    // 要
                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();
                dbfReader.Dispose();

                // 清空 Source 用以等等暫存目標的資料
                string tSQL = string.Empty;
                tSQL = string.Format(@"
                    TRUNCATE TABLE RatioSource;
                ");

                List<Dictionary<String, Object>> pp = new List<Dictionary<String, Object>>();
                int trans = baseDao.getExecuteNonQuery(tSQL, pp.ToArray());

                String strSQL = @"
                    INSERT INTO [FM_OTHER_DATA]
                    ( 
                        [VALID_VER], [NAME], [SUB_NAME], [DATE], [ANNOUNCE], [AREA_HA], [MANAGER], [NOTE], [EDITION], [UPDATETIME]
                    )
                    VALUES
                    (
                        @VALID_VER, @NAME, @SUB_NAME, @DATE, @ANNOUNCE, @AREA_HA, @MANAGER, @NOTE, @EDITION, @UPDATETIME
                    );
                    INSERT INTO [FM_GEO_DATA] 
                    ( 
                        [TYPE_ID], [FM_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        5, (SELECT MAX([SID]) FROM FM_OTHER_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null, null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    );
                    INSERT INTO [FM_RATIO_TARGET] 
                    (
                        [FM_ID], [SHAPE97], [XMIN97], [XMAX97], [YMIN97], [YMAX97], [SUCCESS]
                    )
                    VALUES
                    (
                        (SELECT MAX([SID]) FROM FM_OTHER_DATA), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @XMIN97, @XMAX97, @YMIN97, @YMAX97, @SUCCESS
                    );
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;

                baseDao.WriteLog("VERSION:" + version);

                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    // FM_OTHER_DATA
                    param.Add("@VALID_VER", version);

                    if (_postData.name != null)
                    {
                        param.Add("@NAME", feature.Attributes[_postData.name].ToString());
                        baseDao.WriteLog("NAME:" + feature.Attributes[_postData.name].ToString());
                    }
                    else
                    {
                        param.Add("@NAME", DBNull.Value);
                        baseDao.WriteLog("NAME: NULL");
                    }

                    if (_postData.sub != null)
                    {
                        param.Add("@SUB_NAME", feature.Attributes[_postData.sub].ToString());
                    }
                    else
                    {
                        param.Add("@SUB_NAME", DBNull.Value);
                    }

                    if (_postData.date != null)
                    {
                        param.Add("@DATE", feature.Attributes[_postData.date].ToString());
                    }
                    else
                    {
                        param.Add("@DATE", DBNull.Value);
                    }

                    if (_postData.ann != null)
                    {
                        param.Add("@ANNOUNCE", feature.Attributes[_postData.ann].ToString());
                    }
                    else
                    {
                        param.Add("@ANNOUNCE", DBNull.Value);
                    }

                    if (_postData.ha != null)
                    {
                        param.Add("@AREA_HA", feature.Attributes[_postData.ha].ToString());
                    }
                    else
                    {
                        param.Add("@AREA_HA", DBNull.Value);
                    }

                    if (_postData.manager != null)
                    {
                        param.Add("@MANAGER", feature.Attributes[_postData.manager].ToString());
                    }
                    else
                    {
                        param.Add("@MANAGER", DBNull.Value);
                    }

                    if (_postData.note != null)
                    {
                        param.Add("@NOTE", feature.Attributes[_postData.note].ToString());
                    }
                    else
                    {
                        param.Add("@NOTE", DBNull.Value);
                    }

                    if (_postData.edition != null)
                    {
                        param.Add("@EDITION", feature.Attributes[_postData.edition].ToString());
                    }
                    else
                    {
                        param.Add("@EDITION", DBNull.Value);
                    }

                    param.Add("@SUCCESS", DBNull.Value);

                    param.Add("@UPDATETIME", startTime);

                    // FM_GEO_DATA
                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    param.Add("@EPSG", feature.Geometry.SRID);
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));
                    param.Add("@SHAPE97", strWKT.Replace("Z", ""));

                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    param.Add("@XMIN97", feature.Geometry.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", feature.Geometry.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", feature.Geometry.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", feature.Geometry.EnvelopeInternal.MaxY);

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.WriteLog("處理INSERT");
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                        {
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                        }
                    }

                    idx++;
                }

                // 地籍化 20250522 先拔掉
                CompareOtherDataRatio(_postData);

                state = 1;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool CompareOtherDataRatio(PortFiles.OtherData _postData)
        {
            bool state = false;
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;

            try
            {
                String strSQL = $@"
                    SELECT T.[FC_ID] as targetid, S.[FM_ID] as sourceid,
                    T.SHAPE97.STBuffer(0.0000000001).STIntersection(S.SHAPE97).STArea() / T.SHAPE97.STArea() as RATIO 
                    FROM 
                    (SELECT [FC_ID], [XMAX97], [XMIN97], [YMIN97], [YMAX97], [SHAPE97]
                      FROM [FC_GEO_DATA]
                      WHERE [FC_ID] IN (SELECT [SID]     
                      FROM [FC_VALID_LAND])) T, 
                    (
                      SELECT * FROM [FM_RATIO_TARGET]
                    ) S
                    WHERE 
                    NOT
                       (
                          T.XMIN97 > S.XMAX97
                       OR T.XMAX97 < S.XMIN97
                       OR T.YMIN97 > S.YMAX97
                       OR T.YMAX97 < S.YMIN97
                       )
                    -- 兩者有相交
                    AND T.SHAPE97.STIntersects(S.SHAPE97) = 1
                ";

                List<Dictionary<String, Object>> sp = new List<Dictionary<String, Object>>();

                //取得交集
                DataTable dt = baseDao.getDataTable(strSQL);
                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog("OTHERDATA取得交集" + tss.TotalSeconds + "秒");

                // 過濾並寫入FC_COMPARE_LIST
                List<DataRow> drs = new List<DataRow>();
                RatioFilter(dt, drs);

                // 把資料寫進 FCM_CONNECTION
                WriteToFCM(drs);

                nowTime = System.DateTime.Now;
                TimeSpan ts = nowTime.Subtract(startTime);
                baseDao.WriteLog("資料寫進 FCM_CONNECTION" + ts.TotalSeconds + "秒");
                state = true;

                // 把處理完的資料標記 SUCCESS
                String sSQL = @"
                    UPDATE [FM_RATIO_TARGET]
                    SET [SUCCESS]='true'
                    WHERE [FM_ID]=(SELECT MAX([SID]) FROM FM_OTHER_DATA);
                ";
                int t = baseDao.getExecuteNonQuery(sSQL);
                baseDao.WriteLog("FM_RATIO_TARGET:" + t);
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool RatioFilter(DataTable dtFcmRatio, List<DataRow> drs)
        {
            bool status = false;

            try
            {
                if (dtFcmRatio != null && dtFcmRatio.Rows != null && dtFcmRatio.Rows.Count > 0)
                {
                    Dictionary<String, String> dic = new Dictionary<String, String>(); // 建立 Dictionary 用以查詢是否重複
                    foreach (DataRow row in dtFcmRatio.Rows)
                    {
                        // 判斷是否重複
                        bool isContainsDic = dic.ContainsKey(row["targetid"].ToString() + "_" + row["sourceid"].ToString());
                        if (isContainsDic == true)
                        {
                            continue;
                        }

                        Double dRatio = Convert.ToDouble(row["RATIO"]);

                        if (dRatio >= 0.011)
                        {
                            drs.Add(row);
                            dic.Add(row["targetid"].ToString() + "_" + row["sourceid"].ToString(), "");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return status;
        }
        public int WriteToFCM(List<DataRow> drs)
        {
            int status = -1;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO [FCM_CONNECTION] 
                    (
                        [FC_ID], [FM_TYPE], [FM_ID], [FC_RATIO], [UPDATETIME], [EDITTIME], [NEW_SID], [PARTIAL], [REMOVED]
                    )
                    VALUES
                    (
                        @FC_ID, 5, @FM_ID, @FC_RATIO, GETDATE(), null, null, null, null
                    );
                ");

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;

                foreach (DataRow r in drs)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    param.Add("@FC_ID", r["targetid"].ToString());
                    param.Add("@FM_ID", r["sourceid"].ToString());
                    param.Add("@FC_RATIO", r["RATIO"].ToString());

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == drs.Count)
                    {
                        long t = baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();
                    }

                    idx++;
                }
                status = idx;
            }
            catch (Exception ex)
            {
                WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }

        public int DeleteOtherDataVersion(string version)
        {
            int state = -1;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    DELETE [FM_GEO_DATA]
                    FROM [FM_GEO_DATA]
                    INNER JOIN [FM_OTHER_DATA] on [FM_GEO_DATA].[TYPE_ID] = 4 AND [FM_GEO_DATA].[FM_ID] = [FM_OTHER_DATA].[SID]
                    WHERE [FM_OTHER_DATA].[VALID_VER] = @VERSION;

                    DELETE FROM [FM_OTHER_DATA]
                    WHERE [FM_OTHER_DATA].[VALID_VER] = @VERSION;
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@VERSION", version));

                state = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool CheckOtherDataVersion(PortFiles.OtherData _postData)
        {
            bool state = false;

            string strSQL = string.Empty;
            strSQL = string.Format(@"
                SELECT * FROM [FM_OTHER_VALID]
                WHERE [YEAR]=@YEAR AND [MONTH]=@MONTH AND [TYPE]=@TYPE
            ");

            List<SqlParameter> p = new List<SqlParameter>();
            p.Add(new SqlParameter("@YEAR", _postData.year));
            p.Add(new SqlParameter("@MONTH", _postData.month));
            p.Add(new SqlParameter("@TYPE", _postData.optmap));

            DataTable data = baseDao.getDataTable(strSQL, p.ToArray());

            if (data.Rows.Count > 0)
            {
                state = true;
            }

            return state;
        }
        public String GetOtherDataVersion(PortFiles.OtherData _postData)
        {
            string SID = "-1";

            string strSQL = string.Empty;
            strSQL = string.Format(@"
                SELECT * FROM [FM_OTHER_VALID] 
                WHERE [YEAR]=@YEAR AND [MONTH]=@MONTH AND [TYPE]=@TYPE
            ");

            List<SqlParameter> p = new List<SqlParameter>();
            p.Add(new SqlParameter("@YEAR", _postData.year));
            p.Add(new SqlParameter("@MONTH", _postData.month));
            p.Add(new SqlParameter("@TYPE", _postData.optmap));

            DataTable data = baseDao.getDataTable(strSQL, p.ToArray());

            if (data.Rows.Count > 0)
            {
                // 找到SID 回傳用這個SID
                SID = data.Rows[0]["SID"].ToString();
            }
            else
            {
                // 沒有找到 新增一筆進FM_OTHER_VALID
                strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO [FM_OTHER_VALID]
                    (
                        [YEAR], [MONTH], [NAME], [TYPE], [CREATE_USER], [CREATE_TIME]
                    )
                    VALUES
                    (
                        @YEAR, @MONTH, @NAME, @TYPE, '1', GETDATE()
                    );
                ");

                string nm = _postData.year + _postData.month.PadLeft(2, '0');
                List<SqlParameter> p2 = new List<SqlParameter>();
                p2.Add(new SqlParameter("@YEAR", _postData.year));
                p2.Add(new SqlParameter("@MONTH", _postData.month));
                p2.Add(new SqlParameter("@NAME", nm));
                p2.Add(new SqlParameter("@TYPE", _postData.optmap));

                int trans = baseDao.getExecuteNonQuery(strSQL, p2.ToArray());

                // 新增成功
                if (trans != -1)
                {
                    string tSQL = string.Format(@"
                        SELECT MAX(SID) as msid FROM [FM_OTHER_VALID]
                    ");

                    DataTable data2 = baseDao.getDataTable(tSQL);

                    if (data2.Rows.Count > 0)
                    {
                        SID = data2.Rows[0]["msid"].ToString();
                    }
                }
            }

            return SID;
        }
        public String ExportFileSave(IFormFileCollection files, string out_path)
        {
            String fname = "";
            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    string path = Path.Combine(out_path);
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    string filename = file.FileName;
                    filename = Path.GetFileName(file.FileName);

                    using (var stream = new FileStream(Path.Combine(path, filename), FileMode.Create))
                    {
                        file.CopyTo(stream);
                    };

                    fname = Path.Combine(path, filename);
                }
            }
            return fname;
        }
        public List<PortFiles.OtherType> GetFMOtherType()
        {
            List<PortFiles.OtherType> data = new List<PortFiles.OtherType>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM [FM_C_OTHER_TYPE] 
                ");

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    PortFiles.OtherType d = new PortFiles.OtherType();

                    d.sid = r["SID"].ToString();
                    d.name = r["NAME"].ToString();

                    data.Add(d);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }

        public String UpdateFMGEODATA()
        {
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;
            string state = string.Empty;
            string shpFilename = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFilePath")["TypeFMPath"];

            if (!File.Exists(shpFilename))
            {
                baseDao.WriteLog(shpFilename + "找不到檔案");
                return "File Not Found.";
            }

            try
            {
                // 自行讀取 .dbf 檔 (由 .cpg 判定編碼)
                String dbfFilename = Path.ChangeExtension(shpFilename, ".dbf");
                String cpgFilename = Path.ChangeExtension(shpFilename, ".cpg");
                String prjFilename = Path.ChangeExtension(shpFilename, ".prj");

                Int32 nSRID = 3826;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                Boolean bIsUTF8 = false;
                if (File.Exists(cpgFilename))
                {
                    String strT = File.ReadAllText(cpgFilename);
                    if (strT.StartsWith("UTF-8", StringComparison.OrdinalIgnoreCase))
                    {
                        bIsUTF8 = true;
                    }
                }
                DBFReader dbfReader = new DBFReader(dbfFilename, Encoding.UTF8, bIsUTF8);
                // 讀出全部的屬性
                DataTable _attribute = dbfReader.ReadToDataTable();

                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog("UpdateFMGEODATA" + "讀取總共花費" + tss.TotalSeconds + "秒");

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(shpFilename, factory);

                //Display the shapefile type
                ShapefileHeader shpHeader = shapeFileDataReader.ShapeHeader;

                //Display the min and max bounds of the shapefile
                Envelope bounds = shpHeader.Bounds;

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    // 由自行載入的 dbf 內容取出屬性
                    Int32 nFields = _attribute.Columns.Count;
                    DataRowAdapter adapter = new DataRowAdapter(_attribute.Rows[nCurrentIdx]);

                    AttributesTable attributesTable = new AttributesTable();
                    for (int i = 0; i < nFields; i++)
                    {
                        DataColumn fld = _attribute.Columns[i];
                        attributesTable.Add(fld.ColumnName, adapter.GetValue(i));
                    }

                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;
                    // 要
                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    feature.Attributes = attributesTable;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                String strSQL = @"
                    UPDATE [FM_GEO_DATA] 
                    SET [SHAPE84] = geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), [SHAPE97] = geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(),
                        [XMIN84]=@XMIN84, [XMAX84]=@XMAX84, [YMIN84]=@YMIN84, [YMAX84]=@YMAX84, [XMIN97]=@XMIN97, [XMAX97]=@XMAX97, [YMIN97]=@YMIN97, [YMAX97]=@YMAX97
                    WHERE [TYPE_ID] = 2 AND [FM_ID]=(SELECT [SID] FROM [FM_PROTECTION_DATA] WHERE [PF_ID]=@PF_ID) 
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    param.Add("@PF_ID", feature.Attributes["PF_ID"].ToString());

                    // FM_GEO_DATA
                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));
                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    Geometry geometry97 = CoordinateTransform.ProjectGeomtryTo3826(wgs84);
                    String str97 = geometry97.AsText(); // 由 AsText() 方法得到 WKT 字串
                    param.Add("@SHAPE97", str97.Replace("Z", ""));
                    param.Add("@XMIN97", geometry97.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", geometry97.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", geometry97.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", geometry97.EnvelopeInternal.MaxY);

                    paramList.Add(param);

                    baseDao.WriteLog("PF_ID:" + feature.Attributes["PF_ID"].ToString() + "/SRID:" + nSRID);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }
                    idx++;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            nowTime = System.DateTime.Now;
            TimeSpan ts = nowTime.Subtract(startTime);
            baseDao.WriteLog("寫完資料庫總共花費" + ts.TotalSeconds + "秒");

            return state;
        }
    }
}