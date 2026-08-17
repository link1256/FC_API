using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cadastral.Bll.SyetemManagement;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Cadastral.Enums;

namespace Cadastral.Controllers.SyetemManagement
{
    [Route("api/[controller]")]
    public class CustomThemeManagementController : Controller
    {
        CustomThemeManagementBll Bll;
        private readonly IWebHostEnvironment _env;

        public CustomThemeManagementController(IWebHostEnvironment webHostEnvironment)
        {
            _env = webHostEnvironment;
            Bll = new CustomThemeManagementBll(webHostEnvironment);
        }
        // 新增一筆常用查詢
        [AllowAnonymous]
        [HttpPost]
        [Route("InsertNewCustomSearch")]
        public Bll._baseBll.ApiResult InsertNewCustomSearch(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            return Bll.InsertNewCustomSearch(_postData);
        }
        // 編輯一筆常用查詢
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateCustomSearch")]
        public Bll._baseBll.ApiResult UpdateCustomSearch(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            return Bll.UpdateCustomSearch(_postData);
        }
        // 刪除一筆常用查詢
        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteCustomSearch")]
        public Bll._baseBll.ApiResult DeleteCustomSearch(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            return Bll.DeleteCustomSearch(_postData);
        }
        // 取得CustomThemeTable
        [AllowAnonymous]
        [HttpPost]
        [Route("GetCustomThemeTable")]
        public Bll._baseBll.ApiResult GetCustomThemeTable(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            return Bll.GetCustomThemeTable(_postData);
        }
        // 取得目標CustomTheme
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTargetCustomTheme")]
        public Bll._baseBll.ApiResult GetTargetCustomTheme(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            return Bll.GetTargetCustomTheme(_postData);
        }
        // 取得年分DropList
        [AllowAnonymous]
        [HttpPost]
        [Route("GetYearList")]
        public Bll._baseBll.ApiResult GetYearList()
        {
            return Bll.GetYearList();
        }
        // 取得工作站
        [AllowAnonymous]
        [HttpPost]
        [Route("GetWorkShopList")]
        public Bll._baseBll.ApiResult GetWorkShopList(CustomThemeManagementModel.WorkShop _postData)
        {
            return Bll.GetWorkShopList(_postData);
        }
        // 查詢結果
        [AllowAnonymous]
        [HttpPost]
        [Route("GetSearchList")]
        public Bll._baseBll.ApiResult GetSearchList(CustomThemeManagementModel.SearchTheme _postData)
        {
            return Bll.GetSearchList(_postData);
        }
        // 查詢結果地圖-1
        [AllowAnonymous]
        [RequestFormLimits(MultipartBodyLengthLimit = 209715200)]
        [HttpPost]
        [Route("GetMapList")]
        public Bll._baseBll.ApiResult GetMapList([FromForm]CustomThemeManagementModel.PostLandCode _postData)
        {
            return Bll.GetMapList(_postData);
        }
        // 查詢結果地圖-2
        [AllowAnonymous]
        [RequestFormLimits(MultipartBodyLengthLimit = 209715200)]
        [HttpPost]
        [Route("GetSearchMergePolygon")]
        public Bll._baseBll.ApiResult GetSearchMergePolygon(CustomThemeManagementModel.SearchTheme _postData)
        {
            return Bll.GetSearchMergePolygon(_postData);
        }
        // 查詢結果地圖-3
        [AllowAnonymous]
        [RequestFormLimits(MultipartBodyLengthLimit = 209715200)]
        [HttpPost]
        [Route("GetSearchMergePolygon2")]
        public Bll._baseBll.ApiResult GetSearchMergePolygon2(CustomThemeManagementModel.SearchTheme _postData)
        {
            return Bll.GetSearchMergePolygon2(_postData);
        }
        // 取得組合查詢列表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetCustomThemeList")]
        public Bll._baseBll.ApiResult GetCustomThemeList()
        {
            return Bll.GetCustomThemeList();
        }
        // 一般查詢功能-新
        [AllowAnonymous]
        [HttpPost]
        [Route("GetNormalSearch")]
        public Bll._baseBll.ApiResult GetNormalSearch(CustomThemeManagementModel.PostNormalSearch _postData)
        {
            return Bll.GetNormalSearch(_postData);
        }
        // 自訂常用查詢-下拉選單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetStaticParameter")]
        public Bll._baseBll.ApiResult GetStaticParameter()
        {
            return Bll.GetStaticParameter();
        }
        // 自訂常用查詢-新增
        [AllowAnonymous]
        [HttpPost]
        [Route("InsertIntoCustomSearch")]
        public Bll._baseBll.ApiResult InsertIntoCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            return Bll.InsertIntoCustomSearch(_postData);
        }
        // 自訂常用查詢-編輯取得一筆
        [AllowAnonymous]
        [HttpPost]
        [Route("GetEditCustomSearch")]
        public Bll._baseBll.ApiResult GetEditCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            return Bll.GetEditCustomSearch(_postData);
        }
        // 自訂常用查詢-編輯
        [AllowAnonymous]
        [HttpPost]
        [Route("EditToCustomSearch")]
        public Bll._baseBll.ApiResult EditToCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            return Bll.EditToCustomSearch(_postData);
        }
        // 自訂常用查詢-更新狀態
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateCustomStatus")]
        public Bll._baseBll.ApiResult UpdateCustomStatus(CustomThemeManagementModel.CustomDBPost _postData)
        {
            return Bll.UpdateCustomStatus(_postData);
        }
        // 自訂常用查詢-刪除目標
        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteTargetCustomSearch")]
        public Bll._baseBll.ApiResult DeleteTargetCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            return Bll.DeleteTargetCustomSearch(_postData);
        }
        // 組合查詢-下拉選單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetCustomComboList")]
        public Bll._baseBll.ApiResult GetCustomComboList()
        {
            return Bll.GetCustomComboList();
        }
        // 組合查詢-查詢結果
        [AllowAnonymous]
        [HttpPost]
        [Route("GetCustomComboData")]
        public Bll._baseBll.ApiResult GetCustomComboData(CustomThemeManagementModel.CustomDBPost _postData)
        {
            return Bll.GetCustomComboData(_postData);
        }
        // 查詢-匯出EXCEL
        [AllowAnonymous]
        [HttpPost]
        [Route("GetCustomTableExcel")]
        public ActionResult GetCustomTableExcel([FromForm] CustomThemeManagementModel.CustomPivotTable _postData)
        {
            String strMainFile = "查詢結果";
            FileTypeEnum outputType = FileTypeEnum.xlsx;
            if (_postData.ExportType == "ods")
                outputType = FileTypeEnum.ods;

            byte[] content = Bll.GetCustomTableExcel(_postData, strMainFile, outputType);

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
    }
}