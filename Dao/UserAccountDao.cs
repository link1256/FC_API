using System;
using System.Data;
using System.IO;
using System.Text;
using Catfood.Shapefile;
using GeoAPI.CoordinateSystems;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using ProjNet.CoordinateSystems;
using System.Collections;
using TestShapeFile;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using System.Globalization;

namespace Cadastral.Dao.UserAccount
{
    public class UserAccountDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        public UserAccountDao()
        {
        }
        public UserAccountInfo.UserInfo LoginCheck(UserAccountInfo.PostLogin _post, bool frompage)
        {
            UserAccountInfo.UserInfo data = new UserAccountInfo.UserInfo();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT us.*, ds.NAME as DeptName, [role].[GROUP_ID]
                    FROM [US_ACCOUNT] as us
                    LEFT JOIN [FM_C_DIST] as ds on ds.[DID] = us.[DEPID]
                    LEFT JOIN [US_ROLE] as [role] on us.[SID] = role.[USER_ID]
                    LEFT JOIN [US_GROUP] as [group] on role.[GROUP_ID] = [group].[SID] 
                    WHERE us.[ACCOUNT_ID]=@ACCOUNTID AND us.[PASSWORD]=@PASSWORD
                ");

                if (frompage == true) {
                    strSQL += " AND us.[CREATE_ID] is not null ";
                }

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@ACCOUNTID", _post.account));
                p.Add(new SqlParameter("@PASSWORD", _post.password));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    data.Sid = dt.Rows[0]["SID"].ToString();
                    data.Deptid = dt.Rows[0]["DEPID"].ToString();
                    data.Accountid = dt.Rows[0]["ACCOUNT_ID"].ToString();
                    data.DeptName = dt.Rows[0]["DeptName"].ToString();
                    data.DepName = dt.Rows[0]["DEP_NAME"].ToString();
                    data.Name = dt.Rows[0]["USER_NAME"].ToString();
                    data.GroupId = dt.Rows[0]["GROUP_ID"].ToString();
                    data.State = dt.Rows[0]["STATUS"].ToString();

                    string tSQL = @"
                        SELECT ur.*, sf.[MODEL], sf.[SUB_CLASS], sf.[BUTTON_NAME] 
                        FROM [US_RIGHT_SETTING] as ur
                        LEFT JOIN [SYS_FUNCTION] as sf on sf.[SID] = ur.[FUNCTION_ID] 
                        WHERE ur.[GROUP_ID]=@GROUP_ID 
                    ";

                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@GROUP_ID", data.GroupId));

                    DataTable dt2 = baseDao.getDataTable(tSQL, p2.ToArray());

                    List<string> tmp = new List<string>();
                    foreach (DataRow r in dt2.Rows)
                    {
                        string t = r["MODEL"].ToString() + "/" + r["SUB_CLASS"].ToString() + "/" + r["BUTTON_NAME"].ToString();

                        tmp.Add(t);
                    }

                    data.Access = tmp;

                    data.LoginState = "OK";
                }
                else
                {
                    data.LoginState = "Not Found";
                }
            }
            catch (Exception ex)
            {
                data.LoginState = "Error";
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public UserAccountInfo.UserInfo SignInUpdate(UserAccountInfo.PostLogin _post, string Name, string DeptName, string DepName, string DeptId, string Oid)
        {
            UserAccountInfo.UserInfo data = new UserAccountInfo.UserInfo();

            try
            {
                // 找該帳號是否存在於ACCOUNT表中
                string strSQL = @"
                    SELECT * 
                    FROM [US_ACCOUNT] 
                    WHERE [ACCOUNT_ID]=@ACCOUNT 
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@ACCOUNT", _post.account));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                string groupid = "";

                if (Oid == "00" && DeptName.IndexOf("資訊科") > -1)
                {
                    groupid = "1";
                }
                else if (Oid == "00")
                {
                    groupid = "2";
                }
                else
                {
                    groupid = "3";
                }
                /* else if (DeptName.IndexOf("林管處") > -1)
                {
                    groupid = "3";
                }
                else if (DeptName.IndexOf("工作站") > -1)
                {
                    groupid = "4";
                }
                else
                {
                    groupid = "5";
                }*/

                string sqlstr = "";

                // 不存在新增一筆
                if (dt.Rows.Count < 1)
                {
                    sqlstr = @" INSERT INTO [US_ACCOUNT] ([ACCOUNT_ID], [PASSWORD], [DEPID], [DEPID_API], [DEP_NAME], [USER_NAME], [STATUS], [CREATE_TIME]) ";
                    sqlstr += @" VALUES(@ACCOUNT, @PASSWORD, @DEPID, @DEPID_API, @DEP_NAME, @USER_NAME, 1, GETDATE()); ";
                    sqlstr += @" INSERT INTO [US_ROLE] ([USER_ID], [GROUP_ID])
                                 VALUES ((SELECT MAX([SID]) FROM [US_ACCOUNT]), @GROUP_ID);";
                }
                else // 存在更新該筆
                {
                    sqlstr = @" UPDATE [US_ACCOUNT] SET [ACCOUNT_ID] = @ACCOUNT, [PASSWORD] = @PASSWORD, [DEPID] = @DEPID, [DEPID_API]=@DEPID_API, [DEP_NAME] = @DEP_NAME, [USER_NAME] = @USER_NAME, ";
                    sqlstr += @" [UPDATE_TIME] = GETDATE(), [UPDATE_ID] = null ";
                    sqlstr += @" WHERE [ACCOUNT_ID]=@ACCOUNT AND [CREATE_ID] is null; ";
                    /*sqlstr += @" UPDATE [US_ROLE] SET [GROUP_ID]=@GROUP_ID 
                                 WHERE [USER_ID]=(SELECT TOP 1 [SID] FROM [US_ACCOUNT] WHERE [ACCOUNT_ID]=@ACCOUNT);"; */

                    WriteLog("觸發登入Update對應使用者");
                    WriteLog("ACCOUNT:" + _post.account + " & " + _post.password);
                }

                List<SqlParameter> p1 = new List<SqlParameter>();

                p1.Add(new SqlParameter("@ACCOUNT", _post.account));
                p1.Add(new SqlParameter("@PASSWORD", _post.password));
                p1.Add(new SqlParameter("@DEPID_API", DeptId));
                p1.Add(new SqlParameter("@DEP_NAME", DeptName));
                p1.Add(new SqlParameter("@USER_NAME", Name));
                p1.Add(new SqlParameter("@GROUP_ID", groupid));

                // 判斷DEPID要寫什麼
                string depinid = "";

                if (DepName != "")
                {
                    string pSQL = @"
                        SELECT * 
                        FROM [FM_C_DIST] 
                        WHERE [NAME]=@NAME 
                    ";

                    List<SqlParameter> p5 = new List<SqlParameter>();
                    p5.Add(new SqlParameter("@NAME", DepName));

                    DataTable dt5 = baseDao.getDataTable(pSQL, p5.ToArray());

                    if (dt5.Rows.Count > 0)
                    {
                        depinid = dt5.Rows[0]["DID"].ToString();
                    }
                    else
                    {
                        depinid = "00";
                    }
                }
                else
                {
                    // 其餘 ID 皆寫為00
                    depinid = "00";
                }

                p1.Add(new SqlParameter("@DEPID", depinid));

                baseDao.WriteLog("ACCOUNT:" + _post.account);
                baseDao.WriteLog("PASSWORD:" + _post.password);
                baseDao.WriteLog("DEP_NAME_PARENT:" + DepName);
                baseDao.WriteLog("DEP_NAME:" + DeptName);
                baseDao.WriteLog("USER_NAME:" + Name);
                baseDao.WriteLog("GROUP_ID:" + groupid);
                baseDao.WriteLog("DEP_ID:" + depinid);

                int i = baseDao.getExecuteNonQuery(sqlstr, p1.ToArray());

                if (i > 0)
                {
                    // 再進行一次驗證
                    data = LoginCheck(_post, false);
                }
                else data.LoginState = "Error";
            }
            catch (Exception ex)
            {
                data.LoginState = "Error";
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
    }
}