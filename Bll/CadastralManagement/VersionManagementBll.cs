using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Data;
using Cadastral.Dao.VersionManagement;
using Microsoft.AspNetCore.Hosting;

namespace Cadastral.Bll.VersionManagement
{
    public class VersionManagementBll : _baseBll
    {
        VersionManagementDao Dao;
        public VersionManagementBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new VersionManagementDao(webHostEnvironment);
        }
        public ApiResult GetVersionList()
        {
            ApiResult Result = new ApiResult(new object());
            List<PostVersion.ItemVersion> data = Dao.GetVersionList();
            Result.Data = data;

            return Result;
        }
        public ApiResult AddNewVersion(PostVersion.PostAddNewVersion _post)
        {
            ApiResult Result = new ApiResult(new object());
            string state = Dao.AddNewVersion(_post);
            Result = new ApiResult(state);

            return Result;
        }
        public ApiResult DeleteVersion(PostVersion.PostDeleteVersion _post)
        {
            ApiResult Result = new ApiResult(new object());
            string state = Dao.DeleteVersion(_post);
            Result = new ApiResult(state);

            return Result;
        }
    }
}