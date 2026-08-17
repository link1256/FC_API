using Microsoft.AspNetCore.Mvc;
using Cadastral.Bll.SyetemManagement;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Cadastral.Enums;
using System;

namespace Cadastral.Controllers.SyetemManagement
{
    [Route("api/[controller]")]
    public class LogManagementController : Controller
    {
        LogManagementBll Bll;
        private readonly IWebHostEnvironment _env;

        public LogManagementController(IWebHostEnvironment webHostEnvironment)
        {
            _env = webHostEnvironment;
            Bll = new LogManagementBll(webHostEnvironment);
        }
        // 新增一筆系統操作紀錄
        [AllowAnonymous]
        [HttpPost]
        [Route("AddNewLog")]
        public Bll._baseBll.ApiResult AddNewLog(LogManagementModel.PostLog _postData)
        {
            string remoteip = HttpContext.Connection.RemoteIpAddress.ToString(); // 取得使用者IP
            return Bll.AddNewLog(_postData, remoteip);
        }
        // 新增一筆下載紀錄
        [AllowAnonymous]
        [HttpPost]
        [Route("AddNewDownloadLog")]
        public Bll._baseBll.ApiResult AddNewDownloadLog(LogManagementModel.PostLog _postData)
        {
            string remoteip = HttpContext.Connection.RemoteIpAddress.ToString(); // 取得使用者IP
            return Bll.AddNewDownloadLog(_postData, remoteip);
        }
        // 取得系統操作下拉選單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFunctionList")]
        public Bll._baseBll.ApiResult GetFunctionList(LogManagementModel.LogSearch _postData)
        {
            return Bll.GetFunctionList(_postData);
        }
        // 取得LOG表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetLogList")]
        public Bll._baseBll.ApiResult GetLogList(LogManagementModel.LogSearch _postData)
        {
            return Bll.GetLogList(_postData);
        }
        // 取得DOWNLOAD LOG表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetDownloadLogList")]
        public Bll._baseBll.ApiResult GetDownloadLogList(LogManagementModel.LogSearch _postData)
        {
            return Bll.GetDownloadLogList(_postData);
        }
        // 取得系統操作紀錄EXCEL
        [AllowAnonymous]
        [HttpPost]
        [Route("GetSystemLogExcel")]
        public ActionResult GetSystemLogExcel([FromForm] LogManagementModel.LogSearch _postData)
        {
            String strMainFile = "系統操作紀錄";
            FileTypeEnum outputType = FileTypeEnum.xlsx;
            if (_postData.ExportType == "ods")
                outputType = FileTypeEnum.ods;

            byte[] content = Bll.GetSystemLogExcel(_postData, strMainFile, outputType);

            if (content.Length > 0)
            {
                return Download(content, outputType, strMainFile);
            }
            return null;
        }
        // 取得下載統計紀錄EXCEL
        [AllowAnonymous]
        [HttpPost]
        [Route("GetDownloadLogExcel")]
        public ActionResult GetDownloadLogExcel([FromForm] LogManagementModel.LogSearch _postData)
        {
            String strMainFile = "下載統計紀錄";
            FileTypeEnum outputType = FileTypeEnum.xlsx;
            if (_postData.ExportType == "ods")
                outputType = FileTypeEnum.ods;

            byte[] content = Bll.GetDownloadLogExcel(_postData, strMainFile, outputType);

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