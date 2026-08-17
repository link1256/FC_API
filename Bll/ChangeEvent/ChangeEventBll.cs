using System;
using System.Collections.Generic;
using Cadastral.Dao.ChangeEvent;
using Microsoft.AspNetCore.Hosting;
using GeoAPI.Geometries;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using NetTopologySuite.IO.KML;
using System.IO;
using Microsoft.Extensions.Configuration;
using System.IO.Compression;
using System.Text;
using System.Data;
using Cadastral.Enums;
using StandardAddress_API.Util;

namespace Cadastral.Bll.ChangeEvent
{
    public class ChangeEventBll : _baseBll
    {
        ChangeEventDao Dao;
        public ChangeEventBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new ChangeEventDao(webHostEnvironment);
        }
        public ApiResult GetContainerTable(ChangeEventModel.PostQueryContainer _postData)
        {
            ApiResult Result = new ApiResult(new object());

            List<ChangeEventModel.ContainerTable> data = Dao.GetContainerTable(_postData);
            Result.Data = data;
            return Result;
        }
        public ApiResult GetTargetChangeEventInfo(ChangeEventModel.PostFind _postData)
        {
            ApiResult Result = new ApiResult(new object());
            ChangeEventModel.ChangeEventInfo data = Dao.GetTargetChangeEventInfo(_postData);
            Result.Data = data;

            return Result;
        }
        public ApiResult InsertNewChangeEventInfo(ChangeEventModel.PostInsertNewChangeInfo _postData, String _path)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                String UID = Dao.InsertContainer(_postData);
                if (UID != "-1")
                {
                    if (_postData.files != null)
                    {
                        bool fileupload = Dao.SaveChangeEventFiles(UID, _postData.files, _path);
                    }

                    Result.Data = UID;
                }
                else
                {
                    Result.Data = UID;
                }
            }
            catch (Exception ex)
            {
                Result.Data = "-1";
            }

            return Result;
        }
        public ApiResult UpdateChangeEventInfo(ChangeEventModel.PostEditChangeInfo _postData, String _path)
        {
            ApiResult Result = new ApiResult(new object());
            string State = "-1";

            try
            {
                bool updateok = Dao.UpdateContainer(_postData);
                if (updateok)
                {
                    bool fileupload = Dao.SaveUpdateChangeEventFiles(_postData, _path);
                    if (fileupload == true) State = "1";
                }
                else
                {
                    State = "0";
                }
            }
            catch (Exception ex)
            {
                State = "0";
            }

            Result.Data = State;
            return Result;
        }
        public ApiResult DeleteChangeEventInfo(ChangeEventModel.PostEditChangeInfo _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string State = "-1";

            try
            {
                bool fileupload = Dao.DeleteChangeEventInfo(_postData);
                if (fileupload == true) State = "1";
            }
            catch (Exception ex)
            {
                State = "0";
            }

            Result.Data = State;
            return Result;
        }
        public ApiResult SentChangeEventInfo(ChangeEventModel.PostEditChangeInfo _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string State = "-1";

            try
            {
                bool fileupload = Dao.SentChangeEventInfo(_postData);
                if (fileupload == true) State = "1";
            }
            catch (Exception ex)
            {
                State = "0";
            }

            Result.Data = State;
            return Result;
        }
        public ApiResult GetChangeForestData(ChangeEventModel.PostGetChangeForestData _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string State = "-1";

            try
            {
                List<ChangeEventModel.ChangeForestData> md =  Dao.GetChangeForestData(_postData);

                Result.Data = md;
            }
            catch (Exception ex)
            {
                State = "0";
            }

            return Result;
        }

        public ApiResult GetChangeProtectionData(ChangeEventModel.PostGetChangeProtectionData _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string State = "-1";

            try
            {
                List<ChangeEventModel.ChangeProtectionData> md = Dao.GetChangeProtectionData(_postData);
                Result.Data = md;
            }
            catch (Exception ex)
            {
                State = "0";
            }

            return Result;
        }
        public ApiResult GetDistList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ChangeEventModel.DistListData> md = Dao.GetDistList();
                Result.Data = md;
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        public ApiResult GetWkngList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ChangeEventModel.WkngListData> md = Dao.GetWkngList();
                Result.Data = md;
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        public ApiResult GetPfidList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ChangeEventModel.PfidListData> md = Dao.GetPfidList();
                Result.Data = md;
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        public ApiResult GetChangeEditData(ChangeEventModel.PostEditDataFind _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                if (_postData.type == "國有林事業區")
                {
                    ChangeEventModel.ForestData data = Dao.GetEditForestData(_postData);
                    Result.Data = data;
                }
                else if (_postData.type == "保安林")
                {
                    ChangeEventModel.ProtectionData data = Dao.GetEditProtectionData(_postData);
                    Result.Data = data;
                }
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        public ApiResult ExportTargetShpFile(ChangeEventModel.PostExportFile _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                var geometry = wktReader.Read(_postData.wkt);

                var attributesTable = new AttributesTable();
                attributesTable.Add("Foo", "Bar");
                var features = new List<IFeature>
                {
                    new Feature(geometry, attributesTable)
                };

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, guid);
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                // Construct the shapefile name. Don't add the .shp extension or the ShapefileDataWriter will 
                // produce an unwanted shapefile
                var shapeFileName = Path.Combine(shapeFilePath, name);
                var shapeFilePrjName = Path.Combine(shapeFilePath, $"{name}.prj");
                var shapeFileCpgName = Path.Combine(shapeFilePath, $"{name}.cpg");

                // Create the shapefile
                var outGeomFactory = GeometryFactory.Default;
                var writer = new ShapefileDataWriter(shapeFileName, outGeomFactory, Encoding.UTF8);
                if (features.Count > 0)
                {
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

                    ZipFile.CreateFromDirectory(startPath, zipPath);

                    Result.Data = guid;
                }
                else
                {
                    Result.Data = "NoFeatures";
                }
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        public ApiResult ExportTargetKml(ChangeEventModel.PostExportFile _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                var geometry = wktReader.Read(_postData.wkt);

                IPolygon geomPolygon = geometry as IPolygon;

                var attributesTable = new AttributesTable();
                attributesTable.Add("Foo", "Bar");
                var features = new List<IFeature>
                {
                    new Feature(geometry, attributesTable)
                };

                StringBuilder sb = new StringBuilder();
                KMLWriter w = new KMLWriter();
                foreach (Feature feature in features)
                {
                    w.Write(feature.Geometry, sb);
                }
                String strPartOfKML = sb.ToString();

                string guid = Guid.NewGuid().ToString();
                var shapeFilePath = Path.Combine(path, guid);
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        // 取得異動圖資列表
        public ApiResult GetNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ChangeEventModel.NewChangeMapTableItem> data = Dao.GetNewChangeMaps(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Result.Data = "Error";
            }

            return Result;
        }
        // 新增異動圖資
        public ApiResult InsertNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                bool states = Dao.InsertNewChangeMaps(_postData);
                if (states == true)
                {
                    Result.Data = "Success";
                }
                else
                {
                    Result.Data = "Error";
                }
            }
            catch (Exception ex)
            {
                Result.Data = "Error";
            }

            return Result;
        }
        // 編輯異動圖資
        public ApiResult EditNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                bool states = Dao.EditNewChangeMaps(_postData);
                if (states == true)
                {
                    Result.Data = "Success";
                }
                else
                {
                    Result.Data = "Error";
                }
            }
            catch (Exception ex)
            {
                Result.Data = "Error";
            }

            return Result;
        }
        // 刪除異動圖資
        public ApiResult DeleteNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                bool states = Dao.DeleteNewChangeMaps(_postData);
                if (states == true)
                {
                    Result.Data = "Success";
                }
                else
                {
                    Result.Data = "Error";
                }
            }
            catch (Exception ex)
            {
                Result.Data = "Error";
            }

            return Result;
        }
        // 更新異動圖資
        public ApiResult UpdateNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                bool states = Dao.UpdateNewChangeMaps(_postData);
                if (states == true)
                {
                    Result.Data = "Success";
                }
                else
                {
                    Result.Data = "Error";
                }
            }
            catch (Exception ex)
            {
                Result.Data = "Error";
            }

            return Result;
        }
        // 還原異動圖資
        public ApiResult ResetNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                bool states = Dao.ResetNewChangeMaps(_postData);
                if (states == true)
                {
                    Result.Data = "Success";
                }
                else
                {
                    Result.Data = "Error";
                }
            }
            catch (Exception ex)
            {
                Result.Data = "Error";
            }

            return Result;
        }
        // 取得查詢年度
        public ApiResult GetFindYearList()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<String> data = Dao.GetFindYearList();
                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult GetPfTypeList()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ChangeEventModel.PfTypeData> md = Dao.GetPfTypeList();
                Result.Data = md;
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        // 通過異動
        public ApiResult SubmitApply(ChangeEventModel.PostApply _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                bool states = Dao.SubmitApply(_postData);
                if (states == true)
                {
                    Result.Data = "Success";
                }
                else
                {
                    Result.Data = "Error";
                }
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        // 返還修正
        public ApiResult RejectApply(ChangeEventModel.PostApply _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                bool states = Dao.RejectApply(_postData);
                if (states == true)
                {
                    Result.Data = "Success";
                }
                else
                {
                    Result.Data = "Error";
                }
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        // 單筆匯入
        public ApiResult ExportOneForest(ChangeEventModel.PostSearchLandCode _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                int status = Dao.ExportOneForest(_postData);
                Result.Data = status;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        // 批次匯入
        public ApiResult ExportIsForest(ChangeEventModel.ExportFile _postData, String _path)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                ChangeEventDao.Filedata data = Dao.ExportLandList(_postData, _path);

                if (data != null && data.erroritems.Count == 0) // 正常處理
                {
                    Result.Data = true;
                }
                else if (data != null && data.erroritems.Count > 0) // 回傳遞幾筆出問題
                {
                    Result.Data = data.erroritems;
                }
                else // 沒有正常處理完
                {
                    Result.Data = false;
                }
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        // 取得地籍清單
        public ApiResult GetChangeLandList(ChangeEventModel.SearchLandList _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ChangeEventModel.LandListItem> llist = Dao.GetChangeLandList(_postData);
                Result.Data = llist;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        // 取得所有圖徵
        public ApiResult GetChangeLandMaps(ChangeEventModel.SearchLandList _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<InfoOverViewModel.BaseQueryMap> d = Dao.GetChangeLandMaps(_postData);
                List<InfoOverViewModel.BaseQueryMap> d2 = Dao.GetChangeAssociateLandMaps(_postData);

                InfoOverViewModel.BaseQueryMaps data = new InfoOverViewModel.BaseQueryMaps();
                data.baseMap = d;
                data.assMap = d2;

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult UploadTargetLandList(ChangeEventModel.UploadGeo _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                bool status = Dao.UploadTargetLandList(_postData);
                Result.Data = status;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult GetTargetLandMap(ChangeEventModel.UploadGeo _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                ChangeEventModel.UploadGeo data = Dao.GetTargetLandMap(_postData);
                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult GetBaseQueryMap(ChangeEventModel.PostBaseQuery _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<InfoOverViewModel.BaseQueryMap> data = Dao.GetBaseQueryMap(_postData);
                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult DeleteLandList(ChangeEventModel.PostBaseQuery _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                bool status = Dao.DeleteLandList(_postData);
                Result.Data = status;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult GetChangeSearchList(ChangeEventModel.PostSearchQuery _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ChangeEventModel.SearchListItem> data = Dao.GetChangeSearchList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public byte[] GetChangeSearchListExcel(ChangeEventModel.PostSearchQuery _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                List<ChangeEventModel.SearchListItem> d = Dao.GetChangeSearchList(_postData);

                DataTable data = new DataTable();
                List<String> columns = new List<String>() {
                    "年度",
                    "用地機關",
                    "異動類型",
                    "農委會同意函文號",
                    "林務局同意撥用函文號",
                    "縣市",
                    "鄉鎮市區",
                    "地段",
                    "地號",
                    "地籍編碼",
                    "面積",
                    "林區管理處",
                    "事業區",
                    "林班"
                };

                FromDataTable.CreateTableDefinition(data, "圖徵異動列表", columns);

                foreach (ChangeEventModel.SearchListItem r in d)
                {
                    DataRow tmp = data.NewRow();

                    tmp["年度"] = r.Year;
                    tmp["用地機關"] = r.Dep;
                    tmp["異動類型"] = getchangetypeStr(r.ChangeType, r.ChangeTypeSub);
                    tmp["農委會同意函文號"] = r.FarmNo;
                    tmp["林務局同意撥用函文號"] = r.ForestNo;
                    tmp["縣市"] = r.County;
                    tmp["鄉鎮市區"] = r.Town;
                    tmp["地段"] = r.LandName;
                    tmp["地號"] = r.LandNo;
                    tmp["地籍編碼"] = r.LandCode;
                    tmp["面積"] = r.AreaHa;
                    tmp["林區管理處"] = r.DistName;
                    tmp["事業區"] = r.WkngName;
                    tmp["林班"] = r.Cmpt;

                    data.Rows.Add(tmp);
                }

                if (data != null)
                {
                    rc = FromDataTable.Export(data, outputType, sheetName);

                    data.Clear();
                    data.Dispose();
                    data = null;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            return rc;
        }
        public string getchangetypeStr(string t, string t_sub)
        {
            string str = "";

            if (t == "1")
                str += "森林法第8條撥用";
            else if (t == "2")
                str += "增劃編原住民保留地";
            else if (t == "3")
                str += "專案計畫移出";
            else if (t == "4")
                str += "事業區地籍釐整";

            if (t_sub == "1")
                str += "-公共設施";
            else if (t_sub == "2")
                str += "-國防";
            else if (t_sub == "3")
                str += "-交通";
            else if (t_sub == "4")
                str += "-水利";
            else if (t_sub == "5")
                str += "-公用事業";
            else if (t_sub == "6")
                str += "-國家公園";
            else if (t_sub == "7")
                str += "-風景特定區";

            return str;
        }
        public ApiResult CancelChangeEvnet(ChangeEventModel.CancelPost _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string State = "-1";

            try
            {
                bool updatesuccess = Dao.CancelChangeEvnet(_postData);
                if (updatesuccess == true) State = "1";
            }
            catch (Exception ex)
            {
                State = "0";
            }

            Result.Data = State;
            return Result;
        }
        public ApiResult GetAreaHa(ChangeEventModel.PostSearchLandCode _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                string rd = Dao.GetAreaHa(_postData);
                Result.Data = rd;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            return Result;
        }
        public ApiResult GetChangeData(ChangeEventModel.PostSearchQuery _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                ChangeEventModel.ChangeData rd = Dao.GetChangeData(_postData);

                Result.Data = rd;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            return Result;
        }
        public ApiResult ExportAssShp(ChangeEventModel.SearchLandList _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ChangeEventModel.LandListItem> list = Dao.GetChangeLandList(_postData);
                List<InfoOverViewModel.BaseQueryMap> maps = Dao.GetChangeLandMaps(_postData);

                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                List<IFeature> features = new List<IFeature>();
                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                int count = 1;
                foreach (ChangeEventModel.LandListItem r in list)
                {
                    int tidx = -1;
                    for (int i = 0; i < maps.Count; i++)
                    {
                        if (r.Sno == maps[i].Sid)
                        {
                            tidx = i;
                            break;
                        }
                    }

                    if (tidx == -1) continue; // 沒有GEOM跳過

                    var geometry = wktReader.Read(maps[tidx].Wkt);
                    IPolygon geomPolygon = geometry as IPolygon;

                    var attributesTable = new AttributesTable();

                    attributesTable.Add("序號", count++);
                    attributesTable.Add("縣市", r.County);
                    attributesTable.Add("鄉鎮市區", r.Town);
                    attributesTable.Add("地段", r.LandName);
                    attributesTable.Add("地號", r.LandNo);
                    attributesTable.Add("地籍編碼", r.LandCode);
                    attributesTable.Add("面積", r.AreaHa);
                    attributesTable.Add("管理單位", r.Dist);
                    attributesTable.Add("事業區", r.Wkng);
                    attributesTable.Add("林班", r.Cmpt);

                    features.Add(new Feature(geometry, attributesTable));
                }

                //ZipCompression
                DateTime Now = DateTime.Now;
                string filename = "匯出圖資";
                if (_postData.FileName != null) filename = _postData.FileName;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, filename + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                if (_postData.ShpName != null) name = _postData.ShpName;
                // Construct the shapefile name. Don't add the .shp extension or the ShapefileDataWriter will 
                // produce an unwanted shapefile
                var shapeFileName = Path.Combine(shapeFilePath, name);
                var shapeFilePrjName = Path.Combine(shapeFilePath, $"{name}.prj");
                var shapeFileCpgName = Path.Combine(shapeFilePath, $"{name}.cpg");

                // Create the shapefile
                var outGeomFactory = GeometryFactory.Default;
                var writer = new ShapefileDataWriter(shapeFileName, outGeomFactory, Encoding.UTF8);
                if (features.Count > 0)
                {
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

                    string startPath = shapeFileFloder;
                    string zipPath = path + "/" + filename + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                    ZipFile.CreateFromDirectory(startPath, zipPath);

                    Result.Data = filename + "_" + Now.ToString("yyyyMMddHHmms");
                }
                else
                {
                    Result.Data = "NoFeatures";
                }
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        public byte[] ExportAssExcel(ChangeEventModel.SearchLandList _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;
            try
            {
                _postData.Type = "1";
                List<ChangeEventModel.LandListItem> list1 = Dao.GetChangeLandList(_postData);
                _postData.Type = "2";
                List<ChangeEventModel.LandListItem> list2 = Dao.GetChangeLandList(_postData);

                DataTable data = new DataTable();
                List<String> columns = new List<String>() {
                    "序號",
                    "縣市",
                    "鄉鎮市區",
                    "地段",
                    "地號",
                    "地籍編碼",
                    "面積",
                    "管理單位",
                    "事業區",
                    "林班"
                };

                FromDataTable.CreateTableDefinition(data, "解編地籍清冊", columns);

                int count = 1;
                foreach (ChangeEventModel.LandListItem r in list1)
                {
                    DataRow tmp = data.NewRow();

                    tmp["序號"] = count++;
                    tmp["縣市"] = r.County;
                    tmp["鄉鎮市區"] = r.Town;
                    tmp["地段"] = r.LandName;
                    tmp["地號"] = r.LandNo;
                    tmp["地籍編碼"] = r.LandCode;
                    tmp["面積"] = r.AreaHa;
                    tmp["管理單位"] = r.Dist;
                    tmp["事業區"] = r.Wkng;
                    tmp["林班"] = r.Cmpt;

                    data.Rows.Add(tmp);
                }
                foreach (ChangeEventModel.LandListItem r in list2)
                {
                    DataRow tmp = data.NewRow();

                    tmp["序號"] = count++;
                    tmp["縣市"] = r.County;
                    tmp["鄉鎮市區"] = r.Town;
                    tmp["地段"] = r.LandName;
                    tmp["地號"] = r.LandNo;
                    tmp["地籍編碼"] = r.LandCode;
                    tmp["面積"] = r.AreaHa;
                    tmp["管理單位"] = r.Dist;
                    tmp["事業區"] = r.Wkng;
                    tmp["林班"] = r.Cmpt;

                    data.Rows.Add(tmp);
                }

                if (data != null)
                {
                    rc = FromDataTable.Export(data, outputType, sheetName);

                    data.Clear();
                    data.Dispose();
                    data = null;
                }
            }
            catch (Exception ex)
            {
            }

            return rc;
        }
    }
}