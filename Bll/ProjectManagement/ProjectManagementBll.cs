using Cadastral.Dao;
using Cadastral.Dao.ProjectManagement;
using Cadastral.Enums;
using GeoAPI.Geometries;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using NetTopologySuite.IO.KML;
using NPOI.OpenXmlFormats.Vml;
using Org.BouncyCastle.Bcpg.Sig;
using StandardAddress_API.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Text;
using TestShapeFile;
using static Cadastral.Dao.ChangeEvent.ChangeEventDao;

namespace Cadastral.Bll.ProjectManagement
{
    public class ProjectManagementBll : _baseBll
    {
        ProjectManagementDao Dao;
        public ProjectManagementBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new ProjectManagementDao(webHostEnvironment);
        }
        public ApiResult GetDistList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.DistListData> md = Dao.GetDistList();
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetWkngList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.WkngListData> md = Dao.GetWkngList();
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetPfidList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.PfidListData> md = Dao.GetPfidList();
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetManagerList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.ManagerListData> md = Dao.GetManagerList();
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetDistCmptList(ProjectManagementModel.PostGetChangeForestData _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<String> md = Dao.GetDistCmptList(_postData);
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetForestData(ProjectManagementModel.PostGetChangeForestData _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.ForestData> md = Dao.GetChangeForestData(_postData);

                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetDistLandMaps(ProjectManagementModel.PostDistMapOption _postData)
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


                ProjectManagementModel.PostGetChangeForestData ps = new ProjectManagementModel.PostGetChangeForestData();
                ps.Dist = new String[1];
                ps.Dist[0] = _postData.Dist;

                List<ProjectManagementModel.ForestData> md = Dao.GetChangeForestData(ps);

                foreach (ProjectManagementModel.ForestData r in md)
                {
                    Geometry geometry = wktReader.Read(r.Wkt);
                    geometry = CoordinateTransform.ProjectGeomtryTo3826(geometry);
                    IPolygon geomPolygon = geometry as IPolygon;

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("編號", r.Sid);
                    attributesTable.Add("分署名稱", r.DistName);
                    attributesTable.Add("事業區", r.WeildName);
                    attributesTable.Add("林班號", r.Cmpt);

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
        public ApiResult GetDistProtectMaps(ProjectManagementModel.PostDistMapOption _postData)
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


                ProjectManagementModel.PostGetChangeProtectionData ps = new ProjectManagementModel.PostGetChangeProtectionData();
                ps.Dist = new String[1];
                ps.Dist[0] = _postData.Dist;

                List<ProjectManagementModel.ProtectionData> md = Dao.GetProtectionData(ps);

                foreach (ProjectManagementModel.ProtectionData r in md)
                {
                    Geometry geometry = wktReader.Read(r.Wkt);
                    geometry = CoordinateTransform.ProjectGeomtryTo3826(geometry);
                    IPolygon geomPolygon = geometry as IPolygon;

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("編號", r.Sid);
                    attributesTable.Add("分署名稱", r.DistName);
                    attributesTable.Add("保安林類型", r.PfName);
                    attributesTable.Add("保安林編號", r.Pfid);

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
        public ApiResult GetDistOtherMapsAll(ProjectManagementModel.PostTypeMapOption _postData)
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

                List<ProjectManagementModel.FMOtherDataListItem> md = Dao.GetFMOtherDataListAll(_postData);

                foreach (ProjectManagementModel.FMOtherDataListItem r in md)
                {
                    Geometry geometry = wktReader.Read(r.wkt);
                    geometry = CoordinateTransform.ProjectGeomtryTo3826(geometry);
                    IPolygon geomPolygon = geometry as IPolygon;

                    var attributesTable = new AttributesTable();

                    attributesTable.Add("編號", r.sid);
                    attributesTable.Add("圖資類型", r.typename);
                    attributesTable.Add("圖資種類", r.name);
                    attributesTable.Add("管理單位", r.manager);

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
        public ApiResult GetProtectionData(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.ProtectionData> md = Dao.GetProtectionData(_postData);
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetRecreationData(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.RecreationData> md = Dao.GetRecreationData(_postData);
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetResearchData(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.ResearchData> md = Dao.GetResearchData(_postData);
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetAssociateOption(ProjectManagementModel.PostAssociateOption _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.AssociateOption> md = Dao.GetAssociateOption(_postData);
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetAssociateOptionMaps(ProjectManagementModel.PostAssociateOption _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.AssociateOptionMap> md = Dao.GetAssociateOptionMaps(_postData);
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetOtherAssociateOptionMaps(ProjectManagementModel.PostAssociateOption _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.AssociateOptionMap> md = Dao.GetOtherAssociateOptionMaps(_postData);
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public byte[] DownloadAssociateOptionCSV(ProjectManagementModel.PostAssociateOption _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                List<ProjectManagementModel.AssociateOption> md = Dao.GetAssociateOption(_postData);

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

                foreach (ProjectManagementModel.AssociateOption r in md)
                {
                    DataRow tmp = data.NewRow();

                    tmp["地籍編"] = r.LandCode;
                    tmp["縣市"] = r.CityName;
                    tmp["鄉鎮"] = r.TownName;
                    tmp["地段"] = r.LandName;
                    tmp["地號"] = r.PmNo + "-" + r.PcNo;
                    tmp["登記面"] = r.RegArea;
                    tmp["登記日"] = r.RegDate;
                    tmp["使用分"] = r.ZoningName;
                    tmp["使用類"] = r.LclassName;
                    tmp["事務所"] = r.Unit;
                    tmp["地版本"] = r.Version;
                    tmp["管理單"] = r.Manager;
                    tmp["權屬類"] = r.Own;
                    tmp["權版本"] = r.OVersion;
                    tmp["比例"] = r.Ratio;

                    string NoSimp = "";
                    // 處理母號
                    string pmSimp = r.PmNo.TrimStart('0');
                    // 處理子號
                    string pcSimp = r.PcNo.TrimStart('0');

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
        public ApiResult GetAssociateOptionForForest(ProjectManagementModel.PostAssociateOption _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ProjectManagementModel.AssociateOptionForest> md = Dao.GetAssociateOptionForForest(_postData);
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult DownloadAssociateOptionMapsForForest(ProjectManagementModel.PostAssociateOption _postData)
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

                List<ProjectManagementModel.AssociateOptionForest> md = Dao.GetAssociateOptionForForest(_postData);
                foreach (ProjectManagementModel.AssociateOptionForest r in md)
                {
                    var geometry = wktReader.Read(r.Wkt);
                    Geometry geom97 = CoordinateTransform.ProjectGeomtryTo3826(geometry);
                    IPolygon geomPolygon = geometry as IPolygon;

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("地籍編", r.LandCode);
                    attributesTable.Add("縣市", r.CityName);

                    if (r.TownName == "不明")
                    {
                        attributesTable.Add("鄉鎮", r.TownName);
                        attributesTable.Add("地段", "未登錄段");
                    }
                    else
                    {
                        attributesTable.Add("鄉鎮", r.TownName);
                        attributesTable.Add("地段", r.LandName);
                    }

                    attributesTable.Add("地號", r.PmNo + "-" + r.PcNo);

                    string NoSimp = "";
                    // 處理母號
                    string pmSimp = r.PmNo.TrimStart('0');
                    // 處理子號
                    string pcSimp = r.PcNo.TrimStart('0');

                    if (pcSimp != "")
                        NoSimp = pmSimp + "-" + pcSimp;
                    else
                        NoSimp = pmSimp;

                    attributesTable.Add("地號簡", NoSimp);

                    attributesTable.Add("登記面", r.RegArea);
                    attributesTable.Add("登記日", r.RegDate);
                    attributesTable.Add("使用分", r.ZoningName);
                    attributesTable.Add("使用類", r.LclassName);
                    attributesTable.Add("事務所", r.Unit);
                    attributesTable.Add("地版本", r.Version);
                    attributesTable.Add("管理單", r.Manager);
                    attributesTable.Add("權屬類", r.Own);
                    attributesTable.Add("權版本", r.OVersion);
                    attributesTable.Add("事業區", r.WkngName);
                    attributesTable.Add("林班", r.Cmpt);
                    attributesTable.Add("比例", r.Ratio);

                    features.Add(new Feature(geom97, attributesTable));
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
        public byte[] DownloadAssociateOptionCSVForForest(ProjectManagementModel.PostAssociateOption _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                List<ProjectManagementModel.AssociateOptionForest> md = Dao.GetAssociateOptionForForest(_postData);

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
                    "事業區",
                    "林班",
                    "比例"
                };

                FromDataTable.CreateTableDefinition(data, "檢訂範圍", columns);

                foreach (ProjectManagementModel.AssociateOptionForest r in md)
                {
                    DataRow tmp = data.NewRow();

                    tmp["地籍編"] = r.LandCode;
                    tmp["縣市"] = r.CityName;
                    tmp["鄉鎮"] = r.TownName;
                    tmp["地段"] = r.LandName;
                    tmp["地號"] = r.PmNo + "-" + r.PcNo;
                    tmp["登記面"] = r.RegArea;
                    tmp["登記日"] = r.RegDate;
                    tmp["使用分"] = r.ZoningName;
                    tmp["使用類"] = r.LclassName;
                    tmp["事務所"] = r.Unit;
                    tmp["地版本"] = r.Version;
                    tmp["管理單"] = r.Manager;
                    tmp["權屬類"] = r.Own;
                    tmp["權版本"] = r.OVersion;
                    tmp["比例"] = r.Ratio;
                    tmp["事業區"] = r.WkngName;
                    tmp["林班"] = r.Cmpt;

                    string NoSimp = "";
                    // 處理母號
                    string pmSimp = r.PmNo.TrimStart('0');
                    // 處理子號
                    string pcSimp = r.PcNo.TrimStart('0');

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
        public ApiResult GetFMDetailData(ProjectManagementModel.PostDetailDataFind _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                if (_postData.type == "國有林事業區")
                {
                    ProjectManagementModel.ForestDetailData data = Dao.GetDetailForestData(_postData);
                    Result.Data = data;
                }
                else if (_postData.type == "保安林")
                {
                    ProjectManagementModel.ProtectionDetailData data = Dao.GetDetailProtectionData(_postData);
                    Result.Data = data;
                }
                else if (_postData.type == "其他圖資")
                {
                    ProjectManagementModel.FMOtherDetailData data = Dao.GetDetailOtherData(_postData);
                    Result.Data = data;
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetPfTypeList()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.PfTypeData> md = Dao.GetPfTypeList();
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetProtectionNumbers(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.ProtectionNumber> md = Dao.GetProtectionNumbers(_postData);
                Result.Data = md;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult UpdateFMDetailData(ProjectManagementModel.UpdataDetailData _postData)
        {
            string status = "false";
            ApiResult Result = new ApiResult(new object());

            try
            {
                int t = -1;
                if (_postData.type == "國有林事業區")
                {
                    t = Dao.UpdateFMDetailData_Forset(_postData);
                }
                else if (_postData.type == "保安林")
                {
                    t = Dao.UpdateFMDetailData_Protect(_postData);
                }
                else if (_postData.type == "其他圖資")
                {
                    t = Dao.UpdateFMDetailData_Other(_postData);
                }

                if (t != -1) status = "true";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = status;

            return Result;
        }
        public ApiResult GetFMOtherManagerList(ProjectManagementModel.PostFMOtherMangerList _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.FMOtherMangerListItem> d = Dao.GetFMOtherManagerList(_postData);

                Result.Data = d;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetFMOtherDataList(ProjectManagementModel.PostFMOtherMangerList _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.FMOtherDataListItem> d = Dao.GetFMOtherDataList(_postData);

                Result.Data = d;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetFMProtectionTestList(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.FMProtectionTestData> d = Dao.GetFMProtectionTestList(_postData);

                Result.Data = d;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetFMProtectionTestHistroyList(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.FMProtectionTestHistroyData> d = Dao.GetFMProtectionTestHistroyList(_postData);

                Result.Data = d;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult EditFMProtectionTestHistroy(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                String d = "-1";
                if (_postData.sid == null) // INSERT
                {
                    d = Dao.AddFMProtectionTestHistroy(_postData);
                }
                else // UPDATE
                {
                    d = Dao.UpdateFMProtectionTestHistroy(_postData);
                }

                Result.Data = d;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult DeleteFMProtectionTestHistroy(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                String d = "-1";
                d = Dao.DeleteFMProtectionTestHistroy(_postData);

                Result.Data = d;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetFMProtectionLastTest(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                string year = Dao.GetFMProtectionLastYear(_postData);
                List<ProjectManagementModel.FMProtectionTestHistroyItem> d = Dao.GetFMProtectionLastTest(_postData, true);
                List<ProjectManagementModel.FMProtectionTestHistroyItem> d2 = Dao.GetFMProtectionLastOtherTest(_postData);

                ProjectManagementModel.FMProtectionLastHistroy data = new ProjectManagementModel.FMProtectionLastHistroy();
                data.year = year;
                data.hlist = d;
                data.olist = d2;

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetFMProtectionTargetTest(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.FMProtectionTestHistroyItem> d = Dao.GetFMProtectionTargetTest(_postData, true);
                List<ProjectManagementModel.FMProtectionTestHistroyItem> d2 = Dao.GetFMProtectionTargetOtherTest(_postData, true);

                ProjectManagementModel.FMProtectionLastHistroy data = new ProjectManagementModel.FMProtectionLastHistroy();
                data.hlist = d;
                data.olist = d2;

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult UploadFMProtectionTargetTest(ProjectManagementModel.PostUploadFMProtectionTest _postData, String _path)
        {
            ApiResult Result = new ApiResult(new object());
            string state = "-1";

            try
            {
                Guid gid = Guid.NewGuid(); // 處理的GUID
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                bool fileupload = Dao.UploadFMProtectionTargetTest(_postData, out_path, gid);

                if (fileupload == true) //檔案有上傳時處理
                {
                    // 更新會覆蓋前一次 清除前一次相關的資料
                    bool clearstate = Dao.ClearFMProtectionTargetTest(_postData);

                    if (clearstate == true)
                    {
                        string in_path = $"Files\\Temp\\" + gid + "\\";
                        string path = Path.Combine(out_path, in_path);

                        string[] shpfilesStr = Directory.GetFiles(path, "*.shp"); // 取出SHP副檔名

                        int success = 0;
                        foreach (string s in shpfilesStr)
                        {
                            bool import = Dao.ImportFMProtectionTestShp(s, _postData);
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
                            bool compareratitio = Dao.CompareFMProtectionTestRatio(_postData);
                            if (compareratitio == true) state = "1";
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
        public ApiResult UploadFMProtectionXlsTargetTest(ProjectManagementModel.PostUploadFMProtectionTest _postData, IFormFile[] files, String _path)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                if (files != null && files.Length > 0) // 有檔案時才進行處理
                {
                    // 更新會覆蓋前一次 清除前一次相關的資料
                    bool clearstate = Dao.ClearFMProtectionTargetTest(_postData);

                    if (clearstate == true)
                    {
                        InfoOverViewModel.FromFileReqRes data = Dao.UploadFMProtectionXlsTargetTest(_postData, files, _path);
                        bool import = Dao.ImportFMProtectionTestXls(_postData, data);

                        if (import == true)
                        {
                            bool dbimport = Dao.UploadFMProtectionXlsToDB(_postData, data);
                            Result.Data = data;
                        }
                        else
                        {
                            Result.Data = "ERROR";
                        }
                    }
                    else
                    {
                        Result.Data = "ERROR";
                    }
                }
                else
                {
                    Result.Data = "ERROR";
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
                Result.Data = "ERROR";
            }

            return Result;
        }
        public ApiResult ClearFMProtectionTargetTest(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string state = "-1";

            try
            {
                bool clearstate = Dao.ClearFMProtectionTargetTest(_postData);
                if (clearstate == true)
                {
                    state = "1";
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = state;

            return Result;
        }
        public ApiResult GetFMProtectionTargetTestMap(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<string> twkt = Dao.GetFMProtectionTargetTestMap(_postData);
                List<string> lwkt = Dao.GetFMProtectionLastTestMap(_postData);

                ProjectManagementModel.FMProtectionTestHistroyMap d = new ProjectManagementModel.FMProtectionTestHistroyMap();
                d.nwkt = twkt;
                d.lwkt = lwkt;

                Result.Data = d;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult UpdateFMProtectionTargetProcess(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string state = "-1";

            try
            {
                if (_postData.isother == "0")
                {
                    bool d = Dao.UpdateFMProtectionTargetProcess(_postData);

                    if (d == true) state = "1";
                }
                else
                {
                    bool d = Dao.UpdateFMProtectionTargetOtherProcess(_postData);

                    if (d == true) state = "1";
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = state;

            return Result;
        }
        public ApiResult UpdateFMProtectionTargetRatio(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string state = "-1";

            try
            {
                if (_postData.isother == "0")
                {
                    bool d = Dao.UpdateFMProtectionTargetRatio(_postData);

                    if (d == true) state = "1";
                }
                else
                {
                    bool d = Dao.UpdateFMProtectionTargetOtherRatio(_postData);

                    if (d == true) state = "1";
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = state;

            return Result;
        }
        public ApiResult InsertFMProtectionTargetProcess(ProjectManagementModel.PostFMProtectionProcessItem _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string state = "-1";

            try
            {
                bool d = Dao.InsertFMProtectionTargetProcess(_postData);

                if (d == true) state = "1";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = state;

            return Result;
        }
        public ApiResult ExportFMProtectionTargetProcessSHP(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                List<IFeature> features = new List<IFeature>();

                List<ProjectManagementModel.FMProtectionTestHistroyItem> d = new List<ProjectManagementModel.FMProtectionTestHistroyItem>();
                List<ProjectManagementModel.FMProtectionTestHistroyItem> d2 = new List<ProjectManagementModel.FMProtectionTestHistroyItem>();
                string pfid = Dao.GetTargetPfid(_postData.fmid);

                if (_postData.isbuffer == null)
                {
                    d = Dao.GetFMProtectionTargetTest(_postData, true);
                    d2 = Dao.GetFMProtectionTargetOtherTest(_postData, true);
                }
                else
                {
                    d = Dao.GetFMProtectionTargetTestBuffer(_postData, true);
                    d2 = Dao.GetFMProtectionTargetOtherTest(_postData, true);
                }

                foreach (ProjectManagementModel.FMProtectionTestHistroyItem r in d)
                {
                    if (r.wkt == "" || r.attr == "排除") continue;

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("地籍狀態", r.status);
                    attributesTable.Add("清冊屬性", r.attr);
                    attributesTable.Add("地籍編碼", r.landcode);
                    attributesTable.Add("面積比例", r.ratio);
                    attributesTable.Add("縣市", r.cityname);
                    attributesTable.Add("鄉鎮", r.townname);
                    attributesTable.Add("地段", r.landname);
                    attributesTable.Add("母號", r.pm_no);
                    attributesTable.Add("子號", r.pc_no);
                    attributesTable.Add("使用分區", r.zoingname);
                    attributesTable.Add("使用類別", r.lclassname);
                    attributesTable.Add("登記面積", r.areaha);
                    attributesTable.Add("更新時間", r.updatetime);
                    attributesTable.Add("權別", r.ownertype);
                    attributesTable.Add("管理單位", r.ownermanage);

                    int epsg = Convert.ToInt32(r.epsg);
                    if (epsg == 3826)
                    {
                        GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), Convert.ToInt32(r.epsg));
                        WKTReader wktReader = new WKTReader(geomFactory);
                        wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                        var g = wktReader.Read(r.wkt);

                        Geometry geometry = CoordinateTransform.ProjectGeomtryTo3826(g);
                        features.Add(new Feature(geometry, attributesTable));
                    }
                    else if (epsg == 3825)
                    {
                        GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), Convert.ToInt32(r.epsg));
                        WKTReader wktReader = new WKTReader(geomFactory);
                        wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                        var g = wktReader.Read(r.wkt);

                        Geometry geometry = CoordinateTransform.ProjectGeomtryTo3825(g);
                        features.Add(new Feature(geometry, attributesTable));
                    }
                }
                foreach (ProjectManagementModel.FMProtectionTestHistroyItem r in d2)
                {
                    if (r.wkt == "") continue;

                    GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                    WKTReader wktReader = new WKTReader(geomFactory);
                    wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                    Geometry geometry = wktReader.Read(r.wkt);

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("地籍狀態", r.status);
                    attributesTable.Add("清冊屬性", r.attr);
                    attributesTable.Add("地籍編碼", r.landcode);
                    attributesTable.Add("面積比例", r.ratio);
                    attributesTable.Add("縣市", r.cityname);
                    attributesTable.Add("鄉鎮", r.townname);
                    attributesTable.Add("地段", r.landname);
                    attributesTable.Add("母號", r.pm_no);
                    attributesTable.Add("子號", r.pc_no);
                    attributesTable.Add("使用分區", r.zoingname);
                    attributesTable.Add("使用類別", r.lclassname);
                    attributesTable.Add("登記面積", r.areaha);
                    attributesTable.Add("更新時間", r.updatetime);
                    attributesTable.Add("權別", r.ownertype);
                    attributesTable.Add("管理單位", r.ownermanage);

                    features.Add(new Feature(geometry, attributesTable));
                }

                //ZipCompression
                DateTime Now = DateTime.Now;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, "本次檢定範圍地籍" + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "本次" + pfid + "號保安林範圍地籍";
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
                        if (d.Count > 0 && d[0].epsg == "3825")
                        {
                            streamWriter.Write("PROJCS[\"TWD97 / TM2 zone 119\",GEOGCS[\"TWD97\",DATUM[\"D_Taiwan Datum 1997\",SPHEROID[\"GRS_1980\",6378137.0,298.257222101]],PRIMEM[\"Greenwich\",0.0],UNIT[\"Degree\",0.017453292519943295]],PROJECTION[\"Transverse Mercator\"],PARAMETER[\"central_meridian\",119.0],PARAMETER[\"latitude_of_origin\",0.0],PARAMETER[\"scale_factor\",0.9999],PARAMETER[\"false_easting\",250000.0],PARAMETER[\"false_northing\",0.0],UNIT[\"m\",1.0]]");
                        }
                        else
                        {
                            streamWriter.Write(@"PROJCS[""TWD_1997_TM_Taiwan"",GEOGCS[""GCS_TWD_1997"",DATUM[""D_TWD_1997"",SPHEROID[""GRS_1980"",6378137.0,298.257222101]],PRIMEM[""Greenwich"",0.0],UNIT[""Degree"",0.0174532925199433]],PROJECTION[""Transverse_Mercator""],PARAMETER[""False_Easting"",250000.0],PARAMETER[""False_Northing"",0.0],PARAMETER[""Central_Meridian"",121.0],PARAMETER[""Scale_Factor"",0.9999],PARAMETER[""Latitude_Of_Origin"",0.0],UNIT[""Meter"",1.0]]");
                        }
                    };
                    using (var streamWriter = new StreamWriter(shapeFileCpgName))
                    {
                        streamWriter.Write(@"UTF-8");
                    };

                    string startPath = shapeFilePath;
                    string zipPath = path + "/" + "本次檢定範圍地籍" + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                    ZipFile.CreateFromDirectory(startPath, zipPath);

                    Result.Data = "本次檢定範圍地籍" + "_" + Now.ToString("yyyyMMddHHmms");
                }
                else
                {
                    Result.Data = "NotFound";
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult ExportFMProtectionLastProcessSHP(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                List<IFeature> features = new List<IFeature>();

                List<ProjectManagementModel.FMProtectionTestHistroyItem> d = Dao.GetFMProtectionLastTest(_postData, true);
                List<ProjectManagementModel.FMProtectionTestHistroyItem> d2 = Dao.GetFMProtectionLastOtherTest(_postData, true);
                string pfid = Dao.GetTargetPfid(_postData.fmid);

                foreach (ProjectManagementModel.FMProtectionTestHistroyItem r in d)
                {
                    if (r.wkt == "") continue;

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("地籍狀態", r.status);
                    attributesTable.Add("清冊屬性", r.attr);
                    attributesTable.Add("地籍編碼", r.landcode);
                    attributesTable.Add("面積比例", r.ratio);
                    attributesTable.Add("縣市", r.cityname);
                    attributesTable.Add("鄉鎮", r.townname);
                    attributesTable.Add("地段", r.landname);
                    attributesTable.Add("母號", r.pm_no);
                    attributesTable.Add("子號", r.pc_no);
                    attributesTable.Add("使用分區", r.zoingname);
                    attributesTable.Add("使用類別", r.lclassname);
                    attributesTable.Add("登記面積", r.areaha);
                    attributesTable.Add("更新時間", r.updatetime);
                    attributesTable.Add("權別", r.ownertype);
                    attributesTable.Add("管理單位", r.ownermanage);

                    if (r.epsg == "3826")
                    {
                        GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), Convert.ToInt32(r.epsg));
                        WKTReader wktReader = new WKTReader(geomFactory);
                        wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                        var g = wktReader.Read(r.wkt);

                        Geometry geometry = CoordinateTransform.ProjectGeomtryTo3826(g);
                        features.Add(new Feature(geometry, attributesTable));
                    }
                    else if (r.epsg == "3825")
                    {
                        GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), Convert.ToInt32(r.epsg));
                        WKTReader wktReader = new WKTReader(geomFactory);
                        wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                        var g = wktReader.Read(r.wkt);

                        Geometry geometry = CoordinateTransform.ProjectGeomtryTo3825(g);
                        features.Add(new Feature(geometry, attributesTable));
                    }
                }
                foreach (ProjectManagementModel.FMProtectionTestHistroyItem r in d2)
                {
                    if (r.wkt == "") continue;

                    GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                    WKTReader wktReader = new WKTReader(geomFactory);
                    wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                    Geometry geometry = wktReader.Read(r.wkt);

                    var attributesTable = new AttributesTable();
                    attributesTable.Add("地籍狀態", r.status);
                    attributesTable.Add("清冊屬性", r.attr);
                    attributesTable.Add("地籍編碼", r.landcode);
                    attributesTable.Add("面積比例", r.ratio);
                    attributesTable.Add("縣市", r.cityname);
                    attributesTable.Add("鄉鎮", r.townname);
                    attributesTable.Add("地段", r.landname);
                    attributesTable.Add("母號", r.pm_no);
                    attributesTable.Add("子號", r.pc_no);
                    attributesTable.Add("使用分區", r.zoingname);
                    attributesTable.Add("使用類別", r.lclassname);
                    attributesTable.Add("登記面積", r.areaha);
                    attributesTable.Add("更新時間", r.updatetime);
                    attributesTable.Add("權別", r.ownertype);
                    attributesTable.Add("管理單位", r.ownermanage);

                    features.Add(new Feature(geometry, attributesTable));
                }

                //ZipCompression
                DateTime Now = DateTime.Now;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, "前次檢定範圍地籍" + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "前次" + pfid + "號保安林範圍地籍";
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
                        if (d.Count > 0 && d[0].epsg == "3825")
                        {
                            streamWriter.Write("PROJCS[\"TWD97 / TM2 zone 119\",GEOGCS[\"TWD97\",DATUM[\"D_Taiwan Datum 1997\",SPHEROID[\"GRS_1980\",6378137.0,298.257222101]],PRIMEM[\"Greenwich\",0.0],UNIT[\"Degree\",0.017453292519943295]],PROJECTION[\"Transverse Mercator\"],PARAMETER[\"central_meridian\",119.0],PARAMETER[\"latitude_of_origin\",0.0],PARAMETER[\"scale_factor\",0.9999],PARAMETER[\"false_easting\",250000.0],PARAMETER[\"false_northing\",0.0],UNIT[\"m\",1.0]]");
                        }
                        else
                        {
                            streamWriter.Write(@"PROJCS[""TWD_1997_TM_Taiwan"",GEOGCS[""GCS_TWD_1997"",DATUM[""D_TWD_1997"",SPHEROID[""GRS_1980"",6378137.0,298.257222101]],PRIMEM[""Greenwich"",0.0],UNIT[""Degree"",0.0174532925199433]],PROJECTION[""Transverse_Mercator""],PARAMETER[""False_Easting"",250000.0],PARAMETER[""False_Northing"",0.0],PARAMETER[""Central_Meridian"",121.0],PARAMETER[""Scale_Factor"",0.9999],PARAMETER[""Latitude_Of_Origin"",0.0],UNIT[""Meter"",1.0]]");
                        }
                    };
                    using (var streamWriter = new StreamWriter(shapeFileCpgName))
                    {
                        streamWriter.Write(@"UTF-8");
                    };

                    string startPath = shapeFilePath;
                    string zipPath = path + "/" + "前次檢定範圍地籍" + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                    ZipFile.CreateFromDirectory(startPath, zipPath);

                    Result.Data = "前次檢定範圍地籍" + "_" + Now.ToString("yyyyMMddHHmms");
                }
                else {
                    Result.Data = "NotFound";
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public byte[] ExportFMProtectionTargetProcessCSV(ProjectManagementModel.PostEditFMProtectionTest _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                List<ProjectManagementModel.FMProtectionTestHistroyItem> d = Dao.GetFMProtectionTargetTest(_postData);
                List<ProjectManagementModel.FMProtectionTestHistroyItem> d2 = Dao.GetFMProtectionTargetOtherTest(_postData);

                DataTable data = new DataTable();
                List<String> columns = new List<String>() {
                    "地籍狀態",
                    "清冊屬性",
                    "地籍編碼",
                    "面積比例",
                    "縣市",
                    "鄉鎮",
                    "地段",
                    "母號",
                    "子號",
                    "使用分區",
                    "使用類別",
                    "登記面積",
                    "更新時間",
                    "權別",
                    "管理單位"
                };

                FromDataTable.CreateTableDefinition(data, "檢訂範圍", columns);

                foreach (ProjectManagementModel.FMProtectionTestHistroyItem r in d)
                {
                    if (r.attr == "排除") continue;

                    DataRow tmp = data.NewRow();

                    tmp["地籍狀態"] = r.status;
                    tmp["清冊屬性"] = r.attr;
                    tmp["地籍編碼"] = r.landcode;
                    tmp["面積比例"] = r.ratio;
                    tmp["縣市"] = r.cityname;
                    tmp["鄉鎮"] = r.townname;
                    tmp["地段"] = r.landname;
                    tmp["母號"] = r.pm_no;
                    tmp["子號"] = r.pc_no;
                    tmp["使用分區"] = r.zoingname;
                    tmp["使用類別"] = r.lclassname;
                    tmp["登記面積"] = r.areaha;
                    tmp["更新時間"] = r.updatetime;
                    tmp["權別"] = r.ownertype;
                    tmp["管理單位"] = r.ownermanage;

                    data.Rows.Add(tmp);
                }

                foreach (ProjectManagementModel.FMProtectionTestHistroyItem r in d2)
                {
                    if (r.attr == "排除") continue;

                    DataRow tmp = data.NewRow();

                    tmp["地籍狀態"] = r.status;
                    tmp["清冊屬性"] = r.attr;
                    tmp["地籍編碼"] = r.landcode;
                    tmp["面積比例"] = r.ratio;
                    tmp["縣市"] = r.cityname;
                    tmp["鄉鎮"] = r.townname;
                    tmp["地段"] = r.landname;
                    tmp["母號"] = r.pm_no;
                    tmp["子號"] = r.pc_no;
                    tmp["使用分區"] = r.zoingname;
                    tmp["使用類別"] = r.lclassname;
                    tmp["登記面積"] = r.areaha;
                    tmp["更新時間"] = r.updatetime;
                    tmp["權別"] = r.ownertype;
                    tmp["管理單位"] = r.ownermanage;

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
        public byte[] ExportFMProtectionLastProcessCSV(ProjectManagementModel.PostEditFMProtectionTest _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                List<ProjectManagementModel.FMProtectionTestHistroyItem> d = Dao.GetFMProtectionLastTest(_postData);
                List<ProjectManagementModel.FMProtectionTestHistroyItem> d2 = Dao.GetFMProtectionLastOtherTest(_postData);

                DataTable data = new DataTable();
                List<String> columns = new List<String>() {
                    "地籍狀態",
                    "清冊屬性",
                    "地籍編碼",
                    "面積比例",
                    "縣市",
                    "鄉鎮",
                    "地段",
                    "母號",
                    "子號",
                    "使用分區",
                    "使用類別",
                    "登記面積",
                    "更新時間",
                    "權別",
                    "管理單位"
                };

                FromDataTable.CreateTableDefinition(data, "檢訂範圍", columns);

                foreach (ProjectManagementModel.FMProtectionTestHistroyItem r in d)
                {
                    if (r.attr == "排除") continue;

                    DataRow tmp = data.NewRow();

                    tmp["地籍狀態"] = r.status;
                    tmp["清冊屬性"] = r.attr;
                    tmp["地籍編碼"] = r.landcode;
                    tmp["面積比例"] = r.ratio;
                    tmp["縣市"] = r.cityname;
                    tmp["鄉鎮"] = r.townname;
                    tmp["地段"] = r.landname;
                    tmp["母號"] = r.pm_no;
                    tmp["子號"] = r.pc_no;
                    tmp["使用分區"] = r.zoingname;
                    tmp["使用類別"] = r.lclassname;
                    tmp["登記面積"] = r.areaha;
                    tmp["更新時間"] = r.updatetime;
                    tmp["權別"] = r.ownertype;
                    tmp["管理單位"] = r.ownermanage;

                    data.Rows.Add(tmp);
                }

                foreach (ProjectManagementModel.FMProtectionTestHistroyItem r in d2)
                {
                    if (r.attr == "排除") continue;

                    DataRow tmp = data.NewRow();

                    tmp["地籍狀態"] = r.status;
                    tmp["清冊屬性"] = r.attr;
                    tmp["地籍編碼"] = r.landcode;
                    tmp["面積比例"] = r.ratio;
                    tmp["縣市"] = r.cityname;
                    tmp["鄉鎮"] = r.townname;
                    tmp["地段"] = r.landname;
                    tmp["母號"] = r.pm_no;
                    tmp["子號"] = r.pc_no;
                    tmp["使用分區"] = r.zoingname;
                    tmp["使用類別"] = r.lclassname;
                    tmp["登記面積"] = r.areaha;
                    tmp["更新時間"] = r.updatetime;
                    tmp["權別"] = r.ownertype;
                    tmp["管理單位"] = r.ownermanage;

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
        public ApiResult GetFMProtectionLastFiles(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.FMProtectionFile> data = Dao.GetFMProtectionLastFiles(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetFMProtectionTargetFiles(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.FMProtectionFile> data = Dao.GetFMProtectionTargetFiles(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult UploadFMProtectionTargetFiles(ProjectManagementModel.PostUploadFMProtectionTest _postData, String _path)
        {
            ApiResult Result = new ApiResult(new object());
            string state = "-1";

            try
            {
                Guid gid = Guid.NewGuid(); // 處理的GUID
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                bool fileupload = Dao.UploadFMProtectionTargetFiles(_postData, out_path, gid);

                if (fileupload == true) state = "1";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = state;

            return Result;
        }
        public ApiResult DeleteFMProtectionTargetFile(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string state = "-1";

            try
            {
                bool isdelete = Dao.DeleteFMProtectionTargetFile(_postData);

                if (isdelete == true) state = "1";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = state;

            return Result;
        }
        public ApiResult DownloadFMProtectionAllLastFiles(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string state = "-1";

            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                List<ProjectManagementModel.FMProtectionFile> data = Dao.GetFMProtectionLastFiles(_postData);

                //ZipCompression
                DateTime Now = DateTime.Now;

                Guid gid = Guid.NewGuid(); // 處理的GUID
                string in_path = $"Files\\ProtectionFiles\\" + gid + "\\";
                var fpath = Path.Combine(out_path, in_path);
                if (!Directory.Exists(fpath))
                {
                    Directory.CreateDirectory(fpath);
                }

                var path = Path.Combine(fpath, "前次檢訂所有附件" + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                // 複製檔案到暫存的地方
                foreach (ProjectManagementModel.FMProtectionFile r in data)
                {
                    string ipath = Path.Combine(out_path, r.path);
                    string spath = Path.Combine(ipath, r.savename);
                    if (File.Exists(spath))
                    {
                        string opath = Path.Combine(path, r.filename);
                        File.Copy(spath, opath);
                    }
                }

                string zpath = $"Files\\ProtectionFiles\\";
                string zzpath = Path.Combine(out_path, zpath);

                string startPath = path;
                string zipPath = zzpath + "/" + "前次檢訂所有附件" + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                ZipFile.CreateFromDirectory(startPath, zipPath);

                Result.Data = "前次檢訂所有附件" + "_" + Now.ToString("yyyyMMddHHmms");
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
                Result.Data = state;
            }

            return Result;
        }
        public ApiResult GetFMProtectionFileListState()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.FMProtectionListState> data = Dao.GetFMProtectionFileListState();

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult CheckHasFMTGeoData(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string data = "0";
            try
            {
                data = Dao.CheckHasFMTGeoData(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
                Result.Data = data;
            }

            return Result;
        }
        public ApiResult ExportFMProtectionLastSHP(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                ProjectManagementModel.FMProtectionDetailSHP d = Dao.ExportFMProtectionLastSHP(_postData);

                List<IFeature> features = new List<IFeature>();

                var attributesTable = new AttributesTable();
                attributesTable.Add("Year", d.year);
                attributesTable.Add("PFID", d.pfid);
                attributesTable.Add("PF_C", d.pf_c);
                attributesTable.Add("DIST", d.dist);
                attributesTable.Add("DIST_C", d.dist_c);
                attributesTable.Add("Area_ha", d.area_ha);
                attributesTable.Add("Edition", d.edtion);

                if (d.epsg == "3826")
                {
                    GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), Convert.ToInt32(d.epsg));
                    WKTReader wktReader = new WKTReader(geomFactory);
                    wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                    var g = wktReader.Read(d.wkt);

                    Geometry geometry = CoordinateTransform.ProjectGeomtryTo3826(g);
                    features.Add(new Feature(geometry, attributesTable));
                }
                else if (d.epsg == "3825")
                {
                    GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), Convert.ToInt32(d.epsg));
                    WKTReader wktReader = new WKTReader(geomFactory);
                    wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                    var g = wktReader.Read(d.wkt);

                    Geometry geometry = CoordinateTransform.ProjectGeomtryTo3825(g);
                    features.Add(new Feature(geometry, attributesTable));
                }

                //ZipCompression
                DateTime Now = DateTime.Now;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, "前次檢訂範圍" + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "前次" + d.pfid + "號保安林";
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
                    if (d.epsg == "3825")
                    {
                        streamWriter.Write("PROJCS[\"TWD97 / TM2 zone 119\",GEOGCS[\"TWD97\",DATUM[\"D_Taiwan Datum 1997\",SPHEROID[\"GRS_1980\",6378137.0,298.257222101]],PRIMEM[\"Greenwich\",0.0],UNIT[\"Degree\",0.017453292519943295]],PROJECTION[\"Transverse Mercator\"],PARAMETER[\"central_meridian\",119.0],PARAMETER[\"latitude_of_origin\",0.0],PARAMETER[\"scale_factor\",0.9999],PARAMETER[\"false_easting\",250000.0],PARAMETER[\"false_northing\",0.0],UNIT[\"m\",1.0]]");
                    }
                    else
                    {
                        streamWriter.Write(@"PROJCS[""TWD_1997_TM_Taiwan"",GEOGCS[""GCS_TWD_1997"",DATUM[""D_TWD_1997"",SPHEROID[""GRS_1980"",6378137.0,298.257222101]],PRIMEM[""Greenwich"",0.0],UNIT[""Degree"",0.0174532925199433]],PROJECTION[""Transverse_Mercator""],PARAMETER[""False_Easting"",250000.0],PARAMETER[""False_Northing"",0.0],PARAMETER[""Central_Meridian"",121.0],PARAMETER[""Scale_Factor"",0.9999],PARAMETER[""Latitude_Of_Origin"",0.0],UNIT[""Meter"",1.0]]");
                    }
                };
                using (var streamWriter = new StreamWriter(shapeFileCpgName))
                {
                    streamWriter.Write(@"UTF-8");
                };

                string startPath = shapeFilePath;
                string zipPath = path + "/" + "前次檢訂範圍" + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                ZipFile.CreateFromDirectory(startPath, zipPath);

                Result.Data = "前次檢訂範圍" + "_" + Now.ToString("yyyyMMddHHmms");
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult ExportFMProtectionTargetSHP(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                ProjectManagementModel.FMProtectionDetailSHP d = Dao.ExportFMProtectionTargetSHP(_postData);

                List<IFeature> features = new List<IFeature>();

                var attributesTable = new AttributesTable();
                attributesTable.Add("Year", d.year);
                attributesTable.Add("PFID", d.pfid);
                attributesTable.Add("PF_C", d.pf_c);
                attributesTable.Add("DIST", d.dist);
                attributesTable.Add("DIST_C", d.dist_c);
                attributesTable.Add("Area_ha", d.area_ha);
                attributesTable.Add("Edition", d.edtion);

                if (d.epsg == "3826")
                {
                    GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), Convert.ToInt32(d.epsg));
                    WKTReader wktReader = new WKTReader(geomFactory);
                    wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                    var g = wktReader.Read(d.wkt);

                    Geometry geometry = CoordinateTransform.ProjectGeomtryTo3826(g);
                    features.Add(new Feature(geometry, attributesTable));
                }
                else if (d.epsg == "3825")
                {
                    GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), Convert.ToInt32(d.epsg));
                    WKTReader wktReader = new WKTReader(geomFactory);
                    wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                    var g = wktReader.Read(d.wkt);

                    Geometry geometry = CoordinateTransform.ProjectGeomtryTo3825(g);
                    features.Add(new Feature(geometry, attributesTable));
                }

                //ZipCompression
                DateTime Now = DateTime.Now;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, "本次檢訂範圍" + "_" + Now.ToString("yyyyMMddHHmms"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                var name = "本次" + d.pfid + "號保安林";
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
                    if (d.epsg == "3825")
                    {
                        streamWriter.Write("PROJCS[\"TWD97 / TM2 zone 119\",GEOGCS[\"TWD97\",DATUM[\"D_Taiwan Datum 1997\",SPHEROID[\"GRS_1980\",6378137.0,298.257222101]],PRIMEM[\"Greenwich\",0.0],UNIT[\"Degree\",0.017453292519943295]],PROJECTION[\"Transverse Mercator\"],PARAMETER[\"central_meridian\",119.0],PARAMETER[\"latitude_of_origin\",0.0],PARAMETER[\"scale_factor\",0.9999],PARAMETER[\"false_easting\",250000.0],PARAMETER[\"false_northing\",0.0],UNIT[\"m\",1.0]]");
                    }
                    else
                    {
                        streamWriter.Write(@"PROJCS[""TWD_1997_TM_Taiwan"",GEOGCS[""GCS_TWD_1997"",DATUM[""D_TWD_1997"",SPHEROID[""GRS_1980"",6378137.0,298.257222101]],PRIMEM[""Greenwich"",0.0],UNIT[""Degree"",0.0174532925199433]],PROJECTION[""Transverse_Mercator""],PARAMETER[""False_Easting"",250000.0],PARAMETER[""False_Northing"",0.0],PARAMETER[""Central_Meridian"",121.0],PARAMETER[""Scale_Factor"",0.9999],PARAMETER[""Latitude_Of_Origin"",0.0],UNIT[""Meter"",1.0]]");
                    }
                };
                using (var streamWriter = new StreamWriter(shapeFileCpgName))
                {
                    streamWriter.Write(@"UTF-8");
                };

                string startPath = shapeFilePath;
                string zipPath = path + "/" + "本次檢訂範圍" + "_" + Now.ToString("yyyyMMddHHmms") + ".zip";

                ZipFile.CreateFromDirectory(startPath, zipPath);

                Result.Data = "本次檢訂範圍" + "_" + Now.ToString("yyyyMMddHHmms");
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult AutoLoadingFMProtectionTargetTest(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            string state = "-1";
            ApiResult Result = new ApiResult(new object());

            try
            {
                // 取得前次的FeatureList
                ProjectManagementModel.FMProtectionDetailSHP d = Dao.ExportFMProtectionLastSHP(_postData);

                List<IFeature> features = new List<IFeature>();

                var attributesTable = new AttributesTable();
                attributesTable.Add("Year", d.year);
                attributesTable.Add("PFID", d.pfid);
                attributesTable.Add("PF_C", d.pf_c);
                attributesTable.Add("DIST", d.dist);
                attributesTable.Add("DIST_C", d.dist_c);
                attributesTable.Add("Area_ha", d.area_ha);
                attributesTable.Add("Edition", d.edtion);

                if (d.epsg == "3826")
                {
                    GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), Convert.ToInt32(d.epsg));
                    WKTReader wktReader = new WKTReader(geomFactory);
                    wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                    var g = wktReader.Read(d.wkt);

                    Geometry geometry = CoordinateTransform.ProjectGeomtryTo3826(g);
                    geometry.SRID = 3826;
                    features.Add(new Feature(geometry, attributesTable));
                }
                else if (d.epsg == "3825")
                {
                    GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), Convert.ToInt32(d.epsg));
                    WKTReader wktReader = new WKTReader(geomFactory);
                    wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值
                    var g = wktReader.Read(d.wkt);

                    Geometry geometry = CoordinateTransform.ProjectGeomtryTo3825(g);
                    geometry.SRID = 3825;
                    features.Add(new Feature(geometry, attributesTable));
                }
                bool import = Dao.AutoLoadingFMProtectionTargetTest(features, _postData);
                // 處理完做地籍化(有匯入成功才要做地籍化)
                if (import == true)
                {
                    bool compareratitio = Dao.CompareFMProtectionTestRatio(_postData);
                    if (compareratitio == true) state = "1";
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = state;

            return Result;
        }
        public ApiResult GetLandChangeCheckList(ProjectManagementModel.PostLandChangeCheckList _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.LandChangeCheckItem> data = Dao.GetLandChangeCheckList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetLandChangeCheckListCount(ProjectManagementModel.PostLandChangeCheckList _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                int data = Dao.GetLandChangeCheckListCount(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult EditLandChangeCheck(ProjectManagementModel.PostLandChangeCheckList _postData)
        {
            ApiResult Result = new ApiResult(new object());

            string state = "ERROR";

            try
            {
                bool st = Dao.EditLandChangeCheck(_postData);

                if (st == true) state = "OK";

            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = state;

            return Result;
        }
        public ApiResult DownloadManageLandVersion()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.DownloadVersion> data = Dao.DownloadManageLandVersion();

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult DownloadManageLandVersionList(ProjectManagementModel.DownloadListTarget _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.DownloadVersionList> data = Dao.DownloadManageLandVersionList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult DownloadManageTarget(ProjectManagementModel.DownloadListTarget _postData, string ip)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<InfoOverViewModel.ExportShpItem> list = Dao.DownloadManageTarget(_postData);

                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                string in_path = $"Files\\ExportTemp\\";
                string path = Path.Combine(out_path, in_path);

                List<IFeature> features = new List<IFeature>();
                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                //ZipCompression
                DateTime Now = DateTime.Now;

                string filename = "匯出圖資";
                if (_postData.FileName != null) filename = _postData.FileName;

                string guid = Guid.NewGuid().ToString();
                var shapeFileFloder = Path.Combine(path, guid);
                if (!Directory.Exists(shapeFileFloder))
                    Directory.CreateDirectory(shapeFileFloder);

                var shapeFilePath = Path.Combine(shapeFileFloder, filename + "_" + Now.ToString("yyyyMMdd"));
                if (!Directory.Exists(shapeFilePath))
                    Directory.CreateDirectory(shapeFilePath);

                int count = 0;
                int totalcount = 0;
                int pagecount = 1;
                string nowtown = "";
                foreach (InfoOverViewModel.ExportShpItem r in list)
                {
                    var geometry = wktReader.Read(r.Wkt);

                    var attributesTable = new AttributesTable();

                    attributesTable.Add("地籍編", r.LandCode);
                    attributesTable.Add("縣市", r.County);
                    attributesTable.Add("鄉鎮", r.Town);
                    attributesTable.Add("地段", r.LandName);
                    attributesTable.Add("地號", r.LandNo);

                    string NoSimp = "";
                    // 處理母號
                    string pmSimp = r.PmNo.TrimStart('0');
                    // 處理子號
                    string pcSimp = r.PcNo.TrimStart('0');

                    if (pcSimp != "")
                        NoSimp = pmSimp + "-" + pcSimp;
                    else
                        NoSimp = pmSimp;

                    attributesTable.Add("地號簡", NoSimp);
                    attributesTable.Add("登記面", r.AreaHA);
                    attributesTable.Add("登記日", r.RegDate);
                    attributesTable.Add("使用分", r.ZoningName);
                    attributesTable.Add("使用類", r.LclassName);
                    attributesTable.Add("事務所", r.Unit);
                    attributesTable.Add("地版本", r.Version);
                    attributesTable.Add("管理單", r.Manage);
                    attributesTable.Add("權屬類", r.Own);
                    attributesTable.Add("權版本", r.OVersion);
                    attributesTable.Add("轉檔日", r.BuildDate);

                    features.Add(new Feature(geometry, attributesTable));

                    count++;
                    totalcount++;

                    if ((count / 400000 >= 1 && nowtown != r.Town) || totalcount == list.Count)
                    {
                        var name = "匯出圖資_" + pagecount;
                        if (_postData.ShpName != null) name = _postData.ShpName + "_" + pagecount;
                        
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
                        };
                        using (var streamWriter = new StreamWriter(shapeFileCpgName))
                        {
                            streamWriter.Write(@"UTF-8");
                        };

                        features = new List<IFeature>();
                        count = 0;
                        pagecount++;
                    }
                    nowtown = r.Town;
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
        public ApiResult AnnouncementFileList()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ProjectManagementModel.AnnouncementFileList> list = Dao.AnnouncementFileList();

                Result.Data = list;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult DownloadAnnouncementFile(ProjectManagementModel.DownloadListTarget _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                String data = Dao.DownloadAnnouncementFile(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public byte[] DownloadLandCSVChangeCheckList(ProjectManagementModel.PostLandChangeCheckList _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                List<ProjectManagementModel.LandChangeCheckItem> md = Dao.GetLandChangeCheckList(_postData);

                DataTable data = new DataTable();

                List<String> columns = new List<String>() {
                    "比對",
                    "縣市",
                    "鄉鎮",
                    "地段",
                    "地號",
                    "地號簡",
                    "編碼",
                    "狀態",
                    "備註"
                };

                FromDataTable.CreateTableDefinition(data, "地籍異動", columns);

                foreach (ProjectManagementModel.LandChangeCheckItem r in md)
                {
                    DataRow tmp = data.NewRow();

                    if (r.ComState == "比對成功")
                        tmp["比對"] = "成功";
                    else if (r.ComState == "比對失敗")
                        tmp["比對"] = "失敗";
                    else
                        tmp["比對"] = "";

                    tmp["縣市"] = r.County;
                    tmp["鄉鎮"] = r.Town;
                    tmp["地段"] = r.Sec;

                    string num = r.Number;
                    if (num.Length == 8)
                    {
                        string str = num.Substring(0, 4);
                        string str2 = num.Substring(4, 4);
                        tmp["地號"] = str + "-" + str2;

                        string NoSimp = "";
                        // 處理母號
                        string pmSimp = str.TrimStart('0');
                        // 處理子號
                        string pcSimp = str2.TrimStart('0');

                        if (pcSimp != "")
                            NoSimp = pmSimp + "-" + pcSimp;
                        else
                            NoSimp = pmSimp;

                        tmp["地號簡"] = NoSimp;
                    }
                    else if (num.Length == 9)
                    {
                        tmp["地號"] = r.Number;

                        string[] str = r.Number.Split('-');

                        string NoSimp = "";
                        // 處理母號
                        string pmSimp = str[0].TrimStart('0');
                        // 處理子號
                        string pcSimp = str[1].TrimStart('0');

                        if (pcSimp != "")
                            NoSimp = pmSimp + "-" + pcSimp;
                        else
                            NoSimp = pmSimp;

                        tmp["地號簡"] = NoSimp;
                    }
                    else
                    {
                        tmp["地號"] = r.Number;
                        tmp["地號簡"] = "";
                    }

                    tmp["編碼"] = r.LandCode;
                    tmp["狀態"] = r.State;
                    tmp["備註"] = r.Note;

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
    }
}