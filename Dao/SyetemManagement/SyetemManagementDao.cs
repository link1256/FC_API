using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.IO;
using NPOI.SS.Formula.Functions;

namespace Cadastral.Dao.SyetemManagement
{
    public class SyetemManagementDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public SyetemManagementDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public List<SyetemManagementModel.AccountItem> GetAccountList(SyetemManagementModel.AccountSearch _postData)
        {
            List<SyetemManagementModel.AccountItem> data = new List<SyetemManagementModel.AccountItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT DISTINCT account.*, [group].[GROUP_NAME], [dist].[NAME] as UnitName 
                    FROM [US_ACCOUNT] as account 
                    LEFT JOIN [US_ROLE] as [role] on account.[SID] = role.[USER_ID] 
                    LEFT JOIN [US_GROUP] as [group] on role.[GROUP_ID] = [group].[SID] 
                    LEFT JOIN [FM_C_DIST] as [dist] on dist.[DID] = account.[DEPID] 
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                string whereStr = "";

                if (_postData.Name != null)
                {
                    if (whereStr == "") whereStr += " WHERE ";
                    else whereStr += " AND ";

                    whereStr += " account.[USER_NAME] LIKE '%' + @Name + '%' ";

                    p.Add(new SqlParameter("@Name", _postData.Name));
                }
                if (_postData.DepName != null)
                {
                    if (whereStr == "") whereStr += " WHERE ";
                    else whereStr += " AND ";

                    whereStr += " account.[DEP_NAME] LIKE '%' + @DepName + '%' ";

                    p.Add(new SqlParameter("@DepName", _postData.DepName));
                }
                if (_postData.GroupId != null)
                {
                    if (whereStr == "") whereStr += " WHERE ";
                    else whereStr += " AND ";

                    whereStr += " role.[GROUP_ID] = @GroupId ";

                    p.Add(new SqlParameter("@GroupId", _postData.GroupId));
                }

                strSQL += whereStr;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    SyetemManagementModel.AccountItem tmp = new SyetemManagementModel.AccountItem();

