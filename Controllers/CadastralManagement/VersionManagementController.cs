using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cadastral.Bll.VersionManagement;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;

namespace Cadastral.Controllers.VersionManagement
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    public class VersionManagementController : Controller
    {
        VersionManagementBll Bll;
        public VersionManagementController(IWebHostEnvironment webHostEnvironment)
        {
            Bll = new VersionManagementBll(webHostEnvironment);
        }

        //取得列表
        [HttpGet]
        [Route("GetVersionList")]
        public Bll._baseBll.ApiResult GetVersionList()
        {
            return Bll.GetVersionList();
        }
        //新增新版次
        [HttpPost]
        [Route("AddNewVersion")]
        public Bll._baseBll.ApiResult AddNewVersion(PostVersion.PostAddNewVersion _postData)
        {
            return Bll.AddNewVersion(_postData);
        }
        //刪除版次
        [HttpPost]
        [Route("DeleteVersion")]
        public Bll._baseBll.ApiResult DeleteVersion(PostVersion.PostDeleteVersion _postData)
        {
            return Bll.DeleteVersion(_postData);
        }
    }
}
