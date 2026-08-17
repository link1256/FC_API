using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;

namespace Cadastral.Dao.SyetemManagement
{
    public class ApiManagementDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ApiManagementDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public int ApiApply(ApiManagementModel.ApiApply _postData)
        {
            int idx = 0;
            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    INSERT INTO [API_APPLY_LIST] ([APPLY_NO],[APPLY_NAME],[APPLY_DEP],[APLLY_MAIL],[APPLY_PHONE],[PURPOSE],[APPLY_START_DATE],[APPLY_END_DATE],[SERVICE_NAME],[IP1],[IP2],[IP3],[IP4],[IP5],[REVIEW_STATUS],[SERVICE_STATUS],[CREATE_TIME])
                    VALUES (@APPLY_NO,@APPLY_NAME,@APPLY_DEP,@APLLY_MAIL,@APPLY_PHONE,@PURPOSE,@APPLY_START_DATE,@APPLY_END_DATE,@SERVICE_NAME,@IP1,@IP2,@IP3,@IP4,@IP5,2,2,@CREATE_TIME)
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@APPLY_NO", _postData.ApplyNo == null ? (object)DBNull.Value : _postData.ApplyNo));
                p.Add(new SqlParameter("@APPLY_NAME", _postData.ApplyName == null ? (object)DBNull.Value : _postData.ApplyName));
                p.Add(new SqlParameter("@APPLY_DEP", _postData.ApplyDep == null ? (object)DBNull.Value : _postData.ApplyDep));
                p.Add(new SqlParameter("@APLLY_MAIL", _postData.ApplyMail == null ? (object)DBNull.Value : _postData.ApplyMail));
                p.Add(new SqlParameter("@APPLY_PHONE", _postData.ApplyPhone == null ? (object)DBNull.Value : _postData.ApplyPhone));
                p.Add(new SqlParameter("@PURPOSE", _postData.Purpose == null ? (object)DBNull.Value : _postData.Purpose));
                p.Add(new SqlParameter("@APPLY_START_DATE", _postData.ApplyStartDate == null ? (object)DBNull.Value : _postData.ApplyStartDate));
                p.Add(new SqlParameter("@APPLY_END_DATE", _postData.ApplyEndDate == null ? (object)DBNull.Value : _postData.ApplyEndDate));
                p.Add(new SqlParameter("@SERVICE_NAME", _postData.ServiceName == null ? (object)DBNull.Value : _postData.ServiceName));
                p.Add(new SqlParameter("@IP1", _postData.Ip1 == null ? (object)DBNull.Value : _postData.Ip1));
                p.Add(new SqlParameter("@IP2", _postData.Ip2 == null ? (object)DBNull.Value : _postData.Ip2));
                p.Add(new SqlParameter("@IP3", _postData.Ip3 == null ? (object)DBNull.Value : _postData.Ip3));
                p.Add(new SqlParameter("@IP4", _postData.Ip4 == null ? (object)DBNull.Value : _postData.Ip4));
                p.Add(new SqlParameter("@IP5", _postData.Ip5 == null ? (object)DBNull.Value : _postData.Ip5));
                p.Add(new SqlParameter("@CREATE_TIME", _postData.ApplyTime == null ? (object)DBNull.Value : _postData.ApplyTime));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                idx = t;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return idx;
        }
        public List<ApiManagementModel.ApiListItem> ApiApplyList(ApiManagementModel.ApiApplySearch _postData)
        {
            List<ApiManagementModel.ApiListItem> data = new List<ApiManagementModel.ApiListItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT * FROM [API_APPLY_LIST] 
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                string whereStr = "";

                if (_postData.ApplyName != null)
                {
                    if (whereStr == "") whereStr += " WHERE ";
                    else whereStr += " AND ";

                    whereStr += " [SERVICE_NAME] like '%' + @SERVICE_NAME + '%' ";
                    p.Add(new SqlParameter("@SERVICE_NAME", _postData.ApplyName));
                }
                if (_postData.ApplyUserName != null)
                {
                    if (whereStr == "") whereStr += " WHERE ";
                    else whereStr += " AND ";

                    whereStr += " [APPLY_NAME] like '%' + @APPLY_NAME + '%' ";
                    p.Add(new SqlParameter("@APPLY_NAME", _postData.ApplyUserName));
                }
                if (_postData.ApplyStatus != null)
                {
                    if (whereStr == "") whereStr += " WHERE ";
                    else whereStr += " AND ";

                    whereStr += " [REVIEW_STATUS]=@REVIEW_STATUS ";
                    p.Add(new SqlParameter("@REVIEW_STATUS", _postData.ApplyStatus));
                }
                if (_postData.ServiceStatus != null)
                {
                    if (whereStr == "") whereStr += " WHERE ";
                    else whereStr += " AND ";

                    whereStr += " [SERVICE_STATUS]=@SERVICE_STATUS ";
                    p.Add(new SqlParameter("@SERVICE_STATUS", _postData.ServiceStatus));
                }

                strSQL += whereStr;
                strSQL += " ORDER BY [REVIEW_STATUS] DESC, [CREATE_TIME] DESC ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ApiManagementModel.ApiListItem tmp = new ApiManagementModel.ApiListItem();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["APPLY_NAME"].ToString();
                    tmp.ApplyDep = r["APPLY_DEP"].ToString();
                    tmp.ApplyTime = r["CREATE_TIME"].ToString();
                    tmp.ApplyStatus = r["REVIEW_STATUS"].ToString();
                    tmp.ServiceStatus = r["SERVICE_STATUS"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public ApiManagementModel.ApplyItem ApiApplyItem(ApiManagementModel.ApiApplySearch _postData)
        {
            ApiManagementModel.ApplyItem data = new ApiManagementModel.ApplyItem();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT * FROM [API_APPLY_LIST] 
                    WHERE [SID]=@SID 
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    data.Sid = r["SID"].ToString();
                    data.ApplyNo = r["APPLY_NO"].ToString();
                    data.ApplyName = r["APPLY_NAME"].ToString();
                    data.ApplyDep = r["APPLY_DEP"].ToString();
                    data.ApplyMail = r["APLLY_MAIL"].ToString();
                    data.ApplyPhone = r["APPLY_PHONE"].ToString();
                    data.Purpose = r["PURPOSE"].ToString();
                    data.ApplyStartDate = r["APPLY_START_DATE"].ToString();
                    data.ApplyEndDate = r["APPLY_END_DATE"].ToString();
                    data.ServiceName = r["SERVICE_NAME"].ToString();
                    data.Ip1 = r["IP1"].ToString();
                    data.Ip2 = r["IP2"].ToString();
                    data.Ip3 = r["IP3"].ToString();
                    data.Ip4 = r["IP4"].ToString();
                    data.Ip5 = r["IP5"].ToString();
                    data.ApplyTime = r["CREATE_TIME"].ToString();
                    data.UseStartTime = r["USE_START_DATE"].ToString();
                    data.UseEndTime = r["USE_END_DATE"].ToString();
                    data.ApplyStatus = r["REVIEW_STATUS"].ToString();
                    data.ServiceStatus = r["SERVICE_STATUS"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public int ReviewApplyApi(ApiManagementModel.ReviewApplyApi _postData)
        {
            int t = 0;

            try
            {
                string strSQL = string.Empty;
                strSQL = @"
                    UPDATE [API_APPLY_LIST]
                    SET [USE_START_DATE]=@USE_START_DATE, [USE_END_DATE]=@USE_END_DATE, [REVIEW_STATUS]=@REVIEW_STATUS, [SERVICE_STATUS]=1
                    WHERE [SID]=@SID 
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));

                if (_postData.UserStartDate != null)
                    p.Add(new SqlParameter("@USE_START_DATE", _postData.UserStartDate));
                else
                    p.Add(new SqlParameter("@USE_START_DATE", DBNull.Value));

                if (_postData.UserEndDate != null)
                    p.Add(new SqlParameter("@USE_END_DATE", _postData.UserEndDate));
                else
                    p.Add(new SqlParameter("@USE_END_DATE", DBNull.Value));

                p.Add(new SqlParameter("@REVIEW_STATUS", _postData.ApplyStatus == "pass" ? 1 : 0));

                t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return t;
        }
        public int UpdataApiServiceState(ApiManagementModel.ReviewApplyApi _postData)
        {
            int t = 0;

            try
            {
                string strSQL = string.Empty;
                strSQL = @"
                    UPDATE [API_APPLY_LIST]
                    SET [SERVICE_STATUS]=@SERVICE_STATUS
                    WHERE [SID]=@SID 
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));
                p.Add(new SqlParameter("@SERVICE_STATUS", _postData.ServiceStatus));

                t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return t;
        }
        public List<ApiManagementModel.SearchApiResultItem> GetForestManageInfo(ApiManagementModel.SearchApiPost _postData)
        {
            List<ApiManagementModel.SearchApiResultItem> res = new List<ApiManagementModel.SearchApiResultItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = @"
                    SELECT [FM_GEO_DATA].[TYPE_ID], [FM_GEO_DATA].[FM_ID], [FCM_C_TYPE].[NAME] 
                    FROM [FM_GEO_DATA] 
                    LEFT JOIN [FCM_C_TYPE] on [FM_GEO_DATA].[TYPE_ID] = [FM_C_TYPE].[SID] 
                ";

                if (_postData.EPSG == "3826") // TWD97 查詢
                {
                    strSQL += @"
                        WHERE [XMIN97] <= @X AND [XMAX97] >= @X AND [YMIN97] <= @Y AND [YMAX97] >= @Y 
                    ";
                }
                else // 默認WGS84 查詢
                {
                    strSQL += @"
                        WHERE [XMIN84] <= @X AND [XMAX84] >= @X AND [YMIN84] <= @Y AND [YMAX84] >= @Y 
                    ";
                }

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@X", _postData.X));
                p.Add(new SqlParameter("@Y", _postData.Y));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ApiManagementModel.SearchApiResultItem tmp = new ApiManagementModel.SearchApiResultItem();

                    tmp.type = r["TYPE_ID"].ToString();
                    tmp.name = r["NAME"].ToString();

                    bool t =GetSearchApiItemInfo(r["TYPE_ID"].ToString(), r["FM_ID"].ToString(), tmp);

                    if (t == true) res.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return res;
        }
        public bool GetSearchApiItemInfo(string typeid, string fmid, ApiManagementModel.SearchApiResultItem item)
        {
            bool res = false;

            try
            {
                string strSQL = string.Empty;

                if (typeid == "1")
                {
                    strSQL = @"
                        SELECT [FM_FORESTRY_DATA].[DIST], [FM_C_DIST].[NAME] as DistName, [FM_FORESTRY_DATA].[CMPT], [FM_C_WKNG].[NAME] as WkngName
                        FROM [FM_FORESTRY_DATA] 
                        LEFT JOIN [FM_C_WKNG] on [FM_FORESTRY_DATA].[WKNG] = [FM_C_WKNG].[WID] 
                        LEFT JOIN [FM_C_DIST] on [FM_FORESTRY_DATA].[DIST] = [FM_C_DIST].[DID] 
                        WHERE [FM_FORESTRY_DATA].[SID]=@SID 
                    ";

                    List<SqlParameter> p = new List<SqlParameter>();
                    p.Add(new SqlParameter("@SID", fmid));

                    DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                    if (dt.Rows.Count == 1)
                    {
                        item.dist = dt.Rows[0]["DIST"].ToString();
                        item.dist_name = dt.Rows[0]["DistName"].ToString();
                        item.fm_type = dt.Rows[0]["WkngName"].ToString() + "事業區";
                        item.fm_name = dt.Rows[0]["CMPT"].ToString() + "林班";

                        res = true;
                    }
                }
                else if (typeid == "2")
                {
                    strSQL = @"
                        SELECT [FM_PROTECTION_DATA].[DIST], [FM_C_DIST].[NAME] as DistName, [FM_C_PFTYPE].[NAME] as PfName, [FM_PROTECTION_DATA].[PF_ID]
                        FROM [FM_PROTECTION_DATA] 
                        LEFT JOIN [FM_C_DIST] on [FM_PROTECTION_DATA].[DIST] = [FM_C_DIST].[DID] 
                        LEFT JOIN [FM_C_PFTYPE] on [FM_PROTECTION_DATA].[PFTYPE] = [FM_C_PFTYPE].[PID]
                        WHERE [FM_PROTECTION_DATA].[SID]=@SID 
                    ";

                    List<SqlParameter> p = new List<SqlParameter>();
                    p.Add(new SqlParameter("@SID", fmid));

                    DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                    if (dt.Rows.Count == 1)
                    {
                        item.dist = dt.Rows[0]["DIST"].ToString();
                        item.dist_name = dt.Rows[0]["DistName"].ToString();
                        item.fm_type = dt.Rows[0]["PfName"].ToString();
                        item.fm_name = dt.Rows[0]["PF_ID"].ToString() + "號";

                        res = true;
                    }
                }
                else if (typeid == "3")
                {
                    strSQL = @"
                        SELECT [FM_RECREATION_DATA].[DIST], [FM_C_DIST].[NAME] as DistName, [FM_RECREATION_DATA].[NAME] as RecName
                        FROM [FM_RECREATION_DATA] 
                        LEFT JOIN [FM_C_DIST] on [FM_RECREATION_DATA].[DIST] = [FM_C_DIST].[DID] 
                        WHERE [FM_RECREATION_DATA].[SID]=@SID 
                    ";

                    List<SqlParameter> p = new List<SqlParameter>();
                    p.Add(new SqlParameter("@SID", fmid));

                    DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                    if (dt.Rows.Count == 1)
                    {
                        item.dist = dt.Rows[0]["DIST"].ToString();
                        item.dist_name = dt.Rows[0]["DistName"].ToString();
                        item.fm_type = dt.Rows[0]["RecName"].ToString();

                        res = true;
                    }
                }
                else if (typeid == "4")
                {
                    strSQL = @"
                        SELECT [FM_RESEARCH_DATA].[NAME], [FM_RESEARCH_DATA].[NOTE] 
                        FROM [FM_RESEARCH_DATA] 
                        WHERE [FM_RESEARCH_DATA].[SID]=@SID 
                    ";

                    List<SqlParameter> p = new List<SqlParameter>();
                    p.Add(new SqlParameter("@SID", fmid));

                    DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                    if (dt.Rows.Count == 1)
                    {
                        item.fm_type = dt.Rows[0]["NAME"].ToString();
                        item.fm_name = dt.Rows[0]["NOTE"].ToString();

                        res = true;
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return res;
        }
        public List<ApiManagementModel.ApiUseListItem> GetApiList()
        {
            List<ApiManagementModel.ApiUseListItem> res = new List<ApiManagementModel.ApiUseListItem>();

            try
            {
                string strSQL = string.Empty;

                strSQL = @"
                    SELECT *, (SELECT COUNT([LOG_API].[API_ID]) FROM [LOG_API] WHERE [LOG_API].[API_ID]=[API_LIST].[SID]) as COUNT
                    FROM [API_LIST] 
                    ORDER BY [ORDER];
                ";

                DataTable dt = baseDao.getDataTable(strSQL);

                string subSQL = string.Empty;
                subSQL = @"
                    SELECT * 
                    FROM [API_PARAMETER]
                    WHERE [API_ID]=@SID 
                    ORDER BY [ORDER];
                ";

                foreach (DataRow r in dt.Rows)
                {
                    ApiManagementModel.ApiUseListItem tmp = new ApiManagementModel.ApiUseListItem();

                    tmp.sid = r["API_CODE"].ToString();
                    tmp.name = r["NAME"].ToString();
                    tmp.time = r["PUBLISH_TIME"].ToString();
                    tmp.illustrate = r["DESCRIPTION"].ToString();
                    tmp.count = r["COUNT"].ToString();
                    tmp.api = r["URL"].ToString();

                    List<ApiManagementModel.ApiUseListSubItem> subtmp = new List<ApiManagementModel.ApiUseListSubItem>();

                    List<SqlParameter> p = new List<SqlParameter>();
                    p.Add(new SqlParameter("@SID", r["SID"].ToString()));

                    DataTable sdt = baseDao.getDataTable(subSQL, p.ToArray());

                    foreach (DataRow sr in sdt.Rows)
                    {
                        ApiManagementModel.ApiUseListSubItem t = new ApiManagementModel.ApiUseListSubItem();

                        t.name = sr["NAME"].ToString();
                        t.isRequired = sr["TYPE"].ToString() == "1" ? "必填" : "選填";
                        t.illustrate = sr["DESCRIPTION"].ToString();
                        t.dvalue = sr["DEFAULT"].ToString();

                        subtmp.Add(t);
                    }

                    if (subtmp.Count > 0)
                        tmp.param = subtmp;

                    res.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return res;
        }
        public bool CheckLegality(string remoteip, string apiid)
        {
            bool check = false;

            try
            {
                DateTime dat = DateTime.Now;

                string strSQL = string.Empty;

                strSQL = @"
                    SELECT * 
                    FROM [API_APPLY_LIST] 
                    WHERE ([APPLY_START_DATE] <= @dat AND @dat <= [APPLY_END_DATE]) AND ([IP1]=@IP OR [IP2]=@IP OR [IP3]=@IP OR [IP4]=@IP OR [IP5]=@IP) AND ([SERVICE_STATUS] = 1)
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@dat", dat));
                p.Add(new SqlParameter("@IP", remoteip));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    // 把查詢加入LOG裡面
                    string sSQL = string.Empty;
                    sSQL = @"
                        INSERT INTO [LOG_API] ([API_ID], [UserID], [Time])
                        VALUES (@API_ID, @UserID, @Time)
                    ";

                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@API_ID", apiid));
                    p2.Add(new SqlParameter("@UserID", r["SID"].ToString()));
                    p2.Add(new SqlParameter("@Time", dat));

                    int t = baseDao.getExecuteNonQuery(sSQL, p2.ToArray());

                    // 有查到符合的IP 
                    check = true;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return check;
        }
        public bool CheckDomainRepeat(ApiManagementModel.ApiApply _postData)
        {
            bool check = false;

            try
            {
                DateTime dat = DateTime.Now;

                string strSQL = string.Empty;

                strSQL = @"
                    SELECT * 
                    FROM [API_APPLY_LIST] 
                    WHERE ([APPLY_START_DATE] <= @dat AND @dat <= [APPLY_END_DATE])
                ";

                string whereStr = @" AND ( [IP1]=@IP1 OR [IP2]=@IP1 OR [IP3]=@IP1 OR [IP4]=@IP1 OR [IP5]=@IP1 ";

                if (_postData.Ip2 != null)
                    whereStr += @" OR [IP1]=@IP2 OR [IP2]=@IP2 OR [IP3]=@IP2 OR [IP4]=@IP2 OR [IP5]=@IP2 ";
                if (_postData.Ip3 != null)
                    whereStr += @" OR [IP1]=@IP3 OR [IP2]=@IP3 OR [IP3]=@IP3 OR [IP4]=@IP3 OR [IP5]=@IP3 ";
                if (_postData.Ip4 != null)
                    whereStr += @" OR [IP1]=@IP4 OR [IP2]=@IP4 OR [IP3]=@IP4 OR [IP4]=@IP4 OR [IP5]=@IP4 ";
                if (_postData.Ip5 != null)
                    whereStr += @" OR [IP1]=@IP5 OR [IP2]=@IP5 OR [IP3]=@IP5 OR [IP4]=@IP5 OR [IP5]=@IP5 ";

                whereStr += " ) ";

                strSQL += whereStr;

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@dat", dat));
                p.Add(new SqlParameter("@IP1", _postData.Ip1));

                if (_postData.Ip2 != null)
                    p.Add(new SqlParameter("@IP2", _postData.Ip2));
                if (_postData.Ip3 != null)
                    p.Add(new SqlParameter("@IP3", _postData.Ip3));
                if (_postData.Ip4 != null)
                    p.Add(new SqlParameter("@IP4", _postData.Ip4));
                if (_postData.Ip5 != null)
                    p.Add(new SqlParameter("@IP5", _postData.Ip5));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    check = true;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
                check = true;
            }

            return check;
        }
    }
}