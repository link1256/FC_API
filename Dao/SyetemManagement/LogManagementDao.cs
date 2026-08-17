using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;

namespace Cadastral.Dao.SyetemManagement
{
    public class LogManagementDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public LogManagementDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public bool AddNewLog(LogManagementModel.PostLog _postData, string remoteip)
        {
            bool status = false;

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    INSERT INTO [LOG_LIST] ([USER_ID], [DEP_NAME], [GROUP_ID], [FUNCTION_ID], [IP], [CREATE_TIME])
                    VALUES (@USER_ID, @DEP_NAME, @GROUP_ID, (SELECT [SID] FROM [SYS_FUNCTION] WHERE [MODEL]=@MODEL AND [SUB_CLASS]=@SUB_CLASS AND [BUTTON_NAME]=@BUTTON_NAME), @IP, GETDATE()) 
                ";

                UserAccountInfo.UserInfo user = GetUserAccount();

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@USER_ID", user.Sid));
                p.Add(new SqlParameter("@DEP_NAME", user.DepName));
                p.Add(new SqlParameter("@GROUP_ID", user.GroupId));
                p.Add(new SqlParameter("@MODEL", _postData.Model));
                p.Add(new SqlParameter("@SUB_CLASS", _postData.SubClass));
                p.Add(new SqlParameter("@BUTTON_NAME", _postData.ButtomName));
                p.Add(new SqlParameter("@IP", remoteip));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool AddNewDownloadLog(LogManagementModel.PostLog _postData, string remoteip)
        {
            bool status = false;
            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    INSERT INTO [LOG_DOWNLOAD] ([USER_ID], [DEP_NAME], [GROUP_ID], [DOWNLOAD_ITEM], [DATA_TYPE], [IP], [SUB_TITLE], [CREATE_TIME])
                    VALUES (@USER_ID, @DEP_NAME, @GROUP_ID, (SELECT [SID] FROM [SYS_FUNCTION] WHERE [MODEL]=@MODEL AND [SUB_CLASS]=@SUB_CLASS AND [BUTTON_NAME]=@BUTTON_NAME), @DATA_TYPE, @IP, @SUB_TITLE, GETDATE()) 
                ";

                UserAccountInfo.UserInfo user = GetUserAccount();

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@USER_ID", user.Sid));
                p.Add(new SqlParameter("@DEP_NAME", user.DepName));
                p.Add(new SqlParameter("@GROUP_ID", user.GroupId));
                p.Add(new SqlParameter("@MODEL", _postData.Model));
                p.Add(new SqlParameter("@SUB_CLASS", _postData.SubClass));
                p.Add(new SqlParameter("@BUTTON_NAME", "資料下載"));
                p.Add(new SqlParameter("@DATA_TYPE", _postData.DataType));
                p.Add(new SqlParameter("@IP", remoteip));

                if (_postData.SubTitle != null)
                    p.Add(new SqlParameter("@SUB_TITLE", _postData.SubTitle));
                else
                    p.Add(new SqlParameter("@SUB_TITLE", DBNull.Value));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public List<LogManagementModel.FunctionItem> GetFunctionList(LogManagementModel.LogSearch _postData)
        {
            List<LogManagementModel.FunctionItem> data = new List<LogManagementModel.FunctionItem>();

            try
            {
                string strSQL = @"
                    SELECT * FROM [SYS_FUNCTION] 
                ";

                if (_postData.IsDownload != null) //是資料下載
                {
                    strSQL += @" WHERE [BUTTON_NAME] = '資料下載' ";
                }
                else
                {
                    strSQL += @" WHERE [BUTTON_NAME] is not null ";
                }

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    LogManagementModel.FunctionItem tmp = new LogManagementModel.FunctionItem();
                    tmp.Sid = r["SID"].ToString();
                    tmp.Modal = r["MODEL"].ToString();
                    tmp.Sub = r["SUB_CLASS"].ToString();
                    tmp.Buttom = r["BUTTON_NAME"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<LogManagementModel.LogItem> GetLogList(LogManagementModel.LogSearch _postData)
        {
            List<LogManagementModel.LogItem> data = new List<LogManagementModel.LogItem>();

            try
            {
                string strSQL = @"
                    SELECT log.*, account.[USER_NAME], account.[ACCOUNT_ID], account.[DEP_NAME], sf.[MODEL], sf.[SUB_CLASS], sf.[BUTTON_NAME], [group].[GROUP_NAME] as groupName, [dist].[NAME] as UnitName 
                    FROM [LOG_LIST] as log 
                    LEFT JOIN [US_ACCOUNT] as account on account.[SID] = log.[USER_ID] 
                    LEFT JOIN [SYS_FUNCTION] as sf on sf.[SID] = log.[FUNCTION_ID] 
                    LEFT JOIN [US_ROLE] as role on [role].[USER_ID] = account.[SID] 
                    LEFT JOIN [US_GROUP] as [group] on [group].[SID] = [role].[GROUP_ID] 
                    LEFT JOIN [FM_C_DIST] as [dist] on [dist].[DID] = account.[DEPID] 
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                string whereStr = "";

                if (_postData.Name != null)
                {
                    if (whereStr == "")
                        whereStr += " WHERE ";
                    else
                        whereStr += " AND ";

                    whereStr += " account.[USER_NAME] like '%' + @USER_NAME + '%' ";
                    p.Add(new SqlParameter("@USER_NAME", _postData.Name));
                }
                if (_postData.DepName != null)
                {
                    if (whereStr == "")
                        whereStr += " WHERE ";
                    else
                        whereStr += " AND ";

                    whereStr += " account.[DEP_NAME] like '%' + @DEP_NAME + '%' ";
                    p.Add(new SqlParameter("@DEP_NAME", _postData.DepName));
                }
                if (_postData.Groupid != null)
                {
                    if (whereStr == "")
                        whereStr += " WHERE ";
                    else
                        whereStr += " AND ";

                    whereStr += " role.[GROUP_ID] = @GROUP_ID ";
                    p.Add(new SqlParameter("@GROUP_ID", _postData.Groupid));
                }
                if (_postData.SearchAction != null)
                {
                    if (whereStr == "")
                        whereStr += " WHERE ";
                    else
                        whereStr += " AND ";

                    whereStr += " sf.[BUTTON_NAME] = @BUTTON_NAME ";
                    p.Add(new SqlParameter("@BUTTON_NAME", _postData.SearchAction));
                }
                if (_postData.Function != null)
                {
                    if (whereStr == "")
                        whereStr += " WHERE ";
                    else
                        whereStr += " AND ";

                    string[] modal = _postData.Function.Split('/');
                    whereStr += " sf.[MODEL] = @MODEL AND sf.[SUB_CLASS] = @SUB_CLASS ";
                    p.Add(new SqlParameter("@MODEL", modal[0]));
                    p.Add(new SqlParameter("@SUB_CLASS", modal[1]));
                }

                strSQL += whereStr;

                strSQL += " ORDER BY log.[SID] DESC ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                int i = 1;
                foreach (DataRow r in dt.Rows)
                {
                    LogManagementModel.LogItem tmp = new LogManagementModel.LogItem();

                    tmp.Sid = (i++).ToString();
                    tmp.Account = r["ACCOUNT_ID"].ToString();
                    tmp.UserName = r["USER_NAME"].ToString();
                    tmp.DepName = r["DEP_NAME"].ToString();
                    tmp.UnitName = r["UnitName"].ToString();
                    tmp.GroupName = r["groupName"].ToString();
                    tmp.Time = r["CREATE_TIME"].ToString();
                    tmp.Ip = r["IP"].ToString();

                    string subclass = r["SUB_CLASS"].ToString();
                    if (subclass == "異動總覽")
                        tmp.FunctionName = r["MODEL"].ToString() + "/" + "國有林事業區" + "/" + r["SUB_CLASS"].ToString();
                    else if (subclass == "案件總覽")
                        tmp.FunctionName = r["MODEL"].ToString() + "/" + "保安林檢訂" + "/"  + r["SUB_CLASS"].ToString();
                    else
                        tmp.FunctionName = r["MODEL"].ToString() + "/" + r["SUB_CLASS"].ToString();

                    tmp.Action = r["BUTTON_NAME"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<LogManagementModel.DownloadLogItem> GetDownloadLogList(LogManagementModel.LogSearch _postData)
        {
            List<LogManagementModel.DownloadLogItem> data = new List<LogManagementModel.DownloadLogItem>();

            try
            {
                string strSQL = @"
                    SELECT log.*, account.[USER_NAME], account.[DEP_NAME], sf.[MODEL], sf.[SUB_CLASS], sf.[BUTTON_NAME], [group].[GROUP_NAME] as groupName, [dist].[NAME] as UnitName 
                    FROM [LOG_DOWNLOAD] as log 
                    LEFT JOIN [US_ACCOUNT] as account on account.[SID] = log.[USER_ID] 
                    LEFT JOIN [SYS_FUNCTION] as sf on sf.[SID] = log.[DOWNLOAD_ITEM] 
                    LEFT JOIN [US_ROLE] as role on [role].[USER_ID] = account.[SID] 
                    LEFT JOIN [US_GROUP] as [group] on [group].[SID] = [role].[GROUP_ID] 
                    LEFT JOIN [FM_C_DIST] as [dist] on [dist].[DID] = account.[DEPID]
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                string whereStr = "";

                if (_postData.Name != null)
                {
                    if (whereStr == "")
                        whereStr += " WHERE ";
                    else
                        whereStr += " AND ";

                    whereStr += " account.[USER_NAME] like '%' + @USER_NAME + '%' ";
                    p.Add(new SqlParameter("@USER_NAME", _postData.Name));
                }
                if (_postData.DepName != null)
                {
                    if (whereStr == "")
                        whereStr += " WHERE ";
                    else
                        whereStr += " AND ";

                    whereStr += " account.[DEP_NAME] like '%' + @DEP_NAME + '%' ";
                    p.Add(new SqlParameter("@DEP_NAME", _postData.DepName));
                }
                if (_postData.Function != null)
                {
                    if (whereStr == "")
                        whereStr += " WHERE ";
                    else
                        whereStr += " AND ";

                    string[] modal = _postData.Function.Split('/');
                    whereStr += " sf.[MODEL] = @MODEL AND sf.[SUB_CLASS] = @SUB_CLASS ";
                    p.Add(new SqlParameter("@MODEL", modal[0]));
                    p.Add(new SqlParameter("@SUB_CLASS", modal[1]));
                }

                strSQL += whereStr;

                strSQL += " ORDER BY log.[SID] DESC ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());
                int i = 1;
                foreach (DataRow r in dt.Rows)
                {
                    LogManagementModel.DownloadLogItem tmp = new LogManagementModel.DownloadLogItem();

                    tmp.Sid = (i++).ToString();
                    tmp.UserName = r["USER_NAME"].ToString();
                    tmp.UnitName = r["UnitName"].ToString();
                    tmp.DepName = r["DEP_NAME"].ToString();
                    tmp.GroupName = r["groupName"].ToString();
                    tmp.Time = r["CREATE_TIME"].ToString();
                    tmp.Ip = r["IP"].ToString();
                    
                    if (r["SUB_TITLE"].ToString() != "")
                        tmp.FunctionName = r["MODEL"].ToString() + "/" + r["SUB_CLASS"].ToString() + "/" + r["SUB_TITLE"].ToString();
                    else
                        tmp.FunctionName = r["MODEL"].ToString() + "/" + r["SUB_CLASS"].ToString();

                    tmp.DataType = r["DATA_TYPE"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
    }
}