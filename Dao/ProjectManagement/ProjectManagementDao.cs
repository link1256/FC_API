using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.Extensions.Configuration;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using NetTopologySuite.IO.KML;
using GeoAPI.Geometries;
using TestShapeFile;
using ProjNet.CoordinateSystems;
using GeoAPI.CoordinateSystems;
using System.Collections;
using NPOI.OpenXmlFormats.Vml;
using static Cadastral.Dao.ChangeEvent.ChangeEventDao;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Text.RegularExpressions;
using Org.BouncyCastle.Bcpg.Sig;
using System.Linq;

namespace Cadastral.Dao.ProjectManagement
{
    public class ProjectManagementDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProjectManagementDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public List<ProjectManagementModel.DistListData> GetDistList()
        {
            List<ProjectManagementModel.DistListData> data = new List<ProjectManagementModel.DistListData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * 
                    FROM [FM_C_DIST] 
                    WHERE [SID] < 9 
                ");

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.DistListData tmp = new ProjectManagementModel.DistListData();
                    tmp.DistId = r["DID"].ToString();
                    tmp.DistName = r["NAME"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.WkngListData> GetWkngList()
        {
            List<ProjectManagementModel.WkngListData> data = new List<ProjectManagementModel.WkngListData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * 
                    FROM [FM_C_WKNG]
                ");

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.WkngListData tmp = new ProjectManagementModel.WkngListData();
                    tmp.DistId = r["DIST"].ToString();
                    tmp.WkngName = r["NAME"].ToString();
                    tmp.Wid = r["WID"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public string GetTargetPfid(string targetid)
        {
            string data = "ERROR";

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT DISTINCT [DIST], [PF_ID] 
                    FROM [FM_PROTECTION_DATA] 
                    WHERE [SID]=@SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", targetid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    data = dt.Rows[0]["PF_ID"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.PfidListData> GetPfidList()
        {
            List<ProjectManagementModel.PfidListData> data = new List<ProjectManagementModel.PfidListData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT DISTINCT [DIST], [PF_ID] 
                    FROM [FM_PROTECTION_DATA] 
                ");

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.PfidListData tmp = new ProjectManagementModel.PfidListData();
                    tmp.DistId = r["DIST"].ToString();
                    tmp.Pfid = r["PF_ID"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.ManagerListData> GetManagerList()
        {
            List<ProjectManagementModel.ManagerListData> data = new List<ProjectManagementModel.ManagerListData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT DISTINCT [MANAGER]
                    FROM [FM_RESEARCH_DATA] 
                ");

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.ManagerListData tmp = new ProjectManagementModel.ManagerListData();
                    tmp.Name = r["MANAGER"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<String> GetDistCmptList(ProjectManagementModel.PostGetChangeForestData _postData)
        {
            List<String> data = new List<String>();
            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT DISTINCT [CMPT] FROM [FM_FORESTRY_DATA] WHERE 
                ");

                string wstr = string.Empty;
                wstr += "(";
                List<SqlParameter> p = new List<SqlParameter>();
                int cc = 0;
                foreach (string s in _postData.Dist)
                {
                    if (cc != 0) wstr += " OR ";

                    wstr += " [DIST]=@DIST_" + cc + " ";
                    p.Add(new SqlParameter("@DIST_" + cc, s));

                    cc++;
                }

                wstr += ") AND (";

                int cc2 = 0;
                foreach (string s in _postData.Wid)
                {
                    if (cc2 != 0) wstr += " OR ";

                    wstr += " [WKNG]=@WKNG_" + cc2 + " ";
                    p.Add(new SqlParameter("@WKNG_" + cc2, s));

                    cc2++;
                }

                wstr += " ) ORDER BY [CMPT] ";
                strSQL += wstr;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    string tmp = string.Empty;
                    tmp += r["CMPT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }

        public List<ProjectManagementModel.ForestData> GetChangeForestData(ProjectManagementModel.PostGetChangeForestData _postData)
        {
            List<ProjectManagementModel.ForestData> data = new List<ProjectManagementModel.ForestData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT DISTINCT [FM_FORESTRY_DATA].*, [FM_C_WKNG].NAME as WeildName, [FM_C_DIST].[NAME] as DistName, [FM_GEO_DATA].[SHAPE84].STAsText() as WKT,
                                    (SELECT COUNT(NEW_SID) FROM FCM_CONNECTION WHERE [FM_TYPE] = 1 AND [FM_ID] = [FM_FORESTRY_DATA].[SID]) as HasChange
                    FROM [FM_FORESTRY_DATA] 
                    LEFT JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID] = 1 AND [FM_GEO_DATA].[FM_ID] = [FM_FORESTRY_DATA].[SID] 
                    LEFT JOIN [FM_C_WKNG] on [FM_C_WKNG].WID = [FM_FORESTRY_DATA].WKNG AND [FM_C_WKNG].DIST = [FM_FORESTRY_DATA].DIST 
                    LEFT JOIN [FM_C_DIST] on [FM_C_DIST].DID = [FM_FORESTRY_DATA].DIST 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                string whereSQL = string.Empty;
                if (_postData.Dist != null) //條件管理處編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";

                    int cc = 0;
                    foreach (string s in _postData.Dist)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FM_FORESTRY_DATA].[DIST] = @DIST_" + cc + " ";

                        p.Add(new SqlParameter("@DIST_" + cc, s));
                        cc++;
                    }
                    whereSQL += " ) ";
                }
                if (_postData.Wid != null) //條件事業區編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    int cc = 0;
                    foreach (string s in _postData.Wid)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FM_FORESTRY_DATA].[WKNG] = @WKNG_" + cc + " ";

                        p.Add(new SqlParameter("@WKNG_" + cc, s));

                        cc++;
                    }
                    whereSQL += " ) ";
                }
                if (_postData.Cmpt != null) //指定林班號
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    else whereSQL += " AND ";
                    whereSQL += " [FM_FORESTRY_DATA].[CMPT] = @CMPT ";

                    p.Add(new SqlParameter("@CMPT", _postData.Cmpt));
                }
                if (_postData.Revision != null) //修訂提示
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    else whereSQL += " AND ";

                    if (_postData.Revision == "1") // 無異動地籍
                    {
                        whereSQL += " (SELECT COUNT(NEW_SID) FROM FCM_CONNECTION WHERE [FM_TYPE] = 1 AND [FM_ID] = [FM_FORESTRY_DATA].[SID]) = 0 ";
                    }
                    else if (_postData.Revision == "2") // 有異動地籍
                    {
                        whereSQL += " (SELECT COUNT(NEW_SID) FROM FCM_CONNECTION WHERE [FM_TYPE] = 1 AND [FM_ID] = [FM_FORESTRY_DATA].[SID]) > 0 ";
                    }
                }

                if (whereSQL == "") whereSQL += " WHERE ";
                else whereSQL += " AND ";
                whereSQL += @"
                    [YEAR] =
                    (SELECT MAX([YEAR])
                    FROM FM_FORESTRY_DATA)
                ";

                strSQL += whereSQL + @" ORDER BY [FM_FORESTRY_DATA].[WKNG], [FM_FORESTRY_DATA].[CMPT] ";
                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    // 處理WKT
                    string wkt = r["WKT"].ToString();
                    string qSQL = @"
                        SELECT SHAPE84.STBuffer(0.0000000001).STAsText() as WKT
                        FROM [FC_GEO_DATA]
                        WHERE FC_ID IN ( 
                            SELECT SID
                            FROM [FCM_FORESTRY_ORIGIN]
                            WHERE REMOVED_OWNER_VER IS NOT NULL AND [FM_ID]=@fmid
                        )
                    ";

                    List<SqlParameter> qp = new List<SqlParameter>();
                    qp.Add(new SqlParameter("@fmid", r["SID"].ToString()));
                    DataTable qdt = baseDao.getDataTable(qSQL, qp.ToArray());

                    foreach (DataRow r2 in qdt.Rows)
                    {
                        string dSQL = String.Format(@"
                            DECLARE @g geometry;
                            DECLARE @h geometry;
                            SET @g = geometry::STGeomFromText('{0}', 0);
                            SET @h = geometry::STGeomFromText('{1}', 0);
                            SELECT @g.STDifference(@h).ToString() as dwkt;
                        ", wkt, r2["WKT"].ToString());

                        DataTable ddt = baseDao.getDataTable(dSQL);

                        wkt = ddt.Rows[0]["dwkt"].ToString();
                    }

                    string create = r["FMT_ID_CREATE"].ToString();
                    string destroy = r["FMT_ID_DESTORY"].ToString();

                    if ((create == "" && destroy == "") || (create != "" && destroy != "")) // 沒有變動 或 被異動捨棄
                    {
                        ProjectManagementModel.ForestData tmp = new ProjectManagementModel.ForestData();

                        tmp.Sid = r["SID"].ToString();
                        tmp.DistName = r["DistName"].ToString();
                        tmp.Dist = r["DIST"].ToString();
                        tmp.Area_ha = r["AREA_HA"].ToString();
                        tmp.Edition = r["EDITION"].ToString();
                        tmp.Wkng = r["WKNG"].ToString();
                        tmp.WeildName = r["WeildName"].ToString();
                        tmp.Cmpt = r["CMPT"].ToString();
                        tmp.Wkt = wkt;

                        data.Add(tmp);
                    }
                    else if (create != "") // 只有新增(判斷是否已過審核)
                    {
                        string cSQL = @"
                            SELECT * FROM [FMT_FORESTRY_LIST]
                            WHERE [UID]=@UID 
                        ";

                        List<SqlParameter> p2 = new List<SqlParameter>();

                        p2.Add(new SqlParameter("@UID", create));

                        DataTable dt2 = baseDao.getDataTable(cSQL, p2.ToArray());

                        if (dt2.Rows.Count > 0)
                        {
                            string check = dt2.Rows[0]["CHECK_USERID"].ToString();
                            if (check != "") // 審核過要正常顯示
                            {
                                ProjectManagementModel.ForestData tmp = new ProjectManagementModel.ForestData();

                                tmp.Sid = r["SID"].ToString();
                                tmp.DistName = r["DistName"].ToString();
                                tmp.Dist = r["DIST"].ToString();
                                tmp.Area_ha = r["AREA_HA"].ToString();
                                tmp.Edition = r["EDITION"].ToString();
                                tmp.Wkng = r["WKNG"].ToString();
                                tmp.WeildName = r["WeildName"].ToString();
                                tmp.Cmpt = r["CMPT"].ToString();
                                tmp.Wkt = wkt;

                                data.Add(tmp);
                            }
                        }
                    }
                    else if (destroy != "") // 只有刪除(判斷是否已過審核)
                    {
                        string cSQL = @"
                            SELECT * FROM [FMT_FORESTRY_LIST]
                            WHERE [UID]=@UID
                        ";

                        List<SqlParameter> p3 = new List<SqlParameter>();

                        p3.Add(new SqlParameter("@UID", destroy));

                        DataTable dt3 = baseDao.getDataTable(cSQL, p3.ToArray());

                        if (dt3.Rows.Count > 0)
                        {
                            string check = dt3.Rows[0]["CHECK_USERID"].ToString();
                            if (check == "") // 還沒審核過要正常顯示
                            {
                                ProjectManagementModel.ForestData tmp = new ProjectManagementModel.ForestData();

                                tmp.Sid = r["SID"].ToString();
                                tmp.DistName = r["DistName"].ToString();
                                tmp.Dist = r["DIST"].ToString();
                                tmp.Area_ha = r["AREA_HA"].ToString();
                                tmp.Edition = r["EDITION"].ToString();
                                tmp.Wkng = r["WKNG"].ToString();
                                tmp.WeildName = r["WeildName"].ToString();
                                tmp.Cmpt = r["CMPT"].ToString();
                                tmp.Wkt = wkt;

                                data.Add(tmp);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.ProtectionNumber> GetProtectionNumbers(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            List<ProjectManagementModel.ProtectionNumber> data = new List<ProjectManagementModel.ProtectionNumber>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT DISTINCT [PF_ID], [FMT_ID_CREATE], [FMT_ID_DESTORY] FROM [FM_PROTECTION_DATA] 
                    LEFT JOIN [FM_PROTECTION_TYPE] on [FM_PROTECTION_TYPE].[FM_ID] = [FM_PROTECTION_DATA].[SID] 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                string whereSQL = string.Empty;
                if (_postData.Dist != null) //條件管理處編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";

                    int cc = 0;
                    foreach (string s in _postData.Dist)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FM_PROTECTION_DATA].[DIST] = @DIST_" + cc + " ";

                        p.Add(new SqlParameter("@DIST_" + cc, s));
                        cc++;
                    }
                    whereSQL += " ) ";
                }
                if (_postData.Pftype != null) //條件保安林類型
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    int cc = 0;
                    foreach (string s in _postData.Pftype)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FM_PROTECTION_TYPE].[PID] = @PFTYPE_" + cc + " ";

                        p.Add(new SqlParameter("@PFTYPE_" + cc, s));

                        cc++;
                    }
                    whereSQL += " ) ";
                }

                strSQL += whereSQL;
                strSQL += " ORDER BY [PF_ID] ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    string create = r["FMT_ID_CREATE"].ToString();
                    string destroy = r["FMT_ID_DESTORY"].ToString();

                    if ((create == "" && destroy == "") || (create != "" && destroy != "")) // 沒有變動 或 被異動捨棄
                    {
                        ProjectManagementModel.ProtectionNumber tmp = new ProjectManagementModel.ProtectionNumber();
                        tmp.Pfid = r["PF_ID"].ToString();

                        data.Add(tmp);
                    }
                    else if (create != "") // 只有新增(判斷是否已過審核)
                    {
                        string cSQL = @"
                            SELECT * FROM [FMT_FORESTRY_LIST]
                            WHERE [UID]=@UID
                        ";

                        List<SqlParameter> p2 = new List<SqlParameter>();
                        p2.Add(new SqlParameter("@UID", create));

                        DataTable dt2 = baseDao.getDataTable(cSQL, p2.ToArray());

                        if (dt2.Rows.Count > 0)
                        {
                            string check = dt2.Rows[0]["CHECK_USERID"].ToString();
                            if (check != "") //審核過要正常顯示
                            {
                                ProjectManagementModel.ProtectionNumber tmp = new ProjectManagementModel.ProtectionNumber();
                                tmp.Pfid = r["PF_ID"].ToString();

                                data.Add(tmp);
                            }
                        }
                    }
                    else if (destroy != "") // 只有刪除(判斷是否已過審核)
                    {
                        string cSQL = @"
                            SELECT * FROM [FMT_FORESTRY_LIST]
                            WHERE [UID]=@UID
                        ";

                        List<SqlParameter> p3 = new List<SqlParameter>();
                        p3.Add(new SqlParameter("@UID", destroy));

                        DataTable dt3 = baseDao.getDataTable(cSQL, p3.ToArray());

                        if (dt3.Rows.Count > 0)
                        {
                            string check = dt3.Rows[0]["CHECK_USERID"].ToString();
                            if (check == "") //還沒審核過要正常顯示
                            {
                                ProjectManagementModel.ProtectionNumber tmp = new ProjectManagementModel.ProtectionNumber();
                                tmp.Pfid = r["PF_ID"].ToString();

                                data.Add(tmp);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.ProtectionData> GetProtectionData(ProjectManagementModel.PostGetChangeProtectionData _postData, bool includeExportYear = false)
        {
            List<ProjectManagementModel.ProtectionData> data = new List<ProjectManagementModel.ProtectionData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FM_PROTECTION_DATA].*, [FM_C_DIST].[NAME] as DistName, [FM_C_PFTYPE].[NAME] as PfName, [FM_GEO_DATA].[SHAPE84].STAsText() as WKT" + (includeExportYear ? @", (SELECT TOP (1) revision.[YEAR] FROM [FMT_PROTECTION_LIST] revision WHERE revision.[FM_ID]=[FM_PROTECTION_DATA].[SID] AND revision.[FINISHTIME] IS NOT NULL ORDER BY revision.[YEAR] DESC) AS ExportYear" : "") + @"
                        FROM [FM_PROTECTION_DATA]
                        LEFT JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID] = 2 AND [FM_GEO_DATA].[FM_ID] = [FM_PROTECTION_DATA].[SID] 
                        LEFT JOIN [FM_PROTECTION_TYPE] on [FM_PROTECTION_TYPE].[FM_ID] = [FM_PROTECTION_DATA].[SID] 
                        LEFT JOIN [FM_C_PFTYPE] on [FM_C_PFTYPE].[PID] = [FM_PROTECTION_TYPE].[PID] 
                        LEFT JOIN [FM_C_DIST] on [FM_C_DIST].[DID] = [FM_PROTECTION_DATA].[DIST]
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                string whereSQL = string.Empty;
                if (_postData.Dist != null) //條件管理處編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";

                    int cc = 0;
                    foreach (string s in _postData.Dist)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FM_PROTECTION_DATA].[DIST] = @DIST_" + cc + " ";

                        p.Add(new SqlParameter("@DIST_" + cc, s));
                        cc++;
                    }
                    whereSQL += " ) ";
                }
                if (_postData.Pftype != null) //條件保安林類型
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    int cc = 0;
                    foreach (string s in _postData.Pftype)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FM_PROTECTION_TYPE].[PID] = @PFTYPE_" + cc + " ";

                        p.Add(new SqlParameter("@PFTYPE_" + cc, s));

