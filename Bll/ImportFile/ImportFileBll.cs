using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Data;
using Cadastral.Dao.ImportFile;
using Microsoft.AspNetCore.Hosting;

namespace Cadastral.Bll.ImportFile
{
    public class ImportFileBll : _baseBll
    {
        ImportFileDao Dao;
        public ImportFileBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new ImportFileDao(webHostEnvironment);
        }
        public ApiResult ImportShpFileToDB()
        {
            ApiResult Result = new ApiResult(new object());

            string[] target = {
                "臺南市"
            };

            for (int i = 0; i < target.Length; i++)
            {
                Dao.ImportShpFileToDB(target[i]);
            }
            
            Result = new ApiResult("OK");
            return Result;
        }
        public ApiResult ImportTypeShpFileToDB()
        {
            ApiResult Result = new ApiResult(new object());

            // Dao.ImportType1ToDB("TYPE1");
            // Dao.ImportType2ToDB("TYPE2");
            // Dao.ImportType3ToDB("TYPE3");
            // Dao.ImportType4ToDB("TYPE4");
            // Dao.ImportTypeFWToDB("FW");
            // Dao.ImportTypeMUToDB("MU");
            // Dao.ImprotTypeFFToDB("FF");
            Dao.UpdateFMGEODATA();

            Result = new ApiResult("OK");
            return Result;
        }
        public ApiResult GetUploadShpFileList()
        {
            ApiResult Result = new ApiResult(new object());
            List<PortFiles.ItemFileState> data = Dao.getShpFileList();

            Result.Data = data;

            return Result;
        }
        public ApiResult GetNewestVersionList()
        {
            ApiResult Result = new ApiResult(new object());
            PortFiles.InfoExportVersion data = new PortFiles.InfoExportVersion();
            PortFiles.YearMonth ym = Dao.GetNewestYearMonth();
            data.Year = ym.Year;
            data.Month = ym.Month;
            List<PortFiles.ItemExportVersion> list = Dao.GetExportVersionList(ym);

            data.Versionlist = list;
            Result.Data = data;

            return Result;
        }
        public ApiResult StartCityShpFile(PortFiles.PostTargetCity _post)
        {
            ApiResult Result = new ApiResult(new object());
            PortFiles.ItemPrasingFile data = Dao.ParsingShpfile(_post);

            Result.Data = data;

            return Result;
        }
        public ApiResult UpdateVersionCompare(PortFiles.ItemPrasingFile _post)
        {
            ApiResult Result = new ApiResult(new object());
            Dao.UpdateVersionCompare(_post);

            return Result;
        }
        public ApiResult ImportOwnerDataToDB()
        {
            ApiResult Result = new ApiResult(new object());
            // Dao.ImportOwnerDataToDB("B_LAND.TXT");
            Dao.ImportOwnerDataToDB2();
            // Dao.ImportOwnerDataToDB3("11301.csv");
            // Dao.ImportOwnerDataToDB3("11304.csv");

            return Result;
        }
        public ApiResult SetSecCodeAbandon()
        {
            ApiResult Result = new ApiResult(new object());

            Dao.SetSecCodeAbandon();

            return Result;
        }
        public ApiResult ExportTableShape()
        {
            ApiResult Result = new ApiResult(new object());

            Dao.Export_LAND_PROTECTION();

            return Result;
        }
        public ApiResult CheckOtherDataFile(PortFiles.OtherData _post, String _path)
        {
            ApiResult Result = new ApiResult(new object());

            bool hasversion = Dao.CheckOtherDataVersion(_post);
            PortFiles.CheckBackOtherData data = Dao.CheckOtherDataFile(_post, _path);
            data.hasversion = hasversion;
            Result.Data = data;

            return Result;
        }
        public ApiResult UploadOtherDataFile(PortFiles.OtherData _post, String _path)
        {
            ApiResult Result = new ApiResult(new object());
            int state = -1;
            // 建立版本資訊
            string ver = Dao.GetOtherDataVersion(_post);
            if (_post.isOverWrite == "y") // 覆蓋處理 刪除舊的
            {
                int t = Dao.DeleteOtherDataVersion(ver);
                if (t > -1)
                {
                    // 上傳
                    state = Dao.UploadOtherDataFile(_post, _path, ver);
                }
            }
            else // 新版本無需處理舊資料
            {
                // 上傳
                state = Dao.UploadOtherDataFile(_post, _path, ver);
            }

            Result.Data = state;

            return Result;
        }
        public ApiResult GetFMOtherType()
        {
            ApiResult Result = new ApiResult(new object());

            List<PortFiles.OtherType> data = Dao.GetFMOtherType();

            Result.Data = data;

            return Result;
        }
    }
}