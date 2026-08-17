using System;
using System.Collections.Generic;
using System.Data;
using Cadastral.Dao.SyetemManagement;
using Cadastral.Enums;
using Microsoft.AspNetCore.Hosting;
using StandardAddress_API.Util;

namespace Cadastral.Bll.SyetemManagement
{
    public class LogManagementBll : _baseBll
    {
        LogManagementDao Dao;
        public LogManagementBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new LogManagementDao(webHostEnvironment);
        }
        public ApiResult AddNewLog(LogManagementModel.PostLog _postData, string remoteip)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                Dao.AddNewLog(_postData, remoteip);
                status = "OK";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = status;

            return Result;
        }
        public ApiResult AddNewDownloadLog(LogManagementModel.PostLog _postData, string remoteip)
        {
            string status = "Error";
            ApiResult Result = new ApiResult(new object());
            try
            {
                Dao.AddNewDownloadLog(_postData, remoteip);
                status = "OK";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = status;

            return Result;
        }
        public ApiResult GetFunctionList(LogManagementModel.LogSearch _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<LogManagementModel.FunctionItem> data = Dao.GetFunctionList(_postData);
                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetLogList(LogManagementModel.LogSearch _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<LogManagementModel.LogItem> data = Dao.GetLogList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetDownloadLogList(LogManagementModel.LogSearch _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<LogManagementModel.DownloadLogItem> data = Dao.GetDownloadLogList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public byte[] GetSystemLogExcel(LogManagementModel.LogSearch _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                List<LogManagementModel.LogItem> d = Dao.GetLogList(_postData);

                DataTable data = new DataTable();
                List<String> columns = new List<String>() {
                    "序號",
                    "使用者名稱",
                    "帳號",
                    "署(分署)名稱",
                    "單位名稱",
                    "角色群組",
                    "功能模組",
                    "操作行為",
                    "IP",
                    "操作時間"
                };

                FromDataTable.CreateTableDefinition(data, "系統操作紀錄", columns);

                foreach (LogManagementModel.LogItem r in d)
                {
                    DataRow tmp = data.NewRow();

                    tmp["序號"] = r.Sid;
                    tmp["使用者名稱"] = r.UserName;
                    tmp["帳號"] = r.Account;
                    tmp["署(分署)名稱"] = r.UnitName;
                    tmp["單位名稱"] = r.DepName;
                    tmp["角色群組"] = r.GroupName;
                    tmp["功能模組"] = r.FunctionName;
                    tmp["操作行為"] = r.Action;
                    tmp["IP"] = r.Ip;
                    tmp["操作時間"] = r.Time;

                    data.Rows.Add(tmp);
                }

                if (data != null)
                {
                    rc = FromDataTable.Export(data, outputType, sheetName);

                    data.Clear();
                    data.Dispose();
                    data = null;
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return rc;
        }
        public byte[] GetDownloadLogExcel(LogManagementModel.LogSearch _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                List<LogManagementModel.DownloadLogItem> d = Dao.GetDownloadLogList(_postData);

                DataTable data = new DataTable();
                List<String> columns = new List<String>() {
                    "序號",
                    "使用者名稱",
                    "署(分署)名稱",
                    "單位名稱",
                    "角色群組",
                    "下載項目",
                    "下載資料類型",
                    "IP",
                    "操作時間"
                };

                FromDataTable.CreateTableDefinition(data, "系統操作紀錄", columns);

                foreach (LogManagementModel.DownloadLogItem r in d)
                {
                    DataRow tmp = data.NewRow();

                    tmp["序號"] = r.Sid;
                    tmp["使用者名稱"] = r.UserName;
                    tmp["署(分署)名稱"] = r.UnitName;
                    tmp["單位名稱"] = r.DepName;
                    tmp["角色群組"] = r.GroupName;
                    tmp["下載項目"] = r.FunctionName;
                    tmp["下載資料類型"] = r.DataType;
                    tmp["IP"] = r.Ip;
                    tmp["操作時間"] = r.Time;

                    data.Rows.Add(tmp);
                }

                if (data != null)
                {
                    rc = FromDataTable.Export(data, outputType, sheetName);

                    data.Clear();
                    data.Dispose();
                    data = null;
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return rc;
        }
    }
}