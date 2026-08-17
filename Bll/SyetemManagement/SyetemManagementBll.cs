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
using static Cadastral.SyetemManagementModel;

namespace Cadastral.Bll.SyetemManagement
{
    public class SyetemManagementBll : _baseBll
    {
        SyetemManagementDao Dao;
        public SyetemManagementBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new SyetemManagementDao(webHostEnvironment);
        }
        public ApiResult GetAccountList(SyetemManagementModel.AccountSearch _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<SyetemManagementModel.AccountItem> md = Dao.GetAccountList(_postData);
                List<SyetemManagementModel.GroupItem> gi = Dao.GetGroupList(_postData);
                List<SyetemManagementModel.DeptItem> di = Dao.GetDeptList(_postData);

                SyetemManagementModel.UserManage data = new SyetemManagementModel.UserManage();
                data.Accounts = md;
                data.Groups = gi;
                data.Depts = di;

                Result.Data = data;
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        public ApiResult GetGroupList(SyetemManagementModel.AccountSearch _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<SyetemManagementModel.GroupItem> gi = Dao.GetGroupList(_postData);

                Result.Data = gi;
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        public ApiResult GetTargetAccount(SyetemManagementModel.AccountSearch _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                SyetemManagementModel.AccountInfo data = Dao.GetTargetAccount(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
            }

            return Result;
        }
        public ApiResult UpdateAccountStatus(SyetemManagementModel.AccountItem _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                Dao.UpdateAccountStatus(_postData);
                status = "OK";
            }
            catch (Exception ex)
            {

            }

            Result.Data = status;

            return Result;
        }
        public ApiResult InsertAccount(SyetemManagementModel.AccountInfo _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                Dao.InsertAccount(_postData);
                status = "OK";
            }
            catch (Exception ex)
            {

            }

            Result.Data = status;

            return Result;
        }
        public ApiResult UpdateAccount(SyetemManagementModel.AccountInfo _postData, string remoteip)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                Dao.UpdateAccount(_postData, remoteip);
                status = "OK";
            }
            catch (Exception ex)
            {

            }

            Result.Data = status;

            return Result;
        }
        public ApiResult GetFunctionList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<SyetemManagementModel.FunctionItem> data = Dao.GetFunctionList();

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult GetGroupAccessList(SyetemManagementModel.GroupAccessSerach _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<SyetemManagementModel.GroupAccess> data = Dao.GetGroupAccessList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult InsertNewGroup(SyetemManagementModel.PostGroup _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                Dao.InsertNewGroup(_postData);

                status = "OK";
            }
            catch (Exception ex)
            {

            }
            Result.Data = status;

            return Result;
        }
        public ApiResult DeleteGroup(SyetemManagementModel.GroupAccess _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                Dao.DeleteGroup(_postData);

                status = "OK";
            }
            catch (Exception ex)
            {

            }
            Result.Data = status;

            return Result;
        }
        public ApiResult UpdateGroup(SyetemManagementModel.PostGroup _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                Dao.UpdateGroup(_postData);

                status = "OK";
            }
            catch (Exception ex)
            {

            }
            Result.Data = status;

            return Result;
        }
        public ApiResult GetTargetGroupUser(SyetemManagementModel.PostGroupUser _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<SyetemManagementModel.GroupUser> data = Dao.GetTargetGroupUser(_postData);
                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult UpdateUserGroup(SyetemManagementModel.PostUpdateGroupUser _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                Dao.UpdateUserGroup(_postData);
                status = "OK";
            }
            catch (Exception ex)
            {

            }
            Result.Data = status;

            return Result;
        }
        public ApiResult AnnFileInsert(SyetemManagementModel.PostAnnFiles _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                bool t = Dao.AnnFileInsert(_postData);

                if (t == true)
                    status = "OK";
            }
            catch (Exception ex)
            {

            }
            Result.Data = status;

            return Result;
        }
        public ApiResult GetTargetAnnFile(SyetemManagementModel.PostAnnFiles _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                SyetemManagementModel.EditAnnFiles data = Dao.GetTargetAnnFile(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult AnnFileEdit(SyetemManagementModel.PostAnnFiles _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                bool t = Dao.AnnFileEdit(_postData);

                if (t == true)
                    status = "OK";
            }
            catch (Exception ex)
            {

            }
            Result.Data = status;

            return Result;
        }
        public ApiResult AnnFileDelete(SyetemManagementModel.PostAnnFiles _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                bool t = Dao.AnnFileDelete(_postData);

                if (t == true)
                    status = "OK";
            }
            catch (Exception ex)
            {

            }
            Result.Data = status;

            return Result;
        }
        public ApiResult GetAnnounList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<SyetemManagementModel.AnnounItem> data = Dao.GetAnnounList();

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult GetAnnounShowList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<SyetemManagementModel.AnnounItem> data = Dao.GetAnnounShowList();

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult GetTargetAnnoun(SyetemManagementModel.PostAnnFiles _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                SyetemManagementModel.AnnounItem data = Dao.GetTargetAnnoun(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult AnnounInsert(SyetemManagementModel.PostAnnFiles _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                bool t = Dao.AnnounInsert(_postData);

                if (t == true)
                    status = "OK";
            }
            catch (Exception ex)
            {

            }

            Result.Data = status;

            return Result;
        }
        public ApiResult AnnounEdit(SyetemManagementModel.PostAnnFiles _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                bool t = Dao.AnnounEdit(_postData);

                if (t == true)
                    status = "OK";
            }
            catch (Exception ex)
            {

            }

            Result.Data = status;

            return Result;
        }
        public ApiResult AnnounDelete(SyetemManagementModel.PostAnnFiles _postData)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                bool t = Dao.AnnounDelete(_postData);

                if (t == true)
                    status = "OK";
            }
            catch (Exception ex)
            {

            }

            Result.Data = status;

            return Result;
        }
    }
}