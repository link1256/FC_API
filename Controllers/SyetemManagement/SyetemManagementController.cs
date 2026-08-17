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
    public class SyetemManagementController : Controller
    {
        SyetemManagementBll Bll;
        private readonly IWebHostEnvironment _env;

        public SyetemManagementController(IWebHostEnvironment webHostEnvironment)
        {
            _env = webHostEnvironment;
            Bll = new SyetemManagementBll(webHostEnvironment);
        }
        // 取得使用者管理資料表
        [AllowAnonymous]
        [HttpPost]
        [Route("GetAccountList")]
        public Bll._baseBll.ApiResult GetAccountList(SyetemManagementModel.AccountSearch _postData)
        {
            return Bll.GetAccountList(_postData);
        }
        // 取得權限群組
        [AllowAnonymous]
        [HttpPost]
        [Route("GetGroupList")]
        public Bll._baseBll.ApiResult GetGroupList(SyetemManagementModel.AccountSearch _postData)
        {
            return Bll.GetGroupList(_postData);
        }
        // 取得對象使用者資料
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTargetAccount")]
        public Bll._baseBll.ApiResult GetTargetAccount(SyetemManagementModel.AccountSearch _postData)
        {
            return Bll.GetTargetAccount(_postData);
        }
        // 更新使用者狀態
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateAccountStatus")]
        public Bll._baseBll.ApiResult UpdateAccountStatus(SyetemManagementModel.AccountItem _postData)
        {
            return Bll.UpdateAccountStatus(_postData);
        }
        // 新增使用者
        [AllowAnonymous]
        [HttpPost]
        [Route("InsertAccount")]
        public Bll._baseBll.ApiResult InsertAccount(SyetemManagementModel.AccountInfo _postData)
        {
            return Bll.InsertAccount(_postData);
        }
        // 編輯使用者
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateAccount")]
        public Bll._baseBll.ApiResult UpdateAccount(SyetemManagementModel.AccountInfo _postData)
        {
            string remoteip = HttpContext.Connection.RemoteIpAddress.ToString(); // 取得使用者IP
            return Bll.UpdateAccount(_postData, remoteip);
        }
        // 取得功能Tree
        [AllowAnonymous]
        [HttpPost]
        [Route("GetFunctionList")]
        public Bll._baseBll.ApiResult GetFunctionList()
        {
            return Bll.GetFunctionList();
        }
        // 取得權限表單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetGroupAccessList")]
        public Bll._baseBll.ApiResult GetGroupAccessList(SyetemManagementModel.GroupAccessSerach _postData)
        {
            return Bll.GetGroupAccessList(_postData);
        }
        // 新增一筆Group
        [AllowAnonymous]
        [HttpPost]
        [Route("InsertNewGroup")]
        public Bll._baseBll.ApiResult InsertNewGroup(SyetemManagementModel.PostGroup _postData)
        {
            return Bll.InsertNewGroup(_postData);
        }
        // 刪除Group
        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteGroup")]
        public Bll._baseBll.ApiResult DeleteGroup(SyetemManagementModel.GroupAccess _postData)
        {
            return Bll.DeleteGroup(_postData);
        }
        // GroupEdit更新
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateGroup")]
        public Bll._baseBll.ApiResult UpdateGroup(SyetemManagementModel.PostGroup _postData)
        {
            return Bll.UpdateGroup(_postData);
        }
        // 取得目標GroupUser
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTargetGroupUser")]
        public Bll._baseBll.ApiResult GetTargetGroupUser(SyetemManagementModel.PostGroupUser _postData)
        {
            return Bll.GetTargetGroupUser(_postData);
        }
        // 更新GroupUser
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateUserGroup")]
        public Bll._baseBll.ApiResult UpdateUserGroup(SyetemManagementModel.PostUpdateGroupUser _postData)
        {
            return Bll.UpdateUserGroup(_postData);
        }
        // 檔案管理-新增檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("AnnFileInsert")]
        public Bll._baseBll.ApiResult AnnFileInsert([FromForm] SyetemManagementModel.PostAnnFiles _postData)
        {
            return Bll.AnnFileInsert(_postData);
        }
        // 檔案管理-取得目標
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTargetAnnFile")]
        public Bll._baseBll.ApiResult GetTargetAnnFile(SyetemManagementModel.PostAnnFiles _postData)
        {
            return Bll.GetTargetAnnFile(_postData);
        }
        // 檔案管理-編輯檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("AnnFileEdit")]
        public Bll._baseBll.ApiResult AnnFileEdit([FromForm] SyetemManagementModel.PostAnnFiles _postData)
        {
            return Bll.AnnFileEdit(_postData);
        }
        // 檔案管理-編輯檔案
        [AllowAnonymous]
        [HttpPost]
        [Route("AnnFileDelete")]
        public Bll._baseBll.ApiResult AnnFileDelete(SyetemManagementModel.PostAnnFiles _postData)
        {
            return Bll.AnnFileDelete(_postData);
        }
        // 公告管理-公告清單
        [AllowAnonymous]
        [HttpPost]
        [Route("GetAnnounList")]
        public Bll._baseBll.ApiResult GetAnnounList()
        {
            return Bll.GetAnnounList();
        }
        // 公告管理-公告顯示
        [AllowAnonymous]
        [HttpPost]
        [Route("GetAnnounShowList")]
        public Bll._baseBll.ApiResult GetAnnounShowList()
        {
            return Bll.GetAnnounShowList();
        }
        // 公告管理-取得目標
        [AllowAnonymous]
        [HttpPost]
        [Route("GetTargetAnnoun")]
        public Bll._baseBll.ApiResult GetTargetAnnoun(SyetemManagementModel.PostAnnFiles _postData)
        {
            return Bll.GetTargetAnnoun(_postData);
        }
        // 公告管理-新增公告
        [AllowAnonymous]
        [HttpPost]
        [Route("AnnounInsert")]
        public Bll._baseBll.ApiResult AnnounInsert(SyetemManagementModel.PostAnnFiles _postData)
        {
            return Bll.AnnounInsert(_postData);
        }
        // 公告管理-編輯公告
        [AllowAnonymous]
        [HttpPost]
        [Route("AnnounEdit")]
        public Bll._baseBll.ApiResult AnnounEdit(SyetemManagementModel.PostAnnFiles _postData)
        {
            return Bll.AnnounEdit(_postData);
        }
        // 公告管理-刪除公告
        [AllowAnonymous]
        [HttpPost]
        [Route("AnnounDelete")]
        public Bll._baseBll.ApiResult AnnounDelete(SyetemManagementModel.PostAnnFiles _postData)
        {
            return Bll.AnnounDelete(_postData);
        }
    }
}