                    tmp.Sno = r["SID"].ToString();
                    tmp.Name = r["USER_NAME"].ToString();
                    tmp.Account = r["ACCOUNT_ID"].ToString();
                    tmp.DepName = r["DEP_NAME"].ToString();
                    tmp.UnitName = r["UnitName"].ToString();
                    tmp.GroupName = r["GROUP_NAME"].ToString();
                    tmp.UpdateTime = r["UPDATE_TIME"].ToString();
                    tmp.State = r["STATUS"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<SyetemManagementModel.GroupItem> GetGroupList(SyetemManagementModel.AccountSearch _postData)
        {
            List<SyetemManagementModel.GroupItem> data = new List<SyetemManagementModel.GroupItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM [US_GROUP] 
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                string whereStr = "";

                if (_postData.GroupName != null)
                {
                    if (whereStr == "") whereStr += " WHERE ";
                    else whereStr += " AND ";

                    whereStr += " [GROUP_NAME] LIKE '%' + @GroupName + '%' ";

                    p.Add(new SqlParameter("@GroupName", _postData.GroupName));
                }

                strSQL += whereStr;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    SyetemManagementModel.GroupItem tmp = new SyetemManagementModel.GroupItem();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["GROUP_NAME"].ToString();
                    tmp.Level = r["DEFAULT_LEVEL"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<SyetemManagementModel.DeptItem> GetDeptList(SyetemManagementModel.AccountSearch _postData)
        {
            List<SyetemManagementModel.DeptItem> data = new List<SyetemManagementModel.DeptItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM [FM_C_DIST]
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    SyetemManagementModel.DeptItem tmp = new SyetemManagementModel.DeptItem();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["NAME"].ToString();
                    tmp.Did = r["DID"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public SyetemManagementModel.AccountInfo GetTargetAccount(SyetemManagementModel.AccountSearch _postData)
        {
            SyetemManagementModel.AccountInfo data = new SyetemManagementModel.AccountInfo();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT account.*, [role].[GROUP_ID]
                    FROM [US_ACCOUNT] as account 
                    LEFT JOIN [US_ROLE] as [role] on account.[SID] = role.[USER_ID]
                    LEFT JOIN [US_GROUP] as [group] on role.[GROUP_ID] = [group].[SID] 
                    WHERE account.[SID]=@SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sno));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    data.Sid = r["SID"].ToString();
                    data.Name = r["USER_NAME"].ToString();
                    data.Account = r["ACCOUNT_ID"].ToString();
                    data.Password = r["PASSWORD"].ToString();
                    data.DepName = r["DEP_NAME"].ToString();
                    data.Mail = r["MAIL"].ToString();
                    data.GroupId = r["GROUP_ID"].ToString();
                    data.Did = r["DEPID"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public bool UpdateAccountStatus(SyetemManagementModel.AccountItem _postData)
        {
            bool status = false;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [US_ACCOUNT] 
                    SET [STATUS]=@status 
                    WHERE [SID]=@sid
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@status", _postData.State));
                p.Add(new SqlParameter("@sid", _postData.Sno));

                int i = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (i > 0) status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool InsertAccount(SyetemManagementModel.AccountInfo _postData)
        {
            bool status = false;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO [US_ACCOUNT] ([ACCOUNT_ID], [PASSWORD], [DEPID], [DEP_NAME], [USER_NAME], [MAIL], [STATUS], [CREATE_TIME], [CREATE_ID], [UPDATE_TIME], [UPDATE_ID])
                    VALUES (@ACCOUNT_ID, @PASSWORD, @DEPID, @DEP_NAME, @USER_NAME, @MAIL, 1, GETDATE(), @USER_ID, GETDATE(), @USER_ID);

                    INSERT INTO [US_ROLE] ([USER_ID], [GROUP_ID])
                    VALUES ((SELECT MAX(SID) FROM [US_ACCOUNT]), @GROUP_ID);
                ");

                UserAccountInfo.UserInfo user = GetUserAccount();

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@ACCOUNT_ID", _postData.Account));
                p.Add(new SqlParameter("@PASSWORD", _postData.Password));
                p.Add(new SqlParameter("@DEPID", _postData.Did));
                p.Add(new SqlParameter("@DEP_NAME", _postData.DepName));
                p.Add(new SqlParameter("@USER_NAME", _postData.Name));
                p.Add(new SqlParameter("@MAIL", _postData.Mail));
                p.Add(new SqlParameter("@USER_ID", user.Sid));
                p.Add(new SqlParameter("@GROUP_ID", _postData.GroupId));

                int i = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (i > 0) status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool UpdateAccount(SyetemManagementModel.AccountInfo _postData, string remoteip)
        {
            bool status = false;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [US_ACCOUNT] 
                    SET [ACCOUNT_ID]=@ACCOUNT_ID, [PASSWORD]=@PASSWORD, [DEPID]=@DEPID, [DEP_NAME]=@DEP_NAME, [USER_NAME]=@USER_NAME, [MAIL]=@MAIL, [UPDATE_TIME]=GETDATE(), [UPDATE_ID]=@USER_ID
                    WHERE [SID]=@SID;

                    DELETE FROM [US_ROLE] WHERE [USER_ID]=@SID;
                    
                    INSERT INTO [US_ROLE] ([USER_ID], [GROUP_ID]) VALUES (@SID, @GROUP_ID);
                ");

                UserAccountInfo.UserInfo user = GetUserAccount();

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));
                p.Add(new SqlParameter("@ACCOUNT_ID", _postData.Account));
                p.Add(new SqlParameter("@PASSWORD", _postData.Password));
                p.Add(new SqlParameter("@DEPID", _postData.Did));
                p.Add(new SqlParameter("@DEP_NAME", _postData.DepName));
                p.Add(new SqlParameter("@USER_NAME", _postData.Name));
                p.Add(new SqlParameter("@MAIL", _postData.Mail));
                p.Add(new SqlParameter("@USER_ID", user.Sid));
                p.Add(new SqlParameter("@GROUP_ID", _postData.GroupId));

                int i = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (i > 0) status = true;

                WriteLog("手動觸發並更改帳號密碼: Account:" + _postData.Account + " & " + "Password:" + _postData.Password + " & IP:" + remoteip);
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public List<SyetemManagementModel.FunctionItem> GetFunctionList()
        {
            List<SyetemManagementModel.FunctionItem> data = new List<SyetemManagementModel.FunctionItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = @"
                    SELECT * FROM [SYS_FUNCTION] 
                ";

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    SyetemManagementModel.FunctionItem tmp = new SyetemManagementModel.FunctionItem();
                    tmp.Sid = r["SID"].ToString();
                    tmp.Model = r["MODEL"].ToString();
                    tmp.SubClass = r["SUB_CLASS"].ToString();
                    tmp.ButtonName = r["BUTTON_NAME"].ToString();

                    if (tmp.ButtonName != "") tmp.Level = "3";
                    else if (tmp.SubClass != "") tmp.Level = "2";
                    else tmp.Level = "1";

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<SyetemManagementModel.GroupAccess> GetGroupAccessList(SyetemManagementModel.GroupAccessSerach _postData)
        {
            List<SyetemManagementModel.GroupAccess> data = new List<SyetemManagementModel.GroupAccess>();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT * FROM [US_RIGHT_SETTING] 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                if (_postData.Name != null)
                {
                    strSQL += @"
                        LEFT JOIN [US_GROUP] on [US_GROUP].[SID] = [US_RIGHT_SETTING].[GROUP_ID] 
                        WHERE [US_GROUP].[GROUP_NAME]=@GROUP_NAME 
                    ";
                    p.Add(new SqlParameter("@GROUP_NAME", _postData.Name));
                }

                strSQL += " ORDER BY [GROUP_ID] ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    SyetemManagementModel.GroupAccess tmp = new SyetemManagementModel.GroupAccess();

                    tmp.Groupid = r["GROUP_ID"].ToString();
                    tmp.Functionid = r["FUNCTION_ID"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public bool InsertNewGroup(SyetemManagementModel.PostGroup _postData)
        {
            bool status = false;

            try
            {
                // 新增一筆Group寫進資料
                string strSQL = string.Empty;
                strSQL = @"
                    INSERT INTO [US_GROUP] ([GROUP_NAME], [DEFAULT_LEVEL], [CREATE_TIME], [CREATE_ID]) 
                    VALUES (@GROUP_NAME, @DEFAULT_LEVEL, GETDATE(), @CREATE_ID);
                ";

                UserAccountInfo.UserInfo user = GetUserAccount();

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@GROUP_NAME", _postData.Name));
                p.Add(new SqlParameter("@DEFAULT_LEVEL", _postData.Level));
                p.Add(new SqlParameter("@CREATE_ID", user.Sid));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                string tSQL = string.Empty;
                tSQL = @" SELECT MAX(SID) as mid FROM [US_GROUP] ";
                DataTable dt = baseDao.getDataTable(tSQL);

                string targetsid = dt.Rows[0]["mid"].ToString();

                if (targetsid != "" && _postData.FunctionArray != null)
                {
                    // 寫入US_RIGHT_SETTING
                    string sSQL = string.Empty;
                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@GROUP_ID", targetsid));

                    int count = 0;
                    foreach (string r in _postData.FunctionArray)
                    {
                        sSQL += String.Format(@"
                            INSERT INTO [US_RIGHT_SETTING] ([GROUP_ID], [FUNCTION_ID]) 
                            VALUES (@GROUP_ID, @FUNCTION_ID{0});
                        ", count);

                        string[] tar = r.Split('_');

                        p2.Add(new SqlParameter("@FUNCTION_ID" + count, tar[1]));

                        count++;
                    }

                    int t2 = baseDao.getExecuteNonQuery(sSQL, p2.ToArray());
                }

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool DeleteGroup(SyetemManagementModel.GroupAccess _postData)
        {
            bool status = false;

            try
            {
                // 刪除 Group
                string strSQL = string.Empty;
                strSQL = @"
                    DELETE FROM [US_GROUP]
                    WHERE [SID]=@Sid
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@Sid", _postData.Groupid));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                // 刪除 Function
                string fSQL = string.Empty;
                fSQL = @"
                    DELETE FROM [US_RIGHT_SETTING] 
                    WHERE [GROUP_ID]=@Sid
                ";

                List<SqlParameter> p2 = new List<SqlParameter>();
                p2.Add(new SqlParameter("@Sid", _postData.Groupid));

                int t2 = baseDao.getExecuteNonQuery(fSQL, p2.ToArray());

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool UpdateGroup(SyetemManagementModel.PostGroup _postData)
        {
            try
            {
                if (_postData == null || _postData.GroupIdArray == null || _postData.GroupIdArray.Count == 0)
                {
                    return false;
                }

                HashSet<string> groupIds = new HashSet<string>();
                foreach (string rawGroupId in _postData.GroupIdArray)
                {
                    if (string.IsNullOrWhiteSpace(rawGroupId))
                    {
                        return false;
                    }
                    groupIds.Add(rawGroupId.Trim());
                }

                List<string[]> permissionPairs = new List<string[]>();
                HashSet<string> uniquePermissions = new HashSet<string>();
                if (_postData.FunctionArray2 != null)
                {
                    foreach (string permission in _postData.FunctionArray2)
                    {
                        if (string.IsNullOrWhiteSpace(permission))
                        {
                            return false;
                        }

                        string[] pair = permission.Split('_');
                        if (pair.Length != 2 || string.IsNullOrWhiteSpace(pair[0]) ||
                            string.IsNullOrWhiteSpace(pair[1]) || !groupIds.Contains(pair[0]))
                        {
                            return false;
                        }

                        string key = pair[0] + "_" + pair[1];
                        if (uniquePermissions.Add(key))
                        {
                            permissionPairs.Add(pair);
                        }
                    }
                }

                using (SqlConnection connection = new SqlConnection(baseDao.ConnectionString))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        List<string> groupParameters = new List<string>();
                        using (SqlCommand deleteCommand = connection.CreateCommand())
                        {
                            deleteCommand.Transaction = transaction;
                            int parameterIndex = 0;
                            foreach (string groupId in groupIds)
                            {
                                string parameterName = "@GROUP_ID" + parameterIndex++;
                                groupParameters.Add(parameterName);
                                deleteCommand.Parameters.AddWithValue(parameterName, groupId);
                            }
                            deleteCommand.CommandText = "DELETE FROM [US_RIGHT_SETTING] WHERE [GROUP_ID] IN (" +
                                string.Join(",", groupParameters) + ")";
                            deleteCommand.ExecuteNonQuery();
                        }

                        using (SqlCommand insertCommand = new SqlCommand(
                            "INSERT INTO [US_RIGHT_SETTING] ([GROUP_ID], [FUNCTION_ID]) VALUES (@GROUP_ID, @FUNCTION_ID)",
                            connection, transaction))
                        {
                            SqlParameter groupParameter = insertCommand.Parameters.Add("@GROUP_ID", SqlDbType.NVarChar);
                            SqlParameter functionParameter = insertCommand.Parameters.Add("@FUNCTION_ID", SqlDbType.NVarChar);
                            foreach (string[] pair in permissionPairs)
                            {
                                groupParameter.Value = pair[0];
                                functionParameter.Value = pair[1];
                                insertCommand.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
                return false;
            }
        }
        public List<SyetemManagementModel.GroupUser> GetTargetGroupUser(SyetemManagementModel.PostGroupUser _postData)
        {
            List<SyetemManagementModel.GroupUser> data = new List<SyetemManagementModel.GroupUser>();

            try
            {
                // 取得目標Group的User
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT account.*, [group].[GROUP_NAME]
                    FROM [US_ACCOUNT] as account 
                    LEFT JOIN [US_ROLE] as [role] on account.[SID] = role.[USER_ID]
                    LEFT JOIN [US_GROUP] as [group] on role.[GROUP_ID] = [group].[SID] 
                    WHERE [role].[GROUP_ID]=@GROUP_ID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@GROUP_ID", _postData.Groupid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    SyetemManagementModel.GroupUser tmp = new SyetemManagementModel.GroupUser();
                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["USER_NAME"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public bool UpdateUserGroup(SyetemManagementModel.PostUpdateGroupUser _postData)
        {
            bool status = false;

            try
            {
                string strSQL = string.Empty;
                List<SqlParameter> p = new List<SqlParameter>();

                int count = 0;
                // 更新左邊的GroupUser
                foreach (string r in _postData.FirstGroupUserId)
                {
                    strSQL += string.Format(@"
                        UPDATE [US_ROLE] 
                        SET [GROUP_ID]=@GROUP_ID{0} 
                        WHERE [USER_ID]=@USER_ID{0};
                    ", count);

                    p.Add(new SqlParameter("@GROUP_ID" + count, _postData.FirstGid));
                    p.Add(new SqlParameter("@USER_ID" + count, r));

                    count++;
                }

                // 更新右邊的GroupUser
                foreach (string r in _postData.SecondGroupUserId)
                {
                    strSQL += string.Format(@"
                        UPDATE [US_ROLE] 
                        SET [GROUP_ID]=@GROUP_ID{0} 
                        WHERE [USER_ID]=@USER_ID{0};
                    ", count);

                    p.Add(new SqlParameter("@GROUP_ID" + count, _postData.SecondGid));
                    p.Add(new SqlParameter("@USER_ID" + count, r));

                    count++;
                }

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool AnnFileInsert(SyetemManagementModel.PostAnnFiles _postData)
        {
            bool status = false;

            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                String strSQL = @"
                    INSERT INTO [SYS_CUSTOMFILE_LIST]
                    (
                        [TYPE], [FILENAME], [SAVENAME], [NOTE], [PATH], [USERID], [UPLOADTIME], [STATUS]
                    )
                    VALUES
                    (
                        @TYPE, @FILENAME, @SAVENAME, @NOTE, @PATH, @USERID, GETDATE(), @STATUS
                    );
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                int fcount = 0;
                Guid gid = Guid.NewGuid(); // 處理的GUID
                foreach (var file in _postData.files)
                {
                    if (file.Length > 0)
                    {
                        string ftype = Path.GetExtension(file.FileName);
                        if (ftype == ".zip" || ftype == ".txt" || ftype == ".doc" || ftype == ".docx" || ftype == ".odt" || ftype == ".pdf" || ftype == ".jpg" || ftype == ".png")
                        {
                            string in_path = $"Files\\Temp\\" + gid + "\\";
                            var path = Path.Combine(out_path, in_path);
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            p.Add(new SqlParameter("@PATH", gid));

                            string filename = file.FileName;
                            filename = Path.GetFileName(file.FileName);
                            string[] checkf = filename.Split('\\');

                            if (checkf.Length > 1)
                            {
                                filename = checkf[checkf.Length - 1];
                            }

                            string myUniqueFileName = string.Format(filename);

                            p.Add(new SqlParameter("@SAVENAME", filename));

                            using (var stream = new FileStream(Path.Combine(path, myUniqueFileName), FileMode.Create))
                            {
                                file.CopyTo(stream);
                            };

                            fcount++;
                            break;
                        }
                    }
                }

                if (fcount > 0)
                {
                    var user = baseDao.GetUser();

                    p.Add(new SqlParameter("@TYPE", _postData.type));
                    p.Add(new SqlParameter("@FILENAME", _postData.name));
                    p.Add(new SqlParameter("@NOTE", _postData.note ?? ""));
                    p.Add(new SqlParameter("@USERID", user.Sid));
                    p.Add(new SqlParameter("@STATUS", 1));

                    int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                    if (t > 0)
                        status = true;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public SyetemManagementModel.EditAnnFiles GetTargetAnnFile(SyetemManagementModel.PostAnnFiles _postData)
        {
            SyetemManagementModel.EditAnnFiles data = new SyetemManagementModel.EditAnnFiles();

            try
            {
                String strSQL = @"
                    SELECT * 
                    FROM [SYS_CUSTOMFILE_LIST] 
                    WHERE [SID]=@SID;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    data.Sid = r["SID"].ToString();
                    data.Type = r["TYPE"].ToString();
                    data.Name = r["FILENAME"].ToString();
                    data.Note = r["NOTE"].ToString();

                    if (r["UPLOADTIME"].ToString() != "")
                    {
                        DateTime time = Convert.ToDateTime(r["UPLOADTIME"].ToString());

                        data.Date = time.ToString("yyyy/MM/dd");
                    }
                    else
                    {
                        data.Date = "";
                    }

                    data.Savename = r["SAVENAME"].ToString();
                    data.Path = r["PATH"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public bool AnnFileEdit(SyetemManagementModel.PostAnnFiles _postData)
        {
            bool status = false;

            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                String strSQL = @"
                    UPDATE [SYS_CUSTOMFILE_LIST]
                    SET [TYPE]=@TYPE, [FILENAME]=@FILENAME, [NOTE]=@NOTE, [USERID]=@USERID, [UPLOADTIME]=GETDATE() 
                    WHERE [SID]=@SID;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                int fcount = 0;

                if (_postData.files != null && _postData.files.Count > 0)
                {
                    strSQL = @"
                        UPDATE [SYS_CUSTOMFILE_LIST]
                        SET [TYPE]=@TYPE, [FILENAME]=@FILENAME, [SAVENAME]=@SAVENAME, [NOTE]=@NOTE, [PATH]=@PATH, [USERID]=@USERID, [UPLOADTIME]=GETDATE() 
                        WHERE [SID]=@SID;
                    ";

                    Guid gid = Guid.NewGuid(); // 處理的GUID
                    foreach (var file in _postData.files)
                    {
                        if (file.Length > 0)
                        {
                            string ftype = Path.GetExtension(file.FileName);
                            if (ftype == ".zip" || ftype == ".txt" || ftype == ".doc" || ftype == ".docx" || ftype == ".odt" || ftype == ".pdf" || ftype == ".jpg" || ftype == ".png")
                            {
                                string in_path = $"Files\\Temp\\" + gid + "\\";
                                var path = Path.Combine(out_path, in_path);
                                if (!Directory.Exists(path))
                                {
                                    Directory.CreateDirectory(path);
                                }

                                p.Add(new SqlParameter("@PATH", gid));

                                string filename = file.FileName;
                                filename = Path.GetFileName(file.FileName);
                                string[] checkf = filename.Split('\\');

                                if (checkf.Length > 1)
                                {
                                    filename = checkf[checkf.Length - 1];
                                }

                                string myUniqueFileName = string.Format(filename);

                                p.Add(new SqlParameter("@SAVENAME", filename));

                                using (var stream = new FileStream(Path.Combine(path, myUniqueFileName), FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                };

                                fcount++;
                                break;
                            }
                        }
                    }
                }

                if (_postData.files == null || fcount > 0)
                {
                    var user = baseDao.GetUser();

                    p.Add(new SqlParameter("@SID", _postData.sid));
                    p.Add(new SqlParameter("@TYPE", _postData.type));
                    p.Add(new SqlParameter("@FILENAME", _postData.name));
                    p.Add(new SqlParameter("@NOTE", _postData.note));
                    p.Add(new SqlParameter("@USERID", user.Sid));
                    p.Add(new SqlParameter("@STATUS", 1));

                    int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                    if (t > 0)
                        status = true;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool AnnFileDelete(SyetemManagementModel.PostAnnFiles _postData)
        {
            bool status = false;

            try
            {
                String strSQL = @"
                    UPDATE [SYS_CUSTOMFILE_LIST]
                    SET [STATUS]=0
                    WHERE [SID]=@SID;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.sid));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (t > 0)
                    status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public List<SyetemManagementModel.AnnounItem> GetAnnounList()
        {
            List<SyetemManagementModel.AnnounItem> data = new List<SyetemManagementModel.AnnounItem>();

            try
            {
                String strSQL = @"
                    SELECT * 
                    FROM [SYS_BULLETIN]
                    WHERE [DESTORYTIME] is NULL
                    ORDER BY [CREATETIME] DESC, [SID] DESC
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    SyetemManagementModel.AnnounItem tmp = new SyetemManagementModel.AnnounItem();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Note = r["NOTE"].ToString();
                    tmp.Status = r["STATUS"].ToString();

                    DateTime time = Convert.ToDateTime(r["CREATETIME"].ToString());
                    tmp.Date = time.ToString("yyyy/MM/dd");

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<SyetemManagementModel.AnnounItem> GetAnnounShowList()
        {
            List<SyetemManagementModel.AnnounItem> data = new List<SyetemManagementModel.AnnounItem>();

            try
            {
                String strSQL = @"
                    SELECT * 
                    FROM [SYS_BULLETIN]
                    WHERE [DESTORYTIME] is NULL AND [STATUS]=1
                    ORDER BY [CREATETIME] DESC, [SID] DESC
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    SyetemManagementModel.AnnounItem tmp = new SyetemManagementModel.AnnounItem();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Note = r["NOTE"].ToString();
                    tmp.Status = r["STATUS"].ToString();

                    DateTime time = Convert.ToDateTime(r["CREATETIME"].ToString());
                    tmp.Date = time.ToString("yyyy/MM/dd");

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public SyetemManagementModel.AnnounItem GetTargetAnnoun(SyetemManagementModel.PostAnnFiles _postData)
        {
            SyetemManagementModel.AnnounItem data = new SyetemManagementModel.AnnounItem();

            try
            {
                String strSQL = @"
                    SELECT * 
                    FROM [SYS_BULLETIN]
                    WHERE [SID]=@SID
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    data.Sid = r["SID"].ToString();
                    data.Note = r["NOTE"].ToString();
                    data.Status = r["STATUS"].ToString();

                    DateTime time = Convert.ToDateTime(r["CREATETIME"].ToString());
                    data.Date = time.ToString("yyyy/MM/dd");
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public bool AnnounInsert(SyetemManagementModel.PostAnnFiles _postData)
        {
            bool status = false;

            try
            {
                String strSQL = @"
                    INSERT INTO [SYS_BULLETIN]
                    (
                        [CREATETIME], [NOTE], [STATUS]
                    )
                    VALUES
                    (
                        @CREATETIME, @NOTE, @STATUS
                    );
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@CREATETIME", _postData.date));
                p.Add(new SqlParameter("@NOTE", _postData.note));
                p.Add(new SqlParameter("@STATUS", 1));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (t > 0)
                    status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool AnnounEdit(SyetemManagementModel.PostAnnFiles _postData)
        {
            bool status = false;

            try
            {
                String strSQL = String.Empty;

                if (_postData.status != null)
                {
                    strSQL = @"
                        UPDATE [SYS_BULLETIN]
                        SET [STATUS]=@STATUS
                        WHERE [SID]=@SID;
                    ";
                }
                else
                {
                    strSQL = @"
                        UPDATE [SYS_BULLETIN]
                        SET [NOTE]=@NOTE, [CREATETIME]=@CREATETIME
                        WHERE [SID]=@SID;
                    ";
                }

                List<SqlParameter> p = new List<SqlParameter>();

                if (_postData.status != null)
                {
                    p.Add(new SqlParameter("@STATUS", _postData.status));
                }
                else
                {
                    strSQL = @"
                        UPDATE [SYS_BULLETIN]
                        SET [NOTE]=@NOTE, [CREATETIME]=@CREATETIME
                        WHERE [SID]=@SID;
                    ";
                    p.Add(new SqlParameter("@CREATETIME", _postData.date));
                    p.Add(new SqlParameter("@NOTE", _postData.note));
                }

                p.Add(new SqlParameter("@SID", _postData.sid));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (t > 0)
                    status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool AnnounDelete(SyetemManagementModel.PostAnnFiles _postData)
        {
            bool status = false;

            try
            {
                String strSQL = String.Empty;

                strSQL = @"
                    UPDATE [SYS_BULLETIN]
                    SET [DESTORYTIME]=GETDATE()
                    WHERE [SID]=@SID;
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                
                p.Add(new SqlParameter("@SID", _postData.sid));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (t > 0)
                    status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
    }
}