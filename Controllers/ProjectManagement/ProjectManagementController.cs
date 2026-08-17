using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cadastral.Bll.ProjectManagement;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Cadastral.Enums;

namespace Cadastral.Controllers.ProjectManagement
{
    [Route("api/[controller]")]
    public class ProjectManagementController : Controller
    {
        ProjectManagementBll Bll;
        private readonly IWebHostEnvironment _env;

        public ProjectManagementController(IWebHostEnvironment webHostEnvironment)
        {
            _env = webHostEnvironment;
            Bll = new ProjectManagementBll(webHostEnvironment);
        }
        // 取得林管處選單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetDistList")]
        public Bll._baseBll.ApiResult GetDistList()
        {
            return Bll.GetDistList();
        }
        // 取得林管處林地編號
        [AllowAnonymous]
        [HttpPost]
        [Route("GetDistCmptList")]
        public Bll._baseBll.ApiResult GetDistCmptList(ProjectManagementModel.PostGetChangeForestData _postData)
        {
            return Bll.GetDistCmptList(_postData);
        }
        // 取得事業區選單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetWkngList")]
        public Bll._baseBll.ApiResult GetWkngList()
        {
            return Bll.GetWkngList();
        }
        // 取得保安林編號選單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetPfidList")]
        public Bll._baseBll.ApiResult GetPfidList()
        {
            return Bll.GetPfidList();
        }
        // 取得實業林管理選單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetManagerList")]
        public Bll._baseBll.ApiResult GetManagerList()
        {
            return Bll.GetManagerList();
        }
        // 取得國有林事業區列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetForestData")]
        public Bll._baseBll.ApiResult GetForestData(ProjectManagementModel.PostGetChangeForestData _postData)
        {
            return Bll.GetForestData(_postData);
        }
        // 取得保安林列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetProtectionData")]
        public Bll._baseBll.ApiResult GetProtectionData(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            return Bll.GetProtectionData(_postData);
        }
        // 取得遊樂區列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetRecreationData")]
        public Bll._baseBll.ApiResult GetRecreationData(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            return Bll.GetRecreationData(_postData);
        }
        // 取得實驗林列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetResearchData")]
        public Bll._baseBll.ApiResult GetResearchData(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            return Bll.GetResearchData(_postData);
        }
        // 取得關聯表格
        [AllowAnonymous]
        [HttpPost]
        [Route("GetAssociateOption")]
        public Bll._baseBll.ApiResult GetAssociateOption(ProjectManagementModel.PostAssociateOption _postData)
        {
            return Bll.GetAssociateOption(_postData);
        }
        // 取得關聯表格
        [AllowAnonymous]
        [HttpPost]
        [Route("GetOtherAssociateOptionMaps")]
        public Bll._baseBll.ApiResult GetOtherAssociateOptionMaps(ProjectManagementModel.PostAssociateOption _postData)
        {
            return Bll.GetOtherAssociateOptionMaps(_postData);
        }
        // 取得關聯圖層
        [AllowAnonymous]
        [HttpPost]
        [Route("GetAssociateOptionMaps")]
        public Bll._baseBll.ApiResult GetAssociateOptionMaps(ProjectManagementModel.PostAssociateOption _postData)
        {
            return Bll.GetAssociateOptionMaps(_postData);
        }
        // 下載關聯地籍CSV
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadAssociateOptionCSV")]
        public ActionResult DownloadAssociateOptionCSV([FromForm] ProjectManagementModel.PostAssociateOption _postData)
        {
            String strMainFile = "關聯地籍";
            FileTypeEnum outputType = FileTypeEnum.csv;

            byte[] content = Bll.DownloadAssociateOptionCSV(_postData, strMainFile, outputType);

            if (content.Length > 0)
            {
                return Download(content, outputType, strMainFile);
            }
            return null;
        }
        // 取得關聯表格
        [AllowAnonymous]
        [HttpPost]
        [Route("GetAssociateOptionForForest")]
        public Bll._baseBll.ApiResult GetAssociateOptionForForest(ProjectManagementModel.PostAssociateOption _postData)
        {
            return Bll.GetAssociateOptionForForest(_postData);
        }
        // 下載關聯地籍
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadAssociateOptionMapsForForest")]
        public Bll._baseBll.ApiResult DownloadAssociateOptionMapsForForest(ProjectManagementModel.PostAssociateOption _postData)
        {
            return Bll.DownloadAssociateOptionMapsForForest(_postData);
        }
        // 下載關聯地籍CSV
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadAssociateOptionCSVForForest")]
        public ActionResult DownloadAssociateOptionCSVForForest([FromForm] ProjectManagementModel.PostAssociateOption _postData)
        {
            String strMainFile = "關聯地籍";
            FileTypeEnum outputType = FileTypeEnum.csv;

            byte[] content = Bll.DownloadAssociateOptionCSVForForest(_postData, strMainFile, outputType);

            if (content.Length > 0)
            {
                return Download(content, outputType, strMainFile);
            }
            return null;
        }
        // 下載國有事業林區-分署
        [AllowAnonymous]
        [HttpPost]
        [Route("GetDistLandMaps")]
        public Bll._baseBll.ApiResult GetDistLandMaps(ProjectManagementModel.PostDistMapOption _postData)
        {
            return Bll.GetDistLandMaps(_postData);
        }
        // 下載保安林-分署
        [AllowAnonymous]
        [HttpPost]
        [Route("GetDistProtectMaps")]
        public Bll._baseBll.ApiResult GetDistProtectMaps(ProjectManagementModel.PostDistMapOption _postData)
        {
            return Bll.GetDistProtectMaps(_postData);
        }
        // 下載其他圖資-全部
        [AllowAnonymous]
        [HttpPost]
        [Route("GetDistOtherMapsAll")]
        public Bll._baseBll.ApiResult GetDistOtherMapsAll(ProjectManagementModel.PostTypeMapOption _postData)
        {
            return Bll.GetDistOtherMapsAll(_postData);
        }
        // 取得FM_Detail
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMDetailData")]
        public Bll._baseBll.ApiResult GetFMDetailData(ProjectManagementModel.PostDetailDataFind _postData)
        {
            return Bll.GetFMDetailData(_postData);
        }
        // 取得保安林類型列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetPfTypeList")]
        public Bll._baseBll.ApiResult GetPfTypeList()
        {
            return Bll.GetPfTypeList();
        }
        // 取得保安林編號列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetProtectionNumbers")]
        public Bll._baseBll.ApiResult GetProtectionNumbers(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            return Bll.GetProtectionNumbers(_postData);
        }
        // 編輯圖資查詢Detail
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateFMDetailData")]
        public Bll._baseBll.ApiResult UpdateFMDetailData(ProjectManagementModel.UpdataDetailData _postData)
        {
            return Bll.UpdateFMDetailData(_postData);
        }
        // 取得其他圖資的管理單位列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMOtherManagerList")]
        public Bll._baseBll.ApiResult GetFMOtherManagerList(ProjectManagementModel.PostFMOtherMangerList _postData)
        {
            return Bll.GetFMOtherManagerList(_postData);
        }
        // 搜尋OTHER結果列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMOtherDataList")]
        public Bll._baseBll.ApiResult GetFMOtherDataList(ProjectManagementModel.PostFMOtherMangerList _postData)
        {
            return Bll.GetFMOtherDataList(_postData);
        }
        // 保安林檢定-保安林列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMProtectionTestList")]
        public Bll._baseBll.ApiResult GetFMProtectionTestList(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            return Bll.GetFMProtectionTestList(_postData);
        }
        // 保安林檢定-檢定歷程
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMProtectionTestHistroyList")]
        public Bll._baseBll.ApiResult GetFMProtectionTestHistroyList(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            return Bll.GetFMProtectionTestHistroyList(_postData);
        }
        // 保安林檢定-新增/編輯檢訂
        [AllowAnonymous]
        [HttpPost]
        [Route("EditFMProtectionTestHistroy")]
        public Bll._baseBll.ApiResult EditFMProtectionTestHistroy(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.EditFMProtectionTestHistroy(_postData);
        }
        // 保安林檢定-刪除檢訂
        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteFMProtectionTestHistroy")]
        public Bll._baseBll.ApiResult DeleteFMProtectionTestHistroy(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.DeleteFMProtectionTestHistroy(_postData);
        }
        // 保安林檢訂-取得最後一次檢定
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMProtectionLastTest")]
        public Bll._baseBll.ApiResult GetFMProtectionLastTest(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.GetFMProtectionLastTest(_postData);
        }
        // 保安林檢訂-取得目標檢定
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMProtectionTargetTest")]
        public Bll._baseBll.ApiResult GetFMProtectionTargetTest(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.GetFMProtectionTargetTest(_postData);
        }
        // 保安林檢訂-上傳目標檢訂
        [AllowAnonymous]
        [HttpPost]
        [Route("UploadFMProtectionTargetTest")]
        public Bll._baseBll.ApiResult UploadFMProtectionTargetTest([FromForm] ProjectManagementModel.PostUploadFMProtectionTest _postData, IFormFile[] files)
        {
            return Bll.UploadFMProtectionTargetTest(_postData, _env.ContentRootPath);
        }
        //  保安林檢定-上傳清冊
        [AllowAnonymous]
        [HttpPost]
        [Route("UploadFMProtectionXlsTargetTest")]
        public Bll._baseBll.ApiResult UploadFMProtectionXlsTargetTest([FromForm] ProjectManagementModel.PostUploadFMProtectionTest _postData, IFormFile[] files)
        {
            return Bll.UploadFMProtectionXlsTargetTest(_postData, files, _env.ContentRootPath);
        }
        // 保安林檢訂-清除地籍列表
        [AllowAnonymous]
        [HttpPost]
        [Route("ClearFMProtectionTargetTest")]
        public Bll._baseBll.ApiResult ClearFMProtectionTargetTest(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            return Bll.ClearFMProtectionTargetTest(_postData);
        }
        // 保安林檢訂-取得目標本次上次圖徵
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMProtectionTargetTestMap")]
        public Bll._baseBll.ApiResult GetFMProtectionTargetTestMap(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.GetFMProtectionTargetTestMap(_postData);
        }
        // 保安林檢訂-更新目標註冊屬性
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateFMProtectionTargetProcess")]
        public Bll._baseBll.ApiResult UpdateFMProtectionTargetProcess(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.UpdateFMProtectionTargetProcess(_postData);
        }
        // 保安林檢訂-更新目標面積比例
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateFMProtectionTargetRatio")]
        public Bll._baseBll.ApiResult UpdateFMProtectionTargetRatio(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.UpdateFMProtectionTargetRatio(_postData);
        }
        // 保安林檢訂-新增一筆保安林
        [AllowAnonymous]
        [HttpPost]
        [Route("InsertFMProtectionTargetProcess")]
        public Bll._baseBll.ApiResult InsertFMProtectionTargetProcess(ProjectManagementModel.PostFMProtectionProcessItem _postData)
        {
            return Bll.InsertFMProtectionTargetProcess(_postData);
        }
        // 保安林檢訂-匯出目標CSV
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportFMProtectionTargetProcessCSV")]
        public ActionResult ExportFMProtectionTargetProcessCSV([FromForm] ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            String strMainFile = "本次檢訂範圍";
            FileTypeEnum outputType = FileTypeEnum.csv;

            byte[] content = Bll.ExportFMProtectionTargetProcessCSV(_postData, strMainFile, outputType);

            if (content.Length > 0)
            {
                return Download(content, outputType, strMainFile);
            }
            return null;
        }
        // 保安林檢訂-匯出前次CSV
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportFMProtectionLastProcessCSV")]
        public ActionResult ExportFMProtectionLastProcessCSV([FromForm] ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            String strMainFile = "前次檢訂範圍";
            FileTypeEnum outputType = FileTypeEnum.csv;

            byte[] content = Bll.ExportFMProtectionLastProcessCSV(_postData, strMainFile, outputType);

            if (content.Length > 0)
            {
                return Download(content, outputType, strMainFile);
            }
            return null;
        }
        // 保安林檢訂-匯出本次SHP
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportFMProtectionTargetSHP")]
        public Bll._baseBll.ApiResult ExportFMProtectionTargetSHP(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.ExportFMProtectionTargetSHP(_postData);
        }
        // 保安林檢訂-匯出前次SHP
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportFMProtectionLastSHP")]
        public Bll._baseBll.ApiResult ExportFMProtectionLastSHP(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.ExportFMProtectionLastSHP(_postData);
        }
        // 保安林檢訂-匯出本次ProcessSHP
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportFMProtectionTargetProcessSHP")]
        public Bll._baseBll.ApiResult ExportFMProtectionTargetProcessSHP(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.ExportFMProtectionTargetProcessSHP(_postData);
        }
        // 保安林檢訂-匯出前次ProcessSHP
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportFMProtectionLastProcessSHP")]
        public Bll._baseBll.ApiResult ExportFMProtectionLastProcessSHP(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.ExportFMProtectionLastProcessSHP(_postData);
        }
        // 保安林檢訂-取得上次檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMProtectionLastFiles")]
        public Bll._baseBll.ApiResult GetFMProtectionLastFiles(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            return Bll.GetFMProtectionLastFiles(_postData);
        }
        // 保安林檢訂-取得本次檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMProtectionTargetFiles")]
        public Bll._baseBll.ApiResult GetFMProtectionTargetFiles(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            return Bll.GetFMProtectionTargetFiles(_postData);
        }
        // 保安林檢訂-上傳目標檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("UploadFMProtectionTargetFiles")]
        public Bll._baseBll.ApiResult UploadFMProtectionTargetFiles([FromForm] ProjectManagementModel.PostUploadFMProtectionTest _postData, IFormFile[] files)
        {
            return Bll.UploadFMProtectionTargetFiles(_postData, _env.ContentRootPath);
        }
        // 保安林檢訂-刪除目標檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteFMProtectionTargetFile")]
        public Bll._baseBll.ApiResult DeleteFMProtectionTargetFile(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            return Bll.DeleteFMProtectionTargetFile(_postData);
        }
        // 保安林檢定-下載上次全部檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadFMProtectionAllLastFiles")]
        public Bll._baseBll.ApiResult DownloadFMProtectionAllLastFiles(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            return Bll.DownloadFMProtectionAllLastFiles(_postData);
        }
        // 保安林檢定-列表狀態
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMProtectionFileListState")]
        public Bll._baseBll.ApiResult GetFMProtectionFileListState()
        {
            return Bll.GetFMProtectionFileListState();
        }
        //  保安林檢定-確認是否有範圍資料
        [AllowAnonymous]
        [HttpPost]
        [Route("CheckHasFMTGeoData")]
        public Bll._baseBll.ApiResult CheckHasFMTGeoData(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.CheckHasFMTGeoData(_postData);
        }
        //  保安林檢定-預設載入
        [AllowAnonymous]
        [HttpPost]
        [Route("AutoLoadingFMProtectionTargetTest")]
        public Bll._baseBll.ApiResult AutoLoadingFMProtectionTargetTest(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            return Bll.AutoLoadingFMProtectionTargetTest(_postData);
        }
        // 地籍異動確認-查詢列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetLandChangeCheckList")]
        public Bll._baseBll.ApiResult GetLandChangeCheckList(ProjectManagementModel.PostLandChangeCheckList _postData)
        {
            return Bll.GetLandChangeCheckList(_postData);
        }
        // 地籍異動確認-查詢列表數量
        [AllowAnonymous]
        [HttpPost]
        [Route("GetLandChangeCheckListCount")]
        public Bll._baseBll.ApiResult GetLandChangeCheckListCount(ProjectManagementModel.PostLandChangeCheckList _postData)
        {
            return Bll.GetLandChangeCheckListCount(_postData);
        }
        // 地籍異動確認-編輯
        [AllowAnonymous]
        [HttpPost]
        [Route("EditLandChangeCheck")]
        public Bll._baseBll.ApiResult EditLandChangeCheck(ProjectManagementModel.PostLandChangeCheckList _postData)
        {
            return Bll.EditLandChangeCheck(_postData);
        }
        // 地籍異動下載-CSV
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadLandCSVChangeCheckList")]
        public ActionResult DownloadLandCSVChangeCheckList([FromForm] ProjectManagementModel.PostLandChangeCheckList _postData)
        {
            String strMainFile = "地籍存摺列表";
            FileTypeEnum outputType = FileTypeEnum.csv;

            byte[] content = Bll.DownloadLandCSVChangeCheckList(_postData, strMainFile, outputType);

            if (content.Length > 0)
            {
                return Download(content, outputType, strMainFile);
            }
            return null;
        }
        // 下載專區-取得版本
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadManageLandVersion")]
        public Bll._baseBll.ApiResult DownloadManageLandVersion()
        {
            return Bll.DownloadManageLandVersion();
        }