                        cc++;
                    }
                    whereSQL += " ) ";
                }
                if (_postData.Pfid != null) //保安林編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    else whereSQL += " AND ";
                    whereSQL += " [FM_PROTECTION_DATA].[PF_ID] = @PF_ID ";

                    p.Add(new SqlParameter("@PF_ID", _postData.Pfid));
                }
                if (_postData.Forest != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    else whereSQL += " AND ";
                    whereSQL += " ([FM_PROTECTION_DATA].[CNAME] like '%' + @CNAME + '%' OR [FM_PROTECTION_DATA].[PF_ID] = @CNAME) ";

                    p.Add(new SqlParameter("@CNAME", _postData.Forest));
                }
                if (_postData.Revision != null) //修訂提示
                {
                }

                if (whereSQL == "") whereSQL += " WHERE [FM_PROTECTION_DATA].[DestroyTime] is null ";
                else whereSQL += " AND [FM_PROTECTION_DATA].[DestroyTime] is null ";

                strSQL += whereSQL;
                strSQL += " ORDER BY [PF_ID] ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    string sid = r["SID"].ToString();
                    var existing = data.Find(item => item.Sid == sid);
                    if (existing != null)
                    {
                        if (includeExportYear) existing.PfName += "," + r["PfName"].ToString();
                        continue;
                    }

                    string create = r["FMT_ID_CREATE"].ToString();
                    string destroy = r["FMT_ID_DESTORY"].ToString();

                    if ((create == "" && destroy == "") || (create != "" && destroy != "")) // 沒有變動 或 被異動捨棄
                    {
                        ProjectManagementModel.ProtectionData tmp = new ProjectManagementModel.ProtectionData();

                        tmp.Sid = r["SID"].ToString();
                        tmp.DistName = r["DistName"].ToString();
                        tmp.Dist = r["DIST"].ToString();
                        tmp.Area_ha = r["AREA_HA"].ToString();
                        tmp.Edition = r["EDITION"].ToString();
                        if (includeExportYear) tmp.Year = r["ExportYear"].ToString();
                        tmp.Pfid = r["PF_ID"].ToString();
                        tmp.Wkt = r["WKT"].ToString();

                        string dSQL = @"
                            SELECT DISTINCT [FM_C_PFTYPE].[NAME] as pftypeName, [FM_PROTECTION_TYPE].[PID]
                            FROM [FM_PROTECTION_DATA]
                            INNER JOIN [FM_PROTECTION_TYPE] on [FM_PROTECTION_TYPE].[FM_ID] = [FM_PROTECTION_DATA].[SID]
                            INNER JOIN [FM_C_PFTYPE] on [FM_C_PFTYPE].[PID] = [FM_PROTECTION_TYPE].[PID]
                            LEFT JOIN [FMT_PROTECTION_LIST] on [FM_PROTECTION_DATA].[SID] = [FMT_PROTECTION_LIST].[FM_ID] 
                            WHERE [FM_PROTECTION_DATA].[SID]=@SID;
                        ";

                        List<SqlParameter> p2 = new List<SqlParameter>();
                        p2.Add(new SqlParameter("@SID", r["SID"].ToString()));
                        DataTable dt2 = baseDao.getDataTable(dSQL, p2.ToArray());

                        string pftypeNameStr = "";

                        foreach (DataRow r2 in dt2.Rows)
                        {
                            if (pftypeNameStr != "")
                            {
                                pftypeNameStr += ",";
                            }
                            pftypeNameStr += r2["pftypeName"].ToString();
                        }

                        tmp.PfName = pftypeNameStr;

                        data.Add(tmp);
                    }
                    else if (create != "") // 只有新增(判斷是否已過審核)
                    {
                        string cSQL = @"
                            SELECT * FROM [FMT_FORESTRY_LIST]
                            WHERE [UID]=@UID
                        ";

                        List<SqlParameter> p2 = new List<SqlParameter>();
                        p2.Add(new SqlParameter("@UID", create));

                        DataTable dt2 = baseDao.getDataTable(cSQL, p2.ToArray());

                        if (dt2.Rows.Count > 0)
                        {
                            string check = dt2.Rows[0]["CHECK_USERID"].ToString();
                            if (check != "") //審核過要正常顯示
                            {
                                ProjectManagementModel.ProtectionData tmp = new ProjectManagementModel.ProtectionData();

                                tmp.Sid = r["SID"].ToString();
                                tmp.DistName = r["DistName"].ToString();
                                tmp.Dist = r["DIST"].ToString();
                                tmp.Area_ha = r["AREA_HA"].ToString();
                                tmp.Edition = r["EDITION"].ToString();
                                if (includeExportYear) tmp.Year = r["ExportYear"].ToString();
                                tmp.Pfid = r["PF_ID"].ToString();
                                tmp.Wkt = r["WKT"].ToString();

                                string dSQL = @"
                                    SELECT DISTINCT [FM_C_PFTYPE].[NAME] as pftypeName, [FM_PROTECTION_TYPE].[PID]
                                    FROM [FM_PROTECTION_DATA]
                                    INNER JOIN [FM_PROTECTION_TYPE] on [FM_PROTECTION_TYPE].[FM_ID] = [FM_PROTECTION_DATA].[SID]
                                    INNER JOIN [FM_C_PFTYPE] on [FM_C_PFTYPE].[PID] = [FM_PROTECTION_TYPE].[PID]
                                    LEFT JOIN [FMT_PROTECTION_LIST] on [FM_PROTECTION_DATA].[SID] = [FMT_PROTECTION_LIST].[FM_ID] 
                                    WHERE [FM_PROTECTION_DATA].[SID]=@SID;
                                ";

                                List<SqlParameter> p3 = new List<SqlParameter>();
                                p3.Add(new SqlParameter("@SID", r["SID"].ToString()));
                                DataTable dt3 = baseDao.getDataTable(dSQL, p3.ToArray());

                                string pftypeNameStr = "";

                                foreach (DataRow r2 in dt3.Rows)
                                {
                                    if (pftypeNameStr != "")
                                    {
                                        pftypeNameStr += ",";
                                    }
                                    pftypeNameStr += r2["pftypeName"].ToString();
                                }

                                tmp.PfName = pftypeNameStr;

                                data.Add(tmp);
                            }
                        }
                    }
                    else if (destroy != "") // 只有刪除(判斷是否已過審核)
                    {
                        string cSQL = @"
                            SELECT * FROM [FMT_FORESTRY_LIST]
                            WHERE [UID]=@UID
                        ";

                        List<SqlParameter> p3 = new List<SqlParameter>();
                        p3.Add(new SqlParameter("@UID", destroy));

                        DataTable dt3 = baseDao.getDataTable(cSQL, p3.ToArray());

                        if (dt3.Rows.Count > 0)
                        {
                            string check = dt3.Rows[0]["CHECK_USERID"].ToString();
                            if (check == "") //還沒審核過要正常顯示
                            {
                                bool alreadyhas = false;
                                foreach (ProjectManagementModel.ProtectionData dd in data)
                                {
                                    if (dd.Sid == r["SID"].ToString())
                                    {
                                        dd.PfName += ',' + r["PfName"].ToString();
                                        alreadyhas = true;
                                        break;
                                    }
                                }
                                if (alreadyhas == false)
                                {
                                    ProjectManagementModel.ProtectionData tmp = new ProjectManagementModel.ProtectionData();

                                    tmp.Sid = r["SID"].ToString();
                                    tmp.DistName = r["DistName"].ToString();
                                    tmp.Dist = r["DIST"].ToString();
                                    tmp.Area_ha = r["AREA_HA"].ToString();
                                    tmp.Edition = r["EDITION"].ToString();
                                    if (includeExportYear) tmp.Year = r["ExportYear"].ToString();
                                    tmp.Pfid = r["PF_ID"].ToString();
                                    tmp.PfName = r["PfName"].ToString();
                                    tmp.Wkt = r["WKT"].ToString();

                                    data.Add(tmp);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.RecreationData> GetRecreationData(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            List<ProjectManagementModel.RecreationData> data = new List<ProjectManagementModel.RecreationData>();
            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FM_RECREATION_DATA].*, [FM_C_DIST].NAME as DistName, [FM_GEO_DATA].[SHAPE97].STAsText() as WKT 
                        FROM [FM_RECREATION_DATA]
                        LEFT JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID] = 3 AND [FM_GEO_DATA].[FM_ID] = [FM_RECREATION_DATA].[SID] 
                        LEFT JOIN [FM_C_DIST] on [FM_C_DIST].DID = [FM_RECREATION_DATA].DIST 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                string whereSQL = string.Empty;
                if (_postData.Dist != null) //條件管理處編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    whereSQL += " [FM_RECREATION_DATA].[DIST] = @DIST ";

                    p.Add(new SqlParameter("@DIST", _postData.Dist));
                }

                strSQL += whereSQL;
                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.RecreationData tmp = new ProjectManagementModel.RecreationData();

                    tmp.Sid = r["SID"].ToString();
                    tmp.DistName = r["DistName"].ToString() == "" ? "其他" : r["DistName"].ToString();
                    tmp.ReName = r["NAME"].ToString();
                    tmp.Wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.ResearchData> GetResearchData(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            List<ProjectManagementModel.ResearchData> data = new List<ProjectManagementModel.ResearchData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FM_RESEARCH_DATA].*, [FM_GEO_DATA].[SHAPE97].STAsText() as WKT 
                        FROM [FM_RESEARCH_DATA]
                        LEFT JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID] = 4 AND [FM_GEO_DATA].[FM_ID] = [FM_RESEARCH_DATA].[SID] 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                string whereSQL = string.Empty;
                if (_postData.Dist != null) //條件管理處編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    whereSQL += " [FM_RESEARCH_DATA].[MANAGER] = @MANAGER ";

                    p.Add(new SqlParameter("@MANAGER", _postData.Dist));
                }

                strSQL += whereSQL;
                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.ResearchData tmp = new ProjectManagementModel.ResearchData();
                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["NAME"].ToString();
                    tmp.Manager = r["MANAGER"].ToString();
                    tmp.Wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.AssociateOption> GetAssociateOption(ProjectManagementModel.PostAssociateOption _postData)
        {
            List<ProjectManagementModel.AssociateOption> data = new List<ProjectManagementModel.AssociateOption>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FC_NOW_LAND_TEMP_84].[LAND_CODE], Convert(decimal(18,2),[REG_AREA]) as REG_AREA, [FC_NOW_LAND_TEMP_84].[REG_DATE], [FC_NOW_LAND_TEMP_84].[PM_NO], [FC_NOW_LAND_TEMP_84].[PC_NO],[FC_NOW_LAND_TEMP_84].[COUNTY_C] as CountyName, [FC_NOW_LAND_TEMP_84].[TOWN_C] as TownName, [FCM_CONNECTION].[FC_ID] as fcid, 
                    [FC_NOW_LAND_TEMP_84].[LC_LASS_C] as LclassName, [FC_NOW_LAND_TEMP_84].[ZONING_C] as ZoningName, [FCM_CONNECTION].[UPDATETIME] as Updatetime, [FC_NOW_LAND_TEMP_84].[SEC_C], [FC_NOW_LAND_TEMP_84].[SEC_C_SUB], [FC_NOW_LAND_TEMP_84].[MANAGER] as owner_manage, [FC_NOW_LAND_TEMP_84].[OWN] as owner_type, 
                    [NEW_SID], [FC_NOW_LAND_TEMP_84].[SC_NO] as [SEC], [FC_NOW_LAND_TEMP_84].[UNIT_C], [FC_NOW_LAND_TEMP_84].[LAND_NUMBER], [FCM_CONNECTION].[FC_RATIO], [FC_NOW_LAND_TEMP_84].[VER], [FC_NOW_LAND_TEMP_84].[O_VER]
                    FROM [FCM_CONNECTION]
                    INNER JOIN [FC_NOW_LAND_TEMP_84] on [FCM_CONNECTION].[FC_ID] = [FC_NOW_LAND_TEMP_84].[SID] 
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                if (_postData.Find == null || _postData.Find == "fmid")
                {
                    strSQL += @"
                        WHERE [FCM_CONNECTION].[FM_TYPE]=@TYPE AND [FCM_CONNECTION].[FM_ID]=@FM_ID AND [FCM_CONNECTION].[FC_RATIO] > 0.01 AND ([FCM_CONNECTION].[REMOVED] <> '1' OR [FCM_CONNECTION].[REMOVED] is null)
                        ORDER BY [COUNTY_CODE], [TOWN_CODE], [SC_NO], [PM_NO], [PC_NO]
                    ";

                    p.Add(new SqlParameter("@TYPE", _postData.Type));
                    p.Add(new SqlParameter("@FM_ID", _postData.Fmid));
                }
                else if (_postData.Find == "dist")
                {
                    strSQL += @"
                        INNER JOIN [FM_PROTECTION_DATA] on [FM_PROTECTION_DATA].[SID]=[FCM_CONNECTION].[FM_ID]
                        INNER JOIN [FM_C_DIST] on [FM_C_DIST].[DID]=[FM_PROTECTION_DATA].[DIST]
                        WHERE [FCM_CONNECTION].[FM_TYPE]=@TYPE AND [FM_C_DIST].[NAME]=@FM_ID AND [FCM_CONNECTION].[FC_RATIO] > 0.01 AND ([FCM_CONNECTION].[REMOVED] <> '1' OR [FCM_CONNECTION].[REMOVED] is null)
                        ORDER BY [COUNTY_CODE], [TOWN_CODE], [SC_NO], [PM_NO], [PC_NO]
                    ";

                    p.Add(new SqlParameter("@TYPE", _postData.Type));
                    p.Add(new SqlParameter("@FM_ID", _postData.Fmid));
                }
                else if (_postData.Find == "allrange")
                {
                    strSQL += @"
                        INNER JOIN [FM_OTHER_DATA] on [FM_OTHER_DATA].[SID]=[FCM_CONNECTION].[FM_ID]
                        WHERE [FM_OTHER_DATA].[VALID_VER]=(SELECT [VALID_VER] FROM [FM_OTHER_DATA] WHERE [SID]=@FM_ID)
                        ORDER BY [COUNTY_CODE], [TOWN_CODE], [SC_NO], [PM_NO], [PC_NO]
                    ";

                    p.Add(new SqlParameter("@TYPE", _postData.Type));
                    p.Add(new SqlParameter("@FM_ID", _postData.Fmid));
                }

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.AssociateOption tmp = new ProjectManagementModel.AssociateOption();

                    tmp.Fcid = r["fcid"].ToString();
                    tmp.LandCode = r["LAND_CODE"].ToString();
                    tmp.CityName = r["CountyName"].ToString();
                    tmp.TownName = r["TownName"].ToString();
                    tmp.RegArea = r["REG_AREA"].ToString();
                    tmp.RegDate = r["REG_DATE"].ToString();
                    tmp.PmNo = r["PM_NO"].ToString();
                    tmp.PcNo = r["PC_NO"].ToString();
                    tmp.LandName = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.ZoningName = r["ZoningName"].ToString();
                    tmp.LclassName = r["LclassName"].ToString();
                    tmp.Own = r["owner_type"].ToString();
                    tmp.Manager = r["owner_manage"].ToString();
                    tmp.HasNew = r["NEW_SID"].ToString();
                    tmp.LandNo = r["LAND_NUMBER"].ToString();
                    tmp.Unit = r["UNIT_C"].ToString();
                    tmp.Version = r["VER"].ToString();
                    tmp.OVersion = r["O_VER"].ToString();
                    tmp.Sec = r["SEC"].ToString();
                    tmp.Ratio = r["FC_RATIO"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.AssociateOptionMap> GetAssociateOptionMaps(ProjectManagementModel.PostAssociateOption _postData)
        {
            List<ProjectManagementModel.AssociateOptionMap> data = new List<ProjectManagementModel.AssociateOptionMap>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FCM_CONNECTION].*, [FC_NOW_LAND_TEMP_84].[PM_NO], [FC_NOW_LAND_TEMP_84].[PC_NO], [FC_NOW_LAND_TEMP_84].[LAND_CODE], [FC_NOW_LAND_TEMP_84].[SHAPE84].STAsText() as WKT 
                    FROM [FCM_CONNECTION]
                    INNER JOIN [FC_NOW_LAND_TEMP_84] on [FCM_CONNECTION].[FC_ID] = [FC_NOW_LAND_TEMP_84].[SID] 
                    WHERE [FCM_CONNECTION].[FM_TYPE]=@TYPE AND [FCM_CONNECTION].[FM_ID]=@FM_ID AND [FCM_CONNECTION].[FC_RATIO] > 0.01 AND ([FCM_CONNECTION].[REMOVED] <> '1' OR [FCM_CONNECTION].[REMOVED] is null)
                    ORDER BY [UPDATETIME] DESC
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@TYPE", _postData.Type));
                p.Add(new SqlParameter("@FM_ID", _postData.Fmid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    bool exists = data.Any(p => p.Fcid == r["FC_ID"].ToString());
                    if (exists) continue;

                    ProjectManagementModel.AssociateOptionMap tmp = new ProjectManagementModel.AssociateOptionMap();

                    tmp.Fcid = r["FC_ID"].ToString();
                    tmp.Wkt = r["WKT"].ToString();
                    tmp.LandCode = r["LAND_CODE"].ToString();
                    tmp.LandNo = r["PM_NO"].ToString() + "-" + r["PC_NO"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.AssociateOptionMap> GetOtherAssociateOptionMaps(ProjectManagementModel.PostAssociateOption _postData)
        {
            List<ProjectManagementModel.AssociateOptionMap> data = new List<ProjectManagementModel.AssociateOptionMap>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT A.[SID]  
                        ,A.[LAND_CODE]
                        ,A.[PM_NO]
                        ,A.[PC_NO]
                        ,B.SHAPE97.STAsText() as WKT 
                        FROM [FMT_FORESTRY_OTHERLAND] AS A 
                        JOIN [FMT_FORESTRY_OTHERLAND_GEO] AS B ON A.SID = B.OTHER_ID
                    WHERE [LIST_ID] IN (
                        SELECT [SID]
                        FROM [FMT_FORESTRY_LIST]
                        WHERE CHECK_STATUS = 3
                    ) AND REMOVED_OWNER_VER IS NULL
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.AssociateOptionMap tmp = new ProjectManagementModel.AssociateOptionMap();

                    tmp.Fcid = r["SID"].ToString();
                    tmp.Wkt = r["WKT"].ToString();
                    tmp.LandCode = r["LAND_CODE"].ToString();
                    tmp.LandNo = r["PM_NO"].ToString() + "-" + r["PC_NO"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.AssociateOptionForest> GetAssociateOptionForForest(ProjectManagementModel.PostAssociateOption _postData, bool includePlanning = false)
        {
            List<ProjectManagementModel.AssociateOptionForest> data = new List<ProjectManagementModel.AssociateOptionForest>();

            try
            {
                string planningColumns = includePlanning ? ", planning.[IS_URBAN], planning.[URBAN_TYPE]" : "";
                string strSQL = @"
                    SELECT [SID], [LAND_CODE], Convert(decimal(18,2),[REG_AREA]) as REG_AREA, [REG_DATE], [PM_NO], [PC_NO], [COUNTY_C] as CountyName, [TOWN_C] as TownName, [LC_LASS_C] as LclassName, [ZONING_C] as ZoningName,
                           [BUILDDATE] as Updatetime, [SEC_C], [SEC_C_SUB], [MANAGER] as owner_manage, [OWN] as owner_type, [SC_NO] as [SEC], [UNIT_C], [LAND_NUMBER],
                           [FC_RATIO], [NEW_SID], [O_VER], [VER], [WKNG_NAME], [CMPT], [SHAPE84].STAsText() as WKT" + planningColumns + @"
                    FROM [FM_FORESTRY_LAND] forest";
                if (includePlanning)
                {
                    strSQL += @"
                        OUTER APPLY (
                            SELECT land.[IS_URBAN], land.[URBAN_TYPE]
                            FROM [FC_NOW_LAND_TEMP_84] land
                            WHERE land.[SID]=forest.[SID] AND land.[LAND_CODE]=forest.[LAND_CODE]
                        ) AS planning";
                }

                List<SqlParameter> p = new List<SqlParameter>();

                if (_postData.Find == null || _postData.Find == "fmid")
                {
                    strSQL += " WHERE [FM_ID]=@FM_ID ";
                    p.Add(new SqlParameter("@FM_ID", _postData.Fmid));
                }
                else if (_postData.Find == "wkng")
                {
                    strSQL += " WHERE [WKNG]=@WKNG ";
                    p.Add(new SqlParameter("@WKNG", _postData.Fmid));
                }
                else if (_postData.Find == "dist")
                {
                    strSQL += " WHERE [DIST_NAME]=@DIST ";
                    p.Add(new SqlParameter("@DIST", _postData.Fmid));
                }

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.AssociateOptionForest tmp = new ProjectManagementModel.AssociateOptionForest();

                    tmp.Fcid = r["SID"].ToString();
                    tmp.LandCode = r["LAND_CODE"].ToString();
                    tmp.CityName = r["CountyName"].ToString();
                    tmp.TownName = r["TownName"].ToString();
                    tmp.RegArea = r["REG_AREA"].ToString();
                    tmp.RegDate = r["REG_DATE"].ToString();
                    tmp.PmNo = r["PM_NO"].ToString();
                    tmp.PcNo = r["PC_NO"].ToString();
                    tmp.LandName = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.ZoningName = r["ZoningName"].ToString();
                    tmp.LclassName = r["LclassName"].ToString();
                    if (includePlanning)
                    {
                        tmp.IsUrban = r["IS_URBAN"].ToString();
                        tmp.UrbanType = r["URBAN_TYPE"].ToString();
                    }
                    tmp.WkngName = r["WKNG_NAME"].ToString();
                    tmp.Cmpt = r["CMPT"].ToString();
                    tmp.Own = r["owner_type"].ToString();
                    tmp.Manager = r["owner_manage"].ToString();
                    tmp.LandNo = r["LAND_NUMBER"].ToString();
                    tmp.Unit = r["UNIT_C"].ToString();
                    tmp.Sec = r["SEC"].ToString();
                    tmp.Ratio = r["FC_RATIO"].ToString();
                    tmp.Version = r["VER"].ToString();
                    tmp.OVersion = r["O_VER"].ToString();
                    tmp.Wkt = r["WKT"].ToString();
                    tmp.HasNew = r["NEW_SID"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public ProjectManagementModel.ForestDetailData GetDetailForestData(ProjectManagementModel.PostDetailDataFind _postData)
        {
            ProjectManagementModel.ForestDetailData data = new ProjectManagementModel.ForestDetailData();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT ffd.*, fcd.[Name] as DistName, fcw.[NAME] as WeildName, fcw.[WID]
                    FROM [FM_FORESTRY_DATA] as ffd 
                    LEFT JOIN [FM_C_DIST] as fcd on fcd.[DID] = ffd.[DIST] 
                    LEFT JOIN [FM_C_WKNG] as fcw on fcw.[DIST] = ffd.[DIST] AND fcw.[WID] = ffd.[WKNG] 
                    WHERE ffd.[SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.id));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    data.Sid = r["SID"].ToString();
                    data.Dist = r["DIST"].ToString();
                    data.DistName = r["DistName"].ToString();
                    data.WeildName = r["WeildName"].ToString();
                    data.Wkng = r["WID"].ToString();
                    data.Cmpt = r["CMPT"].ToString();
                    data.Area_ha = r["AREA_HA"].ToString();
                    data.Edition = r["EDITION"].ToString();
                    data.UpdateTime = r["UPDATETIME"].ToString();
                    data.Year = r["YEAR"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public ProjectManagementModel.ProtectionDetailData GetDetailProtectionData(ProjectManagementModel.PostDetailDataFind _postData)
        {
            ProjectManagementModel.ProtectionDetailData data = new ProjectManagementModel.ProtectionDetailData();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT fpd.*,  fcd.[Name] as DistName, fcp.NAME as PfName, fpt.[PID]
                        FROM [FM_PROTECTION_DATA] as fpd
                        LEFT JOIN [FM_C_DIST] as fcd on fcd.[DID] = fpd.[DIST]
                        LEFT JOIN [FM_PROTECTION_TYPE] as fpt on fpt.[FM_ID] = fpd.[SID]
                        LEFT JOIN [FM_C_PFTYPE] as fcp on fcp.[PID] = fpt.[PID]
                    WHERE fpd.[SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.id));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    data.Sid = r["SID"].ToString();
                    data.Dist = r["DIST"].ToString();
                    data.DistName = r["DistName"].ToString();
                    data.Pfid = r["PF_ID"].ToString();
                    data.Area_ha = r["AREA_HA"].ToString();
                    data.Edition = r["EDITION"].ToString();
                    data.UpdateTime = r["UPDATETIME"].ToString();
                    data.Forest = r["CNAME"].ToString();

                    string ySQL = string.Empty;
                    ySQL = string.Format(@"
                        SELECT [YEAR]
                        FROM [FMT_PROTECTION_LIST]
                        WHERE [FM_ID] = @SID AND [FINISHTIME] IS NOT NULL
                        ORDER BY [YEAR] DESC
                    ");

                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@SID", _postData.id));

                    DataTable dt2 = baseDao.getDataTable(ySQL, p2.ToArray());
                    if (dt2.Rows.Count > 0)
                    {
                        data.Year = dt2.Rows[0]["YEAR"].ToString();
                    }

                    data.PfName = "";
                    data.Pid = "";

                    foreach (DataRow rs in dt.Rows)
                    {
                        if (data.PfName.Contains(rs["PfName"].ToString()) == true) continue;
                        if (data.PfName != "") data.PfName += ",";
                        if (data.Pid != "") data.Pid += ",";
                        data.PfName += rs["PfName"].ToString();
                        data.Pid += rs["PID"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public ProjectManagementModel.RecreationDetailData GetDetailRecreationData(ProjectManagementModel.PostDetailDataFind _postData)
        {
            ProjectManagementModel.RecreationDetailData data = new ProjectManagementModel.RecreationDetailData();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT frd.*,  fcd.[Name] as DistName 
                        FROM [FM_RECREATION_DATA] as frd
                        LEFT JOIN [FM_C_DIST] as fcd on fcd.[DID] = frd.[DIST]
                    WHERE frd.[SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.id));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    data.Sid = r["SID"].ToString();
                    data.DistName = r["DistName"].ToString() == "" ? "其他" : r["DistName"].ToString();
                    data.Manager = r["MANAGER"].ToString();
                    data.ReName = r["NAME"].ToString();
                    data.ReName_EN = r["NAME_EN"].ToString();
                    data.Area_ha = r["AREA_HA"].ToString();
                    data.Publish = r["PUBLISH"].ToString();
                    data.Edition = r["EDITION"].ToString();
                    data.UpdateTime = r["UPDATETIME"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public ProjectManagementModel.ResearchDetailData GetDetailResearchDetailData(ProjectManagementModel.PostDetailDataFind _postData)
        {
            ProjectManagementModel.ResearchDetailData data = new ProjectManagementModel.ResearchDetailData();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT frd.*
                    FROM [FM_RESEARCH_DATA] as frd
                    WHERE frd.[SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.id));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    data.Sid = r["SID"].ToString();
                    data.Manager = r["MANAGER"].ToString();
                    data.Name = r["NAME"].ToString();
                    data.Area_ha = r["AREA_HA"].ToString();
                    data.Edition = r["EDITION"].ToString();
                    data.Note = r["NOTE"].ToString();
                    data.UpdateTime = r["UPDATETIME"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.PfTypeData> GetPfTypeList()
        {
            List<ProjectManagementModel.PfTypeData> data = new List<ProjectManagementModel.PfTypeData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM [FM_C_PFTYPE] 
                ");

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.PfTypeData tmp = new ProjectManagementModel.PfTypeData();
                    tmp.Pid = r["PID"].ToString();
                    tmp.PfTypeName = r["NAME"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public int UpdateFMDetailData_Forset(ProjectManagementModel.UpdataDetailData _postData)
        {
            int t = -1;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [FM_FORESTRY_DATA] 
                    SET [AREA_HA]=@AREA_HA, [EDITION]=@EDITION, [UPDATETIME]=GETDATE() 
                    WHERE [SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.id));

                if (_postData.area_ha != null)
                    p.Add(new SqlParameter("@AREA_HA", _postData.area_ha));
                else
                    p.Add(new SqlParameter("@AREA_HA", DBNull.Value));

                if (_postData.edition != null)
                    p.Add(new SqlParameter("@EDITION", _postData.edition));
                else
                    p.Add(new SqlParameter("@EDITION", DBNull.Value));

                t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return t;
        }
        public int UpdateFMDetailData_Protect(ProjectManagementModel.UpdataDetailData _postData)
        {
            int t = -1;

            try
            {
                // 刪除原本的pfid
                string dSQL = string.Empty;
                dSQL = string.Format(@"
                    DELETE FROM [FM_PROTECTION_TYPE]
                    WHERE [FM_ID] = @SID 
                ");

                List<SqlParameter> dp = new List<SqlParameter>();
                dp.Add(new SqlParameter("@SID", _postData.id));
                t = baseDao.getExecuteNonQuery(dSQL, dp.ToArray());

                // 匯入新的pfig
                string[] pftypes = _postData.pid;
                for (int i = 0; i < pftypes.Length; i++)
                {
                    if (pftypes[i] == "") continue;

                    string iSQL = string.Format(@"
                        INSERT INTO [FM_PROTECTION_TYPE]
                        (
                            [FM_ID], [PID]
                        )
                        VALUES
                        (
                            '{1}', '{0}'
                        );
                    ", pftypes[i], _postData.id);

                    t = baseDao.getExecuteNonQuery(iSQL);
                }

                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [FM_PROTECTION_DATA] 
                    SET [AREA_HA]=@AREA_HA, [EDITION]=@EDITION, [UPDATETIME]=GETDATE(), [CNAME]=@CNAME 
                    WHERE [SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.id));

                if (_postData.area_ha != null)
                    p.Add(new SqlParameter("@AREA_HA", _postData.area_ha));
                else
                    p.Add(new SqlParameter("@AREA_HA", DBNull.Value));

                if (_postData.forest == null)
                    p.Add(new SqlParameter("@CNAME", DBNull.Value));
                else
                    p.Add(new SqlParameter("@CNAME", _postData.forest));

                if (_postData.edition == null)
                    p.Add(new SqlParameter("@EDITION", DBNull.Value));
                else
                    p.Add(new SqlParameter("@EDITION", _postData.edition));

                t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                t = -1;
                baseDao.WriteLog(ex.ToString());
            }

            return t;
        }
        public int UpdateFMDetailData_Other(ProjectManagementModel.UpdataDetailData _postData)
        {
            int t = -1;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [FM_OTHER_DATA] 
                    SET [MANAGER]=@MANAGER, [NAME]=@NAME, [AREA_HA]=@AREA_HA, [NOTE]=@NOTE, [SUB_NAME]=@SUB_NAME, [EDITION]=@EDITION, [ANNOUNCE]=@ANNOUNCE, [DATE]=@DATE, [UPDATETIME]=GETDATE() 
                    WHERE [SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.id));

                if (_postData.area_ha != null)
                    p.Add(new SqlParameter("@AREA_HA", _postData.area_ha));
                else
                    p.Add(new SqlParameter("@AREA_HA", DBNull.Value));

                if (_postData.name != null)
                    p.Add(new SqlParameter("@NAME", _postData.name));
                else
                    p.Add(new SqlParameter("@NAME", DBNull.Value));

                if (_postData.manage != null)
                    p.Add(new SqlParameter("@MANAGER", _postData.manage));
                else
                    p.Add(new SqlParameter("@MANAGER", DBNull.Value));

                if (_postData.subname != null)
                    p.Add(new SqlParameter("@SUB_NAME", _postData.subname));
                else
                    p.Add(new SqlParameter("@SUB_NAME", DBNull.Value));

                if (_postData.announce != null)
                    p.Add(new SqlParameter("@ANNOUNCE", _postData.announce));
                else
                    p.Add(new SqlParameter("@ANNOUNCE", DBNull.Value));

                if (_postData.edition != null)
                    p.Add(new SqlParameter("@EDITION", _postData.edition));
                else
                    p.Add(new SqlParameter("@EDITION", DBNull.Value));

                if (_postData.note != null)
                    p.Add(new SqlParameter("@NOTE", _postData.note));
                else
                    p.Add(new SqlParameter("@NOTE", DBNull.Value));

                if (_postData.date != null)
                    p.Add(new SqlParameter("@DATE", _postData.date));
                else
                    p.Add(new SqlParameter("@DATE", DBNull.Value));

                t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return t;
        }
        public List<ProjectManagementModel.FMOtherMangerListItem> GetFMOtherManagerList(ProjectManagementModel.PostFMOtherMangerList _postData)
        {
            List<ProjectManagementModel.FMOtherMangerListItem> data = new List<ProjectManagementModel.FMOtherMangerListItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT DISTINCT [FM_OTHER_DATA].[MANAGER] 
                    FROM [FM_OTHER_DATA] 
                    INNER JOIN (
                        SELECT [TYPE], MAX([SID]) AS max_sid
	                    FROM [FM_OTHER_VALID]
	                    GROUP BY [TYPE]
                    ) FM_VAILD on FM_VAILD.max_sid=[FM_OTHER_DATA].[VALID_VER] 
                    INNER JOIN [FM_C_OTHER_TYPE] on [FM_C_OTHER_TYPE].[SID]=FM_VAILD.[TYPE] 
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                string[] st = _postData.option.Split(',');
                for (int i = 0; i < st.Length; i++)
                {
                    if (st[i] == "-1") break;
                    if (i == 0) strSQL += " WHERE ";
                    else strSQL += " OR ";

                    strSQL += @" [FM_C_OTHER_TYPE].[SID]=@SID_" + i.ToString() + " ";
                    p.Add(new SqlParameter("@SID_" + i.ToString(), st[i]));
                }

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());
                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMOtherMangerListItem tmp = new ProjectManagementModel.FMOtherMangerListItem();
                    tmp.value = r["MANAGER"].ToString();
                    tmp.name = r["MANAGER"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.FMOtherDataListItem> GetFMOtherDataListAll(ProjectManagementModel.PostTypeMapOption _postData)
        {
            List<ProjectManagementModel.FMOtherDataListItem> data = new List<ProjectManagementModel.FMOtherDataListItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FM_OTHER_DATA].[SID], [FM_C_OTHER_TYPE].[NAME] as typename, [FM_OTHER_DATA].[MANAGER], [FM_OTHER_DATA].[NAME], [FM_OTHER_DATA].[SUB_NAME], [FM_OTHER_DATA].[NOTE], [FM_OTHER_DATA].[AREA_HA], [FM_OTHER_DATA].[EDITION], [FM_OTHER_DATA].[ANNOUNCE], [FM_GEO_DATA].[SHAPE84].STAsText() as WKT
                    FROM [FM_OTHER_DATA] 
                    INNER JOIN (SELECT SID, A.[TYPE] FROM (SELECT [TYPE], MAX([NAME]) AS VERSION
                    FROM [FM_OTHER_VALID] WHERE [TYPE]=(SELECT [SID] FROM [FM_C_OTHER_TYPE] WHERE [FM_C_OTHER_TYPE].[NAME]=@TYPE)
                    GROUP BY [TYPE]) AS A 
                    INNER JOIN [FM_OTHER_VALID] AS B ON  A.TYPE = B.TYPE AND  A.VERSION = B.NAME) AS C on C.[SID]=[FM_OTHER_DATA].[VALID_VER] 
                    INNER JOIN [FM_C_OTHER_TYPE] on [FM_C_OTHER_TYPE].[SID]=C.[TYPE] 
                    INNER JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID] = 5 AND [FM_GEO_DATA].[FM_ID]=[FM_OTHER_DATA].[SID] 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@TYPE", _postData.Type));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());
                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMOtherDataListItem tmp = new ProjectManagementModel.FMOtherDataListItem();

                    tmp.sid = r["SID"].ToString();
                    tmp.typename = r["typename"].ToString();
                    tmp.name = r["NAME"].ToString();
                    tmp.manager = r["MANAGER"].ToString();
                    tmp.sub_name = r["SUB_NAME"].ToString();
                    tmp.note = r["NOTE"].ToString();
                    tmp.area_ha = r["AREA_HA"].ToString();
                    tmp.edtion = r["EDITION"].ToString();
                    tmp.announce = r["ANNOUNCE"].ToString();
                    tmp.wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.FMOtherDataListItem> GetFMOtherDataList(ProjectManagementModel.PostFMOtherMangerList _postData)
        {
            List<ProjectManagementModel.FMOtherDataListItem> data = new List<ProjectManagementModel.FMOtherDataListItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FM_OTHER_DATA].[SID], [FM_C_OTHER_TYPE].[NAME] as typename, [FM_OTHER_DATA].[MANAGER], [FM_OTHER_DATA].[NAME], [FM_GEO_DATA].[SHAPE84].STAsText() as WKT 
                    FROM [FM_OTHER_DATA] 
                    INNER JOIN (SELECT SID, A.[TYPE] FROM (SELECT [TYPE], MAX([NAME]) AS VERSION
                    FROM [FM_OTHER_VALID]
                    GROUP BY [TYPE])AS A INNER JOIN [FM_OTHER_VALID] AS B ON  A.TYPE = B.TYPE AND  A.VERSION = B.NAME) AS C on C.[SID]=[FM_OTHER_DATA].[VALID_VER] 
                    INNER JOIN [FM_C_OTHER_TYPE] on [FM_C_OTHER_TYPE].[SID]=C.[TYPE] 
                    INNER JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID] = 5 AND [FM_GEO_DATA].[FM_ID]=[FM_OTHER_DATA].[SID] 
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                string[] st = _postData.option.Split(',');
                for (int i = 0; i < st.Length; i++)
                {
                    if (st[i] == "-1") break;
                    if (i == 0) strSQL += " WHERE (";
                    else strSQL += " OR ";

                    strSQL += @" [FM_C_OTHER_TYPE].[SID]=@VALID_VER_" + i.ToString() + " ";
                    p.Add(new SqlParameter("@VALID_VER_" + i.ToString(), st[i]));
                }

                if (st.Length > 0 && st[0] != "-1") strSQL += " ) ";

                string[] vt = _postData.manager.Split(',');
                for (int i = 0; i < vt.Length; i++)
                {
                    if (vt[i] == "-1") break;
                    if (i == 0 && st.Length == 0) strSQL += " WHERE ";
                    else if (i == 0) strSQL += " AND (";
                    else strSQL += " OR ";
                    
                    if (vt[i] == "無")
                        strSQL += @" [FM_OTHER_DATA].[MANAGER] is null";
                    else
                    {
                        strSQL += @" [FM_OTHER_DATA].[MANAGER]=@MANAGER_" + i.ToString() + " ";
                        p.Add(new SqlParameter("@MANAGER_" + i.ToString(), vt[i]));
                    }
                }

                if (vt.Length > 0 && vt[0] != "-1") strSQL += " ) ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());
                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMOtherDataListItem tmp = new ProjectManagementModel.FMOtherDataListItem();

                    tmp.sid = r["SID"].ToString();
                    tmp.typename = r["typename"].ToString();
                    tmp.name = r["NAME"].ToString();
                    tmp.manager = r["MANAGER"].ToString();
                    tmp.wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public ProjectManagementModel.FMOtherDetailData GetDetailOtherData(ProjectManagementModel.PostDetailDataFind _postData)
        {
            ProjectManagementModel.FMOtherDetailData data = new ProjectManagementModel.FMOtherDetailData();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FM_OTHER_DATA].*, [FM_OTHER_VALID].[YEAR], [FM_OTHER_VALID].[MONTH]
                    FROM [FM_OTHER_DATA]
                    INNER JOIN [FM_OTHER_VALID] on [FM_OTHER_VALID].[SID] = [FM_OTHER_DATA].[VALID_VER]
                    WHERE [FM_OTHER_DATA].[SID]=@SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.id));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    data.manager = r["MANAGER"].ToString();
                    data.name = r["NAME"].ToString();
                    data.sub_name = r["SUB_NAME"].ToString();
                    data.area_ha = r["AREA_HA"].ToString();
                    data.note = r["NOTE"].ToString();
                    data.edtion = r["EDITION"].ToString();
                    data.announce = r["ANNOUNCE"].ToString();
                    data.date = r["DATE"].ToString();
                    data.year = r["YEAR"].ToString();
                    data.month = r["MONTH"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.FMProtectionTestData> GetFMProtectionTestList(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            List<ProjectManagementModel.FMProtectionTestData> data = new List<ProjectManagementModel.FMProtectionTestData>();

            try
            {
                string strSQL = string.Empty;

                strSQL = string.Format(@"
                    SELECT DISTINCT [FMT_PROTECTION_LIST].[SID], [FM_C_DIST].[NAME] as distName, [FM_PROTECTION_DATA].[PF_ID], [FMT_PROTECTION_LIST].[YEAR], [FMT_PROTECTION_LIST].[DESTROYTIME], [FM_PROTECTION_DATA].[DIST], [FM_PROTECTION_DATA].[SID] as fmsid,
                           [FM_PROTECTION_DATA].[SID] as fpid
                    FROM [FM_PROTECTION_DATA]
                    INNER JOIN [FM_C_DIST] on [FM_C_DIST].[DID] = [FM_PROTECTION_DATA].[DIST] 
                    INNER JOIN [FM_PROTECTION_TYPE] on [FM_PROTECTION_TYPE].[FM_ID] = [FM_PROTECTION_DATA].[SID]
                    INNER JOIN [FM_C_PFTYPE] on [FM_C_PFTYPE].[PID] = [FM_PROTECTION_TYPE].[PID]
                    LEFT JOIN [FMT_PROTECTION_LIST] on [FM_PROTECTION_DATA].[SID] = [FMT_PROTECTION_LIST].[FM_ID] 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                string whereSQL = string.Empty;
                if (_postData.Dist != null) //條件管理處編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";

                    int cc = 0;
                    foreach (string s in _postData.Dist)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FM_PROTECTION_DATA].[DIST] = @DIST_" + cc + " ";

                        p.Add(new SqlParameter("@DIST_" + cc, s));
                        cc++;
                    }
                    whereSQL += " ) ";
                }
                if (_postData.Pftype != null) //條件保安林類型
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    int cc = 0;
                    foreach (string s in _postData.Pftype)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FM_PROTECTION_TYPE].[PID] = @PFTYPE_" + cc + " ";
                        p.Add(new SqlParameter("@PFTYPE_" + cc, s));

                        cc++;
                    }

                    whereSQL += " ) ";
                }
                if (_postData.Pfid != null) //保安林編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    else whereSQL += " AND ";
                    whereSQL += " [FM_PROTECTION_DATA].[PF_ID] = @PF_ID ";

                    p.Add(new SqlParameter("@PF_ID", _postData.Pfid));
                }

                strSQL += whereSQL;
                strSQL += " ORDER BY [FM_PROTECTION_DATA].[PF_ID] ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionTestData target = null;
                    foreach (ProjectManagementModel.FMProtectionTestData d in data)
                    {
                        if (d.dist == r["DIST"].ToString() && d.pfid == r["PF_ID"].ToString())
                        {
                            target = d;
                            break;
                        }
                    }

                    if (target == null)
                    {
                        ProjectManagementModel.FMProtectionTestData tmp = new ProjectManagementModel.FMProtectionTestData();

                        tmp.year = r["YEAR"].ToString();
                        tmp.dist = r["DIST"].ToString();
                        tmp.manager = r["distName"].ToString();
                        tmp.pfid = r["PF_ID"].ToString();
                        tmp.fmid = r["fmsid"].ToString();

                        string dSQL = @"
                            SELECT DISTINCT [FM_C_PFTYPE].[NAME] as pftypeName, [FM_PROTECTION_TYPE].[PID]
                            FROM [FM_PROTECTION_DATA]
                            INNER JOIN [FM_PROTECTION_TYPE] on [FM_PROTECTION_TYPE].[FM_ID] = [FM_PROTECTION_DATA].[SID]
                            INNER JOIN [FM_C_PFTYPE] on [FM_C_PFTYPE].[PID] = [FM_PROTECTION_TYPE].[PID]
                            LEFT JOIN [FMT_PROTECTION_LIST] on [FM_PROTECTION_DATA].[SID] = [FMT_PROTECTION_LIST].[FM_ID] 
                            WHERE [FM_PROTECTION_DATA].[SID]=@SID;
                        ";

                        List<SqlParameter> p2 = new List<SqlParameter>();
                        p2.Add(new SqlParameter("@SID", r["fpid"].ToString()));
                        DataTable dt2 = baseDao.getDataTable(dSQL, p2.ToArray());

                        string pftypeStr = "";
                        string pftypeNameStr = "";

                        foreach (DataRow r2 in dt2.Rows)
                        {
                            if (pftypeStr != "")
                            {
                                pftypeStr += ";";
                                pftypeNameStr += ";";
                            }
                            pftypeStr += r2["PID"].ToString();
                            pftypeNameStr += r2["pftypeName"].ToString();
                        }

                        tmp.pftype = pftypeStr;
                        tmp.pftype_name = pftypeNameStr;

                        if (r["YEAR"].ToString() == "" || r["DESTROYTIME"].ToString() != "") // 沒有資料 或 已經被刪除
                            tmp.count = 0;
                        else
                        {
                            tmp.fristyear = r["YEAR"].ToString();
                            tmp.count = 1;
                        }

                        data.Add(tmp);
                    }
                    else
                    {
                        if (r["YEAR"].ToString() == "") // 沒有資料 或 已經被刪除
                        {

                        }
                        else if (r["DESTROYTIME"].ToString() != "")
                        {
                            // 判斷是否為最新年分
                            int ty = Int32.Parse(r["YEAR"].ToString());
                            int ly = Int32.Parse(target.year);
                            if (ty < ly) target.year = r["YEAR"].ToString();
                        }
                        else
                        {
                            // 判斷是否為最新年分
                            int ty = Int32.Parse(r["YEAR"].ToString());
                            int ly = Int32.Parse(target.year);
                            if (ty > ly) target.year = r["YEAR"].ToString();

                            target.count++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public DataTable GetTargetUser(string userid)
        {
            DataTable data = new DataTable();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * 
                    FROM [US_ACCOUNT]
                    WHERE [SID]=@SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", userid));

                data = baseDao.getDataTable(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.FMProtectionTestHistroyData> GetFMProtectionTestHistroyList(ProjectManagementModel.PostGetChangeProtectionData _postData)
        {
            List<ProjectManagementModel.FMProtectionTestHistroyData> data = new List<ProjectManagementModel.FMProtectionTestHistroyData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_PROTECTION_LIST].*
                    FROM [FMT_PROTECTION_LIST] 
                    INNER JOIN [FM_PROTECTION_DATA] on [FM_PROTECTION_DATA].[SID] = [FMT_PROTECTION_LIST].[FM_ID] 
                    WHERE [FMT_PROTECTION_LIST].[FM_ID]=@fmid AND [FMT_PROTECTION_LIST].[DESTROYTIME] is null 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@fmid", _postData.Fmid));

                strSQL += " ORDER BY [FMT_PROTECTION_LIST].[YEAR] DESC, [FM_PROTECTION_DATA].[PF_ID] ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionTestHistroyData tmp = new ProjectManagementModel.FMProtectionTestHistroyData();

                    tmp.sid = r["SID"].ToString();
                    tmp.year = r["YEAR"].ToString();
                    tmp.type = r["TYPE"].ToString();
                    tmp.process = r["FINISHTIME"].ToString();
                    tmp.note = r["NOTE"].ToString();
                    tmp.updatetime = r["UPDATETIME"].ToString();

                    DataTable mfind = GetTargetUser(r["MANAGE_USER_ID"].ToString());
                    if (mfind.Rows.Count > 0)
                    {
                        tmp.undertaker = mfind.Rows[0]["USER_NAME"].ToString();
                    }
                    else
                    {
                        tmp.undertaker = "";
                    }

                    DataTable ufind = GetTargetUser(r["UPDATE_USER_ID"].ToString());
                    if (ufind.Rows.Count > 0)
                    {
                        tmp.updateuser = ufind.Rows[0]["USER_NAME"].ToString();
                    }
                    else
                    {
                        tmp.updateuser = "";
                    }

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public string AddFMProtectionTestHistroy(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            string s = "-1";

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO [FMT_PROTECTION_LIST]
                    (
                        [TYPE], [FM_ID], [YEAR], [CREATETIME], [MANAGE_USER_ID], [NOTE], [UPDATETIME], [UPDATE_USER_ID]
                    )
                    VALUES
                    (
                        @TYPE, @FM_ID, @YEAR, GETDATE(), @MANAGE_USER_ID, @NOTE, GETDATE(), @UPDATE_USER_ID
                    );
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                var user = baseDao.GetUser();
                p.Add(new SqlParameter("@TYPE", _postData.type));
                p.Add(new SqlParameter("@FM_ID", _postData.fmid));
                p.Add(new SqlParameter("@YEAR", _postData.year));
                p.Add(new SqlParameter("@MANAGE_USER_ID", user.Sid));

                if (_postData.note == null)
                    p.Add(new SqlParameter("@NOTE", DBNull.Value));
                else
                    p.Add(new SqlParameter("@NOTE", _postData.note));

                p.Add(new SqlParameter("@UPDATE_USER_ID", user.Sid));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                if (trans > 0)
                {
                    strSQL = string.Format(@"
                        SELECT MAX([SID]) as msid
                        FROM [FMT_PROTECTION_LIST];
                    ");
                    p = new List<SqlParameter>();

                    DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                    if (dt.Rows.Count > 0)
                    {
                        s = dt.Rows[0]["msid"].ToString();
                    }
                }
                else
                {
                    s = "0";
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return s;
        }
        public InfoOverViewModel.FromFileReqRes UploadFMProtectionXlsTargetTest(ProjectManagementModel.PostUploadFMProtectionTest _postData, IFormFile[] files, String out_path)
        {
            InfoOverViewModel.FromFileReqRes data = new InfoOverViewModel.FromFileReqRes();

            try
            {
                String filepath = ExportLandFileSave(files, out_path);
                Filedata d = ReadExcelAsTableNPOI(filepath);

                if (d.filecolerror == true)
                {
                    return data;
                }

                data.dlist = new List<InfoOverViewModel.QueryLandData>();
                data.ulist = new List<InfoOverViewModel.QueryLandData>();
                data.CorrectCount = 0;
                data.ErrorCount = 0;

                DataTable dt = d.table;

                foreach (DataRow rd in dt.Rows)
                {
                    InfoOverViewModel.QueryLandData tmp = new InfoOverViewModel.QueryLandData();
                    tmp.Status = "成功";
                    tmp.CountyName = rd["County"].ToString();
                    tmp.TownName = rd["Town"].ToString();
                    tmp.LandName = rd["LandName"].ToString();
                    tmp.Pm_pc = rd["LandNo"].ToString();

                    data.ulist.Add(tmp);
                }

                CheckandSetCode(d.table);

                int count = 0;
                foreach (DataRow rd in dt.Rows)
                {
                    string insert = rd["NeedInsert"].ToString();
                    if (insert == "0")
                    {
                        data.ErrorCount++;
                        data.ulist[count].Status = "失敗";
                        count++;
                        continue;
                    }

                    string strSQL = string.Empty;

                    strSQL = string.Format(@"
                        SELECT [SID], [COUNTY_C], [TOWN_C], [PM_NO], [PC_NO], [SEC_C], [SEC_C_SUB], [LAND_CODE], [SHAPE84].STAsText() as WKT 
                        FROM [FC_NOW_LAND_TEMP_84] 
                        WHERE ( [COUNTY_CODE]=@COUNTY AND [TOWN_CODE]=@TOWN AND [SC_NO]=@SC_NO AND [LAND_NUMBER]=@LAND_NUMBER )
                    ");

                    List<SqlParameter> p = new List<SqlParameter>();

                    string[] lnos = rd["LandNo"].ToString().Split('-');
                    string landno = "";

                    if (lnos.Length == 2)
                    {
                        lnos[0] = lnos[0].PadLeft(4, '0');
                        lnos[1] = lnos[1].PadLeft(4, '0');

                        landno = lnos[0] + lnos[1];
                    }
                    else if (lnos.Length == 1)
                    {
                        lnos[0] = lnos[0].PadLeft(4, '0');

                        landno = lnos[0] + "0000";
                    }
                    else
                    {
                        data.ulist[count].Status = "失敗";
                        data.ErrorCount++;
                        count++;
                        continue;
                    }

                    SqlParameter county = new SqlParameter("@COUNTY", SqlDbType.Char, 1);
                    county.Value = rd["County"].ToString();
                    p.Add(county);

                    SqlParameter town = new SqlParameter("@TOWN", SqlDbType.Char, 2);
                    town.Value = rd["Town"].ToString();
                    p.Add(town);

                    SqlParameter scno = new SqlParameter("@SC_NO", SqlDbType.Char, 4);
                    scno.Value = rd["LandName"].ToString();
                    p.Add(scno);

                    SqlParameter landnumber = new SqlParameter("@LAND_NUMBER", SqlDbType.Char, 8);
                    landnumber.Value = landno;
                    p.Add(landnumber);

                    DataTable dt2 = baseDao.getDataTable(strSQL, p.ToArray());

                    foreach (DataRow r in dt2.Rows)
                    {
                        InfoOverViewModel.QueryLandData tmp = new InfoOverViewModel.QueryLandData();
                        tmp.Sid = r["SID"].ToString();
                        tmp.CountyName = r["COUNTY_C"].ToString();
                        tmp.TownName = r["TOWN_C"].ToString();
                        tmp.Pm_pc = r["PM_NO"].ToString() + "-" + r["PC_NO"].ToString();
                        tmp.Wkt = r["WKT"].ToString();

                        string landname = "";
                        landname += r["SEC_C"].ToString() == "" ? "" : r["SEC_C"].ToString() + "段";
                        landname += r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段";

                        tmp.LandName = landname;

                        data.dlist.Add(tmp);

                        data.CorrectCount++;
                    }

                    if (dt2.Rows.Count == 0)
                    {
                        data.ulist[count].Status = "失敗";
                        data.ErrorCount++;
                    }
                    count++;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public void CheckandSetCode(DataTable dt)
        {
            foreach (DataRow r in dt.Rows)
            {
                string county = r["County"].ToString().Replace("台", "臺");
                string town = r["Town"].ToString();
                string sec = r["LandName"].ToString();

                // 判斷是否縣市是否要取代碼
                System.Text.RegularExpressions.Match countychk = Regex.Match(county, @"^[A-Za-z]+$");
                if (countychk.Success != true)
                {
                    county = GetCountyCode(county);
                }
                else
                {
                    // 判斷縣市代碼是否正確
                    county = CheckCountyCode(county);
                }

                // 判斷鄉鎮是否要取代碼
                System.Text.RegularExpressions.Match townchk = Regex.Match(town, @"^[0-9]+$");
                if (townchk.Success != true)
                {
                    town = GetTownCode(county, town);
                }
                else
                {
                    // 判斷鄉鎮代碼是否正確
                    town = CheckTownCode(county, town);
                }

                // 判斷地段是否要取代碼
                System.Text.RegularExpressions.Match secchk = Regex.Match(sec, @"^[0-9]+$");
                if (secchk.Success != true)
                {
                    sec = GetSecCode(sec, county);
                }
                else
                {
                    // 判斷地段代碼是否正確
                    sec = CheckSecCode(sec, county);
                }

                if (county == "" || town == "" || sec == "")
                {
                    // 沒有找到代碼或代碼不正確不輸入進資料庫
                    r["NeedInsert"] = "0";
                }
                else
                {
                    // 替換成代碼
                    r["County"] = county;
                    r["Town"] = town;
                    r["LandName"] = sec;
                }
            }
        }
        public String ExportLandFileSave(IFormFile[] files, string out_path)
        {
            String fname = "";
            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    string in_path = $"Files\\Temp\\";
                    string path = Path.Combine(out_path, in_path);
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    string filename = file.FileName;
                    filename = Path.GetFileName(file.FileName);

                    using (var stream = new FileStream(Path.Combine(path, filename), FileMode.Create))
                    {
                        file.CopyTo(stream);
                    };

                    fname = Path.Combine(path, filename);
                }
            }
            return fname;
        }
        // 取得縣市編碼
        public string GetCountyCode(string cstr)
        {
            string ccode = "";

            try
            {
                string strSQL = @"
                    SELECT * 
                    FROM [FC_C_COUNTY]
                    WHERE [FC_C_COUNTY].[COUNTY_C]=@county;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@county", cstr));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    ccode = dt.Rows[0]["COUNTY"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return ccode;
        }
        // 檢查縣市邊碼
        public string CheckCountyCode(string cstr)
        {
            string ccode = "";

            try
            {
                string strSQL = @"
                    SELECT * 
                    FROM [FC_C_COUNTY]
                    WHERE [FC_C_COUNTY].[COUNTY]=@county;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@county", cstr));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    ccode = dt.Rows[0]["COUNTY"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return ccode;
        }
        // 取得鄉鎮編碼
        public string GetTownCode(string county, string tstr)
        {
            string tcode = "";

            try
            {
                string strSQL = @"
                    SELECT [FC_C_TOWN].[COUNTY], [FC_C_TOWN].[TOWN]
                    FROM [FC_C_COUNTY]
                    INNER JOIN [FC_C_TOWN] on [FC_C_TOWN].[COUNTY] = [FC_C_COUNTY].[COUNTY] 
                    WHERE [FC_C_COUNTY].[COUNTY]=@county and [FC_C_TOWN].[TOWN_C]=@town 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@county", county));
                p.Add(new SqlParameter("@town", tstr));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    tcode = dt.Rows[0]["TOWN"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return tcode;
        }
        public string CheckTownCode(string county, string tstr)
        {
            string tcode = "";

            try
            {
                string strSQL = @"
                    SELECT [FC_C_TOWN].[COUNTY], [FC_C_TOWN].[TOWN]
                    FROM [FC_C_COUNTY]
                    INNER JOIN [FC_C_TOWN] on [FC_C_TOWN].[COUNTY] = [FC_C_COUNTY].[COUNTY] 
                    WHERE [FC_C_COUNTY].[COUNTY]=@county and [FC_C_TOWN].[TOWN]=@town 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@county", county));
                p.Add(new SqlParameter("@town", tstr));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    tcode = dt.Rows[0]["TOWN"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return tcode;
        }
        // 取得地段編碼
        public string GetSecCode(string sstr, string county)
        {
            string scode = "";

            try
            {
                string strSQL = @"
                    SELECT * 
                    FROM [FC_C_SEC_CODE] 
                    WHERE [COUNTY]=@county and [SEC_C]=@SEC_C and [SEC_C_SUB]=@SEC_C_SUB;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@county", county));

                //判斷是否有小段
                bool hassub = sstr.IndexOf("小段") >= 0;
                if (hassub == true)
                {
                    string[] subs = sstr.Split("小段");
                    string[] main = subs[0].Split("段");

                    p.Add(new SqlParameter("@SEC_C_SUB", main[1]));
                    p.Add(new SqlParameter("@SEC_C", main[0]));
                }
                else
                {
                    string[] main = sstr.Split("段");

                    p.Add(new SqlParameter("@SEC_C_SUB", ""));
                    p.Add(new SqlParameter("@SEC_C", main[0]));
                }

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    scode = dt.Rows[0]["SEC"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return scode;
        }
        public string CheckSecCode(string sstr, string county)
        {
            string scode = "";

            try
            {
                string strSQL = @"
                    SELECT * 
                    FROM [FC_C_SEC_CODE] 
                    WHERE [COUNTY]=@county and [SEC]=@SEC;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@county", county));
                p.Add(new SqlParameter("@SEC", sstr));


                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    scode = dt.Rows[0]["SEC"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return scode;
        }
        public Filedata ReadExcelAsTableNPOI(string fileName)
        {
            using (FileStream fs = new FileStream(fileName, FileMode.Open))
            {
                XSSFWorkbook wb = new XSSFWorkbook(fs);
                ISheet sheet = wb.GetSheetAt(0);
                DataTable table = new DataTable();
                //由第二列取標題做為欄位名稱
                IRow headerRow = sheet.GetRow(1);

                Filedata filedata = new Filedata();

                // 欄位超出限制
                int DataCellCount = headerRow.LastCellNum;
                if (DataCellCount != 4)
                {
                    filedata.filecolerror = true;
                    filedata.table = table;

                    return filedata;
                }

                int cellCount = 4; // 讀取欄位
                table.Columns.Add(new DataColumn("County"));
                table.Columns.Add(new DataColumn("Town"));
                table.Columns.Add(new DataColumn("LandName"));
                table.Columns.Add(new DataColumn("LandNo"));
                table.Columns.Add(new DataColumn("NeedInsert"));

                // 略過第零列(標題列)，一直處理至最後一列
                int errorline = -1;
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null)
                    {
                        errorline = i;
                        break;
                    }
                    DataRow dataRow = table.NewRow();
                    // 依先前取得的欄位數逐一設定欄位內容
                    for (int j = row.FirstCellNum; j < cellCount; j++)
                    {
                        if (j == -1)
                        {
                            break;
                        }
                        else if (row.GetCell(j) != null)
                        {
                            row.GetCell(j).SetCellType(CellType.String);
                            //如要針對不同型別做個別處理，可善用.CellType判斷型別
                            //再用.StringCellValue, .DateCellValue, .NumericCellValue...取值
                            //此處只簡單轉成字串
                            dataRow[j] = row.GetCell(j).StringCellValue;
                        }
                    }

                    if (dataRow[0].ToString() == "" || dataRow[1].ToString() == "" || dataRow[2].ToString() == "" || dataRow[3].ToString() == "")
                    {
                        dataRow[4] = "0"; // 必填項為空 不進資料庫
                    }
                    else
                    {
                        dataRow[4] = "1"; // 預設正常進資料庫
                    }

                    table.Rows.Add(dataRow);
                }

                filedata.filecolerror = false;
                filedata.table = table;

                return filedata;
            }
        }
        public string UpdateFMProtectionTestHistroy(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            string s = "-1";

            try
            {
                // 完成的情況需要檢查是否有範圍
                if (_postData.process == "2")
                {
                    string gSQL = string.Empty;
                    gSQL = @"
                        SELECT [SHAPE84].STAsText() as WKT
                        FROM [FMT_PROTECTION_GEO]
                        WHERE LIST_ID=@SID;
                    ";

                    List<SqlParameter> p5 = new List<SqlParameter>();
                    p5.Add(new SqlParameter("@SID", _postData.sid));

                    DataTable dt = baseDao.getDataTable(gSQL, p5.ToArray());

                    if (dt.Rows.Count > 0)
                    {
                        DataRow r = dt.Rows[0];
                        if (r["WKT"].ToString() == "")
                        {
                            s = "-2";
                            return s;
                        }
                    }
                    else
                    {
                        s = "-2";
                        return s;
                    }
                }

                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [FMT_PROTECTION_LIST]
                    SET [TYPE]=@TYPE, [YEAR]=@YEAR, [NOTE]=@NOTE
                ");

                if (_postData.process == "1") // 檢訂中
                {
                    strSQL += ", [UPDATETIME]=GETDATE(), [UPDATE_USER_ID]=@UPDATE_USER_ID";
                }
                else if (_postData.process == "2") // 完成
                {
                    strSQL += ", [FINISHTIME]=GETDATE(), [FINISH_USER_ID]=@UPDATE_USER_ID ";
                }
                else if (_postData.process == "3") // 刪除
                {
                    strSQL += ", [DESTROYTIME]=GETDATE(), [DESTROY_USER_ID]=@UPDATE_USER_ID ";
                }

                strSQL += " WHERE [SID]=@SID; ";

                List<SqlParameter> p = new List<SqlParameter>();
                var user = baseDao.GetUser();

                p.Add(new SqlParameter("@SID", _postData.sid));
                p.Add(new SqlParameter("@TYPE", _postData.type));
                p.Add(new SqlParameter("@YEAR", _postData.year));
                p.Add(new SqlParameter("@NOTE", _postData.note));
                p.Add(new SqlParameter("@UPDATE_USER_ID", user.Sid));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                if (trans > 0)
                {
                    s = "1";
                }
                else
                {
                    s = "0";
                }

                // 完成要做後續動作
                if (_postData.process == "2")
                {
                    string tSQL = @"
                        SELECT [SID], [FM_ID]
                        FROM [FMT_PROTECTION_LIST]
                        WHERE [SID]=@SID;
                    ";
                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@SID", _postData.sid));

                    DataTable dt = baseDao.getDataTable(tSQL, p2.ToArray());

                    if (dt.Rows.Count > 0)
                    {
                        DataRow r = dt.Rows[0];

                        string cSQL = @"
                            DELETE FROM [FM_GEO_DATA]
                            WHERE [TYPE_ID] = 2 AND [FM_ID] = @FM_ID;
                            
                            INSERT INTO [FM_GEO_DATA]
                            (
	                            [TYPE_ID],[FM_ID],[SHAPE84],[SHAPE97],[EPSG],[CREATETIME],[OBSOLETE],[XMIN84],[XMAX84],[YMIN84],[YMAX84],[XMIN97],[XMAX97],[YMIN97],[YMAX97]
                            )
                            SELECT 
	                            2,@FM_ID ,[SHAPE84],[SHAPE97],[EPSG],GETDATE(),[OBSOLETE],[XMIN84],[XMAX84],[YMIN84],[YMAX84],[XMIN97],[XMAX97],[YMIN97],[YMAX97]
                            FROM [FMT_PROTECTION_GEO]
                            WHERE LIST_ID = @LIST_ID;

                            DELETE FROM [FCM_CONNECTION]
                            WHERE [FM_TYPE] = 2 AND [FM_ID] = @FM_ID;

                            INSERT INTO [FCM_CONNECTION](
                                [FC_ID],[FM_TYPE],[FM_ID],[FC_RATIO],[UPDATETIME],[PARTIAL],[REMOVED]
                            )
                            SELECT  
                                [FC_ID],[FM_TYPE],[FM_ID],[FC_RATIO],GETDATE(),[PARTIAL],[REMOVED]
                                FROM [FMT_PROTECTION_LAND]
                                WHERE [GEO_ID] in 
                                (
                                    SELECT [SID]
                                    FROM [FMT_PROTECTION_GEO]
                                    WHERE [LIST_ID] = @LIST_ID
                                ) AND [REMOVED] is NULL;
                        ";

                        List<SqlParameter> p3 = new List<SqlParameter>();
                        p3.Add(new SqlParameter("@LIST_ID", r["SID"].ToString()));
                        p3.Add(new SqlParameter("@FM_ID", r["FM_ID"].ToString()));

                        int t = baseDao.getExecuteNonQuery(cSQL, p3.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return s;
        }
        public string DeleteFMProtectionTestHistroy(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            string s = "-1";

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    DELETE FROM [FMT_PROTECTION_LIST] 
                    WHERE [SID]=@SID;
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.sid));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                if (trans > 0)
                {
                    s = "1";
                }
                else
                {
                    s = "0";
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return s;
        }
        public string GetFMProtectionLastYear(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            string s = "-1";

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_PROTECTION_LIST].[YEAR] 
                    FROM [FMT_PROTECTION_LIST]
                    WHERE [FMT_PROTECTION_LIST].[SID]=(SELECT MAX(SID) 
                    FROM [FMT_PROTECTION_LIST] 
                    WHERE [FM_ID] = @fmid AND [FINISHTIME] is not null)
                ");
                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@fmid", _postData.fmid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    s = dt.Rows[0]["YEAR"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return s;
        }
        public List<ProjectManagementModel.FMProtectionTestHistroyItem> GetFMProtectionLastTest(ProjectManagementModel.PostEditFMProtectionTest _postData, bool? exportwkt = false)
        {
            List<ProjectManagementModel.FMProtectionTestHistroyItem> data = new List<ProjectManagementModel.FMProtectionTestHistroyItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_PROTECTION_LAND].[SID], [FC_OLD_LAND].[DESTROY_VALID_VER], [FC_OLD_LAND].[CHECKED_VALID_VER], [FMT_PROTECTION_LAND].[PARTIAL], [FMT_PROTECTION_LAND].[REMOVED], [FC_NOW_LAND_TEMP_84].[LAND_CODE], [FC_NOW_LAND_TEMP_84].[PM_NO], [FC_NOW_LAND_TEMP_84].[PC_NO],
                    [FC_OLD_LAND].[SEC_C], [FC_OLD_LAND].[SEC_C_SUB], [FMT_PROTECTION_LAND].[FC_RATIO], [FC_OLD_LAND].[COUNTY_C] as CountyName, [FC_OLD_LAND].[TOWN_C] as TownName, [FC_OLD_LAND].[LC_LASS_C] as LclassName, [FC_OLD_LAND].[ZONING_C] as ZoningName,
                    [FC_OLD_LAND].[MANAGER] as owner_manage, [FC_OLD_LAND].[OWN] as owner_type, Convert(decimal(18,2),[FC_OLD_LAND].[REG_AREA]) as REG_AREA, [FMT_PROTECTION_LIST].[UPDATETIME] as Updatetime,
                    [FC_OLD_LAND].[SHAPE84].STAsText() as WKT, [FC_OLD_LAND].[LAND_NUMBER], [FC_OLD_LAND].[UNIT_CODE], [FC_OLD_LAND].[SC_NO], [FC_OLD_LAND].[EPSG], [FC_NOW_LAND_TEMP_84].[SID] as Nowid
                    FROM [FMT_PROTECTION_LIST]
                    INNER JOIN [FMT_PROTECTION_GEO] on [FMT_PROTECTION_GEO].[LIST_ID]=[FMT_PROTECTION_LIST].[SID] 
                    INNER JOIN [FMT_PROTECTION_LAND] on [FMT_PROTECTION_LAND].[GEO_ID]=[FMT_PROTECTION_GEO].[SID] 
                    LEFT JOIN [FC_OLD_LAND] on [FC_OLD_LAND].[SID]=[FMT_PROTECTION_LAND].[FC_ID]
                    LEFT JOIN [FC_NOW_LAND_TEMP_84] on [FC_NOW_LAND_TEMP_84].[SID]=[FMT_PROTECTION_LAND].[FC_ID]
                    
                    WHERE [FMT_PROTECTION_LIST].[SID]=(SELECT MAX(SID) 
                    FROM [FMT_PROTECTION_LIST] 
                    WHERE [FM_ID] = @fmid AND [FINISHTIME] is not null)
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@fmid", _postData.fmid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionTestHistroyItem tmp = new ProjectManagementModel.FMProtectionTestHistroyItem();

                    tmp.sid = r["SID"].ToString();
                    tmp.landcode = r["LAND_CODE"].ToString();
                    tmp.pm_no = r["PM_NO"].ToString();
                    tmp.pc_no = r["PC_NO"].ToString();
                    tmp.landname = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.ratio = r["FC_RATIO"].ToString();
                    tmp.cityname = r["CountyName"].ToString();
                    tmp.townname = r["TownName"].ToString();
                    tmp.zoingname = r["ZoningName"].ToString();
                    tmp.lclassname = r["LclassName"].ToString();
                    tmp.areaha = r["REG_AREA"].ToString();
                    tmp.updatetime = r["Updatetime"].ToString();
                    tmp.ownertype = r["owner_type"].ToString();
                    tmp.ownermanage = r["owner_manage"].ToString();
                    tmp.landno = r["LAND_NUMBER"].ToString();
                    tmp.unit = r["UNIT_CODE"].ToString();
                    tmp.sec = r["SC_NO"].ToString();
                    tmp.epsg = r["EPSG"].ToString();


                    if (r["DESTROY_VALID_VER"].ToString() == "" && r["Nowid"].ToString() != "")
                    {
                        tmp.status = "存續";
                    }
                    else if (r["DESTROY_VALID_VER"].ToString() != "" || r["Nowid"].ToString() == "")
                    {
                        tmp.status = "異動";
                    }

                    if (r["PARTIAL"].ToString() == "" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "整筆";
                    }
                    else if (r["PARTIAL"].ToString() == "True" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "之內";
                    }
                    else
                    {
                        tmp.attr = "排除";
                    }

                    if (exportwkt == true)
                        tmp.wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.FMProtectionTestHistroyItem> GetFMProtectionLastOtherTest(ProjectManagementModel.PostEditFMProtectionTest _postData, bool? exportwkt = false)
        {
            List<ProjectManagementModel.FMProtectionTestHistroyItem> data = new List<ProjectManagementModel.FMProtectionTestHistroyItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                   SELECT [FMT_PROTECTION_OTHERLAND].[SID], [FMT_PROTECTION_OTHERLAND].[LAND_CODE], [FMT_PROTECTION_OTHERLAND].[PM_NO], [FMT_PROTECTION_OTHERLAND].[PC_NO], 
                           [FC_C_SEC_CODE].[SEC_C], [FC_C_SEC_CODE].[SEC_C_SUB], [FC_C_COUNTY].[COUNTY_C] as CountyName, [FC_C_TOWN].[TOWN_C] as TownName,
                           [FMT_PROTECTION_OTHERLAND].[AREA], [FMT_PROTECTION_LIST].[UPDATETIME] as Updatetime, [FC_OWNER_NOREPEAT_TEMP].[MANAGER] as owner_manage, [FC_OWNER_NOREPEAT_TEMP].[TYPE] as owner_type,
                           [FMT_PROTECTION_OTHERLAND].[PARTIAL], [FMT_PROTECTION_OTHERLAND].[REMOVED], [FMT_PROTECTION_OTHERLAND_GEO].[SHAPE97].STAsText() as WKT,
                           [FMT_PROTECTION_OTHERLAND].[UNIT_CODE], [FMT_PROTECTION_OTHERLAND].[SC_NO]
                    
                    FROM [FMT_PROTECTION_LIST]
                    INNER JOIN [FMT_PROTECTION_OTHERLAND] on [FMT_PROTECTION_OTHERLAND].[LIST_ID]=[FMT_PROTECTION_LIST].[SID] 
                    LEFT JOIN [FMT_PROTECTION_OTHERLAND_GEO] on [FMT_PROTECTION_OTHERLAND_GEO].[OTHER_ID]=[FMT_PROTECTION_OTHERLAND].[SID] 
                    LEFT JOIN [FC_C_COUNTY] on [FC_C_COUNTY].[COUNTY] = [FMT_PROTECTION_OTHERLAND].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_TOWN] on [FC_C_TOWN].[TOWN] = [FMT_PROTECTION_OTHERLAND].[TOWN_CODE] AND [FC_C_TOWN].[COUNTY]=[FMT_PROTECTION_OTHERLAND].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_SEC_CODE] on [FC_C_SEC_CODE].[COUNTY] = [FMT_PROTECTION_OTHERLAND].[COUNTY_CODE] AND [FC_C_SEC_CODE].[SEC] = [FMT_PROTECTION_OTHERLAND].[SC_NO] AND [FC_C_SEC_CODE].[UNIT] = ([FMT_PROTECTION_OTHERLAND].[UNIT_CODE] + [FMT_PROTECTION_OTHERLAND].[TOWN_CODE])
                    LEFT JOIN [FC_OWNER_NOREPEAT_TEMP] on [FC_OWNER_NOREPEAT_TEMP].[LANDCODE] = [FMT_PROTECTION_OTHERLAND].[LAND_CODE] 
                    
                    WHERE [FMT_PROTECTION_LIST].[SID]=(SELECT MAX(SID) 
                    FROM [FMT_PROTECTION_LIST] 
                    WHERE [FM_ID] = @fmid AND [FINISHTIME] is not null)
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@fmid", _postData.fmid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionTestHistroyItem tmp = new ProjectManagementModel.FMProtectionTestHistroyItem();

                    tmp.sid = r["SID"].ToString();
                    tmp.landcode = r["LAND_CODE"].ToString();
                    tmp.pm_no = r["PM_NO"].ToString();
                    tmp.pc_no = r["PC_NO"].ToString();
                    tmp.landname = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.ratio = "";
                    tmp.cityname = r["CountyName"].ToString();
                    tmp.townname = r["TownName"].ToString();
                    tmp.zoingname = "";
                    tmp.lclassname = "";
                    tmp.areaha = r["Area"].ToString();
                    tmp.updatetime = r["Updatetime"].ToString();
                    tmp.ownertype = r["owner_type"].ToString();
                    tmp.ownermanage = r["owner_manage"].ToString();
                    tmp.landno = r["PM_NO"].ToString() + r["PC_NO"].ToString();
                    tmp.unit = r["UNIT_CODE"].ToString();
                    tmp.sec = r["SC_NO"].ToString();
                    tmp.status = "手動新增";

                    if (r["PARTIAL"].ToString() == "" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "整筆";
                    }
                    else if (r["PARTIAL"].ToString() == "True" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "之內";
                    }
                    else
                    {
                        tmp.attr = "排除";
                    }

                    if (exportwkt == true)
                        tmp.wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.FMProtectionTestHistroyItem> GetFMProtectionTargetTestBuffer(ProjectManagementModel.PostEditFMProtectionTest _postData, bool? exportwkt = false)
        {
            List<ProjectManagementModel.FMProtectionTestHistroyItem> data = new List<ProjectManagementModel.FMProtectionTestHistroyItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_PROTECTION_LAND].[SID], [FMT_PROTECTION_LAND].[PARTIAL], [FMT_PROTECTION_LAND].[REMOVED], [FC_NOW_LAND_TEMP_84].[LAND_CODE], [FC_NOW_LAND_TEMP_84].[PM_NO], [FC_NOW_LAND_TEMP_84].[PC_NO], Convert(decimal(18,2),[FC_NOW_LAND_TEMP_84].[REG_AREA]) as REG_AREA,
                    [FC_NOW_LAND_TEMP_84].[SEC_C], [FC_NOW_LAND_TEMP_84].[SEC_C_SUB], [FMT_PROTECTION_LAND].[FC_RATIO], [FC_NOW_LAND_TEMP_84].[COUNTY_C] as CountyName, [FC_NOW_LAND_TEMP_84].[TOWN_C] as TownName, [FC_NOW_LAND_TEMP_84].[LC_LASS_C] as LclassName, [FC_NOW_LAND_TEMP_84].[ZONING_C] as ZoningName,
                    [FC_NOW_LAND_TEMP_84].[MANAGER] as owner_manage, [FC_NOW_LAND_TEMP_84].[OWN] as owner_type, [FMT_PROTECTION_LIST].[UPDATETIME] as Updatetime,
                    [FC_NOW_LAND_TEMP_84].[SHAPE84].STAsText() as WKT, [FC_NOW_LAND_TEMP_84].[SID] as fc_id, [FC_NOW_LAND_TEMP_84].[LAND_NUMBER], [FC_NOW_LAND_TEMP_84].[UNIT_CODE], [FC_NOW_LAND_TEMP_84].[SC_NO], [FC_NOW_LAND_TEMP_84].[EPSG]
                    FROM [FMT_PROTECTION_LIST]
                    
                    INNER JOIN [FMT_PROTECTION_GEO] on [FMT_PROTECTION_GEO].[LIST_ID]=[FMT_PROTECTION_LIST].[SID] 
                    INNER JOIN [FMT_PROTECTION_LAND] on [FMT_PROTECTION_LAND].[GEO_ID]=[FMT_PROTECTION_GEO].[SID] 
                    INNER JOIN [FC_NOW_LAND_TEMP_84] on [FC_NOW_LAND_TEMP_84].[SID]=[FMT_PROTECTION_LAND].[FC_ID]
                    
                    WHERE (
                        (
                            SELECT [FMT_PROTECTION_GEO].[SHAPE84].STBuffer(0.0009)
                            FROM [FMT_PROTECTION_LIST]
                            INNER JOIN [FMT_PROTECTION_GEO] on [FMT_PROTECTION_GEO].[LIST_ID]=[FMT_PROTECTION_LIST].[SID] 
                            WHERE [FMT_PROTECTION_LIST].[SID]=@sid
                        ).STIntersects([FC_NOW_LAND_TEMP_84].[SHAPE84]) = 1
                    )
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@sid", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                string lSQL = @"
                    SELECT [FC_ID]
                    FROM [FMT_PROTECTION_LAND]
                    WHERE [GEO_ID] IN (
                        SELECT [SID] FROM [FMT_PROTECTION_GEO]
                        WHERE [LIST_ID] = (SELECT MAX(SID) 
                        FROM [FMT_PROTECTION_LIST] 
                        WHERE [FM_ID] = @fmid AND [FINISHTIME] is not null)
                    ) AND ([REMOVED] IS NULL OR [REMOVED] <> 1)
                ";

                List<SqlParameter> p2 = new List<SqlParameter>();

                p2.Add(new SqlParameter("@fmid", _postData.fmid));

                DataTable dt2 = baseDao.getDataTable(lSQL, p2.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionTestHistroyItem tmp = new ProjectManagementModel.FMProtectionTestHistroyItem();

                    tmp.sid = r["SID"].ToString();
                    tmp.landcode = r["LAND_CODE"].ToString();
                    tmp.pm_no = r["PM_NO"].ToString();
                    tmp.pc_no = r["PC_NO"].ToString();
                    tmp.landname = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.ratio = r["FC_RATIO"].ToString();
                    tmp.cityname = r["CountyName"].ToString();
                    tmp.townname = r["TownName"].ToString();
                    tmp.zoingname = r["ZoningName"].ToString();
                    tmp.lclassname = r["LclassName"].ToString();
                    tmp.areaha = r["REG_AREA"].ToString();
                    tmp.updatetime = r["Updatetime"].ToString();
                    tmp.ownertype = r["owner_type"].ToString();
                    tmp.ownermanage = r["owner_manage"].ToString();
                    tmp.landno = r["LAND_NUMBER"].ToString();
                    tmp.unit = r["UNIT_CODE"].ToString();
                    tmp.sec = r["SC_NO"].ToString();
                    tmp.epsg = r["EPSG"].ToString();

                    bool alreadyhas = false;
                    foreach (DataRow r2 in dt2.Rows)
                    {
                        if (r2["FC_ID"].ToString() == r["fc_id"].ToString())
                        {
                            alreadyhas = true;
                        }
                    }
                    if (alreadyhas == true)
                    {
                        tmp.status = "存續";
                    }
                    else
                    {
                        tmp.status = "新增";
                    }

                    if (r["PARTIAL"].ToString() == "" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "整筆";
                    }
                    else if (r["PARTIAL"].ToString() == "True" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "之內";
                    }
                    else
                    {
                        tmp.attr = "排除";
                        continue;
                    }

                    if (exportwkt == true)
                        tmp.wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.FMProtectionTestHistroyItem> GetFMProtectionTargetTest(ProjectManagementModel.PostEditFMProtectionTest _postData, bool? exportwkt = false)
        {
            List<ProjectManagementModel.FMProtectionTestHistroyItem> data = new List<ProjectManagementModel.FMProtectionTestHistroyItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_PROTECTION_LAND].[SID], [FMT_PROTECTION_LAND].[PARTIAL], [FMT_PROTECTION_LAND].[REMOVED], [FC_NOW_LAND_TEMP_84].[LAND_CODE], [FC_NOW_LAND_TEMP_84].[PM_NO], [FC_NOW_LAND_TEMP_84].[PC_NO], Convert(decimal(18,2),[FC_NOW_LAND_TEMP_84].[REG_AREA]) as REG_AREA,
                    [FC_NOW_LAND_TEMP_84].[SEC_C], [FC_NOW_LAND_TEMP_84].[SEC_C_SUB], [FMT_PROTECTION_LAND].[FC_RATIO], [FC_NOW_LAND_TEMP_84].[COUNTY_C] as CountyName, [FC_NOW_LAND_TEMP_84].[TOWN_C] as TownName, [FC_NOW_LAND_TEMP_84].[LC_LASS_C] as LclassName, [FC_NOW_LAND_TEMP_84].[ZONING_C] as ZoningName,
                    [FC_NOW_LAND_TEMP_84].[MANAGER] as owner_manage, [FC_NOW_LAND_TEMP_84].[OWN] as owner_type, [FMT_PROTECTION_LIST].[UPDATETIME] as Updatetime,
                    [FC_NOW_LAND_TEMP_84].[SHAPE84].STAsText() as WKT, [FC_NOW_LAND_TEMP_84].[SID] as fc_id, [FC_NOW_LAND_TEMP_84].[LAND_NUMBER], [FC_NOW_LAND_TEMP_84].[UNIT_CODE], [FC_NOW_LAND_TEMP_84].[SC_NO], [FC_NOW_LAND_TEMP_84].[EPSG]
                    FROM [FMT_PROTECTION_LIST]
                    INNER JOIN [FMT_PROTECTION_GEO] on [FMT_PROTECTION_GEO].[LIST_ID]=[FMT_PROTECTION_LIST].[SID] 
                    INNER JOIN [FMT_PROTECTION_LAND] on [FMT_PROTECTION_LAND].[GEO_ID]=[FMT_PROTECTION_GEO].[SID] 
                    INNER JOIN [FC_NOW_LAND_TEMP_84] on [FC_NOW_LAND_TEMP_84].[SID]=[FMT_PROTECTION_LAND].[FC_ID]
                    
                    WHERE [FMT_PROTECTION_LIST].[SID]=@sid
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@sid", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                string lSQL = @"
                    SELECT [FC_ID]
                    FROM [FMT_PROTECTION_LAND]
                    WHERE [GEO_ID] IN (
                        SELECT [SID] FROM [FMT_PROTECTION_GEO]
                        WHERE [LIST_ID] = (SELECT MAX(SID) 
                        FROM [FMT_PROTECTION_LIST] 
                        WHERE [FM_ID] = @fmid AND [FINISHTIME] is not null)
                    ) AND ([REMOVED] IS NULL OR [REMOVED] <> 1)
                ";

                List<SqlParameter> p2 = new List<SqlParameter>();

                p2.Add(new SqlParameter("@fmid", _postData.fmid));

                DataTable dt2 = baseDao.getDataTable(lSQL, p2.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionTestHistroyItem tmp = new ProjectManagementModel.FMProtectionTestHistroyItem();

                    tmp.sid = r["SID"].ToString();
                    tmp.landcode = r["LAND_CODE"].ToString();
                    tmp.pm_no = r["PM_NO"].ToString();
                    tmp.pc_no = r["PC_NO"].ToString();
                    tmp.landname = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.ratio = r["FC_RATIO"].ToString();
                    tmp.cityname = r["CountyName"].ToString();
                    tmp.townname = r["TownName"].ToString();
                    tmp.zoingname = r["ZoningName"].ToString();
                    tmp.lclassname = r["LclassName"].ToString();
                    tmp.areaha = r["REG_AREA"].ToString();
                    tmp.updatetime = r["Updatetime"].ToString();
                    tmp.ownertype = r["owner_type"].ToString();
                    tmp.ownermanage = r["owner_manage"].ToString();
                    tmp.landno = r["LAND_NUMBER"].ToString();
                    tmp.unit = r["UNIT_CODE"].ToString();
                    tmp.sec = r["SC_NO"].ToString();
                    tmp.epsg = r["EPSG"].ToString();

                    bool alreadyhas = false;
                    foreach (DataRow r2 in dt2.Rows)
                    {
                        if (r2["FC_ID"].ToString() == r["fc_id"].ToString())
                        {
                            alreadyhas = true;
                        }
                    }
                    if (alreadyhas == true)
                    {
                        tmp.status = "存續";
                    }
                    else
                    {
                        tmp.status = "新增";
                    }
                    

                    if (r["PARTIAL"].ToString() == "" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "整筆";
                    }
                    else if (r["PARTIAL"].ToString() == "True" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "之內";
                    }
                    else
                    {
                        tmp.attr = "排除";
                    }

                    if (exportwkt == true)
                        tmp.wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.FMProtectionTestHistroyItem> GetFMProtectionTargetOtherTest(ProjectManagementModel.PostEditFMProtectionTest _postData, bool? exportwkt = false)
        {
            List<ProjectManagementModel.FMProtectionTestHistroyItem> data = new List<ProjectManagementModel.FMProtectionTestHistroyItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_PROTECTION_OTHERLAND].[SID], [FMT_PROTECTION_OTHERLAND].[LAND_CODE], [FMT_PROTECTION_OTHERLAND].[PM_NO], [FMT_PROTECTION_OTHERLAND].[PC_NO], 
                           [FC_C_SEC_CODE].[SEC_C], [FC_C_SEC_CODE].[SEC_C_SUB], [FC_C_COUNTY].[COUNTY_C] as CountyName, [FC_C_TOWN].[TOWN_C] as TownName,
                           [FMT_PROTECTION_OTHERLAND].[AREA], [FMT_PROTECTION_LIST].[UPDATETIME] as Updatetime, [FC_OWNER_NOREPEAT_TEMP].[MANAGER] as owner_manage, [FC_OWNER_NOREPEAT_TEMP].[TYPE] as owner_type,
                           [FMT_PROTECTION_OTHERLAND].[PARTIAL], [FMT_PROTECTION_OTHERLAND].[REMOVED], [FMT_PROTECTION_OTHERLAND_GEO].[SHAPE97].STAsText() as WKT,
                           [FMT_PROTECTION_OTHERLAND].[UNIT_CODE], [FMT_PROTECTION_OTHERLAND].[SC_NO], [FMT_PROTECTION_OTHERLAND].[RATIO], [FC_C_LC_LASS].[LC_LASS_C] 
                    
                    FROM [FMT_PROTECTION_LIST]
                    INNER JOIN [FMT_PROTECTION_OTHERLAND] on [FMT_PROTECTION_OTHERLAND].[LIST_ID]=[FMT_PROTECTION_LIST].[SID] 
                    LEFT JOIN [FMT_PROTECTION_OTHERLAND_GEO] on [FMT_PROTECTION_OTHERLAND_GEO].[OTHER_ID]=[FMT_PROTECTION_OTHERLAND].[SID] 
                    LEFT JOIN [FC_C_COUNTY] on [FC_C_COUNTY].[COUNTY] = [FMT_PROTECTION_OTHERLAND].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_TOWN] on [FC_C_TOWN].[TOWN] = [FMT_PROTECTION_OTHERLAND].[TOWN_CODE] AND [FC_C_TOWN].[COUNTY]=[FMT_PROTECTION_OTHERLAND].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_SEC_CODE] on [FC_C_SEC_CODE].[COUNTY] = [FMT_PROTECTION_OTHERLAND].[COUNTY_CODE] AND [FC_C_SEC_CODE].[SEC] = [FMT_PROTECTION_OTHERLAND].[SC_NO] AND [FC_C_SEC_CODE].[UNIT] = ([FMT_PROTECTION_OTHERLAND].[UNIT_CODE] + [FMT_PROTECTION_OTHERLAND].[TOWN_CODE])
                    LEFT JOIN [FC_OWNER_NOREPEAT_TEMP] on [FC_OWNER_NOREPEAT_TEMP].[LANDCODE] = [FMT_PROTECTION_OTHERLAND].[LAND_CODE] 
                    LEFT JOIN [FC_C_LC_LASS] on [FC_C_LC_LASS].[LC_LASS] = [FMT_PROTECTION_OTHERLAND].[LC_LASS]
                    
                    WHERE [FMT_PROTECTION_LIST].[SID]=@sid
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@sid", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionTestHistroyItem tmp = new ProjectManagementModel.FMProtectionTestHistroyItem();

                    tmp.sid = r["SID"].ToString();
                    tmp.landcode = r["LAND_CODE"].ToString();
                    tmp.pm_no = r["PM_NO"].ToString();
                    tmp.pc_no = r["PC_NO"].ToString();
                    tmp.landname = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.ratio = r["RATIO"].ToString();
                    tmp.cityname = r["CountyName"].ToString();
                    tmp.townname = r["TownName"].ToString();
                    tmp.zoingname = "";
                    tmp.lclassname = r["LC_LASS_C"].ToString();
                    tmp.areaha = r["Area"].ToString();
                    tmp.updatetime = r["Updatetime"].ToString();
                    tmp.ownertype = r["owner_type"].ToString();
                    tmp.ownermanage = r["owner_manage"].ToString();
                    tmp.landno = r["PM_NO"].ToString() + r["PC_NO"].ToString();
                    tmp.unit = r["UNIT_CODE"].ToString();
                    tmp.sec = r["SC_NO"].ToString();
                    tmp.status = "手動新增";

                    if (r["PARTIAL"].ToString() == "" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "整筆";
                    }
                    else if (r["PARTIAL"].ToString() == "True" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "之內";
                    }
                    else
                    {
                        tmp.attr = "排除";
                        continue;
                    }

                    if (exportwkt == true)
                        tmp.wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public bool UploadFMProtectionTargetTest(ProjectManagementModel.PostUploadFMProtectionTest _postData, String _path, Guid gid)
        {
            bool state = false;

            try
            {
                string out_path = _path;

                foreach (var file in _postData.files)
                {
                    if (file.Length > 0)
                    {
                        string ftype = Path.GetExtension(file.FileName);
                        if (ftype == ".shp" || ftype == ".prj" || ftype == ".dbf")
                        {
                            string in_path = $"Files\\Temp\\" + gid + "\\";
                            var path = Path.Combine(out_path, in_path);
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            string filename = file.FileName;
                            filename = Path.GetFileName(file.FileName);
                            string[] checkf = filename.Split('\\');

                            if (checkf.Length > 1)
                            {
                                filename = checkf[checkf.Length - 1];
                            }

                            string myUniqueFileName = string.Format(filename);

                            using (var stream = new FileStream(Path.Combine(path, myUniqueFileName), FileMode.Create))
                            {
                                file.CopyTo(stream);
                            };
                        }
                    }
                }

                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool UploadFMProtectionXlsTargetTest(ProjectManagementModel.PostUploadFMProtectionTest _postData, String _path, Guid gid)
        {
            bool state = false;

            try
            {
                string out_path = _path;

                foreach (var file in _postData.files)
                {
                    if (file.Length > 0)
                    {
                        string ftype = Path.GetExtension(file.FileName);
                        if (ftype == ".xls" || ftype == ".xlsx")
                        {
                            string in_path = $"Files\\Temp\\" + gid + "\\";
                            var path = Path.Combine(out_path, in_path);
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            string filename = file.FileName;
                            filename = Path.GetFileName(file.FileName);
                            string[] checkf = filename.Split('\\');

                            if (checkf.Length > 1)
                            {
                                filename = checkf[checkf.Length - 1];
                            }

                            string myUniqueFileName = string.Format(filename);

                            using (var stream = new FileStream(Path.Combine(path, myUniqueFileName), FileMode.Create))
                            {
                                file.CopyTo(stream);
                            };
                        }
                    }
                }

                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool ClearFMProtectionTargetTest(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            bool state = false;

            try
            {
                // 刪除LAND
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [SID]
                    FROM [FMT_PROTECTION_GEO] 
                    WHERE [LIST_ID]=@listid;
                    DELETE FROM [FMT_PROTECTION_GEO] 
                    WHERE [LIST_ID]=@listid;
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@listid", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                String dSQL = @"
                    DELETE FROM [FMT_PROTECTION_LAND] 
                    WHERE [GEO_ID]=@gid;
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                foreach (DataRow r in dt.Rows)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    param.Add("@gid", r["SID"].ToString());

                    paramList.Add(param);

                    idx++;
                }

                long trans = baseDao.ExcuteByTransaction(dSQL, paramList.ToArray());

                // 刪除OTHERLAND
                string sSQL = string.Format(@"
                    SELECT [SID]
                    FROM [FMT_PROTECTION_OTHERLAND] 
                    WHERE [LIST_ID]=@listid;
                    DELETE FROM [FMT_PROTECTION_OTHERLAND]
                    WHERE [LIST_ID]=@listid;
                ");
                List<SqlParameter> p2 = new List<SqlParameter>();
                p2.Add(new SqlParameter("@listid", _postData.sid));

                DataTable dt2 = baseDao.getDataTable(sSQL, p2.ToArray());

                String dSQL2 = @"
                    DELETE FROM [FMT_PROTECTION_LAND] 
                    WHERE [GEO_ID]=@gid;
                ";

                List<Dictionary<String, Object>> paramList2 = new List<Dictionary<String, Object>>();
                int idx2 = 0;
                foreach (DataRow r in dt2.Rows)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    param.Add("@gid", r["SID"].ToString());

                    paramList2.Add(param);

                    idx2++;
                }

                long trans2 = baseDao.ExcuteByTransaction(dSQL2, paramList2.ToArray());

                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool ImportFMProtectionTestShp(string filename, ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            bool state = false;
            if (!File.Exists(filename))
            {
                baseDao.WriteLog(filename + "找不到檔案");
                return false;
            }

            try
            {
                String prjFilename = Path.ChangeExtension(filename, ".prj");
                if (!File.Exists(prjFilename))
                {
                    baseDao.WriteLog(prjFilename + "找不到檔案");
                    return false;
                }

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(filename, factory);

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;

                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                // 清空 Source 用以等等暫存目標的資料
                string tSQL = string.Empty;
                tSQL = string.Format(@"
                    TRUNCATE TABLE RatioSource;
                ");

                List<Dictionary<String, Object>> pp = new List<Dictionary<String, Object>>();
                int trans = baseDao.getExecuteNonQuery(tSQL, pp.ToArray());

                String strSQL = @"
                    INSERT INTO [FMT_PROTECTION_GEO] 
                    (
                        [LIST_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        @sid, geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null, null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    );
                    INSERT INTO [RatioSource] 
                    (
                        [FC_ID], [SHAPE97], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        (SELECT MAX(SID) FROM [FMT_PROTECTION_GEO]), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    );
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;

                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    param.Add("@sid", _postData.sid);
                    param.Add("@EPSG", feature.Geometry.SRID);
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));

                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    Geometry geometry97 = CoordinateTransform.ProjectGeomtryTo3826(wgs84);
                    String str97 = geometry97.AsText(); // 由 AsText() 方法得到 WKT 字串
                    param.Add("@SHAPE97", str97.Replace("Z", ""));

                    param.Add("@XMIN97", geometry97.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", geometry97.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", geometry97.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", geometry97.EnvelopeInternal.MaxY);

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }

                    idx++;
                }

                if (idx > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool ImportFMProtectionTestXls (ProjectManagementModel.PostUploadFMProtectionTest _postData, InfoOverViewModel.FromFileReqRes xlsdata)
        {
            bool state = false;

            try
            {
                String strSQL = @"
                    INSERT INTO [FMT_PROTECTION_GEO] 
                    (
                        [LIST_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        @sid, null, null, null, null, null, null, null, null, null, null, null, null, null
                    );
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@sid", _postData.sid));

                int idx = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (idx > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool UploadFMProtectionXlsToDB(ProjectManagementModel.PostUploadFMProtectionTest _postData, InfoOverViewModel.FromFileReqRes data)
        {
            bool state = false;

            try
            {
                foreach (InfoOverViewModel.QueryLandData r in data.dlist)
                {
                    if (r.Status == "失敗") continue;

                    String strSQL = @"
                        INSERT INTO [FMT_PROTECTION_LAND] 
                        (
                            [GEO_ID], [FC_ID], [FM_TYPE], [FM_ID], [FC_RATIO], [UPDATETIME], [PARTIAL], [REMOVED]
                        )
                        VALUES
                        (
                            (SELECT MAX([SID]) FROM [FMT_PROTECTION_GEO]), @fcid, 2, @fmid, 1, null, null, null
                        );
                    ";

                    List<SqlParameter> p = new List<SqlParameter>();

                    p.Add(new SqlParameter("@fcid", r.Sid));
                    p.Add(new SqlParameter("@fmid", _postData.fmid));

                    int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                }

                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool AutoLoadingFMProtectionTargetTest(List<IFeature> features, ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            bool state = false;

            try
            {
                // 清空 Source 用以等等暫存目標的資料
                string tSQL = string.Empty;
                tSQL = string.Format(@"
                    TRUNCATE TABLE RatioSource;
                ");

                List<Dictionary<String, Object>> pp = new List<Dictionary<String, Object>>();
                int trans = baseDao.getExecuteNonQuery(tSQL, pp.ToArray());

                String strSQL = @"
                    INSERT INTO [FMT_PROTECTION_GEO] 
                    (
                        [LIST_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        @sid, geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null, null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    );
                    INSERT INTO [RatioSource] 
                    (
                        [FC_ID], [SHAPE97], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        (SELECT MAX(SID) FROM [FMT_PROTECTION_GEO]), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    );
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;

                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    param.Add("@sid", _postData.sid);
                    param.Add("@EPSG", feature.Geometry.SRID);
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));

                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    Geometry geometry97 = CoordinateTransform.ProjectGeomtryTo3826(wgs84);
                    String str97 = geometry97.AsText(); // 由 AsText() 方法得到 WKT 字串
                    param.Add("@SHAPE97", str97.Replace("Z", ""));

                    param.Add("@XMIN97", geometry97.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", geometry97.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", geometry97.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", geometry97.EnvelopeInternal.MaxY);

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }

                    idx++;
                }

                if (idx > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool CompareFMProtectionTestRatio(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            bool state = false;
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;

            try
            {
                String strSQL = $@"
                    SELECT T.FC_ID as targetid, S.FC_ID as sourceid,
                    T.SHAPE97.STBuffer(0.0000000001).STIntersection(S.SHAPE97).STArea() / T.SHAPE97.STArea() as RATIO 
                    FROM [FC_GEO_DATA] T, 
                    (
                      SELECT * FROM [RatioSource]
                    ) S
                    WHERE 
                    NOT
                       (
                          T.XMIN97 > S.XMAX97
                       OR T.XMAX97 < S.XMIN97
                       OR T.YMIN97 > S.YMAX97
                       OR T.YMAX97 < S.YMIN97
                       )
                    -- 兩者有相交
                    AND T.SHAPE97.STIntersects(S.SHAPE97) = 1
                ";

                List<Dictionary<String, Object>> sp = new List<Dictionary<String, Object>>();

                //取得交集
                DataTable dt = baseDao.getDataTable(strSQL);
                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog("取得交集" + tss.TotalSeconds + "秒");

                // 過濾並寫入FC_COMPARE_LIST
                List<DataRow> drs = new List<DataRow>();
                RatioFilter(dt, drs); 

                // 把資料寫進 FMT_PROTECTION_LAND
                int k = WriteToProtectionLand(drs, _postData.fmid);

                nowTime = System.DateTime.Now;
                TimeSpan ts = nowTime.Subtract(startTime);
                baseDao.WriteLog("資料寫進 FMT_PROTECTION_LAND" + ts.TotalSeconds + "秒");
                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool CompareFMProtectionTestRatio(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            bool state = false;

            try
            {
                String strSQL = $@"
                    SELECT T.FC_ID as targetid, S.FC_ID as sourceid,
                    T.SHAPE97.STBuffer(0.0000000001).STIntersection(S.SHAPE97).STArea() / T.SHAPE97.STArea() as RATIO 
                    FROM [FC_GEO_DATA] T, 
                    (
                      SELECT * FROM [RatioSource]
                    ) S
                    WHERE 
                    NOT
                       (
                          T.XMIN97 > S.XMAX97
                       OR T.XMAX97 < S.XMIN97
                       OR T.YMIN97 > S.YMAX97
                       OR T.YMAX97 < S.YMIN97
                       )
                    -- 兩者有相交
                    AND T.SHAPE97.STIntersects(S.SHAPE97) = 1
                ";

                
                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public int WriteToProtectionLand(List<DataRow> drs, string fmid)
        {
            int status = -1;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO [FMT_PROTECTION_LAND] 
                    (
                        [GEO_ID], [FC_ID], [FM_TYPE], [FM_ID], [FC_RATIO], [PARTIAL], [REMOVED]
                    )
                    VALUES
                    (
                        @GEO_ID, @FC_ID, 2, @fmid, @FC_RATIO, @PARTIAL, @REMOVED
                    );
                ");

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;

                foreach (DataRow r in drs)
                {
                    if (r["targetid"].ToString() == r["sourceid"].ToString()) continue;

                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    param.Add("@FC_ID", r["targetid"].ToString());
                    param.Add("@GEO_ID", r["sourceid"].ToString());
                    param.Add("@FC_RATIO", r["RATIO"].ToString());
                    param.Add("@fmid", fmid);

                    Double ratio;
                    bool dparse = Double.TryParse(r["RATIO"].ToString(), out ratio);
                    if (dparse == true)
                    {
                        if (ratio >= 0.9) // 整筆
                        {
                            param.Add("@PARTIAL", DBNull.Value);
                            param.Add("@REMOVED", DBNull.Value);
                        }
                        else if (0.1 <= ratio && ratio < 0.9) //之內
                        {
                            param.Add("@PARTIAL", "1");
                            param.Add("@REMOVED", DBNull.Value);
                        }
                        else if (ratio < 0.1) //排除
                        {
                            param.Add("@PARTIAL", DBNull.Value);
                            param.Add("@REMOVED", "1");
                        }
                    }
                    else //排除
                    {
                        param.Add("@PARTIAL", DBNull.Value);
                        param.Add("@REMOVED", "1");
                    }

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == drs.Count)
                    {
                        long t = baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();
                    }

                    idx++;
                }
                status = idx;
            }
            catch (Exception ex)
            {
                WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool RatioFilter(DataTable dtFcmRatio, List<DataRow> drs)
        {
            bool status = false;

            try
            {
                if (dtFcmRatio != null && dtFcmRatio.Rows != null && dtFcmRatio.Rows.Count > 0)
                {
                    Dictionary<String, String> dic = new Dictionary<String, String>(); // 建立 Dictionary 用以查詢是否重複
                    foreach (DataRow row in dtFcmRatio.Rows)
                    {
                        // 判斷是否重複
                        bool isContainsDic = dic.ContainsKey(row["targetid"].ToString() + "_" + row["sourceid"].ToString());
                        if (isContainsDic == true)
                        {
                            continue;
                        }

                        Double dRatio = Convert.ToDouble(row["RATIO"]);

                        if (dRatio >= 0.011)
                        {
                            drs.Add(row);
                            dic.Add(row["targetid"].ToString() + "_" + row["sourceid"].ToString(), "");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public List<string> GetFMProtectionLastTestMap(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            List<string> wkts = new List<string>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_PROTECTION_GEO].[SHAPE84].STAsText() as WKT 
                    FROM [FMT_PROTECTION_GEO]
                    WHERE [FMT_PROTECTION_GEO].[LIST_ID]=(SELECT MAX(SID) 
                    FROM [FMT_PROTECTION_LIST] 
                    WHERE [FM_ID] = @fmid AND [FINISHTIME] is not null)
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@fmid", _postData.fmid));
                
                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    wkts.Add(r["WKT"].ToString());
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return wkts;
        }
        public List<string> GetFMProtectionTargetTestMap(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            List<string> wkts = new List<string>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_PROTECTION_GEO].[SHAPE84].STAsText() as WKT 
                    FROM [FMT_PROTECTION_GEO]
                    WHERE [FMT_PROTECTION_GEO].[LIST_ID]=@sid
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@sid", _postData.sid));
                
                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    wkts.Add(r["WKT"].ToString());
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return wkts;
        }
        public List<string> GetFMProtectionLastTestOtherMap(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            List<string> wkts = new List<string>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_PROTECTION_OTHERLAND_GEO].[SHAPE97].STAsText() as WKT 
                    FROM [FMT_PROTECTION_OTHERLAND_GEO]
                    INNER JOIN [FMT_PROTECTION_OTHERLAND] on [FMT_PROTECTION_OTHERLAND].[SID]=[FMT_PROTECTION_OTHERLAND_GEO].[OTHER_ID] 
                    WHERE [FMT_PROTECTION_OTHERLAND].[LIST_ID]=(SELECT MAX(SID) 
                    FROM [FMT_PROTECTION_LIST] 
                    WHERE [FM_ID] = @fmid AND [FINISHTIME] is not null)
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@fmid", _postData.fmid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    wkts.Add(r["WKT"].ToString());
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return wkts;
        }
        public List<string> GetFMProtectionTargetTestOtherMap(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            List<string> wkts = new List<string>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_PROTECTION_OTHERLAND_GEO].[SHAPE97].STAsText() as WKT 
                    FROM [FMT_PROTECTION_OTHERLAND_GEO]
                    INNER JOIN [FMT_PROTECTION_OTHERLAND] on [FMT_PROTECTION_OTHERLAND].[SID]=[FMT_PROTECTION_OTHERLAND_GEO].[OTHER_ID] 
                    WHERE [FMT_PROTECTION_OTHERLAND].[LIST_ID]=@sid
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@sid", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    wkts.Add(r["WKT"].ToString());
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return wkts;
        }
        public bool UpdateFMProtectionTargetRatio(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            bool state = false;
            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [FMT_PROTECTION_LAND]
                    SET [FC_RATIO]=@ratio
                    WHERE [SID]=@sid
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@sid", _postData.sid));
                p.Add(new SqlParameter("@ratio", _postData.ratio));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (trans > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }
            return state;
        }
        public bool UpdateFMProtectionTargetOtherRatio(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            bool state = false;
            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [FMT_PROTECTION_OTHERLAND]
                    SET [RATIO]=@ratio
                    WHERE [SID]=@sid
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@sid", _postData.sid));
                p.Add(new SqlParameter("@ratio", _postData.ratio));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (trans > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }
            return state;
        }
        public bool UpdateFMProtectionTargetProcess(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            bool state = false;
            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [FMT_PROTECTION_LAND]
                    SET [PARTIAL]=@partial, [REMOVED]=@removed
                    WHERE [SID]=@sid
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@sid", _postData.sid));

                if (_postData.process == "整筆")
                {
                    p.Add(new SqlParameter("@partial", DBNull.Value));
                    p.Add(new SqlParameter("@removed", DBNull.Value));
                }
                else if (_postData.process == "之內")
                {
                    p.Add(new SqlParameter("@partial", "1"));
                    p.Add(new SqlParameter("@removed", DBNull.Value));
                }
                else if (_postData.process == "排除")
                {
                    p.Add(new SqlParameter("@partial", DBNull.Value));
                    p.Add(new SqlParameter("@removed", "1"));
                }

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (trans > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }
            return state;
        }
        public bool UpdateFMProtectionTargetOtherProcess(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            bool state = false;
            try
            {
                if (_postData.process == "排除")
                {
                    string strSQL = string.Empty;
                    strSQL = string.Format(@"
                        DELETE FROM [FMT_PROTECTION_OTHERLAND] 
                        WHERE [SID]=@sid
                    ");

                    List<SqlParameter> p = new List<SqlParameter>();
                    p.Add(new SqlParameter("@sid", _postData.sid));

                    int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                    if (trans > 0) state = true;
                }
                else
                {
                    string strSQL = string.Empty;
                    strSQL = string.Format(@"
                        UPDATE [FMT_PROTECTION_OTHERLAND] 
                        SET [PARTIAL]=@partial, [REMOVED]=@removed, [RATIO]=@ratio
                        WHERE [SID]=@sid
                    ");

                    List<SqlParameter> p = new List<SqlParameter>();
                    p.Add(new SqlParameter("@sid", _postData.sid));

                    if (_postData.process == "整筆")
                    {
                        p.Add(new SqlParameter("@partial", DBNull.Value));
                        p.Add(new SqlParameter("@removed", DBNull.Value));
                        p.Add(new SqlParameter("@ratio", 1));
                    }
                    else if (_postData.process == "之內")
                    {
                        p.Add(new SqlParameter("@partial", "1"));
                        p.Add(new SqlParameter("@removed", DBNull.Value));
                        p.Add(new SqlParameter("@ratio", DBNull.Value));
                    }
                    /*else if (_postData.process == "排除")
                    {
                        p.Add(new SqlParameter("@partial", DBNull.Value));
                        p.Add(new SqlParameter("@removed", "1"));
                    } */

                    int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                    if (trans > 0) state = true;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }
            return state;
        }
        public bool InsertFMProtectionTargetProcess(ProjectManagementModel.PostFMProtectionProcessItem _postData)
        {
            bool state = false;
            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO [FMT_PROTECTION_OTHERLAND]
                    (
                        [LIST_ID], [COUNTY_CODE], [TOWN_CODE], [UNIT_CODE], [PM_NO], [PC_NO], [SC_NO], [SC_NAME], [RATIO], [AREA], [LAND_CODE], [LC_LASS], [MAPPING], [DESTROYTIME], [PARTIAL], [REMOVED]
                    )
                    VALUES
                    (
                        @LIST_ID, @COUNTY_CODE, @TOWN_CODE, @UNIT_CODE, @PM_NO, @PC_NO, @SC_NO, @SC_NAME, @RATIO, @AREA, @LAND_CODE, @LC_LASS, @MAPPING, null, @PARTIAL, @REMOVED
                    )
                ");

                DataTable hasland = new DataTable();
                List<SqlParameter> param = new List<SqlParameter>();
                param.Add(new SqlParameter("@LIST_ID", _postData.sid));

                ChangeEventModel.PostSearchLandCode tmp = new ChangeEventModel.PostSearchLandCode();
                tmp.County = _postData.county;
                tmp.Town = _postData.town;
                tmp.LandName = _postData.landname;
                tmp.LandNo = FormatLandCode(_postData.landno);
                tmp.AreaHa = _postData.areaha;

                // 取得縣市 鄉鎮 編碼
                ChangeEventModel.PostitionData pd = GetPositionData(tmp.County, tmp.Town);

                param.Add(new SqlParameter("@COUNTY_CODE", pd.CountyCode));
                param.Add(new SqlParameter("@TOWN_CODE", pd.TownCode));
                param.Add(new SqlParameter("@AREA", tmp.AreaHa));
                
                ChangeEventModel.LandCodeData landdata = FindLandCode(tmp); // 找 LANDCODE 是否存在
                if (landdata.LandCode != "" && landdata.LandCode != "-" && landdata.LandCode != null) // 有組出 LANDCODE 判斷是否存在系統內
                {
                    param.Add(new SqlParameter("@PM_NO", landdata.PmNo));
                    param.Add(new SqlParameter("@PC_NO", landdata.PcNo));
                    param.Add(new SqlParameter("@SC_NO", landdata.SecCode));
                    param.Add(new SqlParameter("@SC_NAME", landdata.SecName));
                    param.Add(new SqlParameter("@LAND_CODE", landdata.LandCode));
                    param.Add(new SqlParameter("@UNIT_CODE", landdata.LandCode.Substring(0, 2)));

                    hasland = CheckHasLandCode(landdata.LandCode);

                    if (hasland.Rows.Count > 0) //有找到 landcode
                    {
                        param.Add(new SqlParameter("@MAPPING", "1"));

                        if (hasland.Rows[0]["LC_LASS"].ToString() == "")
                            param.Add(new SqlParameter("@LC_LASS", DBNull.Value));
                        else
                            param.Add(new SqlParameter("@LC_LASS", hasland.Rows[0]["LC_LASS"].ToString()));
                    }
                    else // 沒有找到 landcode
                    {
                        param.Add(new SqlParameter("@MAPPING", "0"));
                        param.Add(new SqlParameter("@LC_LASS", DBNull.Value));
                    }
                }
                else // 沒有組出 LANDCODE 的情況
                {
                    param.Add(new SqlParameter("@PM_NO", landdata.PmNo));
                    param.Add(new SqlParameter("@PC_NO", landdata.PcNo));
                    param.Add(new SqlParameter("@SC_NO", landdata.SecCode));
                    param.Add(new SqlParameter("@SC_NAME", landdata.SecName));
                    param.Add(new SqlParameter("@LAND_CODE", "-"));
                    param.Add(new SqlParameter("@UNIT_CODE", "-"));
                    param.Add(new SqlParameter("@LC_LASS", DBNull.Value));

                    param.Add(new SqlParameter("@MAPPING", "0"));
                }

                if (_postData.attr == "整筆")
                {
                    param.Add(new SqlParameter("@PARTIAL", DBNull.Value));
                    param.Add(new SqlParameter("@REMOVED", DBNull.Value));
                    param.Add(new SqlParameter("@RATIO", 1));
                }
                else if (_postData.attr == "之內")
                {
                    param.Add(new SqlParameter("@PARTIAL", "1"));
                    param.Add(new SqlParameter("@REMOVED", DBNull.Value));
                    param.Add(new SqlParameter("@RATIO", DBNull.Value));
                }
                else if (_postData.attr == "排除")
                {
                    param.Add(new SqlParameter("@PARTIAL", DBNull.Value));
                    param.Add(new SqlParameter("@REMOVED", "1"));
                    param.Add(new SqlParameter("@RATIO", DBNull.Value));
                }

                int trans = baseDao.getExecuteNonQuery(strSQL, param.ToArray());

                // 有找到LandCode將對應的圖徵匯入
                if (hasland.Rows.Count > 0)
                {
                    string tSQL = @" 
                        SELECT [SHAPE84].STAsText() as Shp84, [SHAPE97].STAsText() as Shp97, [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97], [EPSG] 
                        FROM [FC_GEO_DATA] WHERE [FC_ID]=@FCID 
                    ";

                    List<SqlParameter> p = new List<SqlParameter>();

                    p.Add(new SqlParameter("@FCID", hasland.Rows[0]["FcId"].ToString()));

                    DataTable dt = baseDao.getDataTable(tSQL, p.ToArray());

                    string iSQL = @"
                        INSERT INTO [FMT_PROTECTION_OTHERLAND_GEO]
                        (
                            [OTHER_ID], [SHAPE84], [SHAPE97], [EPSG], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97], [CREATETIME]
                        )
                        VALUES 
                        (
                            (SELECT MAX([SID]) FROM [FMT_PROTECTION_OTHERLAND]), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97, GETDATE()
                        )
                    ";

                    List<SqlParameter> p2 = new List<SqlParameter>();

                    p2.Add(new SqlParameter("@SHAPE84", dt.Rows[0]["Shp84"].ToString()));
                    p2.Add(new SqlParameter("@SHAPE97", dt.Rows[0]["Shp97"].ToString()));
                    p2.Add(new SqlParameter("@EPSG", dt.Rows[0]["EPSG"].ToString()));
                    p2.Add(new SqlParameter("@XMIN84", dt.Rows[0]["XMIN84"].ToString()));
                    p2.Add(new SqlParameter("@XMAX84", dt.Rows[0]["XMAX84"].ToString()));
                    p2.Add(new SqlParameter("@YMIN84", dt.Rows[0]["YMIN84"].ToString()));
                    p2.Add(new SqlParameter("@YMAX84", dt.Rows[0]["YMAX84"].ToString()));
                    p2.Add(new SqlParameter("@XMIN97", dt.Rows[0]["XMIN97"].ToString()));
                    p2.Add(new SqlParameter("@XMAX97", dt.Rows[0]["XMAX97"].ToString()));
                    p2.Add(new SqlParameter("@YMIN97", dt.Rows[0]["YMIN97"].ToString()));
                    p2.Add(new SqlParameter("@YMAX97", dt.Rows[0]["YMAX97"].ToString()));

                    int t2 = baseDao.getExecuteNonQuery(iSQL.ToString(), p2.ToArray());
                }

                if (trans > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return state;
        }
        public ChangeEventModel.PostitionData GetPositionData(string county, string town)
        {
            ChangeEventModel.PostitionData data = new ChangeEventModel.PostitionData();

            try
            {
                string strSQL = @"
                    SELECT [FC_C_TOWN].[COUNTY], [FC_C_TOWN].[TOWN]
                    FROM [FC_C_COUNTY]
                    INNER JOIN [FC_C_TOWN] on [FC_C_TOWN].[COUNTY] = [FC_C_COUNTY].[COUNTY] 
                    WHERE [FC_C_COUNTY].[COUNTY_C]=@county and [FC_C_TOWN].[TOWN_C]=@town 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@county", county));
                p.Add(new SqlParameter("@town", town));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    data.CountyName = county;
                    data.TownName = town;
                    data.CountyCode = dt.Rows[0]["COUNTY"].ToString();
                    data.TownCode = dt.Rows[0]["TOWN"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public ChangeEventModel.LandCodeData FindLandCode(ChangeEventModel.PostSearchLandCode _postData)
        {
            ChangeEventModel.LandCodeData data = new ChangeEventModel.LandCodeData();
            try
            {
                string strSQL = @"
                    SELECT DISTINCT [UNIT_CODE] as LANDCODE, [SEC], [SEC_C], [SEC_C_SUB]
                    FROM [FC_C_SEC_CODE_NOREPEAT] 
                    WHERE [COUNTY] = (SELECT [COUNTY] FROM [FC_C_COUNTY] WHERE [COUNTY_C]=@COUNTY) AND [TOWN] = (SELECT [TOWN] FROM [FC_C_TOWN] WHERE [TOWN_C]=@TOWN) AND [SEC_C] = @SEC_C AND [ABANDON] = 0
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@COUNTY", _postData.County));
                p.Add(new SqlParameter("@TOWN", _postData.Town));

                //判斷是否有小段
                bool hassub = _postData.LandName.IndexOf("小段") >= 0;
                if (hassub == true)
                {
                    strSQL += @" AND [SEC_C_SUB]=@SEC_C_SUB ";
                    string[] subs = _postData.LandName.Split("小段");
                    string[] main = subs[0].Split("段");

                    p.Add(new SqlParameter("@SEC_C_SUB", main[1]));
                    p.Add(new SqlParameter("@SEC_C", main[0]));
                }
                else
                {
                    strSQL += @" AND [SEC_C_SUB] is null ";
                    string[] main = _postData.LandName.Split("段");

                    p.Add(new SqlParameter("@SEC_C_SUB", DBNull.Value));
                    p.Add(new SqlParameter("@SEC_C", main[0]));
                }

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count == 1)
                {
                    DataRow r = dt.Rows[0];
                    string[] LandNo = _postData.LandNo.Split('-');
                    if (LandNo.Length > 1)
                    {
                        data.LandCode = r["LANDCODE"].ToString() + r["SEC"].ToString() + LandNo[0] + LandNo[1];
                        data.SecCode = r["SEC"].ToString();
                        data.PmNo = LandNo[0];
                        data.PcNo = LandNo[1];
                        data.SecName = _postData.LandName;
                    }
                    else if (_postData.LandNo.Length == 8)
                    {
                        data.LandCode = r["LANDCODE"].ToString() + r["SEC"].ToString() + _postData.LandNo;
                        data.SecCode = r["SEC"].ToString();
                        data.PmNo = _postData.LandNo[0].ToString() + _postData.LandNo[1].ToString() + _postData.LandNo[2].ToString() + _postData.LandNo[3].ToString();
                        data.PcNo = _postData.LandNo[4].ToString() + _postData.LandNo[5].ToString() + _postData.LandNo[6].ToString() + _postData.LandNo[7].ToString();
                        data.SecName = _postData.LandName;
                    }
                }
                else
                {
                    string[] LandNo = _postData.LandNo.Split('-');

                    data.LandCode = "-";
                    data.SecCode = "-";

                    if (LandNo.Length > 1)
                    {
                        data.PmNo = LandNo[0];
                        data.PcNo = LandNo[1];
                        data.SecName = _postData.LandName;
                    }
                    else if (_postData.LandNo.Length == 8)
                    {
                        data.PmNo = _postData.LandNo[0].ToString() + _postData.LandNo[1].ToString() + _postData.LandNo[2].ToString() + _postData.LandNo[3].ToString();
                        data.PcNo = _postData.LandNo[4].ToString() + _postData.LandNo[5].ToString() + _postData.LandNo[6].ToString() + _postData.LandNo[7].ToString();
                        data.SecName = _postData.LandName;
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public DataTable CheckHasLandCode(string landcode)
        {
            DataTable dt = new DataTable();

            try
            {
                string strSQL = @"
                    SELECT DISTINCT TOP 1 [FC_MAIN_DATA].[SID] as FcId, Convert(decimal(18,2),[REG_AREA]) as REG_AREA, [LC_LASS]
                    FROM [FC_MAIN_DATA] 
                    WHERE [LAND_CODE]=@LAND_CODE 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@LAND_CODE", landcode));

                dt = baseDao.getDataTable(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return dt;
        }
        public string FormatLandCode(string LandCode)
        {
            string result = "";
            string[] t = LandCode.Split('-');

            if (t.Length > 1) // 含有Dash
            {
                string f = "";
                if (t[0].Length < 4)
                {
                    f = t[0].PadLeft(4, '0');
                }
                else if (t[0].Length == 4)
                {
                    f = t[0];
                }
                else
                {
                    f = "-";
                }

                string s = "";
                if (t[1].Length < 4)
                {
                    s = t[1].PadLeft(4, '0');
                }
                else if (t[1].Length == 4)
                {
                    s = t[1];
                }
                else
                {
                    s = "-";
                }

                if (f != "-" && s != "-")
                {
                    result = f + "-" + s;
                }
            }
            else
            {
                if (LandCode.Length <= 4) // 只有前段地號
                {
                    result = LandCode.PadLeft(4, '0') + "-0000";
                }
                else if (LandCode.Length <= 8) //含有後段地號
                {
                    string f = "";
                    string s = "";

                    int icount = 0;
                    foreach (char c in LandCode)
                    {
                        if (icount < 4)
                            f += c;
                        else
                            s += c;

                        icount++;
                    }

                    s = s.PadLeft(4, '0');

                    result = f + "-" + s;
                }
                else
                {
                    result = "-";
                }
            }

            return result;
        }
        public List<ProjectManagementModel.FMProtectionFile> GetFMProtectionLastFiles(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            List<ProjectManagementModel.FMProtectionFile> data = new List<ProjectManagementModel.FMProtectionFile>();

            try
            {
                string strSQL = @"
                    SELECT [SID], [LIST_ID], [TYPE], [FILENAME], [SAVENAME], [PATH], [UPLOADTIME] 
                    FROM [FMT_PROTECTION_FILE]
                    WHERE [LIST_ID]=(SELECT MAX(SID) 
                    FROM [FMT_PROTECTION_LIST] 
                    WHERE [FM_ID] = @fmid AND [FINISHTIME] is not null)
                ";
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@fmid", _postData.fmid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionFile tmp = new ProjectManagementModel.FMProtectionFile();

                    tmp.sid = r["SID"].ToString();
                    tmp.type = r["TYPE"].ToString();
                    tmp.filename = r["FILENAME"].ToString();
                    tmp.savename = r["SAVENAME"].ToString();
                    tmp.path = r["PATH"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.FMProtectionFile> GetFMProtectionTargetFiles(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            List<ProjectManagementModel.FMProtectionFile> data = new List<ProjectManagementModel.FMProtectionFile>();

            try
            {
                string strSQL = @"
                    SELECT [SID], [LIST_ID], [TYPE], [FILENAME], [SAVENAME], [PATH], [UPLOADTIME] 
                    FROM [FMT_PROTECTION_FILE]
                    WHERE [LIST_ID]=@LIST_ID;
                ";
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@LIST_ID", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionFile tmp = new ProjectManagementModel.FMProtectionFile();

                    tmp.sid = r["SID"].ToString();
                    tmp.type = r["TYPE"].ToString();
                    tmp.filename = r["FILENAME"].ToString();
                    tmp.savename = r["SAVENAME"].ToString();
                    tmp.path = r["PATH"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public bool UploadFMProtectionTargetFiles(ProjectManagementModel.PostUploadFMProtectionTest _postData, String _path, Guid gid)
        {
            bool state = false;

            try
            {
                string out_path = _path;

                foreach (var file in _postData.files)
                {
                    if (file.Length > 0)
                    {
                        string in_path = $"Files\\ProtectionFiles\\" + _postData.sid + "\\";
                        var path = Path.Combine(out_path, in_path);
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        
                        string ftype = Path.GetExtension(file.FileName);
                        string myUniqueFileName = string.Format(gid + ftype);

                        using (var stream = new FileStream(Path.Combine(path, myUniqueFileName), FileMode.Create))
                        {
                            file.CopyTo(stream);
                        };

                        string strSQL = @"
                            INSERT INTO [FMT_PROTECTION_FILE]
                            (
                                [LIST_ID], [TYPE], [FILENAME], [SAVENAME], [PATH], [UPLOADTIME]
                            )
                            VALUES
                            (
                                @LIST_ID, @TYPE, @FILENAME, @SAVENAME, @PATH, GETDATE()
                            )
                        ";
                        List<SqlParameter> p = new List<SqlParameter>();
                        p.Add(new SqlParameter("@LIST_ID", _postData.sid));
                        p.Add(new SqlParameter("@TYPE", _postData.filetype));
                        p.Add(new SqlParameter("@FILENAME", Path.GetFileName(file.FileName)));
                        p.Add(new SqlParameter("@SAVENAME", myUniqueFileName));
                        p.Add(new SqlParameter("@PATH", in_path));

                        int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                    }
                }

                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool DeleteFMProtectionTargetFile(ProjectManagementModel.PostUploadFMProtectionTest _postData)
        {
            bool state = false;

            try
            {
                string strSQL = @"
                    DELETE FROM [FMT_PROTECTION_FILE] 
                    WHERE [SID] = @sid;
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@sid", _postData.fileid));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (t > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public List<ProjectManagementModel.FMProtectionListState> GetFMProtectionFileListState()
        {
            List<ProjectManagementModel.FMProtectionListState> data = new List<ProjectManagementModel.FMProtectionListState>();

            try
            {
                string strSQL = @"
                    SELECT * 
                    FROM [FMT_C_PROTECTION_FILE_TYPE]
                ";

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionListState tmp = new ProjectManagementModel.FMProtectionListState();

                    tmp.name = r["NAME"].ToString();
                    tmp.format = r["FORMAT"].ToString();
                    tmp.note = r["NOTE"].ToString();
                    tmp.order = r["ORDER"].ToString();
                    tmp.status = r["STATUS"].ToString();
                    tmp.template = r["TEMPLATE"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public string CheckHasFMTGeoData(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            string d = "0";

            try
            {
                string strSQL = string.Empty;
                strSQL = @"
                    SELECT COUNT([LIST_ID]) as ccount
                    FROM [FMT_PROTECTION_GEO]
                    WHERE [LIST_ID]=@SID
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    d = dt.Rows[0]["ccount"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return d;
        }
        public ProjectManagementModel.FMProtectionDetailSHP ExportFMProtectionLastSHP(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ProjectManagementModel.FMProtectionDetailSHP data = new ProjectManagementModel.FMProtectionDetailSHP();

            try
            {
                string strSQL = string.Empty;
                strSQL = @"
                    SELECT DISTINCT [FM_PROTECTION_DATA].*, [FM_C_PFTYPE].NAME as PfName, [FM_C_DIST].[Name] as DistName, [FM_C_PFTYPE].[PID], [FMT_PROTECTION_GEO].[SHAPE84].STAsText() as WKT,
                                    [FMT_PROTECTION_GEO].[EPSG]
                    FROM [FMT_PROTECTION_GEO]
                    INNER JOIN [FMT_PROTECTION_LIST] on [FMT_PROTECTION_GEO].[LIST_ID]=[FMT_PROTECTION_LIST].[SID] 
                    INNER JOIN [FMT_PROTECTION_LAND] on [FMT_PROTECTION_LAND].[GEO_ID]=[FMT_PROTECTION_GEO].[SID] 
                    INNER JOIN [FM_PROTECTION_DATA] on [FM_PROTECTION_DATA].[SID]=[FMT_PROTECTION_LAND].[FM_ID]
                    LEFT JOIN [FM_C_DIST] on [FM_C_DIST].[DID] = [FM_PROTECTION_DATA].[DIST]
                    LEFT JOIN [FM_PROTECTION_TYPE] on [FM_PROTECTION_TYPE].[FM_ID] = [FM_PROTECTION_DATA].[SID]
                    LEFT JOIN [FM_C_PFTYPE] on [FM_C_PFTYPE].[PID] = [FM_PROTECTION_TYPE].[PID]
                    WHERE [FMT_PROTECTION_GEO].[LIST_ID]=(SELECT MAX(SID) 
                    FROM [FMT_PROTECTION_LIST] 
                    WHERE [FM_ID] = @fmid AND [FINISHTIME] is not null)
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@fmid", _postData.fmid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    data.year = _postData.year;
                    data.pfid = r["PF_ID"].ToString();
                    data.dist = r["DIST"].ToString();
                    data.dist_c = r["DistName"].ToString();
                    data.area_ha = r["AREA_HA"].ToString();
                    data.edtion = r["EDITION"].ToString();
                    data.epsg = r["EPSG"].ToString();
                    data.wkt = r["WKT"].ToString();
                    
                    data.pf_c = "";
                    data.pid = "";

                    foreach (DataRow rs in dt.Rows)
                    {
                        if (data.pf_c != "") data.pf_c += ",";
                        if (data.pid != "") data.pid += ",";
                        data.pf_c += rs["PfName"].ToString();
                        data.pid += rs["PID"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public ProjectManagementModel.FMProtectionDetailSHP ExportFMProtectionTargetSHP(ProjectManagementModel.PostEditFMProtectionTest _postData)
        {
            ProjectManagementModel.FMProtectionDetailSHP data = new ProjectManagementModel.FMProtectionDetailSHP();

            try
            {
                string strSQL = string.Empty;
                strSQL = @"
                    SELECT DISTINCT [FM_PROTECTION_DATA].*, [FM_C_PFTYPE].NAME as PfName, [FM_C_DIST].[Name] as DistName, [FM_C_PFTYPE].[PID], [FMT_PROTECTION_GEO].[SHAPE84].STAsText() as WKT,
                                    [FMT_PROTECTION_GEO].[EPSG]
                    FROM [FMT_PROTECTION_GEO]
                    INNER JOIN [FMT_PROTECTION_LIST] on [FMT_PROTECTION_GEO].[LIST_ID]=[FMT_PROTECTION_LIST].[SID] 
                    INNER JOIN [FMT_PROTECTION_LAND] on [FMT_PROTECTION_LAND].[GEO_ID]=[FMT_PROTECTION_GEO].[SID] 
                    INNER JOIN [FM_PROTECTION_DATA] on [FM_PROTECTION_DATA].[SID]=[FMT_PROTECTION_LAND].[FM_ID]
                    LEFT JOIN [FM_C_DIST] on [FM_C_DIST].[DID] = [FM_PROTECTION_DATA].[DIST]
                    LEFT JOIN [FM_PROTECTION_TYPE] on [FM_PROTECTION_TYPE].[FM_ID] = [FM_PROTECTION_DATA].[SID]
                    LEFT JOIN [FM_C_PFTYPE] on [FM_C_PFTYPE].[PID] = [FM_PROTECTION_TYPE].[PID]
                    WHERE [FMT_PROTECTION_GEO].[LIST_ID]=@sid
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    data.year = _postData.year;
                    data.pfid = r["PF_ID"].ToString();
                    data.dist = r["DIST"].ToString();
                    data.dist_c = r["DistName"].ToString();
                    data.area_ha = r["AREA_HA"].ToString();
                    data.edtion = r["EDITION"].ToString();
                    data.wkt = r["WKT"].ToString();
                    data.epsg = r["EPSG"].ToString();

                    data.pf_c = "";
                    data.pid = "";

                    foreach (DataRow rs in dt.Rows)
                    {
                        if (data.pf_c != "") data.pf_c += ",";
                        if (data.pid != "") data.pid += ",";
                        data.pf_c += rs["PfName"].ToString();
                        data.pid += rs["PID"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public int GetLandChangeCheckListCount(ProjectManagementModel.PostLandChangeCheckList _postData)
        {
            int count = 0;
            try
            {
                string strSQL = string.Empty;
                strSQL = @"
                    SELECT COUNT([FC_MANAGER_LAND].[SID]) as TotalCount 
                    FROM [FC_MANAGER_LAND] 
                    LEFT OUTER JOIN [FC_OWNER_NOLAND_LIST] on [FC_OWNER_NOLAND_LIST].[LANDCODE]=[FC_MANAGER_LAND].[LANDCODE]
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                string whereSQL = string.Empty;
                if (_postData.County != null && _postData.County.Length > 0 && _postData.County.Length < 22)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    int cc = 0;
                    foreach (string s in _postData.County)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FC_MANAGER_LAND].[COUNTY] = @COUNTY_" + cc + " ";

                        SqlParameter tt = new SqlParameter("@COUNTY_" + cc, SqlDbType.Char, 1);
                        tt.Value = s;
                        p.Add(tt);

                        cc++;
                    }

                    whereSQL += " ) ";
                }
                if (_postData.Town != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    whereSQL += " [FC_MANAGER_LAND].[TOWN] = @TOWN ";

                    SqlParameter tt = new SqlParameter("@TOWN", SqlDbType.Char, 2);
                    tt.Value = _postData.Town;
                    p.Add(tt);

                    whereSQL += " ) ";
                }
                if (_postData.Sec != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    whereSQL += " [FC_MANAGER_LAND].[SEC] = @SEC ";

                    SqlParameter tt = new SqlParameter("@SEC", SqlDbType.Char, 4);
                    tt.Value = _postData.Sec;
                    p.Add(tt);

                    whereSQL += " ) ";
                }
                if (_postData.Number1 != null && _postData.Number2 != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    string number = _postData.Number1.PadLeft(4, '0') + _postData.Number2.PadLeft(4, '0');

                    whereSQL += " [FC_MANAGER_LAND].[NUMBER] = @NUMBER ";

                    SqlParameter tt = new SqlParameter("@NUMBER", SqlDbType.VarChar, 14);
                    tt.Value = number;
                    p.Add(tt);

                    whereSQL += " ) ";
                }
                if (_postData.Manage != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    whereSQL += " [FC_MANAGER_LAND].[MANAGER] = @MANAGER ";

                    SqlParameter tt = new SqlParameter("@MANAGER", SqlDbType.NVarChar, 200);
                    tt.Value = _postData.Manage;
                    p.Add(tt);

                    whereSQL += " ) ";
                }
                if (_postData.LandNo != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    whereSQL += " [FC_MANAGER_LAND].[LANDCODE] = @LANDCODE ";

                    SqlParameter tt = new SqlParameter("@LANDCODE", SqlDbType.VarChar, 14);
                    tt.Value = _postData.LandNo;
                    p.Add(tt);

                    whereSQL += " ) ";
                }
                if (_postData.State != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    if (_postData.State == "0")
                    {
                        whereSQL += " [FC_OWNER_NOLAND_LIST].[STATE] is null OR [FC_OWNER_NOLAND_LIST].[STATE]='' ";
                    }
                    else
                    {
                        whereSQL += " [FC_OWNER_NOLAND_LIST].[STATE] = @STATE ";
                        p.Add(new SqlParameter("@STATE", _postData.State));
                    }

                    whereSQL += " ) ";
                }
                if (_postData.Zoning != null && _postData.Zoning.Length < 63)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    int cc = 0;
                    foreach (string s in _postData.Zoning)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FC_MANAGER_LAND].[ZONING] = @ZONING_" + cc + " ";

                        SqlParameter tt = new SqlParameter("@ZONING_" + cc, SqlDbType.Char, 2);
                        tt.Value = s;
                        p.Add(tt);

                        cc++;
                    }

                    whereSQL += " ) ";
                }
                if (_postData.ComState != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    if (_postData.ComState == "1")
                    {
                        whereSQL += " [FC_MANAGER_LAND].[LAND_CODE] is not null ";
                    }
                    else if (_postData.ComState == "2")
                    {
                        whereSQL += " [FC_MANAGER_LAND].[LAND_CODE] is null ";
                    }

                    whereSQL += " ) ";
                }

                strSQL += whereSQL;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    count = Convert.ToInt32(dt.Rows[0]["TotalCount"].ToString());
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return count;
        }
        public List<ProjectManagementModel.LandChangeCheckItem> GetLandChangeCheckList(ProjectManagementModel.PostLandChangeCheckList _postData)
        {
            List<ProjectManagementModel.LandChangeCheckItem> data = new List<ProjectManagementModel.LandChangeCheckItem>();

            try
            {
                string strSQL = string.Empty;

                strSQL = @"
                        SELECT [FC_MANAGER_LAND].[SID], [FC_MANAGER_LAND].[COUNTY_C], [FC_MANAGER_LAND].[TOWN_C], [FC_MANAGER_LAND].[SEC_C], [FC_MANAGER_LAND].[SEC_C_SUB],
                               [FC_MANAGER_LAND].[NUMBER], [FC_MANAGER_LAND].[LANDCODE], [FC_MANAGER_LAND].[LAND_CODE], [FC_MANAGER_LAND].[O_VER],
                               [FC_OWNER_NOLAND_LIST].[NOTE], [FC_OWNER_NOLAND_LIST].[STATE] 
                        FROM [FC_MANAGER_LAND] 
                        LEFT OUTER JOIN [FC_OWNER_NOLAND_LIST] on [FC_OWNER_NOLAND_LIST].[LANDCODE]=[FC_MANAGER_LAND].[LANDCODE]
                    ";

                List<SqlParameter> p = new List<SqlParameter>();

                string whereSQL = string.Empty;
                if (_postData.County != null && _postData.County.Length > 0 && _postData.County.Length < 22)
                {
                    if (_postData.County.Length == 1) // POST FORM 的 COUNTY 回傳陣列會是逗號字串
                    {
                        string[] cSplit = _postData.County[0].Split(',');

                        if (whereSQL == "") whereSQL += " WHERE ( ";
                        else whereSQL += " AND ( ";

                        int cc = 0;
                        foreach (string s in cSplit)
                        {
                            if (cc != 0) whereSQL += " OR ";

                            whereSQL += " [FC_MANAGER_LAND].[COUNTY] = @COUNTY_" + cc + " ";

                            SqlParameter tt = new SqlParameter("@COUNTY_" + cc, SqlDbType.Char, 1);
                            tt.Value = s;
                            p.Add(tt);

                            cc++;
                        }

                        whereSQL += " ) ";
                    }
                    else
                    {
                        if (whereSQL == "") whereSQL += " WHERE ( ";
                        else whereSQL += " AND ( ";

                        int cc = 0;
                        foreach (string s in _postData.County)
                        {
                            if (cc != 0) whereSQL += " OR ";

                            whereSQL += " [FC_MANAGER_LAND].[COUNTY] = @COUNTY_" + cc + " ";

                            SqlParameter tt = new SqlParameter("@COUNTY_" + cc, SqlDbType.Char, 1);
                            tt.Value = s;
                            p.Add(tt);

                            cc++;
                        }

                        whereSQL += " ) ";
                    }
                }
                if (_postData.Town != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    whereSQL += " [FC_MANAGER_LAND].[TOWN] = @TOWN ";

                    SqlParameter tt = new SqlParameter("@TOWN", SqlDbType.Char, 2);
                    tt.Value = _postData.Town;
                    p.Add(tt);

                    whereSQL += " ) ";
                }
                if (_postData.Sec != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    whereSQL += " [FC_MANAGER_LAND].[SEC] = @SEC ";

                    SqlParameter tt = new SqlParameter("@SEC", SqlDbType.Char, 4);
                    tt.Value = _postData.Sec;
                    p.Add(tt);

                    whereSQL += " ) ";
                }
                if (_postData.Number1 != null && _postData.Number2 != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    string number = _postData.Number1.PadLeft(4, '0') + _postData.Number2.PadLeft(4, '0');

                    whereSQL += " [FC_MANAGER_LAND].[NUMBER] = @NUMBER ";

                    SqlParameter tt = new SqlParameter("@NUMBER", SqlDbType.VarChar, 14);
                    tt.Value = number;
                    p.Add(tt);

                    whereSQL += " ) ";
                }
                if (_postData.Manage != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    whereSQL += " [FC_MANAGER_LAND].[MANAGER] = @MANAGER ";

                    SqlParameter tt = new SqlParameter("@MANAGER", SqlDbType.NVarChar, 200);
                    tt.Value = _postData.Manage;
                    p.Add(tt);

                    whereSQL += " ) ";
                }
                if (_postData.LandNo != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    whereSQL += " [FC_MANAGER_LAND].[LANDCODE] = @LANDCODE ";

                    SqlParameter tt = new SqlParameter("@LANDCODE", SqlDbType.VarChar, 14);
                    tt.Value = _postData.LandNo;
                    p.Add(tt);

                    whereSQL += " ) ";
                }
                if (_postData.State != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    if (_postData.State == "0")
                    {
                        whereSQL += " [FC_OWNER_NOLAND_LIST].[STATE] is null OR [FC_OWNER_NOLAND_LIST].[STATE]='' ";
                    }
                    else
                    {
                        whereSQL += " [FC_OWNER_NOLAND_LIST].[STATE] = @STATE ";
                        p.Add(new SqlParameter("@STATE", _postData.State));
                    }

                    whereSQL += " ) ";
                }
                if (_postData.Zoning != null && _postData.Zoning.Length < 63)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    int cc = 0;
                    foreach (string s in _postData.Zoning)
                    {
                        if (cc != 0) whereSQL += " OR ";

                        whereSQL += " [FC_MANAGER_LAND].[ZONING] = @ZONING_" + cc + " ";

                        SqlParameter tt = new SqlParameter("@ZONING_" + cc, SqlDbType.Char, 2);
                        tt.Value = s;
                        p.Add(tt);

                        cc++;
                    }

                    whereSQL += " ) ";
                }
                if (_postData.ComState != null)
                {
                    if (whereSQL == "") whereSQL += " WHERE ( ";
                    else whereSQL += " AND ( ";

                    if (_postData.ComState == "1")
                    {
                        whereSQL += " [FC_MANAGER_LAND].[LAND_CODE] is not null ";
                    }
                    else if (_postData.ComState == "2")
                    {
                        whereSQL += " [FC_MANAGER_LAND].[LAND_CODE] is null ";
                    }

                    whereSQL += " ) ";
                }
                if (_postData.Page != null)
                {
                    whereSQL += @"
                        ORDER BY [FC_MANAGER_LAND].[SID] 
                        OFFSET (" + _postData.Page + " - 1) * " + _postData.PageLength + " ROWS " +
                        " FETCH NEXT " + _postData.PageLength + " ROWS ONLY ";
                }

                strSQL += whereSQL;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.LandChangeCheckItem tmp = new ProjectManagementModel.LandChangeCheckItem();

                    tmp.Id = r["SID"].ToString();
                    tmp.County = r["COUNTY_C"].ToString();
                    tmp.Town = r["TOWN_C"].ToString();
                    tmp.Sec = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");

                    string num = r["NUMBER"].ToString();
                    if (num.Length == 8)
                    {
                        string str = num.Substring(0, 4);
                        string str2 = num.Substring(4, 4);
                        tmp.Number = str + "-" + str2;
                    }
                    else
                    {
                        tmp.Number = r["NUMBER"].ToString();
                    }

                    tmp.LandCode = r["LANDCODE"].ToString();
                    tmp.ComState = r["LAND_CODE"].ToString() == "" ? "比對失敗" : "比對成功";
                    tmp.Over = r["O_VER"].ToString();

                    tmp.State = r["STATE"].ToString() == "" ? "" : r["STATE"].ToString() == "0" ? "未確認" : r["STATE"].ToString() == "1" ? "已確認" : r["STATE"].ToString() == "2" ? "持續追蹤" : "不查核";
                    tmp.Note = r["NOTE"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public bool EditLandChangeCheck(ProjectManagementModel.PostLandChangeCheckList _postData)
        {
            bool state = false;

            try
            {
                // 判斷是不是已經存在
                string lstrSQL = @"
                    SELECT * 
                    FROM [FC_OWNER_NOLAND_LIST] 
                    WHERE [LANDCODE]=@LANDCODE
                ";
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@LANDCODE", _postData.LandNo));

                DataTable dt = baseDao.getDataTable(lstrSQL, p.ToArray());

                string strSQL = string.Empty;
                List<SqlParameter> p1 = new List<SqlParameter>();
                if (dt.Rows.Count > 0)
                {
                    strSQL = @"
                        UPDATE [FC_OWNER_NOLAND_LIST]
                        SET [STATE]=@STATE,[NOTE]=@NOTE,[USERID]=@USERID,[UPDATETIME]=GETDATE()
                        WHERE [LANDCODE]=@LANDCODE;
                    ";

                    p1.Add(new SqlParameter("@STATE", _postData.State));

                    if (_postData.Note != null)
                        p1.Add(new SqlParameter("@NOTE", _postData.Note));
                    else
                        p1.Add(new SqlParameter("@NOTE", DBNull.Value));

                    p1.Add(new SqlParameter("@USERID", _postData.UserId));
                    p1.Add(new SqlParameter("@LANDCODE", _postData.LandNo));
                }
                else
                {
                    strSQL = @"
                        INSERT INTO [FC_OWNER_NOLAND_LIST]
                        (
                            [LANDCODE], [STATE], [NOTE], [USERID], [UPDATETIME]
                        )
                        VALUES
                        (
                            @LANDCODE, @STATE, @NOTE, @USERID, GETDATE()
                        )
                    ";

                    p1.Add(new SqlParameter("@STATE", _postData.State));

                    if (_postData.Note != null)
                        p1.Add(new SqlParameter("@NOTE", _postData.Note));
                    else
                        p1.Add(new SqlParameter("@NOTE", DBNull.Value));

                    p1.Add(new SqlParameter("@USERID", _postData.UserId));
                    p1.Add(new SqlParameter("@LANDCODE", _postData.LandNo));
                }

                int t = baseDao.getExecuteNonQuery(strSQL, p1.ToArray());

                if (t > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public List<ProjectManagementModel.DownloadVersion> DownloadManageLandVersion()
        {
            List<ProjectManagementModel.DownloadVersion> data = new List<ProjectManagementModel.DownloadVersion>();

            try
            {
                string strSQL = @"
                    SELECT * 
                    FROM [FC_VALID]
                    ORDER BY [SID] DESC
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.DownloadVersion tmp = new ProjectManagementModel.DownloadVersion();

                    tmp.value = r["SID"].ToString();
                    tmp.text = r["YEAR"].ToString() + "年" + r["MONTH"].ToString() + "月";

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.DownloadVersionList> DownloadManageLandVersionList(ProjectManagementModel.DownloadListTarget _postData)
        {
            List<ProjectManagementModel.DownloadVersionList> data = new List<ProjectManagementModel.DownloadVersionList>();

            try
            {
                string strSQL = @"
                    SELECT [FC_C_COUNTY].*, (SELECT [YEAR] FROM [FC_VALID] WHERE [SID]=@SID) as YEAR, (SELECT [MONTH] FROM [FC_VALID] WHERE [SID]=@SID) as MONTH
                    FROM [FC_C_COUNTY] 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.DownloadVersionList tmp = new ProjectManagementModel.DownloadVersionList();

                    tmp.Code = r["COUNTY"].ToString();
                    tmp.County = r["COUNTY_C"].ToString();
                    tmp.VersionText = r["YEAR"].ToString() + "年" + r["MONTH"].ToString() + "月";
                    tmp.Text = r["COUNTY_C"].ToString() + "地籍資料";
                    tmp.Version = _postData.sid;

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.ExportShpItem> DownloadManageTarget(ProjectManagementModel.DownloadListTarget _postData)
        {
            List<InfoOverViewModel.ExportShpItem> data = new List<InfoOverViewModel.ExportShpItem>();

            try
            {
                try
                {
                    string strSQL = string.Empty;
                    strSQL = string.Format(@"
                        SELECT [LAND_CODE], [COUNTY_C], [TOWN_C], [UNIT_C], [SEC_C], [SEC_C_SUB], [REG_DATE], [REG_AREA], [MANAGER], [OWN], [PM_NO], [PC_NO], [O_VER], [VER], [ZONING_C], [LC_LASS_C], [BUILDDATE], [SHAPE97].STAsText() as WKT 
                        FROM [FC_OLD_LAND_TEMP_97] 
                        WHERE ((CREATE_VALID_VER = @SID) OR ((CREATE_VALID_VER < @SID) AND (CHECKED_VALID_VER >= @SID))) AND [COUNTY_CODE] = @COUNTY
                        ORDER BY [TOWN_CODE];
                    ");

                    List<SqlParameter> p = new List<SqlParameter>();
                    p.Add(new SqlParameter("@SID", _postData.sid));
                    p.Add(new SqlParameter("@COUNTY", _postData.county));

                    DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                    foreach (DataRow r in dt.Rows)
                    {
                        InfoOverViewModel.ExportShpItem tmp = new InfoOverViewModel.ExportShpItem();

                        tmp.LandCode = r["LAND_CODE"].ToString();
                        tmp.County = r["COUNTY_C"].ToString();
                        tmp.Town = r["TOWN_C"].ToString();
                        tmp.Unit = r["UNIT_C"].ToString();

                        string landname = "";
                        landname += r["SEC_C"].ToString() == "" ? "" : r["SEC_C"].ToString() + "段";
                        landname += r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段";
                        tmp.LandName = landname;

                        tmp.LandNo = r["PM_NO"].ToString() + "-" + r["PC_NO"].ToString();
                        tmp.AreaHA = r["REG_AREA"].ToString();
                        tmp.Manage = r["MANAGER"].ToString();
                        tmp.Own = r["OWN"].ToString();
                        tmp.Wkt = r["WKT"].ToString();

                        tmp.PmNo = r["PM_NO"].ToString();
                        tmp.PcNo = r["PC_NO"].ToString();

                        tmp.RegDate = r["REG_DATE"].ToString();
                        tmp.ZoningName = r["ZONING_C"].ToString();
                        tmp.LclassName = r["LC_LASS_C"].ToString();
                        tmp.Version = r["VER"].ToString();
                        tmp.OVersion = r["O_VER"].ToString();
                        
                        string builddate = r["BUILDDATE"].ToString();
                        if (builddate != "")
                        {
                            DateTime time = Convert.ToDateTime(builddate);
                            tmp.BuildDate = time.ToString("yyyyMMdd");
                        }
                        else
                        {
                            tmp.BuildDate = "";
                        }

                        data.Add(tmp);
                    }
                }
                catch (Exception ex)
                {
                    baseDao.WriteLog(ex.ToString());
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<ProjectManagementModel.AnnouncementFileList> AnnouncementFileList()
        {
            List<ProjectManagementModel.AnnouncementFileList> data = new List<ProjectManagementModel.AnnouncementFileList>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [SYS_CUSTOMFILE_LIST].[SID], [SYS_CUSTOMFILE_LIST].[TYPE], [SYS_CUSTOMFILE_LIST].[FILENAME], [SYS_CUSTOMFILE_LIST].[SAVENAME], [SYS_CUSTOMFILE_LIST].[NOTE], [SYS_CUSTOMFILE_LIST].[UPLOADTIME]
                           , [SYS_C_CUSTOMFILE_TYPE].[NAME] 
                    FROM [SYS_CUSTOMFILE_LIST] 
                    LEFT JOIN [SYS_C_CUSTOMFILE_TYPE] on [SYS_C_CUSTOMFILE_TYPE].[SID] = [SYS_CUSTOMFILE_LIST].[TYPE] 
                    WHERE [SYS_CUSTOMFILE_LIST].[STATUS] <> 0
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.AnnouncementFileList tmp = new ProjectManagementModel.AnnouncementFileList();

                    tmp.Sid = r["SID"].ToString();
                    tmp.ClassName = r["NAME"].ToString();
                    tmp.Name = r["FILENAME"].ToString();
                    tmp.Note = r["NOTE"].ToString();

                    if (r["UPLOADTIME"].ToString() != "")
                    {
                        DateTime time = Convert.ToDateTime(r["UPLOADTIME"].ToString());

                        tmp.Date = time.ToString("yyyy/MM/dd");
                    }
                    else
                    {
                        tmp.Date = "";
                    }

                    string savename = r["SAVENAME"].ToString();
                    string[] sname = savename.Split('.');

                    if (sname.Length >= 2)
                    {
                        tmp.FileType = sname[sname.Length - 1];
                    }
                    else
                    {
                        tmp.FileType = "";
                    }

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public string DownloadAnnouncementFile(ProjectManagementModel.DownloadListTarget _postData)
        {
            string data = string.Empty;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [SAVENAME], [PATH] 
                    FROM [SYS_CUSTOMFILE_LIST] 
                    WHERE [SID]=@SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0) {
                    DataRow r = dt.Rows[0];

                    data = r["PATH"].ToString() + "/" + r["SAVENAME"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
    }
}