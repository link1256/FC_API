using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cadastral.Bll.ChangeEvent;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Cadastral.Enums;

namespace Cadastral.Controllers.ChangeEvent
{
    [Route("api/[controller]")]
    public class ChangeEventController : Controller
    {
        ChangeEventBll Bll;
        private readonly IWebHostEnvironment _env;

        public ChangeEventController(IWebHostEnvironment webHostEnvironment)
        {
            _env = webHostEnvironment;
            Bll = new ChangeEventBll(webHostEnvironment);
        }

        // 取得異動列表
        [AllowAnonymous]
        [HttpPost]
        [HttpGet]
        [Route("GetContainerTable")]
        public Bll._baseBll.ApiResult GetContainerTable(ChangeEventModel.PostQueryContainer _postData)
        {
            return Bll.GetContainerTable(_postData);
        }

        // 取得選擇的異動資料
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTargetChangeEventInfo")]
        public Bll._baseBll.ApiResult GetTargetChangeEventInfo(ChangeEventModel.PostFind _postData)
        {
            return Bll.GetTargetChangeEventInfo(_postData);
        }

        // 新增一個異動的資料
        [AllowAnonymous]
        [HttpPost]
        [Route("InsertNewChangeEventInfo")]
        public Bll._baseBll.ApiResult InsertNewChangeEventInfo([FromForm] ChangeEventModel.PostInsertNewChangeInfo _postData, IFormFile[] files)
        {
            return Bll.InsertNewChangeEventInfo(_postData, _env.ContentRootPath);
        }
        // 編輯一個異動資料
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateChangeEventInfo")]
        public Bll._baseBll.ApiResult UpdateChangeEventInfo([FromForm] ChangeEventModel.PostEditChangeInfo _postData, IFormFile[] files)
        {
            return Bll.UpdateChangeEventInfo(_postData, _env.ContentRootPath);
        }
        // 刪除一個異動資料
        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteChangeEventInfo")]
        public Bll._baseBll.ApiResult DeleteChangeEventInfo(ChangeEventModel.PostEditChangeInfo _postData)
        {
            return Bll.DeleteChangeEventInfo(_postData);
        }
        // 送審一個異動資料
        [AllowAnonymous]
        [HttpPost]
        [Route("SentChangeEventInfo")]
        public Bll._baseBll.ApiResult SentChangeEventInfo(ChangeEventModel.PostEditChangeInfo _postData)
        {
            return Bll.SentChangeEventInfo(_postData);
        }
        // 取得林管處選單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetDistList")]
        public Bll._baseBll.ApiResult GetDistList()
        {
            return Bll.GetDistList();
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
        // 新增異動取得國有林事業區列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetChangeForestData")]
        public Bll._baseBll.ApiResult GetChangeForestData(ChangeEventModel.PostGetChangeForestData _postData)
        {
            return Bll.GetChangeForestData(_postData);
        }
        // 新增異動取得保安林列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetChangeProtectionData")]
        public Bll._baseBll.ApiResult GetChangeProtectionData(ChangeEventModel.PostGetChangeProtectionData _postData)
        {
            return Bll.GetChangeProtectionData(_postData);
        }
        // 取得新增編輯資料
        [AllowAnonymous]
        [HttpPost]
        [Route("GetChangeEditData")]
        public Bll._baseBll.ApiResult GetChangeEditData(ChangeEventModel.PostEditDataFind _postData)
        {
            return Bll.GetChangeEditData(_postData);
        }
        // 匯出目標ShpFile
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportTargetShpFile")]
        public Bll._baseBll.ApiResult ExportTargetShpFile(ChangeEventModel.PostExportFile _postData)
        {
            return Bll.ExportTargetShpFile(_postData);
        }
        // 匯出目標KML
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportTargetKml")]
        public Bll._baseBll.ApiResult ExportTargetKml(ChangeEventModel.PostExportFile _postData)
        {
            return Bll.ExportTargetKml(_postData);
        }
        // 取得異動圖資列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetNewChangeMaps")]
        public Bll._baseBll.ApiResult GetNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            return Bll.GetNewChangeMaps(_postData);
        }
        // 新增異動圖資
        [AllowAnonymous]
        [HttpPost]
        [Route("InsertNewChangeMaps")]
        public Bll._baseBll.ApiResult InsertNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            return Bll.InsertNewChangeMaps(_postData);
        }
        // 編輯異動圖資
        [AllowAnonymous]
        [HttpPost]
        [Route("EditNewChangeMaps")]
        public Bll._baseBll.ApiResult EditNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            return Bll.EditNewChangeMaps(_postData);
        }
        // 刪除異動圖資
        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteNewChangeMaps")]
        public Bll._baseBll.ApiResult DeleteNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            return Bll.DeleteNewChangeMaps(_postData);
        }
        // 更新異動圖資
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateNewChangeMaps")]
        public Bll._baseBll.ApiResult UpdateNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            return Bll.UpdateNewChangeMaps(_postData);
        }
        // 還原異動圖資
        [AllowAnonymous]
        [HttpPost]
        [Route("ResetNewChangeMaps")]
        public Bll._baseBll.ApiResult ResetNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            return Bll.ResetNewChangeMaps(_postData);
        }
        // 取得查詢年度
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFindYearList")]
        public Bll._baseBll.ApiResult GetFindYearList()
        {
            return Bll.GetFindYearList();
        }
        // 取得保安林類型
        [AllowAnonymous]
        [HttpPost]
        [Route("GetPfTypeList")]
        public Bll._baseBll.ApiResult GetPfTypeList()
        {
            return Bll.GetPfTypeList();
        }
        // 通過異動
        [AllowAnonymous]
        [HttpPost]
        [Route("SubmitApply")]
        public Bll._baseBll.ApiResult SubmitApply(ChangeEventModel.PostApply _postData)
        {
            return Bll.SubmitApply(_postData);
        }
        // 返還修正
        [AllowAnonymous]
        [HttpPost]
        [Route("RejectApply")]
        public Bll._baseBll.ApiResult RejectApply(ChangeEventModel.PostApply _postData)
        {
            return Bll.RejectApply(_postData);
        }
        // 單筆匯入
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportOneForest")]
        public Bll._baseBll.ApiResult ExportOneForest(ChangeEventModel.PostSearchLandCode _postData)
        {
            return Bll.ExportOneForest(_postData);
        }
        // 批次匯入
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportIsForest")]
        public Bll._baseBll.ApiResult ExportIsForest([FromForm] ChangeEventModel.ExportFile _postData)
        {
            return Bll.ExportIsForest(_postData, _env.ContentRootPath);
        }
        // 取得地籍清單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetChangeLandList")]
        public Bll._baseBll.ApiResult GetChangeLandList(ChangeEventModel.SearchLandList _postData)
        {
            return Bll.GetChangeLandList(_postData);
        }
        // 取得所有圖徵
        [AllowAnonymous]
        [HttpPost]
        [Route("GetChangeLandMaps")]
        public Bll._baseBll.ApiResult GetChangeLandMaps(ChangeEventModel.SearchLandList _postData)
        {
            return Bll.GetChangeLandMaps(_postData);
        }
        // 上傳異動的圖徵
        [AllowAnonymous]
        [HttpPost]
        [Route("UploadTargetLandList")]
        public Bll._baseBll.ApiResult UploadTargetLandList(ChangeEventModel.UploadGeo _postData)
        {
            return Bll.UploadTargetLandList(_postData);
        }
        // 取得上傳後的圖徵
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTargetLandMap")]
        public Bll._baseBll.ApiResult GetTargetLandMap(ChangeEventModel.UploadGeo _postData)
        {
            return Bll.GetTargetLandMap(_postData);
        }
        // 取得要加入的圖徵
        [AllowAnonymous]
        [HttpPost]
        [Route("GetBaseQueryMap")]
        public Bll._baseBll.ApiResult GetBaseQueryMap(ChangeEventModel.PostBaseQuery _postData)
        {
            return Bll.GetBaseQueryMap(_postData);
        }
        // 選擇刪除的比數
        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteLandList")]
        public Bll._baseBll.ApiResult DeleteLandList(ChangeEventModel.PostBaseQuery _postData)
        {
            return Bll.DeleteLandList(_postData);
        }
        // 取得圖徵異動
        [AllowAnonymous]
        [HttpPost]
        [Route("GetChangeSearchList")]
        public Bll._baseBll.ApiResult GetChangeSearchList(ChangeEventModel.PostSearchQuery _postData)
        {
            return Bll.GetChangeSearchList(_postData);
        }
        // 取得圖徵異動EXCEL
        [AllowAnonymous]
        [HttpPost]
        [Route("GetChangeSearchListExcel")]
        public ActionResult GetChangeSearchListExcel([FromForm] ChangeEventModel.PostSearchQuery _postData)
        {
            String strMainFile = "圖徵異動列表";
            FileTypeEnum outputType = FileTypeEnum.xlsx;

            byte[] content = Bll.GetChangeSearchListExcel(_postData, strMainFile, outputType);

            if (content.Length > 0)
            {
                return Download(content, outputType, strMainFile);
            }
            return null;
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
        // 取消異動
        [AllowAnonymous]
        [HttpPost]
        [Route("CancelChangeEvnet")]
        public Bll._baseBll.ApiResult CancelChangeEvnet(ChangeEventModel.CancelPost _postData)
        {
            return Bll.CancelChangeEvnet(_postData);
        }
        // 取得整筆移出的面積
        [AllowAnonymous]
        [HttpPost]
        [Route("GetAreaHa")]
        public Bll._baseBll.ApiResult GetAreaHa(ChangeEventModel.PostSearchLandCode _postData)
        {
            return Bll.GetAreaHa(_postData);
        }
        // 取得異動資料
        [AllowAnonymous]
        [HttpPost]
        [Route("GetChangeData")]
        public Bll._baseBll.ApiResult GetChangeData(ChangeEventModel.PostSearchQuery _postData)
        {
            return Bll.GetChangeData(_postData);
        }
        // 匯出SHP
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportAssShp")]
        public Bll._baseBll.ApiResult ExportAssShp(ChangeEventModel.SearchLandList _postData)
        {
            return Bll.ExportAssShp(_postData);
        }
        // 匯出EXCEL
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportAssExcel")]
        public ActionResult ExportAssExcel(ChangeEventModel.SearchLandList _postData)
        {
            String strMainFile = _postData.FileName + "_解編地籍清冊";
            FileTypeEnum outputType = FileTypeEnum.xlsx;

            byte[] content = Bll.ExportAssExcel(_postData, strMainFile, outputType);

            if (content.Length > 0)
            {
                return Download(content, outputType, strMainFile);
            }
            return null;
        }
    }
}