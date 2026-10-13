using Cadastral.Bll.InfoOverView;
using Cadastral.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cadastral.Controllers.InfoOverView
{
    [Route("api/[controller]")]
    public class InfoOverViewController : Controller
    {
        InfoOverViewBll Bll;
        private readonly IWebHostEnvironment _env;
        public InfoOverViewController(IWebHostEnvironment webHostEnvironment)
        {
            Bll = new InfoOverViewBll(webHostEnvironment);
            _env = webHostEnvironment;
        }
        // 取得縣市
        [AllowAnonymous]
        [HttpPost]
        [Route("GetCountyList")]
        public Bll._baseBll.ApiResult GetCountyList()
        {
            return Bll.GetCountyList();
        }
        // 取得鄉鎮
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTownList")]
        public Bll._baseBll.ApiResult GetTownList(InfoOverViewModel.PostQuery _postdata)
        {
            return Bll.GetTownList(_postdata);
        }
        // 取得地段
        [AllowAnonymous]
        [HttpPost]
        [Route("GetLandList")]
        public Bll._baseBll.ApiResult GetLandList(InfoOverViewModel.PostQuery _postdata)
        {
            return Bll.GetLandList(_postdata);
        }
        // 查詢地籍
        [AllowAnonymous]
        [HttpPost]
        [Route("QueryLandList")]
        public Bll._baseBll.ApiResult QueryLandList(InfoOverViewModel.PostQuery _postdata)
        {
            return Bll.QueryLandList(_postdata);
        }
        // 查詢地籍-檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("QueryLandListFromFile")]
        public Bll._baseBll.ApiResult QueryLandListFromFile(IFormFile[] files)
        {
            return Bll.QueryLandListFromFile(files, _env.ContentRootPath);
        }
        // 查詢表格
        [AllowAnonymous]
        [HttpPost]
        [Route("QueryTargetLand")]
        public Bll._baseBll.ApiResult QueryTargetLand(InfoOverViewModel.PostQuery _postdata)
        {
            return Bll.QueryTargetLand(_postdata);
        }
        // 下載SHP圖徵
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadQueryShp")]
        public Bll._baseBll.ApiResult DownloadQueryShp(InfoOverViewModel.WktsToShp _postdata)
        {
            return Bll.DownloadQueryShp(_postdata);
        }
        // 下載關聯地籍
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadAssociateOptionMaps")]
        public Bll._baseBll.ApiResult DownloadAssociateOptionMaps(InfoOverViewModel.PostAssociateOption _postData)
        {
            return Bll.DownloadAssociateOptionMaps(_postData);
        }
        // 輸出Associate Merge後的SHP
        [AllowAnonymous]
        [HttpPost]
        [Route("GetMergeAssociateLandMaps")]
        public Bll._baseBll.ApiResult GetMergeAssociateLandMaps(InfoOverViewModel.PostQuery _postdata)
        {
            return Bll.GetMergeAssociateLandMaps(_postdata);
        }
        // 取得所有權部資料
        [AllowAnonymous]
        [HttpPost]
        [Route("GetOwnerData")]
        public String GetOwnerData(InfoOverViewModel.PostOwner _postdata)
        {
            return Bll.GetOwnerData(_postdata);
        }
        // 取得移轉歷程
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTransOwnerData")]
        public String GetTransOwnerData(InfoOverViewModel.PostOwner _postdata)
        {
            return Bll.GetTransOwnerData(_postdata);
        }
        // 取得管理機關名稱
        [AllowAnonymous]
        [HttpPost]
        [Route("GetPublicLandQuery")]
        public String GetPublicLandQuery(InfoOverViewModel.PostOwner _postdata)
        {
            return Bll.GetPublicLandQuery(_postdata);
        }
        // 取得權利人類別
        [AllowAnonymous]
        [HttpPost]
        [Route("GetQueryObligeeType")]
        public String GetQueryObligeeType()
        {
            return Bll.GetQueryObligeeType();
        }
        // 取得權利範圍類別代碼
        [AllowAnonymous]
        [HttpPost]
        [Route("GetQueryRights")]
        public String GetQueryRights()
        {
            return Bll.GetQueryRights();
        }
        // 取得登記原因代碼
        [AllowAnonymous]
        [HttpPost]
        [Route("GetQueryReason")]
        public String GetQueryReason()
        {
            return Bll.GetQueryReason();
        }
        // 取得FM_C_OTHER_TYPE
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportSecShp")]
        public Bll._baseBll.ApiResult ExportSecShp(InfoOverViewModel.PostQuery _postdata)
        {
            return Bll.ExportSecShp(_postdata);
        }
        // 取得FM_C_OTHER_TYPE
        [AllowAnonymous]
        [HttpPost]
        [Route("ExportSearchShp")]
        [RequestFormLimits(ValueCountLimit = 100000)]
        public async Task<Bll._baseBll.ApiResult> ExportSearchShp()
        {
            InfoOverViewModel.PostQuery2 postdata;
            try
            {
                if (Request.HasJsonContentType())
                {
                    postdata = await Request.ReadFromJsonAsync<InfoOverViewModel.PostQuery2>();
                }
                else if (Request.HasFormContentType)
                {
                    // 相容瀏覽器快取的舊版 jQuery：sid[]=...，以及 traditional: true 的 sid=...。
                    // 直接讀取表單，避免 MVC 集合繫結預設的 1024 筆限制。
                    var form = await Request.ReadFormAsync();
                    var ids = form["sid[]"].Concat(form["sid"]).ToArray();
                    postdata = new InfoOverViewModel.PostQuery2
                    {
                        Sid = ids,
                        FileName = form["FileName"].FirstOrDefault(),
                        ShpName = form["ShpName"].FirstOrDefault()
                    };
                }
                else
                {
                    return new Bll._baseBll.ApiResult(415, "請使用 JSON 或表單傳送查詢結果。");
                }
            }
            catch (JsonException)
            {
                return new Bll._baseBll.ApiResult(400, "查詢結果格式有誤，請重新查詢後再匯出。");
            }
            catch (InvalidDataException)
            {
                return new Bll._baseBll.ApiResult(400, "查詢結果格式有誤，請重新查詢後再匯出。");
            }

            return Bll.ExportSearchShp(postdata);
        }
        // 取得FM_C_OTHER_TYPE
        [AllowAnonymous]
        [HttpPost]
        [Route("GetLastVersion")]
        public Bll._baseBll.ApiResult GetLastVersion()
        {
            return Bll.GetLastVersion();
        }
        // 取得FC_C_ZONING
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFcZoning")]
        public Bll._baseBll.ApiResult GetFcZoning()
        {
            return Bll.GetFcZoning();
        }
        // 取得FC_NOTIFICATION_LIST
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFcNotificationList")]
        public Bll._baseBll.ApiResult GetFcNotificationList(InfoOverViewModel.PostFcNotification _postdata)
        {
            return Bll.GetFcNotificationList(_postdata);
        }
        // INSERT FcNotificationItem
        [AllowAnonymous]
        [HttpPost]
        [Route("AddNewFcNotificationItem")]
        public Bll._baseBll.ApiResult AddNewFcNotificationItem(InfoOverViewModel.FcNotificationItem _postdata)
        {
            return Bll.AddNewFcNotificationItem(_postdata);
        }
        // EDIT EditFcNotificationItem
        [AllowAnonymous]
        [HttpPost]
        [Route("EditFcNotificationItem")]
        public Bll._baseBll.ApiResult EditFcNotificationItem(InfoOverViewModel.FcNotificationItem _postdata)
        {
            return Bll.EditFcNotificationItem(_postdata);
        }
        // EDIT DeleteFcNotificationItem
        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteFcNotificationItem")]
        public Bll._baseBll.ApiResult DeleteFcNotificationItem(InfoOverViewModel.FcNotificationItem _postdata)
        {
            return Bll.DeleteFcNotificationItem(_postdata);
        }
        // 全國地籍範圍上傳
        [AllowAnonymous]
        [HttpPost]
        [Route("UploadFMLandArea")]
        public Bll._baseBll.ApiResult UploadFMLandArea([FromForm] InfoOverViewModel.PostUploadFMProtectionTest _postData, IFormFile[] files)
        {
            return Bll.UploadFMLandArea(_postData, _env.ContentRootPath);
        }
        // 查詢地籍範圍上傳
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFMLandArea")]
        public Bll._baseBll.ApiResult GetFMLandArea(InfoOverViewModel.PostFMProtectionLand _postData)
        {
            return Bll.GetFMLandArea(_postData);
        }
        // 下載關聯地籍CSV
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadFMLandCSV")]
        public ActionResult DownloadFMLandCSV([FromForm] InfoOverViewModel.PostFMProtectionLand _postData)
        {
            String strMainFile = "關聯地籍";
            FileTypeEnum outputType = FileTypeEnum.csv;

            byte[] content = Bll.DownloadFMLandCSV(_postData, strMainFile, outputType);

            if (content.Length > 0)
            {
                return Download(content, outputType, strMainFile);
            }
            return null;
        }
        // 下載關聯地籍SHP
        [AllowAnonymous]
        [HttpPost]
        [Route("DownloadFMLandSHP")]
        public Bll._baseBll.ApiResult DownloadFMLandSHP(InfoOverViewModel.PostFMProtectionLand _postData)
        {
            return Bll.DownloadFMLandSHP(_postData);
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
