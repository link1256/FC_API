using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cadastral.Bll.Centimeter;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Cadastral.Enums;

namespace Cadastral.Controllers.CentimeterController
{
    [Route("api/[controller]")]
    public class CentimeterController : Controller
    {
        CentimeterBll Bll;
        private readonly IWebHostEnvironment _env;

        public CentimeterController(IWebHostEnvironment webHostEnvironment)
        {
            _env = webHostEnvironment;
            Bll = new CentimeterBll(webHostEnvironment);
        }
        // 取得關聯圖層
        [AllowAnonymous]
        [HttpPost]
        [Route("GetAssociateOptionMaps")]
        public Bll._baseBll.ApiResult GetAssociateOptionMaps(CentimeterModel.PostSearchList _postData)
        {
            return Bll.GetAssociateOptionMaps(_postData);
        }
        // 取得選擇的圖徵資料
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTargetLandInfo")]
        public Bll._baseBll.ApiResult GetTargetLandInfo(CentimeterModel.PostSearchTarget _postData)
        {
            return Bll.GetTargetLandInfo(_postData);
        }
        // 編輯選擇的地籍資料
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateLandInfo")]
        public Bll._baseBll.ApiResult UpdateLandInfo(CentimeterModel.PostUpdateTarget _postData)
        {
            return Bll.UpdateLandInfo(_postData);
        }
        // 取得釐整紀錄表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetCentimeterRecordList")]
        public Bll._baseBll.ApiResult GetCentimeterRecordList(CentimeterModel.PostRecordSearch _postData)
        {
            return Bll.GetCentimeterRecordList(_postData);
        }
        // 取得TOPFM圖層
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTopFMOptionMaps")]
        public Bll._baseBll.ApiResult GetTopFMOptionMaps(CentimeterModel.PostFMSearch _postData)
        {
            return Bll.GetTopFMOptionMaps(_postData);
        }
        // 取得釐整紀錄表EXCEL
        [AllowAnonymous]
        [HttpPost]
        [Route("GetChangeSearchListExcel")]
        public ActionResult GetChangeSearchListExcel([FromForm] CentimeterModel.PostRecordSearch _postData)
        {
            String strMainFile = "釐整紀錄列表";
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
    }
}