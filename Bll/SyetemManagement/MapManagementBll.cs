using static Cadastral.Bll._baseBll;
using System.Collections.Generic;
using System;
using Cadastral.Dao.SyetemManagement;
using Microsoft.AspNetCore.Hosting;
using Cadastral.ViewModels.SyetemManagement;

namespace Cadastral.Bll.SyetemManagement
{
    public class MapManagementBll : _baseBll
    {
        MapManagementDao Dao;
        public MapManagementBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new MapManagementDao(webHostEnvironment);
        }
        public ApiResult GetMapList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<MapManagementModel.MapItem> md = Dao.GetMapList();
                Result.Data = md;
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
    }
}
