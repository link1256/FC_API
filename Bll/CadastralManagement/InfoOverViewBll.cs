using Cadastral.Dao;
using Cadastral.Dao.InfoOverView;
using Cadastral.Enums;
using Cadastral.Util;
using GeoAPI.Geometries;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using Newtonsoft.Json;
using StandardAddress_API.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Cadastral.InfoOverViewModel;

namespace Cadastral.Bll.InfoOverView
{
    public class InfoOverViewBll : _baseBll
    {
        InfoOverViewDao Dao;
        public InfoOverViewBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new InfoOverViewDao(webHostEnvironment);
        }
        public ApiResult GetCountyList()
        {
            ApiResult Result = new ApiResult(new object());
            List<InfoOverViewModel.CountyData> data = Dao.GetCountyList();

            Result.Data = data;
            return Result;
        }
        public ApiResult GetTownList(InfoOverViewModel.PostQuery _postdata)
        {
            ApiResult Result = new ApiResult(new object());
            List<InfoOverViewModel.TownData> data = Dao.GetTownList(_postdata);

            Result.Data = data;

            return Result;
        }
        public ApiResult GetLandList(InfoOverViewModel.PostQuery _postdata)
        {
            ApiResult Result = new ApiResult(new object());
            List<InfoOverViewModel.LandData> data = Dao.GetLandList(_postdata);

            Result.Data = data;

            return Result;
        }
        public ApiResult QueryLandList(InfoOverViewModel.PostQuery _postdata)
        {
            ApiResult Result = new ApiResult(new object());
            List<InfoOverViewModel.QueryLandData> data = Dao.QueryLandList(_postdata);

            Result.Data = data;

            return Result;
        }
        public ApiResult QueryLandListFromFile(IFormFile[] files)
        {
            try
            {
                return new ApiResult(Dao.QueryLandListFromFile(files));
            }
            catch (InvalidDataException ex)
            {
                return new ApiResult(400, ex.Message);
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
                return new ApiResult(500, "批次地籍查詢失敗，請稍後再試。");
            }
        }
        public ApiResult QueryTargetLand(InfoOverViewModel.PostQuery _postdata)
        {
            ApiResult Result = new ApiResult(new object());

            InfoOverViewModel.QuerySingleData data = new InfoOverViewModel.QuerySingleData();
            // 取得基本標示(改成從FC_NOW_LAND_TEMP_84來)
            InfoOverViewModel.LandBaseInfo baseinfo = Dao.GetLandBaseInfoData(_postdata);
            // 取得所有權部(要跟基本標示併在一起)
            List<InfoOverViewModel.OwnerInfo> overinfolist = Dao.GetOwnerInfoList(_postdata);

            // 取得關聯項目
            List<InfoOverViewModel.AssociateForestData> forestlist = Dao.GetAssociateForestData(_postdata);
            List<InfoOverViewModel.AssociateProtectionData> protectlist = Dao.GetAssociateProtectionData(_postdata);
            List<InfoOverViewModel.AssociateRecreationData> recreationlist = Dao.GetAssociateRecreationData(_postdata);
            List<InfoOverViewModel.AssociateResearchData> researchlist = Dao.GetAssociateResearchData(_postdata);
            List<InfoOverViewModel.AssociateGreenMeshBelt> greenmlist = Dao.GetAssociateGreenMeshBelt(_postdata);
            List<InfoOverViewModel.AssociateGreenNetworkFocus> greennlist = Dao.GetAssociateGreenNetworkFocus(_postdata);

            data.BaseData = baseinfo;
            data.OwnerData = overinfolist;
            data.ForestData = forestlist;
            data.ProtectionData = protectlist;
            data.RecreationData = recreationlist;
            data.ResearchData = researchlist;
            data.GreenMeshBelt = greenmlist;
            data.GreenNetworkFocus = greennlist;

            // 判斷是否是林地
            bool isForest = Dao.IsForestLand(_postdata);
            data.IsForsetLand = isForest;

            Result.Data = data;

            return Result;
        }
        public ApiResult DownloadQueryShp(InfoOverViewModel.WktsToShp _postdata)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                List<IFeature> features = new List<IFeature>();
                GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                WKTReader wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                if (_postdata.ForestDetail != null)
                {
                    var detail = _postdata.ForestDetail;
                    var attributesTable = ScopeShpAttributes.Forest(detail.Wkng, detail.Cmpt, detail.Dist,
                        detail.WeildName, detail.DistName, detail.Area_ha, detail.Edition, _postdata.Sid);
                    // 取得對應的WKT-國有事業林區
                    DataTable dt = Dao.GetDownloadQueryShp_ForForest(_postdata.Sid);

                    if (dt.Rows.Count > 0)
                    {
                        var geometry = wktReader.Read(dt.Rows[0]["WKT"].ToString());
                        features.Add(new Feature(geometry, attributesTable));
                    }
                }
                else if (_postdata.ProtectionDetail != null)
                {
                    var detail = _postdata.ProtectionDetail;
                    var attributesTable = ScopeShpAttributes.Protection(detail.Year, detail.Pfid, detail.PfName,
                        detail.Dist, detail.DistName, detail.Area_ha, detail.Edition, _postdata.Sid);
                    // 取得對應的WKT-保安林
                    DataTable dt = Dao.GetDownloadQueryShp_Project(_postdata.Sid);

                    if (dt.Rows.Count > 0)
                    {
                        var geometry = wktReader.Read(dt.Rows[0]["WKT"].ToString());
                        features.Add(new Feature(geometry, attributesTable));
                    }
                }
                else if (_postdata.OtherDetail != null)
                {
                    // 取得對應的WKT-其他圖資
                    DataTable dt = Dao.GetDownloadQueryShp_Other(_postdata.Sid);

                    if (dt.Rows.Count > 0)
                    {
                        var detail = _postdata.OtherDetail;
                        var attributesTable = ScopeShpAttributes.Other(detail.manager, detail.name, detail.sub_name,
                            detail.note, detail.area_ha, detail.edtion, detail.announce,
                            dt.Rows[0]["TYPE_NAME"].ToString(), _postdata.Sid);
                        var geometry = wktReader.Read(dt.Rows[0]["WKT"].ToString());
                        features.Add(new Feature(geometry, attributesTable));
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(_postdata.Sid))
                        return new ApiResult(400, "缺少可匯出的地籍編號。");

                    var land = Dao.GetDownloadQueryShp_Land(_postdata.Sid);
                    if (land == null)
                        return new ApiResult(404, "查無可匯出的地籍圖資。");

                    var geometry = wktReader.Read(land.Wkt);
                    features.Add(new Feature(geometry, CadastralShpAttributes.Create(land)));
                }