        // 下載專區-取得List
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadManageLandVersionList")]
        public Bll._baseBll.ApiResult DownloadManageLandVersionList(ProjectManagementModel.DownloadListTarget _postData)
        {
            return Bll.DownloadManageLandVersionList(_postData);
        }
        // 下載專區-下載檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadManageTarget")]
        public Bll._baseBll.ApiResult DownloadManageTarget(ProjectManagementModel.DownloadListTarget _postData)
        {
            string remoteip = HttpContext.Connection.RemoteIpAddress.ToString(); // 取得使用者IP
            return Bll.DownloadManageTarget(_postData, remoteip);
        }
        // 公告檔案-取得List
        [AllowAnonymous]
        [HttpPost]
        [Route("AnnouncementFileList")]
        public Bll._baseBll.ApiResult AnnouncementFileList()
        {
            return Bll.AnnouncementFileList();
        }
        // 公告檔案-下載檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadAnnouncementFile")]
        public Bll._baseBll.ApiResult DownloadAnnouncementFile(ProjectManagementModel.DownloadListTarget _postData)
        {
            return Bll.DownloadAnnouncementFile(_postData);
        }
        protected ActionResult Download(byte[] fileContent, FileTypeEnum fileType, String fileMain)
        {
            String strNow = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            String fileName = $"{fileMain}_{strNow}";

            String mimeContent = "text/plain";
            if (fileType == FileTypeEnum.xls)
            {
                mimeContent = "application/vnd.ms-excel";
                fileName += ".xls";
            }
            else if (fileType == FileTypeEnum.xlsx)
            {
                mimeContent = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                fileName += ".xlsx";
            }
            else if (fileType == FileTypeEnum.csv)
            {
                mimeContent = "text/csv";
                fileName += ".csv";
            }
            else if (fileType == FileTypeEnum.txt)
            {
                mimeContent = "text/plain";
                fileName += ".txt";
            }
            else if (fileType == FileTypeEnum.ods)
            {
                mimeContent = "application/vnd.oasis.opendocument.spreadsheet";
                fileName += ".ods";
            }

            return File(fileContent, mimeContent, fileName);
        }
    }
}