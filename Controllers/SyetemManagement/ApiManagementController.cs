using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cadastral.Bll.SyetemManagement;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace Cadastral.Controllers.SyetemManagement
{
    [Route("api/[controller]")]
    public class ApiManagementController : Controller
    {
        ApiManagementBll Bll;
        private readonly IWebHostEnvironment _env;

        public ApiManagementController(IWebHostEnvironment webHostEnvironment)
        {
            _env = webHostEnvironment;
            Bll = new ApiManagementBll(webHostEnvironment);
        }
        // 取得申請API的伺服器時間/流水號
        [AllowAnonymous]
        [HttpPost]
        [Route("GetApiApplyBase")]
        public Bll._baseBll.ApiResult GetApiApplyBase()
        {
            return Bll.GetApiApplyBase();
        }
        // 申請API
        [AllowAnonymous]
        [HttpPost]
        [Route("ApiApply")]
        public Bll._baseBll.ApiResult ApiApply(ApiManagementModel.ApiApply _postData)
        {
            return Bll.ApiApply(_postData);
        }
        // 取得API審核列表
        [AllowAnonymous]
        [HttpPost]
        [Route("ApiApplyList")]
        public Bll._baseBll.ApiResult ApiApplyList(ApiManagementModel.ApiApplySearch _postData)
        {
            return Bll.ApiApplyList(_postData);
        }
        // 取得選擇審核API的詳細資料
        [AllowAnonymous]
        [HttpPost]
        [Route("ApiApplyItem")]
        public Bll._baseBll.ApiResult ApiApplyItem(ApiManagementModel.ApiApplySearch _postData)
        {
            return Bll.ApiApplyItem(_postData);
        }
        // 取得選擇審核API的詳細資料
        [AllowAnonymous]
        [HttpPost]
        [Route("ReviewApplyApi")]
        public Bll._baseBll.ApiResult ReviewApplyApi(ApiManagementModel.ReviewApplyApi _postData)
        {
            return Bll.ReviewApplyApi(_postData);
        }
        // 更新API State
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdataApiServiceState")]
        public Bll._baseBll.ApiResult UpdataApiServiceState(ApiManagementModel.ReviewApplyApi _postData)
        {
            return Bll.UpdataApiServiceState(_postData);
        }
        // 取得API LIST
        [AllowAnonymous]
        [HttpPost]
        [Route("GetApiList")]
        public Bll._baseBll.ApiResult GetApiList()
        {
            return Bll.GetApiList();
        }
        // API座標查詢功能
        [AllowAnonymous]
        [HttpPost]
        [HttpGet]
        [Route("GetForestManageInfo")]
        public Bll._baseBll.ApiResult GetForestManageInfo(ApiManagementModel.SearchApiPost _postData)
        {
            string remoteip = HttpContext.Connection.RemoteIpAddress.ToString(); // 取得使用者IP
            return Bll.GetForestManageInfo(_postData, remoteip);
        }
    }
}