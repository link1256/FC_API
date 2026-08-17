using System;
using System.Collections.Generic;
using Cadastral.Dao.SyetemManagement;
using Microsoft.AspNetCore.Hosting;
using GeoAPI.Geometries;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using NetTopologySuite.IO.KML;
using System.IO;
using Microsoft.Extensions.Configuration;
using System.IO.Compression;
using System.Text;

namespace Cadastral.Bll.SyetemManagement
{
    public class ApiManagementBll : _baseBll
    {
        ApiManagementDao Dao;
        public ApiManagementBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new ApiManagementDao(webHostEnvironment);
        }
        public ApiResult GetApiApplyBase()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                ApiManagementModel.ApiBase data = new ApiManagementModel.ApiBase();

                DateTime date = DateTime.Now;

                data.ApplyTime = date.ToString("yyyy/MM/dd hh:mm");
                data.ApplyGid = date.ToString("yyyyMMddhhmmssfff");

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult ApiApply(ApiManagementModel.ApiApply _postData)
        {
            string status = "ERROR";
            ApiResult Result = new ApiResult(new object());
            try
            {
                bool check = Dao.CheckDomainRepeat(_postData);

                if (check == true)
                {
                    status = "IPISREPEAT";
                }
                else
                {
                    int idx = Dao.ApiApply(_postData);

                    if (idx > 0) status = "OK";
                }
            }
            catch (Exception ex)
            {

            }

            Result.Data = status;

            return Result;
        }
        public ApiResult ApiApplyList(ApiManagementModel.ApiApplySearch _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<ApiManagementModel.ApiListItem> data = Dao.ApiApplyList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult ApiApplyItem(ApiManagementModel.ApiApplySearch _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                ApiManagementModel.ApplyItem data = Dao.ApiApplyItem(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult ReviewApplyApi(ApiManagementModel.ReviewApplyApi _postData)
        {
            string status = "ERROR";
            ApiResult Result = new ApiResult(new object());

            try
            {
                int t = Dao.ReviewApplyApi(_postData);

                if (t > 0) status = "OK";
            }
            catch (Exception ex)
            {

            }

            Result.Data = status;

            return Result;
        }
        public ApiResult UpdataApiServiceState(ApiManagementModel.ReviewApplyApi _postData)
        {
            string status = "ERROR";
            ApiResult Result = new ApiResult(new object());

            try
            {
                int t = Dao.UpdataApiServiceState(_postData);

                if (t > 0) status = "OK";
            }
            catch (Exception ex)
            {

            }

            Result.Data = status;

            return Result;
        }
        public ApiResult GetForestManageInfo(ApiManagementModel.SearchApiPost _postData, string remoteip)
        {
            string status = "ERROR";
            ApiResult Result = new ApiResult(new object());

            try
            {
                bool check = Dao.CheckLegality(remoteip, "1");

                if (check == true)
                {
                    List<ApiManagementModel.SearchApiResultItem> t = Dao.GetForestManageInfo(_postData);
                    Result.Data = t;
                }
                else
                {
                    Result.Message = "您沒有權限使用API.";
                }
            }
            catch (Exception ex)
            {
                Result.Data = status;
            }

            return Result;
        }
        public ApiResult GetApiList()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<ApiManagementModel.ApiUseListItem> t = Dao.GetApiList();

                Result.Data = t;
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
    }
}