using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cadastral.Bll.ImportFile;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;

namespace Cadastral.Controllers.ImportFile
{
    [Route("api/[controller]")]
    public class ImportFileController : Controller
    {
        ImportFileBll Bll;
        private readonly IWebHostEnvironment _env;
        public ImportFileController(IWebHostEnvironment webHostEnvironment)
        {
            Bll = new ImportFileBll(webHostEnvironment);
            _env = webHostEnvironment;
        }

        // 預留初始倒入資料用功能
        [AllowAnonymous]
        [HttpGet]
        [Route("ImportShpFileToDB")]
        public Bll._baseBll.ApiResult ImportShpFileToDB()
        {
            return Bll.ImportShpFileToDB();
        }

        // 預留初始倒入資料用功能(TYPE資料)
        [AllowAnonymous]
        [HttpGet]
        [Route("ImportTypeShpFileToDB")]
        public Bll._baseBll.ApiResult ImportTypeShpFileToDB()
        {
            return Bll.ImportTypeShpFileToDB();
        }

        // 取得Server上 Shpfile List
        [AllowAnonymous]
        [HttpGet]
        [Route("GetUploadShpFileList")]
        public Bll._baseBll.ApiResult GetUploadShpFileList()
        {
            return Bll.GetUploadShpFileList();
        }

        // 取得最新版本
        [AllowAnonymous]
        [HttpGet]
        [Route("GetNewestVersionList")]
        public Bll._baseBll.ApiResult GetNewestVersionList()
        {
            return Bll.GetNewestVersionList();
        }

        // 啟動可執行的檔案進行比對
        [AllowAnonymous]
        [HttpPost]
        [Route("StartCityShpFile")]
        public Bll._baseBll.ApiResult StartCityShpFile(PortFiles.PostTargetCity _post)
        {
            return Bll.StartCityShpFile(_post);
        }

        // 更新版次異動
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateVersionCompare")]
        public Bll._baseBll.ApiResult UpdateVersionCompare(PortFiles.ItemPrasingFile _post)
        {
            return Bll.UpdateVersionCompare(_post);
        }
        // 將資料寫進OWNER_DATA
        [AllowAnonymous]
        [HttpGet]
        [Route("ImportOwnerDataToDB")]
        public Bll._baseBll.ApiResult ImportOwnerDataToDB()
        {
            return Bll.ImportOwnerDataToDB();
        }
        // 判斷[UNIT_CODE]是否存在於[FC_MAIN_DATA] 如果是狀態為1作為廢止
        [AllowAnonymous]
        [HttpGet]
        [Route("SetSecCodeAbandon")]                                                       
        public Bll._baseBll.ApiResult SetSecCodeAbandon()
        {
            return Bll.SetSecCodeAbandon();
        }
        // 輸出ShapeFile
        [AllowAnonymous]
        [HttpGet]
        [Route("ExportTableShape")]
        public Bll._baseBll.ApiResult ExportTableShape()
        {
            return Bll.ExportTableShape();
        }
        // FM_OTHER_DATA Shape欄位 筆數檢查
        [AllowAnonymous]
        [HttpPost]
        [Route("CheckOtherDataFile")]
        public Bll._baseBll.ApiResult CheckOtherDataFile([FromForm] PortFiles.OtherData _postData)
        {
            return Bll.CheckOtherDataFile(_postData, _env.ContentRootPath);
        }
        // SHP 匯入 FM_OTHER_DATA
        [AllowAnonymous]
        [HttpPost]
        [Route("UploadOtherDataFile")]
        public Bll._baseBll.ApiResult UploadOtherDataFile([FromForm] PortFiles.OtherData _postData)
        {
            return Bll.UploadOtherDataFile(_postData, _env.ContentRootPath);
        }
        // 取得FM_C_OTHER_TYPE
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMOtherType")]
        public Bll._baseBll.ApiResult GetFMOtherType()
        {
            return Bll.GetFMOtherType();
        }
    }
}