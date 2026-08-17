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
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System.Text;
using ForestCadastralRatio;

namespace Cadastral.Dao.Centimeter
{
    public class CentimeterDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public CentimeterDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public List<CentimeterModel.AssociateOptionMap> GetAssociateOptionMaps(CentimeterModel.PostSearchList _postData)
        {
            List<CentimeterModel.AssociateOptionMap> data = new List<CentimeterModel.AssociateOptionMap>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FCM_CONNECTION].*, [FC_MAIN_DATA].[LAND_CODE], [FC_GEO_DATA].[SHAPE97].STAsText() as WKT 
                    FROM [FCM_CONNECTION]
                    
                    LEFT JOIN [FC_MAIN_DATA] on [FCM_CONNECTION].[FC_ID] = [FC_MAIN_DATA].[SID] 
                    LEFT JOIN [FC_GEO_DATA] on [FC_GEO_DATA].[FC_ID] = [FC_MAIN_DATA].[SID] 
                    LEFT JOIN [FC_C_COUNTY] on [FC_C_COUNTY].[COUNTY] = [FC_MAIN_DATA].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_TOWN] on [FC_C_TOWN].[TOWN] = [FC_MAIN_DATA].[TOWN_CODE] AND [FC_C_TOWN].[COUNTY]=[FC_MAIN_DATA].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_LC_LASS] on [FC_C_LC_LASS].[LC_LASS] = [FC_MAIN_DATA].[LC_LASS] 
                    LEFT JOIN [FC_C_ZONING] on [FC_C_ZONING].[ZONING] = [FC_MAIN_DATA].[ZONING] 
                    LEFT JOIN [FC_C_SEC_CODE] on [FC_C_SEC_CODE].[COUNTY] = [FC_MAIN_DATA].[COUNTY_CODE] AND [FC_C_SEC_CODE].[SEC] = [FC_MAIN_DATA].[SC_NO] AND [FC_C_SEC_CODE].[UNIT] = ([FC_MAIN_DATA].[UNIT_CODE] + [FC_MAIN_DATA].[TOWN_CODE])
                    LEFT JOIN [FC_OWNER_NOREPEAT_TEMP] on [FC_OWNER_NOREPEAT_TEMP].[LANDCODE] = [FC_MAIN_DATA].[LAND_CODE] 
                    
                    WHERE [FCM_CONNECTION].[FM_TYPE]=@TYPE AND [FCM_CONNECTION].[FC_RATIO] > 0.01 AND [FCM_CONNECTION].[FC_ID] IN (SELECT [SID] FROM [FC_VALID_LAND])
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@TYPE", _postData.Type));

                string where = " AND ( ";
                int count = 0;
                foreach (string r in _postData.Sid)
                {
                    if (count != 0) where += " OR ";

                    where += " [FCM_CONNECTION].[FM_ID]=@FM_ID_" + count + " ";
                    p.Add(new SqlParameter("@FM_ID_" + count, r));

                    count++;
                }

                where += " ) ";

                if (count > 0)
                    strSQL += where;

                strSQL += " ORDER BY [FCM_CONNECTION].[FM_ID] ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    CentimeterModel.AssociateOptionMap tmp = new CentimeterModel.AssociateOptionMap();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Fmid = r["FM_ID"].ToString();
                    tmp.Fcid = r["FC_ID"].ToString();
                    tmp.Wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public CentimeterModel.AssociateOption GetTargetLandInfo(CentimeterModel.PostSearchTarget _postData)
        {
            CentimeterModel.AssociateOption tmp = new CentimeterModel.AssociateOption();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FC_MAIN_DATA].*, [FC_C_COUNTY].[COUNTY_C] as CountyName, [FC_C_TOWN].[TOWN_C] as TownName, [FCM_CONNECTION].[FC_ID] as fcid, [FC_C_SEC_CODE].[SEC_C], [FC_C_SEC_CODE].[SEC_C_SUB], 
                           [FM_C_WKNG].NAME as WeildName, [FM_C_DIST].[NAME] as DistName, [FM_FORESTRY_DATA].[CMPT] as Cmpt, [FM_C_WKNG].WID, [FM_C_DIST].DID 
                    FROM [FCM_CONNECTION]
                    LEFT JOIN [FC_MAIN_DATA] on [FCM_CONNECTION].[FC_ID] = [FC_MAIN_DATA].[SID] 
                    LEFT JOIN [FC_GEO_DATA] on [FC_GEO_DATA].[FC_ID] = [FC_MAIN_DATA].[SID] 
                    LEFT JOIN [FC_C_COUNTY] on [FC_C_COUNTY].[COUNTY] = [FC_MAIN_DATA].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_TOWN] on [FC_C_TOWN].[TOWN] = [FC_MAIN_DATA].[TOWN_CODE] AND [FC_C_TOWN].[COUNTY]=[FC_MAIN_DATA].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_SEC_CODE] on [FC_C_SEC_CODE].[COUNTY] = [FC_MAIN_DATA].[COUNTY_CODE] AND [FC_C_SEC_CODE].[SEC] = [FC_MAIN_DATA].[SC_NO] AND [FC_C_SEC_CODE].[UNIT] = ([FC_MAIN_DATA].[UNIT_CODE] + [FC_MAIN_DATA].[TOWN_CODE])
                    LEFT JOIN [FM_FORESTRY_DATA] on [FM_FORESTRY_DATA].[SID] = [FCM_CONNECTION].[FM_ID] 
                    LEFT JOIN [FM_C_WKNG] on [FM_C_WKNG].WID = [FM_FORESTRY_DATA].WKNG AND [FM_C_WKNG].DIST = [FM_FORESTRY_DATA].DIST 
                    LEFT JOIN [FM_C_DIST] on [FM_C_DIST].DID = [FM_FORESTRY_DATA].DIST  
                    
                    WHERE [FCM_CONNECTION].[SID]=@SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    tmp.Sid = _postData.Sid;
                    tmp.LandCode = r["LAND_CODE"].ToString();
                    tmp.CityName = r["CountyName"].ToString();
                    tmp.TownName = r["TownName"].ToString();
                    tmp.PmNo = r["PM_NO"].ToString();
                    tmp.PcNo = r["PC_NO"].ToString();
                    tmp.LandName = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.DistName = r["DistName"].ToString();
                    tmp.WeildName = r["WeildName"].ToString();
                    tmp.Cmpt = r["Cmpt"].ToString();
                    tmp.DistCode = r["DID"].ToString();
                    tmp.WkngCode = r["WID"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return tmp;
        }
        public bool UpdateLandInfo(CentimeterModel.PostUpdateTarget _postData)
        {
            bool s = false;

            try
            {
                // 取得原本的
                string tSQL = string.Empty;
                tSQL = string.Format(@"
                    SELECT * FROM [FCM_CONNECTION] 
                    WHERE [SID]=@SID;
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));

                DataTable dt = baseDao.getDataTable(tSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow tr = dt.Rows[0];

                    string strSQL = string.Empty;
                    strSQL = string.Format(@"
                        INSERT INTO [FCM_CONNECTION] ([FC_ID], [FM_TYPE], [FM_ID], [FC_RATIO], [UPDATETIME])
                        VALUES (@FC_ID, 1, (SELECT TOP(1) [SID] FROM [FM_FORESTRY_DATA] WHERE [DIST]=@DIST AND [WKNG]=@WKNG AND [CMPT]=@CMPT), @FC_RATIO, @UPDATETIME);
                        UPDATE [FCM_CONNECTION] 
                        SET [USER_ID]=@USER_ID, [NEW_SID]=(SELECT MAX([SID]) FROM [FCM_CONNECTION]), [EDITTIME]=@UPDATETIME 
                        WHERE [SID]=@SID;
                    ");

                    DateTime date = DateTime.Now;

                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@FC_ID", tr["FC_ID"].ToString()));
                    p2.Add(new SqlParameter("@DIST", _postData.Distid));
                    p2.Add(new SqlParameter("@WKNG", _postData.Wkngid));
                    p2.Add(new SqlParameter("@CMPT", _postData.Cmpt));
                    p2.Add(new SqlParameter("@FC_RATIO", tr["FC_RATIO"].ToString()));
                    p2.Add(new SqlParameter("@USER_ID", _postData.Userid));
                    p2.Add(new SqlParameter("@SID", _postData.Sid));
                    p2.Add(new SqlParameter("@UPDATETIME", date));

                    baseDao.getExecuteNonQuery(strSQL, p2.ToArray());

                    s = true;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return s;
        }
        public List<CentimeterModel.RecordListItem> GetCentimeterRecordList(CentimeterModel.PostRecordSearch _postData)
        {
            List<CentimeterModel.RecordListItem> data = new List<CentimeterModel.RecordListItem>();

            try
            {
                string strSQL = string.Empty;

                // 搜尋本次查詢的SID & NEWSID
                strSQL = string.Format(@"
                    SELECT [FCM_CONNECTION].[SID], [FCM_CONNECTION].[NEW_SID]
                    FROM [FCM_CONNECTION]
                    LEFT JOIN [FC_MAIN_DATA] on [FCM_CONNECTION].[FC_ID] = [FC_MAIN_DATA].[SID] 
                    LEFT JOIN [FC_GEO_DATA] on [FC_GEO_DATA].[FC_ID] = [FC_MAIN_DATA].[SID] 
                    LEFT JOIN [FC_C_COUNTY] on [FC_C_COUNTY].[COUNTY] = [FC_MAIN_DATA].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_TOWN] on [FC_C_TOWN].[TOWN] = [FC_MAIN_DATA].[TOWN_CODE] AND [FC_C_TOWN].[COUNTY]=[FC_MAIN_DATA].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_SEC_CODE] on [FC_C_SEC_CODE].[COUNTY] = [FC_MAIN_DATA].[COUNTY_CODE] AND [FC_C_SEC_CODE].[SEC] = [FC_MAIN_DATA].[SC_NO] AND [FC_C_SEC_CODE].[UNIT] = ([FC_MAIN_DATA].[UNIT_CODE] + [FC_MAIN_DATA].[TOWN_CODE])
                    LEFT JOIN [FM_FORESTRY_DATA] on [FM_FORESTRY_DATA].[SID] = [FCM_CONNECTION].[FM_ID] 
                    LEFT JOIN [FM_C_WKNG] on [FM_C_WKNG].WID = [FM_FORESTRY_DATA].WKNG AND [FM_C_WKNG].DIST = [FM_FORESTRY_DATA].DIST 
                    LEFT JOIN [FM_C_DIST] on [FM_C_DIST].DID = [FM_FORESTRY_DATA].DIST  
                    
                    WHERE [NEW_SID] is not null
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                string where = "";

                if (_postData.Start != null)
                {
                    where += " AND ( [FCM_CONNECTION].[EDITTIME] >= @START ) ";
                    p.Add(new SqlParameter("@START", _postData.Start));
                }
                if (_postData.End != null)
                {
                    where += " AND ( [FCM_CONNECTION].[EDITTIME] <= @END ) ";
                    p.Add(new SqlParameter("@END", _postData.End));
                }
                if (_postData.County != null)
                {
                    where += " AND ( [FC_MAIN_DATA].[COUNTY_CODE] = @COUNTY ) ";
                    p.Add(new SqlParameter("@COUNTY", _postData.County));
                }
                if (_postData.Town != null)
                {
                    where += " AND ( [FC_MAIN_DATA].[TOWN_CODE] = @TOWN ) ";
                    p.Add(new SqlParameter("@TOWN", _postData.Town));
                }
                if (_postData.Sec != null)
                {
                    where += " AND ( [FC_MAIN_DATA].[SC_NO] = @SEC ) ";
                    p.Add(new SqlParameter("@SEC", _postData.Sec));
                }
                if (_postData.LandNo1 != null)
                {
                    where += " AND ( [FC_MAIN_DATA].[PM_NO] = @LandNo1 ) ";
                    p.Add(new SqlParameter("@LandNo1", _postData.LandNo1));
                }
                if (_postData.LandNo2 != null)
                {
                    where += " AND ( [FC_MAIN_DATA].[PC_NO] = @LandNo2 ) ";
                    p.Add(new SqlParameter("@LandNo2", _postData.LandNo2));
                }
                if (_postData.LandCode != null)
                {
                    where += " AND ( [FC_MAIN_DATA].[LAND_CODE] = @LandCode ) ";
                    p.Add(new SqlParameter("@LandCode", _postData.LandCode));
                }
                if (_postData.Dist != null)
                {
                    where += " AND ( [FM_FORESTRY_DATA].[DIST] = @Dist ) ";
                    p.Add(new SqlParameter("@Dist", _postData.Dist));
                }
                if (_postData.Wkng != null)
                {
                    where += " AND ( [FM_FORESTRY_DATA].[WKNG] = @Wkng ) ";
                    p.Add(new SqlParameter("@Wkng", _postData.Wkng));
                }
                if (_postData.Cmpt != null)
                {
                    where += " AND ( [FM_FORESTRY_DATA].[CMPT] = @Cmpt ) ";
                    p.Add(new SqlParameter("@Cmpt", _postData.Cmpt));
                }

                strSQL += where;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                string tSQL = string.Empty;
                tSQL = string.Format(@"
                    SELECT [FC_MAIN_DATA].*, [FC_C_COUNTY].[COUNTY_C] as CountyName, [FC_C_TOWN].[TOWN_C] as TownName, [FCM_CONNECTION].[FC_ID] as fcid, [FC_C_SEC_CODE].[SEC_C], [FC_C_SEC_CODE].[SEC_C_SUB], 
                    [FM_C_WKNG].NAME as WeildName, [FM_C_DIST].[NAME] as DistName, [FM_FORESTRY_DATA].[CMPT] as Cmpt, [FM_C_WKNG].WID, [FM_C_DIST].DID, [US_ACCOUNT].[USER_NAME], [FCM_CONNECTION].[EDITTIME] 

                    FROM [FCM_CONNECTION]
                    LEFT JOIN [FC_MAIN_DATA] on [FCM_CONNECTION].[FC_ID] = [FC_MAIN_DATA].[SID] 
                    LEFT JOIN [FC_GEO_DATA] on [FC_GEO_DATA].[FC_ID] = [FC_MAIN_DATA].[SID] 
                    LEFT JOIN [FC_C_COUNTY] on [FC_C_COUNTY].[COUNTY] = [FC_MAIN_DATA].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_TOWN] on [FC_C_TOWN].[TOWN] = [FC_MAIN_DATA].[TOWN_CODE] AND [FC_C_TOWN].[COUNTY]=[FC_MAIN_DATA].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_SEC_CODE] on [FC_C_SEC_CODE].[COUNTY] = [FC_MAIN_DATA].[COUNTY_CODE] AND [FC_C_SEC_CODE].[SEC] = [FC_MAIN_DATA].[SC_NO] AND [FC_C_SEC_CODE].[UNIT] = ([FC_MAIN_DATA].[UNIT_CODE] + [FC_MAIN_DATA].[TOWN_CODE])
                    LEFT JOIN [FM_FORESTRY_DATA] on [FM_FORESTRY_DATA].[SID] = [FCM_CONNECTION].[FM_ID] 
                    LEFT JOIN [FM_C_WKNG] on [FM_C_WKNG].WID = [FM_FORESTRY_DATA].WKNG AND [FM_C_WKNG].DIST = [FM_FORESTRY_DATA].DIST 
                    LEFT JOIN [FM_C_DIST] on [FM_C_DIST].DID = [FM_FORESTRY_DATA].DIST 
                    LEFT JOIN [US_ACCOUNT] on [US_ACCOUNT].[SID] = [FCM_CONNECTION].[USER_ID]
                ");

                foreach (DataRow r in dt.Rows)
                {
                    CentimeterModel.RecordListItem tmp = new CentimeterModel.RecordListItem();

                    string nSQL = tSQL + " WHERE [FCM_CONNECTION].[SID]=@OLDSID OR [FCM_CONNECTION].[SID]=@NEWSID ";

                    List<SqlParameter> p2 = new List<SqlParameter>();

                    p2.Add(new SqlParameter("@OLDSID", r["SID"].ToString()));
                    p2.Add(new SqlParameter("@NEWSID", r["NEW_SID"].ToString()));

                    DataTable tdt = baseDao.getDataTable(nSQL, p2.ToArray());

                    if (tdt.Rows.Count == 2)
                    {
                        DataRow olds = tdt.Rows[0];
                        DataRow news = tdt.Rows[1];

                        tmp.UpdateUserName = olds["USER_NAME"].ToString();
                        tmp.UpdateTime = olds["EDITTIME"].ToString();
                        tmp.CountyName = news["CountyName"].ToString();
                        tmp.TownName = news["TownName"].ToString();
                        tmp.LandName = news["SEC_C"].ToString() + "段" + (news["SEC_C_SUB"].ToString() == "" ? "" : news["SEC_C_SUB"].ToString() + "小段");
                        tmp.LandNo = news["PM_NO"].ToString() + "-" + news["PC_NO"].ToString();
                        tmp.LandCode = news["LAND_CODE"].ToString();
                        tmp.DistName = news["DistName"].ToString();
                        tmp.WkngName = news["WeildName"].ToString();
                        tmp.Cmpt = news["Cmpt"].ToString();

                        tmp.PreDistName = olds["DistName"].ToString();
                        tmp.PreWkngName = olds["WeildName"].ToString();
                        tmp.PreCmpt = olds["Cmpt"].ToString();

                        data.Add(tmp);
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<CentimeterModel.AssociateOptionMap> GetTopFMOptionMaps(CentimeterModel.PostFMSearch _postData)
        {
            List<CentimeterModel.AssociateOptionMap> data = new List<CentimeterModel.AssociateOptionMap>();
            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [SID], [FM_ID], [SHAPE97].STAsText() as WKT 
                    FROM [FM_GEO_DATA]
                    
                    WHERE [TYPE_ID]=1 AND ([XMIN84] >= @Xmin AND [XMAX84] <= @Xmax AND [YMIN84] >= @Ymin AND [YMAX84] <= @Ymax)
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@Xmin", _postData.Xmin));
                p.Add(new SqlParameter("@Xmax", _postData.Xmax));
                p.Add(new SqlParameter("@Ymin", _postData.Ymin));
                p.Add(new SqlParameter("@Ymax", _postData.Ymax));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    CentimeterModel.AssociateOptionMap tmp = new CentimeterModel.AssociateOptionMap();
                    tmp.Sid = r["SID"].ToString();
                    tmp.Fmid = r["FM_ID"].ToString();
                    tmp.Wkt = r["WKT"].ToString();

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