                if (features.Count == 0)
                    return new ApiResult(404, "查無可匯出的範圍圖資。");

                //ZipCompression
                DateTime Now = DateTime.Now;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, _postdata.FileName + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                if (_postdata.ShpName != null) name = _postdata.ShpName;
                // Construct the shapefile name. Don't add the .shp extension or the ShapefileDataWriter will 
                // produce an unwanted shapefile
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

                string startPath = shapeFilePath;
                string zipPath = path + "/" + _postdata.FileName + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                ZipFile.CreateFromDirectory(startPath, zipPath);

                Result.Data = _postdata.FileName + "_" + Now.ToString("yyyyMMddHHmms");
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult DownloadAssociateOptionMaps(InfoOverViewModel.PostAssociateOption _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                List<IFeature> features = new List<IFeature>();
                GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                WKTReader wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                List<InfoOverViewModel.AssociateOption> md = Dao.GetAssociateOptionMaps(_postData);
                foreach (InfoOverViewModel.AssociateOption r in md)
                {
                    var geometry = wktReader.Read(r.Wkt);
                    IPolygon geomPolygon = geometry as IPolygon;

                    var attributesTable = CadastralShpAttributes.Create(new ExportShpItem
                    {
                        LandCode = r.LandCode,
                        County = r.CityName,
                        Town = r.TownName,
                        LandName = r.TownName == "不明" ? "未登錄段" : r.LandName,
                        PmNo = r.PmNo,
                        PcNo = r.PcNo,
                        AreaHA = r.RegArea,
                        RegDate = r.RegDate,
                        ZoningName = r.ZoningName,
                        LclassName = r.LclassName,
                        IsUrban = r.IsUrban,
                        UrbanType = r.UrbanType,
                        Unit = r.Unit,
                        Version = r.Version,
                        Manage = r.Manager,
                        Own = r.Own,
                        OVersion = r.OVersion
                    });
                    attributesTable.Add("比例", r.Ratio);

                    features.Add(new Feature(geometry, attributesTable));
                }

                //ZipCompression
                DateTime Now = DateTime.Now;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, _postData.FileName + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                if (_postData.ShpName != null) name = _postData.ShpName;
                // Construct the shapefile name. Don't add the .shp extension or the ShapefileDataWriter will 
                // produce an unwanted shapefile
                var shapeFileName = Path.Combine(shapeFilePath, name);
                var shapeFilePrjName = Path.Combine(shapeFilePath, $"{name}.prj");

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
                
                File.WriteAllText(Path.Combine(shapeFilePath, name + ".cpg"), "UTF-8");

                string startPath = shapeFilePath;
                string zipPath = path + "/" + _postData.FileName + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                ZipFile.CreateFromDirectory(startPath, zipPath);

                Result.Data = _postData.FileName + "_" + Now.ToString("yyyyMMddHHmms");
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetMergeAssociateLandMaps(InfoOverViewModel.PostQuery _postdata)
        {
            ApiResult Result = new ApiResult(new object());

            string gguid = "";
            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                DataTable rows = Dao.GetMergeAssociateLandMaps(_postdata);
                if (rows.Rows.Count == 0)
                    return new ApiResult(404, "查無可匯出的事業區圖資。");

                List<IFeature> features = new List<IFeature>();
                GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                WKTReader wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                int idx = 1;
                foreach (DataRow row in rows.Rows)
                {
                    var geometry = wktReader.Read(row["WKT"].ToString());

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("SID", idx++);
                    attributesTable.Add("WKNG", row["WKNG"].ToString());
                    attributesTable.Add("DIST", row["DIST"].ToString());
                    attributesTable.Add("WKNG_C", row["WKNG_C"].ToString());
                    attributesTable.Add("DIST_C", row["DIST_C"].ToString());
                    features.Add(new Feature(geometry, attributesTable));
                }

                //ZipCompression
                DateTime Now = DateTime.Now;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, _postdata.FileName + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                if (_postdata.ShpName != null) name = _postdata.ShpName;
                // Construct the shapefile name. Don't add the .shp extension or the ShapefileDataWriter will 
                // produce an unwanted shapefile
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
                    streamWriter.Dispose();
                };
                using (var streamWriter = new StreamWriter(shapeFileCpgName))
                {
                    streamWriter.Write(@"UTF-8");
                    streamWriter.Dispose();
                };

                string startPath = shapeFilePath;
                string zipPath = path + "/" + _postdata.FileName + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                ZipFile.CreateFromDirectory(startPath, zipPath);

                gguid = _postdata.FileName + "_" + Now.ToString("yyyyMMddHHmms");

                GC.Collect();
                GC.WaitForPendingFinalizers();

                features = null;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = gguid;

            return Result;
        }
        public string GetOwnerData(InfoOverViewModel.PostOwner _postdata)
        {
            string Result = "";

            try
            {
                // 建立要進行查詢的List
                var obj = new List<object>();

                string unitcode = Dao.GetUnitCode(_postdata.Unit);
                obj.Add(new { UNIT = unitcode, SEC = _postdata.Sec, NO = _postdata.No, OFFSET = 1, LIMIT = 100 });

                string json = JsonConvert.SerializeObject(obj);

                string _url = "https://copapi.moi.gov.tw/cp/api/LandOwnership/1.0/";

                string reponse = ApiHelper.Request(_url, "QueryByLimit", json);

                Result = reponse;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public string GetTransOwnerData(InfoOverViewModel.PostOwner _postdata)
        {
            string Result = "";

            try
            {
                // 建立要進行查詢的List
                var obj = new List<object>();

                string unitcode = Dao.GetUnitCode(_postdata.Unit);
                obj.Add(new { UNIT = unitcode, SEC = _postdata.Sec, NO = _postdata.No });

                string json = JsonConvert.SerializeObject(obj);

                string _url = "https://copapi.moi.gov.tw/cp/api/LandChangeQuery/1.0/";
                string reponse = ApiHelper.Request(_url, "QueryByLandNo", json);

                Result = reponse;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public string GetPublicLandQuery(InfoOverViewModel.PostOwner _postdata)
        {
            string Result = "";

            try
            {
                // 建立要進行查詢的List
                var obj = new List<object>();

                // 取得對應UNITCODE

                string unitcode = Dao.GetUnitCode(_postdata.Unit);

                obj.Add(new { UNIT = unitcode, SEC = _postdata.Sec, NO = _postdata.No, OFFSET = 1, LIMIT = 100 });

                string json = JsonConvert.SerializeObject(obj);

                string _url = "https://copapi.moi.gov.tw/cp/api/LandOwnership/1.0/";

                Dao.WriteLog(_url);

                string reponse = ApiHelper.Request(_url, "QueryByLimit", json);

                Result = reponse;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public string GetQueryObligeeType()
        {
            string Result = "";

            try
            {
                // 建立要進行查詢的List
                var obj = new List<object>();

                obj.Add(new { });

                string json = JsonConvert.SerializeObject(obj);

                string _url = "https://openapi.moi.gov.tw/WEBAPI/LandQuery/";
                string reponse = ApiHelper.Request(_url, "QueryObligeeType", json);

                Result = reponse;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public string GetQueryRights()
        {
            string Result = "";

            try
            {
                // 建立要進行查詢的List
                var obj = new List<object>();

                obj.Add(new { });

                string json = JsonConvert.SerializeObject(obj);

                string _url = "https://openapi.moi.gov.tw/WEBAPI/LandQuery/";
                string reponse = ApiHelper.Request(_url, "QueryRights", json);

                Result = reponse;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public string GetQueryReason()
        {
            string Result = "";

            try
            {
                // 建立要進行查詢的List
                var obj = new List<object>();

                obj.Add(new { });

                string json = JsonConvert.SerializeObject(obj);

                string _url = "https://openapi.moi.gov.tw/WEBAPI/LandQuery/";
                string reponse = ApiHelper.Request(_url, "QueryReason", json);

                Result = reponse;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult ExportSecShp(InfoOverViewModel.PostQuery _postdata)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<InfoOverViewModel.ExportShpItem> list = Dao.ExportSecShp(_postdata);

                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                List<IFeature> features = new List<IFeature>();
                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                foreach (InfoOverViewModel.ExportShpItem r in list)
                {
                    var geometry = wktReader.Read(r.Wkt);

                    var attributesTable = CadastralShpAttributes.Create(r);
                    features.Add(new Feature(geometry, attributesTable));
                }

                //ZipCompression
                DateTime Now = DateTime.Now;

                string filename = "匯出圖資";
                if (_postdata.FileName != null) filename = _postdata.FileName;
                
                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, filename + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                if (_postdata.ShpName != null) name = _postdata.ShpName;
                // Construct the shapefile name. Don't add the .shp extension or the ShapefileDataWriter will 
                // produce an unwanted shapefile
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

                string startPath = shapeFilePath;
                string zipPath = path + "/" + filename + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                ZipFile.CreateFromDirectory(startPath, zipPath);

                Result.Data = filename + "_" + Now.ToString("yyyyMMddHHmms");
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult ExportSearchShp(InfoOverViewModel.PostQuery2 _postdata)
        {
            ApiResult Result = new ApiResult(new object());
            if (_postdata?.Sid == null || !_postdata.Sid.Any(id => !string.IsNullOrWhiteSpace(id)))
                return new ApiResult(400, "沒有可匯出的查詢結果。");

            try
            {
                List<InfoOverViewModel.ExportShpItem> list = Dao.ExportSearchShp(_postdata);
                if (list.Count == 0)
                    return new ApiResult(404, "查無可匯出的地籍圖資，請重新查詢後再匯出。");

                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                List<IFeature> features = new List<IFeature>();
                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                foreach (InfoOverViewModel.ExportShpItem r in list)
                {
                    var geometry = wktReader.Read(r.Wkt);

                    var attributesTable = CadastralShpAttributes.Create(r);
                    features.Add(new Feature(geometry, attributesTable));
                }

                //ZipCompression
                DateTime Now = DateTime.Now;

                string filename = "匯出圖資";
                if (_postdata.FileName != null) filename = _postdata.FileName;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, filename + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "匯出圖資";
                if (_postdata.ShpName != null) name = _postdata.ShpName;
                // Construct the shapefile name. Don't add the .shp extension or the ShapefileDataWriter will 
                // produce an unwanted shapefile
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

                string startPath = shapeFilePath;
                // ZIP 放在唯一目錄中，下載名稱沿用原本的「檔名_yyyyMMddHHmms」。
                string downloadName = filename + "_" + Now.ToString("yyyyMMddHHmms");
                string zipPath = Path.Combine(shapeFileFloder, downloadName + ".zip");

                ZipFile.CreateFromDirectory(startPath, zipPath);

                Result.Data = guid + "/" + downloadName;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
                return new ApiResult(500, "匯出查詢結果失敗，請稍後再試。");
            }

            return Result;
        }
        public ApiResult GetLastVersion()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                string verstr = Dao.GetLastVersion();

                Result.Data = verstr;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetFcZoning()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<InfoOverViewModel.FcZoingItem> data = Dao.GetFcZoning();

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetFcNotificationList(InfoOverViewModel.PostFcNotification _postdata)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                InfoOverViewModel.FcNotificationList data = Dao.GetFcNotificationList(_postdata);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult AddNewFcNotificationItem(InfoOverViewModel.FcNotificationItem _postdata)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                String data = Dao.AddNewFcNotificationItem(_postdata);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult EditFcNotificationItem(InfoOverViewModel.FcNotificationItem _postdata)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                String data = Dao.EditFcNotificationItem(_postdata);
                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult DeleteFcNotificationItem(InfoOverViewModel.FcNotificationItem _postdata)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                String data = Dao.DeleteFcNotificationItem(_postdata);
                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult UploadFMLandArea(InfoOverViewModel.PostUploadFMProtectionTest _postData, String _path)
        {
            ApiResult Result = new ApiResult(new object());
            string state = "-1";

            try
            {
                Guid gid = Guid.NewGuid(); // 處理的GUID
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                bool fileupload = Dao.UploadFMLandTarget(_postData, out_path, gid);

                if (fileupload == true) //檔案有上傳時處理
                {
                    // Random亂數產生一個查詢用的sid
                    _postData.sid = new Random().Next(1, 999999).ToString();
                    // 更新會覆蓋前一次 清除前一次相關的資料
                    bool clearstate = Dao.ClearFMLandTargetTest(_postData);

                    if (clearstate == true)
                    {
                        string in_path = $"Files\\Temp\\" + gid + "\\";
                        string path = Path.Combine(out_path, in_path);

                        string[] shpfilesStr = Directory.GetFiles(path, "*.shp"); // 取出SHP副檔名

                        int success = 0;
                        foreach (string s in shpfilesStr)
                        {
                            bool import = Dao.ImportFMLandTestShp(s, _postData);
                            if (import == true)
                            {
                                Dao.WriteLog(s + "匯入資料庫成功.");
                                success++;
                            }
                            else
                                Dao.WriteLog(s + "匯入資料庫失敗.");
                        }

                        // 處理完做地籍化(有匯入成功才要做地籍化)
                        if (success > 0)
                        {
                            bool compareratitio = Dao.CompareFMLandTestRatio(_postData);
                            if (compareratitio == true) state = _postData.sid;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = state;

            return Result;
        }
        public ApiResult GetFMLandArea(InfoOverViewModel.PostFMProtectionLand _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                FMProtectionLandList data = new FMProtectionLandList();

                data.List = Dao.GetFMLandArea(_postData);
                data.UploadList = Dao.GetUploadFMLandArea(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public byte[] DownloadFMLandCSV(InfoOverViewModel.PostFMProtectionLand _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                List<InfoOverViewModel.FMLandAreaItem> md = Dao.GetFMLandArea(_postData);

                DataTable data = new DataTable();

                List<String> columns = new List<String>() {
                    "地籍編",
                    "縣市",
                    "鄉鎮",
                    "地段",
                    "地號",
                    "地號簡",
                    "登記面",
                    "登記日",
                    "使用分",
                    "使用類",
                    "事務所",
                    "地版本",
                    "管理單",
                    "權屬類",
                    "權版本",
                    "比例"
                };

                FromDataTable.CreateTableDefinition(data, "檢訂範圍", columns);

                foreach (InfoOverViewModel.FMLandAreaItem r in md)
                {
                    DataRow tmp = data.NewRow();

                    tmp["地籍編"] = r.landcode;
                    tmp["縣市"] = r.cityname;
                    tmp["鄉鎮"] = r.townname;
                    tmp["地段"] = r.landname;
                    tmp["地號"] = r.pm_no + "-" + r.pc_no;
                    tmp["登記面"] = r.areaha;
                    tmp["登記日"] = r.regdate;
                    tmp["使用分"] = r.zoingname;
                    tmp["使用類"] = r.lclassname;
                    tmp["事務所"] = r.unit;
                    tmp["地版本"] = r.ver;
                    tmp["管理單"] = r.ownermanage;
                    tmp["權屬類"] = r.ownertype;
                    tmp["權版本"] = r.over;
                    tmp["比例"] = r.ratio;

                    string NoSimp = "";
                    // 處理母號
                    string pmSimp = r.pm_no.TrimStart('0');
                    // 處理子號
                    string pcSimp = r.pc_no.TrimStart('0');

                    if (pcSimp != "")
                        NoSimp = pmSimp + "-" + pcSimp;
                    else
                        NoSimp = pmSimp;

                    tmp["地號簡"] = NoSimp;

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
                Dao.WriteLog(ex.ToString());
            }

            return rc;
        }
        public ApiResult DownloadFMLandSHP(InfoOverViewModel.PostFMProtectionLand _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<InfoOverViewModel.FMLandAreaItem> list = Dao.GetFMLandArea(_postData);

                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                List<IFeature> features = new List<IFeature>();
                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                //ZipCompression
                DateTime Now = DateTime.Now;

                string filename = "關聯範圍地籍";
                // if (_postData.FileName != null) filename = _postData.FileName;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var yyyyMMdd = Now.ToString("yyyyMMdd");
                var shapeFilePath = Path.Combine(shapeFileFloder, filename + "_" + yyyyMMdd);
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                int count = 0;
                int totalcount = 0;
                int pagecount = 1;
                string nowtown = "";
                foreach (InfoOverViewModel.FMLandAreaItem r in list)
                {
                    var geometry = wktReader.Read(r.wkt97);

                    var attributesTable = CadastralShpAttributes.Create(new ExportShpItem
                    {
                        LandCode = r.landcode,
                        County = r.cityname,
                        Town = r.townname,
                        LandName = r.landname,
                        PmNo = r.pm_no,
                        PcNo = r.pc_no,
                        AreaHA = r.areaha,
                        RegDate = r.regdate,
                        ZoningName = r.zoingname,
                        LclassName = r.lclassname,
                        IsUrban = r.isUrban,
                        UrbanType = r.urbanType,
                        Unit = r.unitName,
                        Version = r.ver,
                        Manage = r.ownermanage,
                        Own = r.ownertype,
                        OVersion = r.over
                    });
                    attributesTable.Add("比例", r.ratio);
                    features.Add(new Feature(geometry, attributesTable));

                    count++;
                    totalcount++;

                    if ((count / 400000 >= 1 && nowtown != r.townname) || totalcount == list.Count)
                    {
                        var name = "關聯範圍地籍" + "_" + yyyyMMdd + "_" + pagecount;
                        // if (_postData.ShpName != null) name = _postData.ShpName + "_" + pagecount;

                        var shapeFileName = Path.Combine(shapeFilePath, name);
                        var shapeFilePrjName = Path.Combine(shapeFilePath, $"{name}.prj");
                        var shapeFileCpgName = Path.Combine(shapeFilePath, $"{name}.cpg");

                        Dao.WriteLog("count:" + features.Count + " nowtown:" + nowtown);
                        var outGeomFactory = GeometryFactory.Default;
                        var writer = new ShapefileDataWriter(shapeFileName, outGeomFactory, Encoding.UTF8);
                        var outDbaseHeader = ShapefileDataWriter.GetHeader(features[0], features.Count, Encoding.UTF8);
                        writer.Header = outDbaseHeader;
                        writer.Write(features);

                        using (var streamWriter = new StreamWriter(shapeFilePrjName))
                        {
                            streamWriter.Write(@"PROJCS[""TWD_1997_TM_Taiwan"",GEOGCS[""GCS_TWD_1997"",DATUM[""D_TWD_1997"",SPHEROID[""GRS_1980"",6378137.0,298.257222101]],PRIMEM[""Greenwich"",0.0],UNIT[""Degree"",0.0174532925199433]],PROJECTION[""Transverse_Mercator""],PARAMETER[""False_Easting"",250000.0],PARAMETER[""False_Northing"",0.0],PARAMETER[""Central_Meridian"",121.0],PARAMETER[""Scale_Factor"",0.9999],PARAMETER[""Latitude_Of_Origin"",0.0],UNIT[""Meter"",1.0]]");
                        }
                        ;
                        using (var streamWriter = new StreamWriter(shapeFileCpgName))
                        {
                            streamWriter.Write(@"UTF-8");
                        }
                        ;

                        features = new List<IFeature>();
                        count = 0;
                        pagecount++;
                    }
                    nowtown = r.townname;
                }

                list.Clear();
                list = null;

                string startPath = shapeFilePath;
                string zipPath = path + "/" + filename + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                ZipFile.CreateFromDirectory(startPath, zipPath);

                Result.Data = filename + "_" + Now.ToString("yyyyMMddHHmms");
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
    }
}
