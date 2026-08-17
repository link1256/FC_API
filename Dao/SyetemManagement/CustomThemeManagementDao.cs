using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using NPOI.SS.Formula.Functions;
using static Cadastral.CustomThemeManagementModel;
using Microsoft.AspNetCore.Mvc;
using System.Configuration;

namespace Cadastral.Dao.SyetemManagement
{
    public class CustomThemeManagementDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CustomThemeManagementDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public int InsertNewCustomSearch(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            int t = 0;

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    INSERT INTO [SYS_SEARCH_MANAGE] ([NAME], [CHART_TYPE], [SEARCH_ITEM], [DATA_UNIT], [STAT_ITEM], [ITEM_CATEGORY], [UPDATE_TIME], [UPDATE_ID])
                    VALUES (@NAME, @CHART_TYPE, @SEARCH_ITEM, @DATA_UNIT, @STAT_ITEM, @ITEM_CATEGORY, GETDATE(), @UPDATE_ID)
                ";

                UserAccountInfo.UserInfo user = GetUserAccount();
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@NAME", _postData.Name));
                p.Add(new SqlParameter("@CHART_TYPE", _postData.ChartType));
                p.Add(new SqlParameter("@SEARCH_ITEM", _postData.SearchItem));
                p.Add(new SqlParameter("@DATA_UNIT", _postData.DataUnit));
                p.Add(new SqlParameter("@STAT_ITEM", _postData.StatItem));
                p.Add(new SqlParameter("@ITEM_CATEGORY", _postData.ItemCategory));
                p.Add(new SqlParameter("@UPDATE_ID", user.Sid));

                t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return t;
        }
        public int UpdateCustomSearch(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            int t = 0;

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    UPDATE [SYS_SEARCH_MANAGE]
                    SET [NAME]=@NAME, [CHART_TYPE]=@CHART_TYPE, [SEARCH_ITEM]=@SEARCH_ITEM, [DATA_UNIT]=@DATA_UNIT, [STAT_ITEM]=@STAT_ITEM, [ITEM_CATEGORY]=@ITEM_CATEGORY, [UPDATE_TIME]=GETDATE(), [UPDATE_ID]=@UPDATE_ID 
                    WHERE [SID]=@SID
                ";

                UserAccountInfo.UserInfo user = GetUserAccount();
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));
                p.Add(new SqlParameter("@NAME", _postData.Name));
                p.Add(new SqlParameter("@CHART_TYPE", _postData.ChartType));
                p.Add(new SqlParameter("@SEARCH_ITEM", _postData.SearchItem));
                p.Add(new SqlParameter("@DATA_UNIT", _postData.DataUnit));
                p.Add(new SqlParameter("@STAT_ITEM", _postData.StatItem));
                p.Add(new SqlParameter("@ITEM_CATEGORY", _postData.ItemCategory));
                p.Add(new SqlParameter("@UPDATE_ID", user.Sid));

                t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return t;
        }
        public int DeleteCustomSearch(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            int t = 0;

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    DELETE FROM [SYS_SEARCH_MANAGE] 
                    WHERE [SID]=@SID
                ";

                UserAccountInfo.UserInfo user = GetUserAccount();
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));

                t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return t;
        }
        public List<CustomThemeManagementModel.CustomThemeTable> GetCustomThemeTable(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            List<CustomThemeManagementModel.CustomThemeTable> data = new List<CustomThemeManagementModel.CustomThemeTable>();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT * 
                    FROM [SYS_STATISTIC_LIST] 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    CustomThemeManagementModel.CustomThemeTable tmp = new CustomThemeManagementModel.CustomThemeTable();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["NAME"].ToString();
                    tmp.Note = r["NOTE"].ToString();
                    
                    tmp.State = r["STATUS"].ToString();

                    tmp.Unit = r["UNIT"].ToString();
                    tmp.LandType = r["LAND_TYPE"].ToString();

                    DateTime time = DateTime.Now;
                    bool trans = DateTime.TryParse(r["CREATE_TIME"].ToString(), out time);

                    if (trans == true)
                        tmp.Time = time.ToString("yyyy/M/dd");
                    else
                        tmp.Time = "";

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public CustomThemeManagementModel.CustomThemeItem GetTargetCustomTheme(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            CustomThemeManagementModel.CustomThemeItem data = new CustomThemeManagementModel.CustomThemeItem();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT [SYS_SEARCH_MANAGE].*, [US_ACCOUNT].[USER_NAME] 
                    FROM [SYS_SEARCH_MANAGE] 
                    LEFT JOIN [US_ACCOUNT] on [US_ACCOUNT].[SID] = [SYS_SEARCH_MANAGE].[UPDATE_ID] 
                    WHERE [SYS_SEARCH_MANAGE].[SID]=@SID
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    data.Sid = r["SID"].ToString();
                    data.Name = r["NAME"].ToString();
                    data.ChartType = r["CHART_TYPE"].ToString();
                    data.DataUnit = r["DATA_UNIT"].ToString();
                    data.ItemCategory = r["ITEM_CATEGORY"].ToString();
                    data.SearchItem = r["SEARCH_ITEM"].ToString();
                    data.StatItem = r["STAT_ITEM"].ToString();
                    data.UserName = r["USER_NAME"].ToString();
                    data.Time = r["UPDATE_TIME"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<CustomThemeManagementModel.WorkShop> GetWorkShopList(CustomThemeManagementModel.WorkShop _postData)
        {
            List<CustomThemeManagementModel.WorkShop> data = new List<CustomThemeManagementModel.WorkShop>();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT * FROM [FW_MAIN_DATA]
                    WHERE [DIST]=@DIST 
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@DIST", _postData.DistId));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    CustomThemeManagementModel.WorkShop tmp = new CustomThemeManagementModel.WorkShop();

                    tmp.DistId = r["DIST"].ToString();
                    tmp.Name = r["NAME"].ToString();
                    tmp.WorkId = r["SID"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }


            return data;
        }
        public List<CustomThemeManagementModel.ResultTheme> GetSearchList(CustomThemeManagementModel.SearchTheme _postData)
        {
            List<CustomThemeManagementModel.ResultTheme> data = new List<CustomThemeManagementModel.ResultTheme>();

            try
            {
                if (_postData.Type == null) // 沒有選擇的話 則全部撈取
                {
                    _postData.Type = new List<string>();

                    for (int i = 1; i <= 4; i++)
                    {
                        _postData.Type.Add(i.ToString());
                    }
                }

                List<string> types = _postData.Type;

                for (int i = 0; i < types.Count; i++)
                {
                    List<CustomThemeManagementModel.ResultTheme> tmp = new List<CustomThemeManagementModel.ResultTheme>();
                    if (types[i] == "1")
                    {
                        tmp = GetForestList(_postData);
                    }
                    else if (types[i] == "2")
                    {
                        tmp = GetProtectList(_postData);
                    }
                    else if (types[i] == "3")
                    {
                        tmp = GetRecreationList(_postData);
                    }
                    else if (types[i] == "4")
                    {
                        tmp = GetResearchList(_postData);
                    }

                    foreach (CustomThemeManagementModel.ResultTheme r in tmp)
                    {
                        data.Add(r);
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<CustomThemeManagementModel.ResultTheme> GetForestList(CustomThemeManagementModel.SearchTheme _postData) // 國有林
        {
            List<CustomThemeManagementModel.ResultTheme> data = new List<CustomThemeManagementModel.ResultTheme>();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT DISTINCT county.[COUNTY_C] as CountyName, town.[TOWN_C] as TownName, owndata.[MANAGER] as [Owner], (fcmain.[REG_AREA] * fmconn.[FC_RATIO]) as AreaHa, dist.[NAME] as DistName, fwmain.[NAME] as WorkName, owndata.[TYPE] as Own, main.[SID] as FmId
                                   ,county.[COUNTY] as CountyCode, town.[TOWN] as TownCode, dist.[DID] as DistCode, fwmain.[SID] as WorkCode 
                    FROM [FCM_CONNECTION] as fmconn 

                    INNER JOIN [FC_MAIN_DATA] as fcmain on fmconn.[FC_ID]=fcmain.[SID] 
                    INNER JOIN [FC_C_COUNTY] as county on county.[COUNTY]=fcmain.[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] as town on town.[COUNTY]=fcmain.[COUNTY_CODE] and town.[TOWN]=fcmain.[TOWN_CODE] 
                    INNER JOIN [FC_OWNER_DATA] as owndata on owndata.[LANDCODE]=fcmain.[LAND_CODE] 
                    INNER JOIN [FM_FORESTRY_DATA] as main on fmconn.[FM_ID]=main.[SID]
                    INNER JOIN [FM_C_DIST] as dist on main.[DIST]=dist.[DID]
                    INNER JOIN [FW_FC_CONNECTION] as fwconn on fwconn.[SID]=(SELECT TOP 1 [SID] FROM [FW_FC_CONNECTION] WHERE fmconn.[FC_ID] = [FC_ID])
                    INNER JOIN [FW_MAIN_DATA] as fwmain on fwmain.[SID]=fwconn.[FW_ID] 
                    
                    WHERE fmconn.[FM_TYPE] = 1 AND (owndata.[MANAGER] is not null AND owndata.[OWN] is not null) 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";
                if (_postData.Year != null) // 年份保留方法
                {
                    
                }
                if (_postData.County != null) // 縣市
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.County.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                        p.Add(new SqlParameter("@COUNTY_CODE" + i, _postData.County[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Town != null) // 鄉鎮
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Town.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[TOWN_CODE]=@TOWN_CODE" + i + " ";

                        p.Add(new SqlParameter("@TOWN_CODE" + i, _postData.Town[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Owner != null) // 管理機關
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Owner.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.Owner[i] == "其他")
                        {
                            wherestring += @" (owndata.[MANAGER] NOT LIKE '%中興大學%' AND owndata.[MANAGER] NOT LIKE '%宜蘭大學%' AND owndata.[MANAGER] NOT LIKE '%屏東科技大學%' AND owndata.[MANAGER] NOT LIKE '%嘉義大學%' AND owndata.[MANAGER] NOT LIKE '%臺灣大學%' AND owndata.[MANAGER] NOT LIKE '%林務局%' AND owndata.[MANAGER] NOT LIKE '%林業試驗所%' AND owndata.[MANAGER] NOT LIKE '%原住民族事務委員會%' AND owndata.[MANAGER] NOT LIKE '%國有財產署%') ";
                        }
                        else
                        {
                            wherestring += " owndata.[MANAGER] LIKE '%' + @MANAGER" + i + " + '%' ";
                            p.Add(new SqlParameter("@MANAGER" + i, _postData.Owner[i]));
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.Dist != null) // 林區管理處
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Dist.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " main.[DIST]=@DIST" + i + " ";

                        p.Add(new SqlParameter("@DIST" + i, _postData.Dist[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.WorkShop != null) // 工作站
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.WorkShop.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fwconn.[FW_ID]=@FW_ID" + i + " ";

                        p.Add(new SqlParameter("@FW_ID" + i, _postData.WorkShop[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.OwnerClass != null) // 所有權類別
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.OwnerClass.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.OwnerClass[i] == "公有")
                        {
                            wherestring += " (owndata.[TYPE]='直轄市有' OR owndata.[TYPE]='縣(市)有' OR owndata.[TYPE]='鄉(鎮、市)有') ";
                        }
                        else
                        {
                            wherestring += " owndata.[TYPE]=@OWN" + i + " ";

                            p.Add(new SqlParameter("@OWN" + i, _postData.OwnerClass[i]));
                        }
                    }

                    wherestring += " ) ";
                }

                strSQL += wherestring;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    CustomThemeManagementModel.ResultTheme tmp = new CustomThemeManagementModel.ResultTheme();

                    tmp.Year = "109"; // 年份暫時保留
                    tmp.County = r["CountyName"].ToString();
                    tmp.Town = r["TownName"].ToString();

                    tmp.Owner = getOwnerManage(r["Owner"].ToString());

                    tmp.Dist = r["DistName"].ToString();
                    tmp.WorkShop = r["WorkName"].ToString();

                    if (r["Own"].ToString() == "直轄市有" || r["Own"].ToString() == "縣(市)有" || r["Own"].ToString() == "鄉(鎮、市)有")
                        tmp.OwnerClass = "公有";
                    else
                        tmp.OwnerClass = r["Own"].ToString();

                    tmp.Type = "1";
                    tmp.AreaHa = r["AreaHa"].ToString();
                    tmp.FmId = r["FmId"].ToString();
                    tmp.CountyCode = r["CountyCode"].ToString();
                    tmp.TownCode = r["TownCode"].ToString();
                    tmp.DistCode = r["DistCode"].ToString();
                    tmp.WorkCode = r["WorkCode"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<CustomThemeManagementModel.ResultTheme> GetProtectList(CustomThemeManagementModel.SearchTheme _postData) // 保護林
        {
            List<CustomThemeManagementModel.ResultTheme> data = new List<CustomThemeManagementModel.ResultTheme>();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT DISTINCT county.[COUNTY_C] as CountyName, town.[TOWN_C] as TownName, owndata.[MANAGER] as [Owner], (fcmain.[REG_AREA] * fmconn.[FC_RATIO]) as AreaHa, owndata.[TYPE] as Own, fwmain.[NAME] as WorkName, dist.[NAME] as DistName, main.[SID] as FmId 
                          ,county.[COUNTY] as CountyCode, town.[TOWN] as TownCode, dist.[DID] as DistCode, fwmain.[SID] as WorkCode 
                    FROM [FCM_CONNECTION] as fmconn 
                    
                    INNER JOIN [FC_MAIN_DATA] as fcmain on fmconn.[FC_ID]=fcmain.[SID] 
                    INNER JOIN [FC_C_COUNTY] as county on county.[COUNTY]=fcmain.[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] as town on town.[COUNTY]=fcmain.[COUNTY_CODE] and town.[TOWN]=fcmain.[TOWN_CODE] 
                    INNER JOIN [FC_OWNER_DATA] as owndata on owndata.[LANDCODE]=fcmain.[LAND_CODE] 
                    INNER JOIN [FM_PROTECTION_DATA] as main on fmconn.[FM_ID]=main.[SID]
                    INNER JOIN [FM_C_DIST] as dist on main.[DIST]=dist.[DID]
                    INNER JOIN [FW_FC_CONNECTION] as fwconn on fwconn.[SID]=(SELECT TOP 1 [SID] FROM [FW_FC_CONNECTION] WHERE fmconn.[FC_ID] = [FC_ID])
                    INNER JOIN [FW_MAIN_DATA] as fwmain on fwmain.[SID]=fwconn.[FW_ID] 
                    
                    WHERE fmconn.[FM_TYPE] = 2 AND (owndata.[MANAGER] is not null AND owndata.[OWN] is not null) 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";
                if (_postData.Year != null) // 年份保留方法
                {

                }
                if (_postData.County != null) // 縣市
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.County.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                        p.Add(new SqlParameter("@COUNTY_CODE" + i, _postData.County[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Town != null) // 鄉鎮
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Town.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[TOWN_CODE]=@TOWN_CODE" + i + " ";

                        p.Add(new SqlParameter("@TOWN_CODE" + i, _postData.Town[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Owner != null) // 管理機關
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Owner.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.Owner[i] == "其他")
                        {
                            wherestring += @" (owndata.[MANAGER] NOT LIKE '%中興大學%' AND owndata.[MANAGER] NOT LIKE '%宜蘭大學%' AND owndata.[MANAGER] NOT LIKE '%屏東科技大學%' AND owndata.[MANAGER] NOT LIKE '%嘉義大學%' AND owndata.[MANAGER] NOT LIKE '%臺灣大學%' AND owndata.[MANAGER] NOT LIKE '%林務局%' AND owndata.[MANAGER] NOT LIKE '%林業試驗所%' AND owndata.[MANAGER] NOT LIKE '%原住民族事務委員會%' AND owndata.[MANAGER] NOT LIKE '%國有財產署%') ";
                        }
                        else
                        {
                            wherestring += " owndata.[MANAGER] LIKE '%' + @MANAGER" + i + " + '%' ";
                            p.Add(new SqlParameter("@MANAGER" + i, _postData.Owner[i]));
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.Dist != null) // 林區管理處
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Dist.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " main.[DIST]=@DIST" + i + " ";

                        p.Add(new SqlParameter("@DIST" + i, _postData.Dist[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.WorkShop != null) // 工作站
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.WorkShop.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fwconn.[FW_ID]=@FW_ID" + i + " ";

                        p.Add(new SqlParameter("@FW_ID" + i, _postData.WorkShop[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.OwnerClass != null) // 所有權類別
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.OwnerClass.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.OwnerClass[i] == "公有")
                        {
                            wherestring += " (owndata.[TYPE]='直轄市有' OR owndata.[TYPE]='縣(市)有' OR owndata.[TYPE]='鄉(鎮、市)有') ";
                        }
                        else
                        {
                            wherestring += " owndata.[TYPE]=@OWN" + i + " ";

                            p.Add(new SqlParameter("@OWN" + i, _postData.OwnerClass[i]));
                        }
                    }

                    wherestring += " ) ";
                }

                strSQL += wherestring;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    CustomThemeManagementModel.ResultTheme tmp = new CustomThemeManagementModel.ResultTheme();

                    tmp.Year = "109"; // 年份暫時保留
                    tmp.County = r["CountyName"].ToString();
                    tmp.Town = r["TownName"].ToString();

                    tmp.Owner = getOwnerManage(r["Owner"].ToString());

                    tmp.Dist = r["DistName"].ToString();
                    tmp.WorkShop = r["WorkName"].ToString();

                    if (r["Own"].ToString() == "直轄市有" || r["Own"].ToString() == "縣(市)有" || r["Own"].ToString() == "鄉(鎮、市)有")
                        tmp.OwnerClass = "公有";
                    else
                        tmp.OwnerClass = r["Own"].ToString();

                    tmp.Type = "2";
                    tmp.AreaHa = r["AreaHa"].ToString();
                    tmp.FmId = r["FmId"].ToString();
                    tmp.CountyCode = r["CountyCode"].ToString();
                    tmp.TownCode = r["TownCode"].ToString();
                    tmp.DistCode = r["DistCode"].ToString();
                    tmp.WorkCode = r["WorkCode"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<CustomThemeManagementModel.ResultTheme> GetRecreationList(CustomThemeManagementModel.SearchTheme _postData) // 遊樂區
        {
            List<CustomThemeManagementModel.ResultTheme> data = new List<CustomThemeManagementModel.ResultTheme>();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT DISTINCT county.[COUNTY_C] as CountyName, town.[TOWN_C] as TownName, owndata.[MANAGER] as [Owner], (fcmain.[REG_AREA] * fmconn.[FC_RATIO]) as AreaHa, owndata.[TYPE] as Own, fwmain.[NAME] as WorkName, dist.[NAME] as DistName, main.[SID] as FmId 
                                   ,county.[COUNTY] as CountyCode, town.[TOWN] as TownCode, dist.[DID] as DistCode, fwmain.[SID] as WorkCode 
                    FROM [FCM_CONNECTION] as fmconn 
                    
                    INNER JOIN [FC_MAIN_DATA] as fcmain on fmconn.[FC_ID]=fcmain.[SID] 
                    INNER JOIN [FC_C_COUNTY] as county on county.[COUNTY]=fcmain.[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] as town on town.[COUNTY]=fcmain.[COUNTY_CODE] and town.[TOWN]=fcmain.[TOWN_CODE] 
                    INNER JOIN [FC_OWNER_DATA] as owndata on owndata.[LANDCODE]=fcmain.[LAND_CODE] 
                    INNER JOIN [FM_RECREATION_DATA] as main on fmconn.[FM_ID]=main.[SID]
                    INNER JOIN [FM_C_DIST] as dist on main.[DIST]=dist.[DID]
                    INNER JOIN [FW_FC_CONNECTION] as fwconn on fwconn.[SID]=(SELECT TOP 1 [SID] FROM [FW_FC_CONNECTION] WHERE fmconn.[FC_ID] = [FC_ID])
                    INNER JOIN [FW_MAIN_DATA] as fwmain on fwmain.[SID]=fwconn.[FW_ID] 
                    
                    WHERE fmconn.[FM_TYPE] = 3 AND (owndata.[MANAGER] is not null AND owndata.[OWN] is not null) 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";
                if (_postData.Year != null) // 年份保留方法
                {

                }
                if (_postData.County != null) // 縣市
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.County.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                        p.Add(new SqlParameter("@COUNTY_CODE" + i, _postData.County[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Town != null) // 鄉鎮
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Town.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[TOWN_CODE]=@TOWN_CODE" + i + " ";

                        p.Add(new SqlParameter("@TOWN_CODE" + i, _postData.Town[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Owner != null) // 管理機關
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Owner.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.Owner[i] == "其他")
                        {
                            wherestring += @" (owndata.[MANAGER] NOT LIKE '%中興大學%' AND owndata.[MANAGER] NOT LIKE '%宜蘭大學%' AND owndata.[MANAGER] NOT LIKE '%屏東科技大學%' AND owndata.[MANAGER] NOT LIKE '%嘉義大學%' AND owndata.[MANAGER] NOT LIKE '%臺灣大學%' AND owndata.[MANAGER] NOT LIKE '%林務局%' AND owndata.[MANAGER] NOT LIKE '%林業試驗所%' AND owndata.[MANAGER] NOT LIKE '%原住民族事務委員會%' AND owndata.[MANAGER] NOT LIKE '%國有財產署%') ";
                        }
                        else
                        {
                            wherestring += " owndata.[MANAGER] LIKE '%' + @MANAGER" + i + " + '%' ";
                            p.Add(new SqlParameter("@MANAGER" + i, _postData.Owner[i]));
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.Dist != null) // 林區管理處
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Dist.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " main.[DIST]=@DIST" + i + " ";

                        p.Add(new SqlParameter("@DIST" + i, _postData.Dist[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.WorkShop != null) // 工作站
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.WorkShop.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fwconn.[FW_ID]=@FW_ID" + i + " ";

                        p.Add(new SqlParameter("@FW_ID" + i, _postData.WorkShop[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.OwnerClass != null) // 所有權類別
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.OwnerClass.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.OwnerClass[i] == "公有")
                        {
                            wherestring += " (owndata.[TYPE]='直轄市有' OR owndata.[TYPE]='縣(市)有' OR owndata.[TYPE]='鄉(鎮、市)有') ";
                        }
                        else
                        {
                            wherestring += " owndata.[TYPE]=@OWN" + i + " ";

                            p.Add(new SqlParameter("@OWN" + i, _postData.OwnerClass[i]));
                        }
                    }

                    wherestring += " ) ";
                }

                strSQL += wherestring;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    CustomThemeManagementModel.ResultTheme tmp = new CustomThemeManagementModel.ResultTheme();

                    tmp.Year = "109"; // 年份暫時保留
                    tmp.County = r["CountyName"].ToString();
                    tmp.Town = r["TownName"].ToString();

                    tmp.Owner = getOwnerManage(r["Owner"].ToString());

                    tmp.Dist = r["DistName"].ToString();
                    tmp.WorkShop = r["WorkName"].ToString();

                    if (r["Own"].ToString() == "直轄市有" || r["Own"].ToString() == "縣(市)有" || r["Own"].ToString() == "鄉(鎮、市)有")
                        tmp.OwnerClass = "公有";
                    else
                        tmp.OwnerClass = r["Own"].ToString();

                    tmp.Type = "3";
                    tmp.AreaHa = r["AreaHa"].ToString();
                    tmp.FmId = r["FmId"].ToString();
                    tmp.CountyCode = r["CountyCode"].ToString();
                    tmp.TownCode = r["TownCode"].ToString();
                    tmp.DistCode = r["DistCode"].ToString();
                    tmp.WorkCode = r["WorkCode"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<CustomThemeManagementModel.ResultTheme> GetResearchList(CustomThemeManagementModel.SearchTheme _postData) // 遊樂區
        {
            List<CustomThemeManagementModel.ResultTheme> data = new List<CustomThemeManagementModel.ResultTheme>();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT DISTINCT county.[COUNTY_C] as CountyName, town.[TOWN_C] as TownName, owndata.[MANAGER] as [Owner], (fcmain.[REG_AREA] * fmconn.[FC_RATIO]) as AreaHa, fwmain.[NAME] as WorkName, owndata.[TYPE] as Own, main.[SID] as FmId 
                                   ,county.[COUNTY] as CountyCode, town.[TOWN] as TownCode, fwmain.[SID] as WorkCode 
                    FROM [FCM_CONNECTION] as fmconn 
                    
                    INNER JOIN [FC_MAIN_DATA] as fcmain on fmconn.[FC_ID]=fcmain.[SID] 
                    INNER JOIN [FC_C_COUNTY] as county on county.[COUNTY]=fcmain.[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] as town on town.[COUNTY]=fcmain.[COUNTY_CODE] and town.[TOWN]=fcmain.[TOWN_CODE] 
                    INNER JOIN [FC_OWNER_DATA] as owndata on owndata.[LANDCODE]=fcmain.[LAND_CODE] 
                    INNER JOIN [FM_RESEARCH_DATA] as main on fmconn.[FM_ID]=main.[SID]
                    INNER JOIN [FW_FC_CONNECTION] as fwconn on fwconn.[SID]=(SELECT TOP 1 [SID] FROM [FW_FC_CONNECTION] WHERE fmconn.[FC_ID] = [FC_ID])
                    INNER JOIN [FW_MAIN_DATA] as fwmain on fwmain.[SID]=fwconn.[FW_ID] 

                    WHERE fmconn.[FM_TYPE] = 4 AND (owndata.[MANAGER] is not null AND owndata.[OWN] is not null) 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";
                if (_postData.Year != null) // 年份保留方法
                {

                }
                if (_postData.County != null) // 縣市
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.County.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                        p.Add(new SqlParameter("@COUNTY_CODE" + i, _postData.County[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Town != null) // 鄉鎮
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Town.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[TOWN_CODE]=@TOWN_CODE" + i + " ";

                        p.Add(new SqlParameter("@TOWN_CODE" + i, _postData.Town[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Owner != null) // 管理機關
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Owner.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.Owner[i] == "其他")
                        {
                            wherestring += @" (owndata.[MANAGER] NOT LIKE '%中興大學%' AND owndata.[MANAGER] NOT LIKE '%宜蘭大學%' AND owndata.[MANAGER] NOT LIKE '%屏東科技大學%' AND owndata.[MANAGER] NOT LIKE '%嘉義大學%' AND owndata.[MANAGER] NOT LIKE '%臺灣大學%' AND owndata.[MANAGER] NOT LIKE '%林務局%' AND owndata.[MANAGER] NOT LIKE '%林業試驗所%' AND owndata.[MANAGER] NOT LIKE '%原住民族事務委員會%' AND owndata.[MANAGER] NOT LIKE '%國有財產署%') ";
                        }
                        else
                        {
                            wherestring += " owndata.[MANAGER] LIKE '%' + @MANAGER" + i + " + '%' ";
                            p.Add(new SqlParameter("@MANAGER" + i, _postData.Owner[i]));
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.Dist != null) // 實驗林沒有林區管理處搜尋條件
                {

                }
                if (_postData.WorkShop != null) // 工作站
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.WorkShop.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fwconn.[FW_ID]=@FW_ID" + i + " ";

                        p.Add(new SqlParameter("@FW_ID" + i, _postData.WorkShop[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.OwnerClass != null) // 所有權類別
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.OwnerClass.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.OwnerClass[i] == "公有")
                        {
                            wherestring += " (owndata.[TYPE]='直轄市有' OR owndata.[TYPE]='縣(市)有' OR owndata.[TYPE]='鄉(鎮、市)有') ";
                        }
                        else
                        {
                            wherestring += " owndata.[TYPE]=@OWN" + i + " ";

                            p.Add(new SqlParameter("@OWN" + i, _postData.OwnerClass[i]));
                        }
                    }

                    wherestring += " ) ";
                }

                strSQL += wherestring;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    CustomThemeManagementModel.ResultTheme tmp = new CustomThemeManagementModel.ResultTheme();

                    tmp.Year = "109"; // 年份暫時保留
                    tmp.County = r["CountyName"].ToString();
                    tmp.Town = r["TownName"].ToString();

                    tmp.Owner = getOwnerManage(r["Owner"].ToString());

                    tmp.Dist = "無";
                    tmp.WorkShop = r["WorkName"].ToString();

                    if (r["Own"].ToString() == "直轄市有" || r["Own"].ToString() == "縣(市)有" || r["Own"].ToString() == "鄉(鎮、市)有")
                        tmp.OwnerClass = "公有";
                    else
                        tmp.OwnerClass = r["Own"].ToString();

                    tmp.Type = "4";
                    tmp.AreaHa = r["AreaHa"].ToString();
                    tmp.FmId = r["FmId"].ToString();
                    tmp.CountyCode = r["CountyCode"].ToString();
                    tmp.TownCode = r["TownCode"].ToString();
                    tmp.DistCode = "None";
                    tmp.WorkCode = r["WorkCode"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public String GetSearchMergePolygon(CustomThemeManagementModel.SearchTheme _postData)
        {
            String result = "";
            
            try
            {
                string table = "";
                string typeid = _postData.Type[0];

                if (typeid == "1")
                    table = "[FM_FORESTRY_DATA]";
                else if (typeid == "2")
                    table = "[FM_PROTECTION_DATA]";
                else if (typeid == "3")
                    table = "[FM_RECREATION_DATA]";
                else if (typeid == "4")
                    table = "[FM_RESEARCH_DATA]";

                string strSQL = string.Empty;
                strSQL = String.Format(@"
                    SELECT DISTINCT GEOMETRY::UnionAggregate(geo.[SHAPE97]).STAsText() as WKT 
                    FROM [FC_MAIN_DATA] as fcmain 
                    
                    INNER JOIN [FC_C_COUNTY] as county on county.[COUNTY]=fcmain.[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] as town on town.[COUNTY]=fcmain.[COUNTY_CODE] and town.[TOWN]=fcmain.[TOWN_CODE] 
                    INNER JOIN [FC_OWNER_DATA] as owndata on owndata.[LANDCODE]=fcmain.[LAND_CODE] 
                    INNER JOIN [FCM_CONNECTION] as fmconn on fmconn.[FC_ID]=fcmain.[SID] 
                    INNER JOIN {0} as main on fmconn.[FM_ID]=main.[SID] 
                    INNER JOIN [FC_GEO_DATA] as geo on fmconn.[FC_ID]=geo.[FC_ID] 
                    INNER JOIN [FM_C_DIST] as dist on main.[DIST]=dist.[DID] 
                    INNER JOIN [FW_FC_CONNECTION] as fwconn on fwconn.[SID]=(SELECT TOP 1 [SID] FROM [FW_FC_CONNECTION] WHERE fmconn.[FC_ID] = [FC_ID])
                    INNER JOIN [FW_MAIN_DATA] as fwmain on fwmain.[SID]=fwconn.[FW_ID] 
                    
                    WHERE fmconn.[FM_TYPE] = {1} AND (owndata.[MANAGER] is not null AND owndata.[OWN] is not null) 
                ", table, typeid);

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";
                if (_postData.Year != null) // 年份保留方法
                {

                }
                if (_postData.County != null) // 縣市
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.County.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                        p.Add(new SqlParameter("@COUNTY_CODE" + i, _postData.County[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Town != null) // 鄉鎮
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Town.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[TOWN_CODE]=@TOWN_CODE" + i + " ";

                        p.Add(new SqlParameter("@TOWN_CODE" + i, _postData.Town[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Owner != null) // 管理機關
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Owner.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.Owner[i] == "其他")
                        {
                            wherestring += @" (owndata.[MANAGER] NOT LIKE '%中興大學%' AND owndata.[MANAGER] NOT LIKE '%宜蘭大學%' AND owndata.[MANAGER] NOT LIKE '%屏東科技大學%' AND owndata.[MANAGER] NOT LIKE '%嘉義大學%' AND owndata.[MANAGER] NOT LIKE '%臺灣大學%' AND owndata.[MANAGER] NOT LIKE '%林務局%' AND owndata.[MANAGER] NOT LIKE '%林業試驗所%' AND owndata.[MANAGER] NOT LIKE '%原住民族事務委員會%' AND owndata.[MANAGER] NOT LIKE '%國有財產署%') ";
                        }
                        else
                        {
                            wherestring += " owndata.[MANAGER] LIKE '%' + @MANAGER" + i + " + '%' ";
                            p.Add(new SqlParameter("@MANAGER" + i, _postData.Owner[i]));
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.Dist != null) // 林區管理處
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Dist.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " main.[DIST]=@DIST" + i + " ";

                        p.Add(new SqlParameter("@DIST" + i, _postData.Dist[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.WorkShop != null) // 工作站
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.WorkShop.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fwconn.[FW_ID]=@FW_ID" + i + " ";

                        p.Add(new SqlParameter("@FW_ID" + i, _postData.WorkShop[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.OwnerClass != null) // 所有權類別
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.OwnerClass.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.OwnerClass[i] == "公有")
                        {
                            wherestring += " (owndata.[TYPE]='直轄市有' OR owndata.[TYPE]='縣(市)有' OR owndata.[TYPE]='鄉(鎮、市)有') ";
                        }
                        else
                        {
                            wherestring += " owndata.[TYPE]=@OWN" + i + " ";

                            p.Add(new SqlParameter("@OWN" + i, _postData.OwnerClass[i]));
                        }
                    }

                    wherestring += " ) ";
                }

                strSQL += wherestring;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0]["Wkt"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return result;
        }
        public String GetSearchForestMergePolygon(CustomThemeManagementModel.SearchTheme _postData)
        {
            String result = "";

            try
            {
                string table = "";
                string typeid = "1";

                if (typeid == "1")
                    table = "[FM_FORESTRY_DATA]";
                else if (typeid == "2")
                    table = "[FM_PROTECTION_DATA]";
                else if (typeid == "3")
                    table = "[FM_RECREATION_DATA]";
                else if (typeid == "4")
                    table = "[FM_RESEARCH_DATA]";

                string strSQL = string.Empty;
                strSQL = String.Format(@"
                    SELECT DISTINCT GEOMETRY::UnionAggregate(geo.[SHAPE97]).STAsText() as WKT 
                    FROM [FC_FOREST_LAND] as fall

                    INNER JOIN [FC_MAIN_DATA] as fcmain on fcmain.LAND_CODE = fall.[LAND_CODE]
                    INNER JOIN [FC_C_COUNTY] as county on county.[COUNTY]=fcmain.[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] as town on town.[COUNTY]=fcmain.[COUNTY_CODE] and town.[TOWN]=fcmain.[TOWN_CODE] 
                    INNER JOIN [FC_OWNER_DATA] as owndata on owndata.[LANDCODE]=fcmain.[LAND_CODE] 
                    INNER JOIN [FCM_CONNECTION] as fmconn on fmconn.[FC_ID]=fcmain.[SID] AND fmconn.[FC_RATIO] > 0.01
                    INNER JOIN {0} as main on fmconn.[FM_ID]=main.[SID] 
                    INNER JOIN [FC_GEO_DATA] as geo on fmconn.[FC_ID]=geo.[FC_ID] 
                    INNER JOIN [FM_C_DIST] as dist on main.[DIST]=dist.[DID] 
                    INNER JOIN [FW_FC_CONNECTION] as fwconn on fwconn.[SID]=(SELECT TOP 1 [SID] FROM [FW_FC_CONNECTION] WHERE fmconn.[FC_ID] = [FC_ID])
                    INNER JOIN [FW_MAIN_DATA] as fwmain on fwmain.[SID]=fwconn.[FW_ID] 
                    
                    WHERE fmconn.[FM_TYPE] = {1} AND (owndata.[MANAGER] is not null AND owndata.[OWN] is not null) 
                ", table, typeid);

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";
                if (_postData.Year != null) // 年份保留方法
                {

                }
                if (_postData.County != null) // 縣市
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.County.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                        p.Add(new SqlParameter("@COUNTY_CODE" + i, _postData.County[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Town != null) // 鄉鎮
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Town.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[TOWN_CODE]=@TOWN_CODE" + i + " ";

                        p.Add(new SqlParameter("@TOWN_CODE" + i, _postData.Town[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Owner != null) // 管理機關
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Owner.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.Owner[i] == "其他")
                        {
                            wherestring += @" (owndata.[MANAGER] NOT LIKE '%中興大學%' AND owndata.[MANAGER] NOT LIKE '%宜蘭大學%' AND owndata.[MANAGER] NOT LIKE '%屏東科技大學%' AND owndata.[MANAGER] NOT LIKE '%嘉義大學%' AND owndata.[MANAGER] NOT LIKE '%臺灣大學%' AND owndata.[MANAGER] NOT LIKE '%林務局%' AND owndata.[MANAGER] NOT LIKE '%林業試驗所%' AND owndata.[MANAGER] NOT LIKE '%原住民族事務委員會%' AND owndata.[MANAGER] NOT LIKE '%國有財產署%') ";
                        }
                        else
                        {
                            wherestring += " owndata.[MANAGER] LIKE '%' + @MANAGER" + i + " + '%' ";
                            p.Add(new SqlParameter("@MANAGER" + i, _postData.Owner[i]));
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.Dist != null) // 林區管理處
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Dist.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " main.[DIST]=@DIST" + i + " ";

                        p.Add(new SqlParameter("@DIST" + i, _postData.Dist[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.WorkShop != null) // 工作站
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.WorkShop.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fwconn.[FW_ID]=@FW_ID" + i + " ";

                        p.Add(new SqlParameter("@FW_ID" + i, _postData.WorkShop[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.OwnerClass != null) // 所有權類別
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.OwnerClass.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.OwnerClass[i] == "公有")
                        {
                            wherestring += " (owndata.[TYPE]='直轄市有' OR owndata.[TYPE]='縣(市)有' OR owndata.[TYPE]='鄉(鎮、市)有') ";
                        }
                        else
                        {
                            wherestring += " owndata.[TYPE]=@OWN" + i + " ";

                            p.Add(new SqlParameter("@OWN" + i, _postData.OwnerClass[i]));
                        }
                    }

                    wherestring += " ) ";
                }

                strSQL += wherestring;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0]["Wkt"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return result;
        }
        public String GetSearchProtectMergePolygon(CustomThemeManagementModel.SearchTheme _postData)
        {
            String result = "";

            try
            {
                string table = "";
                string typeid = "2";

                if (typeid == "1")
                    table = "[FM_FORESTRY_DATA]";
                else if (typeid == "2")
                    table = "[FM_PROTECTION_DATA]";
                else if (typeid == "3")
                    table = "[FM_RECREATION_DATA]";
                else if (typeid == "4")
                    table = "[FM_RESEARCH_DATA]";

                string strSQL = string.Empty;
                strSQL = String.Format(@"
                    SELECT DISTINCT geo.[SID] 
                    FROM [FC_FOREST_LAND] as fall

                    INNER JOIN [FC_MAIN_DATA] as fcmain on fcmain.LAND_CODE = fall.[LAND_CODE]

                    INNER JOIN [FC_C_COUNTY] as county on county.[COUNTY]=fcmain.[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] as town on town.[COUNTY]=fcmain.[COUNTY_CODE] and town.[TOWN]=fcmain.[TOWN_CODE] 
                    INNER JOIN [FC_OWNER_DATA] as owndata on owndata.[LANDCODE]=fcmain.[LAND_CODE] 
                    INNER JOIN [FCM_CONNECTION] as fmconn on fmconn.[FC_ID]=fcmain.[SID] AND fmconn.[FC_RATIO] > 0.01 
                    INNER JOIN {0} as main on fmconn.[FM_ID]=main.[SID] 
                    INNER JOIN [FC_GEO_DATA] as geo on fmconn.[FC_ID]=geo.[FC_ID] 
                    INNER JOIN [FM_C_DIST] as dist on main.[DIST]=dist.[DID] 
                    INNER JOIN [FW_FC_CONNECTION] as fwconn on fwconn.[SID]=(SELECT TOP 1 [SID] FROM [FW_FC_CONNECTION] WHERE fmconn.[FC_ID] = [FC_ID]) 
                    INNER JOIN [FW_MAIN_DATA] as fwmain on fwmain.[SID]=fwconn.[FW_ID] 
                    
                    WHERE fmconn.[FM_TYPE] = {1} AND (owndata.[MANAGER] is not null AND owndata.[OWN] is not null) 
                ", table, typeid);

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";
                if (_postData.Year != null) // 年份保留方法
                {

                }
                if (_postData.County != null) // 縣市
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.County.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                        p.Add(new SqlParameter("@COUNTY_CODE" + i, _postData.County[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Town != null) // 鄉鎮
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Town.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[TOWN_CODE]=@TOWN_CODE" + i + " ";

                        p.Add(new SqlParameter("@TOWN_CODE" + i, _postData.Town[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Owner != null) // 管理機關
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Owner.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.Owner[i] == "其他")
                        {
                            wherestring += @" (owndata.[MANAGER] NOT LIKE '%中興大學%' AND owndata.[MANAGER] NOT LIKE '%宜蘭大學%' AND owndata.[MANAGER] NOT LIKE '%屏東科技大學%' AND owndata.[MANAGER] NOT LIKE '%嘉義大學%' AND owndata.[MANAGER] NOT LIKE '%臺灣大學%' AND owndata.[MANAGER] NOT LIKE '%林務局%' AND owndata.[MANAGER] NOT LIKE '%林業試驗所%' AND owndata.[MANAGER] NOT LIKE '%原住民族事務委員會%' AND owndata.[MANAGER] NOT LIKE '%國有財產署%') ";
                        }
                        else
                        {
                            wherestring += " owndata.[MANAGER] LIKE '%' + @MANAGER" + i + " + '%' ";
                            p.Add(new SqlParameter("@MANAGER" + i, _postData.Owner[i]));
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.Dist != null) // 林區管理處
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Dist.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " main.[DIST]=@DIST" + i + " ";

                        p.Add(new SqlParameter("@DIST" + i, _postData.Dist[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.WorkShop != null) // 工作站
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.WorkShop.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fwconn.[FW_ID]=@FW_ID" + i + " ";

                        p.Add(new SqlParameter("@FW_ID" + i, _postData.WorkShop[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.OwnerClass != null) // 所有權類別
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.OwnerClass.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.OwnerClass[i] == "公有")
                        {
                            wherestring += " (owndata.[TYPE]='直轄市有' OR owndata.[TYPE]='縣(市)有' OR owndata.[TYPE]='鄉(鎮、市)有') ";
                        }
                        else
                        {
                            wherestring += " owndata.[TYPE]=@OWN" + i + " ";

                            p.Add(new SqlParameter("@OWN" + i, _postData.OwnerClass[i]));
                        }
                    }

                    wherestring += " ) ";
                }

                strSQL += wherestring;

                string tSQL = string.Format(@"
                    SELECT GEOMETRY::UnionAggregate(geot.[SHAPE97]).STAsText() as WKT
                    FROM [FC_GEO_DATA] as geot
                    WHERE geot.[SID] in ({0})
                ", strSQL);

                DataTable dt = baseDao.getDataTable(tSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0]["Wkt"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return result;
        }
        public String GetSearchRecreationMergePolygon(CustomThemeManagementModel.SearchTheme _postData)
        {
            String result = "";

            try
            {
                string table = "";
                string typeid = "3";

                if (typeid == "1")
                    table = "[FM_FORESTRY_DATA]";
                else if (typeid == "2")
                    table = "[FM_PROTECTION_DATA]";
                else if (typeid == "3")
                    table = "[FM_RECREATION_DATA]";
                else if (typeid == "4")
                    table = "[FM_RESEARCH_DATA]";

                string strSQL = string.Empty;
                strSQL = String.Format(@"
                    SELECT DISTINCT geo.[SID] 
                    FROM [FC_FOREST_ALL] as fall

                    INNER JOIN [FC_MAIN_DATA] as fcmain on fcmain.LAND_CODE = fall.[LAND_CODE]
                    
                    INNER JOIN [FC_C_COUNTY] as county on county.[COUNTY]=fcmain.[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] as town on town.[COUNTY]=fcmain.[COUNTY_CODE] and town.[TOWN]=fcmain.[TOWN_CODE] 
                    INNER JOIN [FC_OWNER_DATA] as owndata on owndata.[LANDCODE]=fcmain.[LAND_CODE] 
                    INNER JOIN [FCM_CONNECTION] as fmconn on fmconn.[FC_ID]=fcmain.[SID] AND fmconn.[FC_RATIO] > 0.01 
                    INNER JOIN {0} as main on fmconn.[FM_ID]=main.[SID] 
                    INNER JOIN [FC_GEO_DATA] as geo on fmconn.[FC_ID]=geo.[FC_ID] 
                    INNER JOIN [FM_C_DIST] as dist on main.[DIST]=dist.[DID] 
                    INNER JOIN [FW_FC_CONNECTION] as fwconn on fwconn.[SID]=(SELECT TOP 1 [SID] FROM [FW_FC_CONNECTION] WHERE fmconn.[FC_ID] = [FC_ID])
                    INNER JOIN [FW_MAIN_DATA] as fwmain on fwmain.[SID]=fwconn.[FW_ID] 
                    
                    WHERE fmconn.[FM_TYPE] = {1} AND (owndata.[MANAGER] is not null AND owndata.[OWN] is not null) 
                ", table, typeid);

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";
                if (_postData.Year != null) // 年份保留方法
                {

                }
                if (_postData.County != null) // 縣市
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.County.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                        p.Add(new SqlParameter("@COUNTY_CODE" + i, _postData.County[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Town != null) // 鄉鎮
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Town.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[TOWN_CODE]=@TOWN_CODE" + i + " ";

                        p.Add(new SqlParameter("@TOWN_CODE" + i, _postData.Town[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Owner != null) // 管理機關
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Owner.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.Owner[i] == "其他")
                        {
                            wherestring += @" (owndata.[MANAGER] NOT LIKE '%中興大學%' AND owndata.[MANAGER] NOT LIKE '%宜蘭大學%' AND owndata.[MANAGER] NOT LIKE '%屏東科技大學%' AND owndata.[MANAGER] NOT LIKE '%嘉義大學%' AND owndata.[MANAGER] NOT LIKE '%臺灣大學%' AND owndata.[MANAGER] NOT LIKE '%林務局%' AND owndata.[MANAGER] NOT LIKE '%林業試驗所%' AND owndata.[MANAGER] NOT LIKE '%原住民族事務委員會%' AND owndata.[MANAGER] NOT LIKE '%國有財產署%') ";
                        }
                        else
                        {
                            wherestring += " owndata.[MANAGER] LIKE '%' + @MANAGER" + i + " + '%' ";
                            p.Add(new SqlParameter("@MANAGER" + i, _postData.Owner[i]));
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.Dist != null) // 林區管理處
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Dist.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " main.[DIST]=@DIST" + i + " ";

                        p.Add(new SqlParameter("@DIST" + i, _postData.Dist[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.WorkShop != null) // 工作站
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.WorkShop.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fwconn.[FW_ID]=@FW_ID" + i + " ";

                        p.Add(new SqlParameter("@FW_ID" + i, _postData.WorkShop[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.OwnerClass != null) // 所有權類別
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.OwnerClass.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.OwnerClass[i] == "公有")
                        {
                            wherestring += " (owndata.[TYPE]='直轄市有' OR owndata.[TYPE]='縣(市)有' OR owndata.[TYPE]='鄉(鎮、市)有') ";
                        }
                        else
                        {
                            wherestring += " owndata.[TYPE]=@OWN" + i + " ";

                            p.Add(new SqlParameter("@OWN" + i, _postData.OwnerClass[i]));
                        }
                    }

                    wherestring += " ) ";
                }

                strSQL += wherestring;

                string tSQL = string.Format(@"
                    SELECT GEOMETRY::UnionAggregate(geot.[SHAPE97]).STAsText() as WKT
                    FROM [FC_GEO_DATA] as geot
                    WHERE geot.[SID] in ({0})
                ", strSQL);

                DataTable dt = baseDao.getDataTable(tSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0]["Wkt"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return result;
        }
        public String GetSearchResearchMergePolygon(CustomThemeManagementModel.SearchTheme _postData)
        {
            String result = "";

            try
            {
                string table = "";
                string typeid = "4";

                if (typeid == "1")
                    table = "[FM_FORESTRY_DATA]";
                else if (typeid == "2")
                    table = "[FM_PROTECTION_DATA]";
                else if (typeid == "3")
                    table = "[FM_RECREATION_DATA]";
                else if (typeid == "4")
                    table = "[FM_RESEARCH_DATA]";

                string strSQL = string.Empty;
                strSQL = String.Format(@"
                    SELECT DISTINCT geo.[SID] 
                    FROM [FC_FOREST_ALL] as fall

                    INNER JOIN [FC_MAIN_DATA] as fcmain on fcmain.LAND_CODE = fall.[LAND_CODE]
                    
                    INNER JOIN [FC_C_COUNTY] as county on county.[COUNTY]=fcmain.[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] as town on town.[COUNTY]=fcmain.[COUNTY_CODE] and town.[TOWN]=fcmain.[TOWN_CODE] 
                    INNER JOIN [FC_OWNER_DATA] as owndata on owndata.[LANDCODE]=fcmain.[LAND_CODE] 
                    INNER JOIN [FCM_CONNECTION] as fmconn on fmconn.[FC_ID]=fcmain.[SID] AND fmconn.[FC_RATIO] > 0.01 
                    INNER JOIN {0} as main on fmconn.[FM_ID]=main.[SID] 
                    INNER JOIN [FC_GEO_DATA] as geo on fmconn.[FC_ID]=geo.[FC_ID] 
                    INNER JOIN [FW_FC_CONNECTION] as fwconn on fwconn.[SID]=(SELECT TOP 1 [SID] FROM [FW_FC_CONNECTION] WHERE fmconn.[FC_ID] = [FC_ID])
                    INNER JOIN [FW_MAIN_DATA] as fwmain on fwmain.[SID]=fwconn.[FW_ID] 
                    
                    WHERE fmconn.[FM_TYPE] = {1} AND (owndata.[MANAGER] is not null AND owndata.[OWN] is not null) 
                ", table, typeid);

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";
                if (_postData.Year != null) // 年份保留方法
                {

                }
                if (_postData.County != null) // 縣市
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.County.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                        p.Add(new SqlParameter("@COUNTY_CODE" + i, _postData.County[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Town != null) // 鄉鎮
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Town.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fcmain.[TOWN_CODE]=@TOWN_CODE" + i + " ";

                        p.Add(new SqlParameter("@TOWN_CODE" + i, _postData.Town[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.Owner != null) // 管理機關
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.Owner.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.Owner[i] == "其他")
                        {
                            wherestring += @" (owndata.[MANAGER] NOT LIKE '%中興大學%' AND owndata.[MANAGER] NOT LIKE '%宜蘭大學%' AND owndata.[MANAGER] NOT LIKE '%屏東科技大學%' AND owndata.[MANAGER] NOT LIKE '%嘉義大學%' AND owndata.[MANAGER] NOT LIKE '%臺灣大學%' AND owndata.[MANAGER] NOT LIKE '%林務局%' AND owndata.[MANAGER] NOT LIKE '%林業試驗所%' AND owndata.[MANAGER] NOT LIKE '%原住民族事務委員會%' AND owndata.[MANAGER] NOT LIKE '%國有財產署%') ";
                        }
                        else
                        {
                            wherestring += " owndata.[MANAGER] LIKE '%' + @MANAGER" + i + " + '%' ";
                            p.Add(new SqlParameter("@MANAGER" + i, _postData.Owner[i]));
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.WorkShop != null) // 工作站
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.WorkShop.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " fwconn.[FW_ID]=@FW_ID" + i + " ";

                        p.Add(new SqlParameter("@FW_ID" + i, _postData.WorkShop[i]));
                    }

                    wherestring += " ) ";
                }
                if (_postData.OwnerClass != null) // 所有權類別
                {
                    wherestring += " AND ( ";

                    for (int i = 0; i < _postData.OwnerClass.Count; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.OwnerClass[i] == "公有")
                        {
                            wherestring += " (owndata.[TYPE]='直轄市有' OR owndata.[TYPE]='縣(市)有' OR owndata.[TYPE]='鄉(鎮、市)有') ";
                        }
                        else
                        {
                            wherestring += " owndata.[TYPE]=@OWN" + i + " ";

                            p.Add(new SqlParameter("@OWN" + i, _postData.OwnerClass[i]));
                        }
                    }

                    wherestring += " ) ";
                }

                strSQL += wherestring;

                string tSQL = string.Format(@"
                    SELECT GEOMETRY::UnionAggregate(geot.[SHAPE97]).STAsText() as WKT
                    FROM [FC_GEO_DATA] as geot
                    WHERE geot.[SID] in ({0})
                ", strSQL);

                DataTable dt = baseDao.getDataTable(tSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0]["Wkt"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return result;
        }
        public List<CustomThemeManagementModel.LandCodeMap> GetMapList(CustomThemeManagementModel.PostLandCode _postData)
        {
            List<CustomThemeManagementModel.LandCodeMap> data = new List<CustomThemeManagementModel.LandCodeMap>();

            if (_postData.LandCode.Count == 0)
            {
                return data;
            }

            string[] landcodes = _postData.LandCode[0].Split(',');

            try
            {
                string strSQL = string.Empty;
                strSQL = @"
                    SELECT GEOMETRY::UnionAggregate([SHAPE97]).STAsText() as WKT 
                    FROM [ForestLand] 
                ";

                string whereStr = "";
                List<SqlParameter> p = new List<SqlParameter>();

                int count = 0;
                foreach (string r in landcodes)
                {
                    if (whereStr == "")
                        whereStr += " WHERE ";
                    else
                        whereStr += " OR ";

                    whereStr += " [LAND_CODE]=@LAND_CODE" + count + " ";
                    p.Add(new SqlParameter("@LAND_CODE" + count, r));

                    if ((count != 0 && count % 100 == 0) || (count + 1 == landcodes.Length))
                    {
                        string tSQL = strSQL + whereStr;
                        DataTable dt = baseDao.getDataTable(tSQL, p.ToArray());

                        foreach (DataRow dr in dt.Rows)
                        {
                            CustomThemeManagementModel.LandCodeMap tmp = new CustomThemeManagementModel.LandCodeMap();
                            // tmp.LandCode = dr["LAND_CODE"].ToString();
                            // tmp.CountyCode = dr["COUNTY_CODE"].ToString();
                            tmp.Wkt = dr["WKT"].ToString();

                            data.Add(tmp);
                        }

                        //Reset
                        whereStr = "";
                        p = new List<SqlParameter>();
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
        public List<CustomThemeManagementModel.CustomTheme> GetCustomThemeList()
        {
            List<CustomThemeManagementModel.CustomTheme> data = new List<CustomThemeManagementModel.CustomTheme>();

            try
            {
                string strSQL = string.Empty;
                strSQL = @"
                    SELECT * FROM [SYS_SEARCH_MANAGE] 
                ";

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    CustomThemeManagementModel.CustomTheme tmp = new CustomThemeManagementModel.CustomTheme();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["NAME"].ToString();
                    tmp.ChartType = r["CHART_TYPE"].ToString();
                    tmp.SearchItem = r["SEARCH_ITEM"].ToString();
                    tmp.DataUnit = r["DATA_UNIT"].ToString();
                    tmp.StatItem = r["STAT_ITEM"].ToString();
                    tmp.ItemCategory = r["ITEM_CATEGORY"].ToString();
                    tmp.X_name = r["X_NAME"].ToString();
                    tmp.Y_name = r["Y_NAME"].ToString();
                    
                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public string MergeWkts(List<string> wkts)
        {
            string data = "";

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    DECLARE @Geom TABLE 
                    ( 
                       shape geometry, 
                       shapeType nvarchar(50) 
                    );
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                for (int i = 0; i < wkts.Count; i++) {
                    if (wkts[i] == "") continue;

                    strSQL += " INSERT @Geom(shape,shapeType) VALUES (@wkt" + i + ", @type" + i + ");";

                    p.Add(new SqlParameter("@wkt" + i, wkts[i]));
                    p.Add(new SqlParameter("@type" + i, i));
                }

                strSQL += @"
                    SELECT 
                        GEOMETRY::UnionAggregate(shape).STAsText() as WKT 
                    FROM @Geom;
                ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    data = dt.Rows[0]["WKT"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public string getOwnerManage(string managestr)
        {
            string ownerstr = "";

            if (managestr.IndexOf("中興大學") > -1)
            {
                ownerstr = "中興大學實驗林";
            }
            else if (managestr.IndexOf("宜蘭大學") > -1)
            {
                ownerstr = "宜蘭大學實驗林";
            }
            else if (managestr.IndexOf("屏東科技大學") > -1)
            {
                ownerstr = "屏東科技大學實驗林";
            }
            else if (managestr.IndexOf("嘉義大學") > -1)
            {
                ownerstr = "嘉義大學實驗林";
            }
            else if (managestr.IndexOf("臺灣大學") > -1)
            {
                ownerstr = "臺灣大學實驗林";
            }
            else if (managestr.IndexOf("林務局") > -1)
            {
                ownerstr = "林務局";
            }
            else if (managestr.IndexOf("林業試驗所") > -1)
            {
                ownerstr = "林業試驗所";
            }
            else if (managestr.IndexOf("原住民族事務委員會") > -1)
            {
                ownerstr = "原住民族事務委員會";
            }
            else if (managestr.IndexOf("國有財產署") > -1)
            {
                ownerstr = "國有財產署";
            }
            else
            {
                ownerstr = "其他";
            }

            return ownerstr;
        }
        public List<CustomThemeManagementModel.ParameterListItem> GetStaticParameter()
        {
            List<CustomThemeManagementModel.ParameterListItem> data = new List<CustomThemeManagementModel.ParameterListItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT * 
                    FROM [SYS_STATISTIC_PARAMETER] 
                    WHERE [STATUS] = '1'
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    CustomThemeManagementModel.ParameterListItem tmp = new CustomThemeManagementModel.ParameterListItem();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["NAME"].ToString();
                    tmp.Parameter = r["PARAMETER"].ToString();
                    tmp.Type = r["TYPE"].ToString();
                    tmp.GroupY = r["GROUP_Y"].ToString();
                    tmp.GroupX = r["GROUP_X"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<CustomThemeManagementModel.NormalSearchItem> GetNormalSearch(CustomThemeManagementModel.PostNormalSearch _postData)
        {
            List<CustomThemeManagementModel.NormalSearchItem> data = new List<CustomThemeManagementModel.NormalSearchItem>();

            try
            {
                bool needfindwkng = false;
                bool needfindpfid = false;
                bool needfindsen = false;
                bool nnedfindnull = false;

                string strSQL = string.Empty;
                strSQL += @"
                    SELECT * 
                    FROM [STATISTIC_VIEW] 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";

                if (_postData.County != null)
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    for (int i = 0; i < _postData.County.Length; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " [STATISTIC_VIEW].[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                        SqlParameter tt = new SqlParameter("@COUNTY_CODE" + i, SqlDbType.Char, 1);
                        tt.Value = _postData.County[i];
                        p.Add(tt);
                    }

                    wherestring += " ) ";
                }
                if (_postData.Dist != null)
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    for (int i = 0; i < _postData.Dist.Length; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.Dist[i] == "ZZ")
                        {
                            wherestring += " [STATISTIC_VIEW].[DIST] IS NULL ";
                        }
                        else
                        {
                            wherestring += " [STATISTIC_VIEW].[DIST]=@DIST" + i + " ";

                            SqlParameter tt = new SqlParameter("@DIST" + i, SqlDbType.Char, 2);
                            tt.Value = _postData.Dist[i];
                            p.Add(tt);
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.Manager != null)
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    wherestring += " [STATISTIC_VIEW].[MANAGER] LIKE '%@MANAGER%'";

                    SqlParameter tt = new SqlParameter("@MANAGER", SqlDbType.NVarChar, 200);
                    tt.Value = _postData.Manager;
                    p.Add(tt);

                    wherestring += " ) ";
                }
                if (_postData.Owner != null)
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    for (int i = 0; i < _postData.Owner.Length; i++)
                    {
                        if (i != 0) wherestring += " OR ";
                        
                        wherestring += " [STATISTIC_VIEW].[OWN]=@OWN" + i + " ";

                        if (_postData.Owner[i] == "1")
                        {
                            SqlParameter tt = new SqlParameter("@OWN" + i, SqlDbType.NVarChar, 4);
                            tt.Value = "國有";
                            p.Add(tt);
                        }
                        else if (_postData.Owner[i] == "2")
                        {
                            SqlParameter tt = new SqlParameter("@OWN" + i, SqlDbType.NVarChar, 4);
                            tt.Value = "公有";
                            p.Add(tt);
                        }
                        else if (_postData.Owner[i] == "3")
                        {
                            SqlParameter tt = new SqlParameter("@OWN" + i, SqlDbType.NVarChar, 4);
                            tt.Value = "私有";
                            p.Add(tt);
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.LandFromClass != null)
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    for (int i = 0; i < _postData.LandFromClass.Length; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (_postData.LandFromClass[i] == "1")
                        {
                            needfindwkng = true;
                            wherestring += " [STATISTIC_VIEW].[WKNG] IS NOT NULL ";
                        }
                        else if (_postData.LandFromClass[i] == "2")
                        {
                            needfindpfid = true;
                            wherestring += " [STATISTIC_VIEW].[PF_ID] IS NOT NULL ";
                        }
                        else if (_postData.LandFromClass[i] == "3")
                        {
                            needfindsen = true;
                            wherestring += " [STATISTIC_VIEW].[SENEITIVE_LAND] IS NOT NULL ";
                        }
                        else if (_postData.LandFromClass[i] == "4")
                        {
                            nnedfindnull = true;
                            wherestring += " ( [STATISTIC_VIEW].[WKNG] IS NULL AND [STATISTIC_VIEW].[PF_ID] IS NULL AND [STATISTIC_VIEW].[SENEITIVE_LAND] IS NULL ) ";
                        }
                    }

                    wherestring += " ) ";
                }
                if (_postData.LandClass != "2")
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    wherestring += " [STATISTIC_VIEW].[FOREST_LAND] IS NOT NULL ";

                    wherestring += " ) ";
                }

                strSQL += wherestring + " AND [MANAGER] IS NOT NULL ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    string county = r["COUNTY_C"].ToString();
                    string dist = r["DNAME"].ToString();
                    string manager = r["MANAGER"].ToString();
                    string owner = r["OWN"].ToString();
                    string countycode = r["COUNTY_CODE"].ToString();

                    if (dist == "")
                        dist = "其他";

                    double reg = 0;
                    if (r["REG_AREA"].ToString() != "")
                    {
                        reg = Convert.ToDouble(r["REG_AREA"].ToString());
                    }

                    int weight = 1;

                    if (needfindwkng == true && r["WKNG"].ToString() != "")
                    {
                        CustomThemeManagementModel.NormalSearchItem tmp = new CustomThemeManagementModel.NormalSearchItem();

                        tmp.County = county;
                        tmp.CountyCode = countycode;
                        tmp.Dist = dist;
                        tmp.Manager = manager;
                        tmp.Owner = owner;

                        tmp.RegArea = reg;
                        tmp.Weight = weight;

                        tmp.Type = "國有林事業區";

                        data.Add(tmp);
                    }
                    if (needfindpfid == true && r["PF_ID"].ToString() != "")
                    {
                        CustomThemeManagementModel.NormalSearchItem tmp = new CustomThemeManagementModel.NormalSearchItem();

                        tmp.County = county;
                        tmp.CountyCode = countycode;
                        tmp.Dist = dist;
                        tmp.Manager = manager;
                        tmp.Owner = owner;

                        tmp.RegArea = reg;
                        tmp.Weight = weight;

                        tmp.Type = "保安林";

                        data.Add(tmp);
                    }
                    if (needfindsen == true && r["SENEITIVE_LAND"].ToString() != "")
                    {
                        CustomThemeManagementModel.NormalSearchItem tmp = new CustomThemeManagementModel.NormalSearchItem();

                        tmp.County = county;
                        tmp.CountyCode = countycode;
                        tmp.Dist = dist;
                        tmp.Manager = manager;
                        tmp.Owner = owner;

                        tmp.RegArea = reg;
                        tmp.Weight = weight;

                        tmp.Type = "環境敏感區";

                        data.Add(tmp);
                    }
                    if ((nnedfindnull == true) && (r["WKNG"].ToString() == "" && r["PF_ID"].ToString() == "" && r["SENEITIVE_LAND"].ToString() == ""))
                    {
                        CustomThemeManagementModel.NormalSearchItem tmp = new CustomThemeManagementModel.NormalSearchItem();

                        tmp.CountyCode = countycode;
                        tmp.County = county;
                        tmp.Dist = dist;
                        tmp.Manager = manager;
                        tmp.Owner = owner;

                        tmp.RegArea = reg;
                        tmp.Weight = weight;

                        tmp.Type = "其他";

                        data.Add(tmp);
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public int InsertIntoCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            int t = 0;

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    INSERT INTO [SYS_STATISTIC_LIST] 
                    (
                        [NAME], [UNIT], [LAND_TYPE], [NOTE], [CREATE_TIME], [STATUS]
                    )
                    VALUES
                    (
                        @NAME, @UNIT, @LAND_TYPE, @NOTE, GETDATE(), @STATUS
                    )
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@NAME", _postData.Name));
                p.Add(new SqlParameter("@NOTE", _postData.Note));
                p.Add(new SqlParameter("@UNIT", _postData.Unit));
                p.Add(new SqlParameter("@LAND_TYPE", _postData.LandClass));
                p.Add(new SqlParameter("@STATUS", 1));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                t += trans;

                if (trans > 0)
                { 
                    string tSQL = string.Empty;
                    tSQL += @"
                        INSERT INTO [SYS_STATISTIC_CONTENT] 
                        (
                            [LIST_ID], [PARAMETER_ID], [SELECTED_ITEM], [GROUP_Y], [GROUP_X]
                        )
                        VALUES
                        (
                            (SELECT MAX([SID]) FROM [SYS_STATISTIC_LIST]), @PARAMETER_ID, @SELECTED_ITEM, @GROUP_Y, @GROUP_X
                        )
                    ";

                    // 主
                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@PARAMETER_ID", _postData.MainType));

                    if (_postData.MainFilter != null)
                        p2.Add(new SqlParameter("@SELECTED_ITEM", _postData.MainFilter));
                    else
                        p2.Add(new SqlParameter("@SELECTED_ITEM", _postData.MainInput));

                    p2.Add(new SqlParameter("@GROUP_Y", 1));
                    p2.Add(new SqlParameter("@GROUP_X", (object)DBNull.Value));

                    int t1 = baseDao.getExecuteNonQuery(tSQL, p2.ToArray());
                    t += t1;

                    // 次
                    List<SqlParameter> p3 = new List<SqlParameter>();
                    p3.Add(new SqlParameter("@PARAMETER_ID", _postData.SubType));

                    if (_postData.SubFilter != null)
                        p3.Add(new SqlParameter("@SELECTED_ITEM", _postData.SubFilter));
                    else
                        p3.Add(new SqlParameter("@SELECTED_ITEM", _postData.SubInput));

                    p3.Add(new SqlParameter("@GROUP_Y", (object)DBNull.Value));
                    p3.Add(new SqlParameter("@GROUP_X", 1));

                    int t2 = baseDao.getExecuteNonQuery(tSQL, p3.ToArray());
                    t += t2;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return t;
        }
        public int EditToCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            int t = 0;

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    UPDATE [SYS_STATISTIC_LIST] 
                    SET [NAME]=@NAME, [UNIT]=@UNIT, [LAND_TYPE]=@LAND_TYPE, [NOTE]=@NOTE
                    WHERE [SID]=@SID;
                    DELETE FROM [SYS_STATISTIC_CONTENT] 
                    WHERE [LIST_ID]=@SID;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@NAME", _postData.Name));
                p.Add(new SqlParameter("@NOTE", _postData.Note));
                p.Add(new SqlParameter("@UNIT", _postData.Unit));
                p.Add(new SqlParameter("@LAND_TYPE", _postData.LandClass));
                p.Add(new SqlParameter("@SID", _postData.Id));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                t += trans;

                if (trans > 0)
                {
                    string tSQL = string.Empty;
                    tSQL += @"
                        INSERT INTO [SYS_STATISTIC_CONTENT] 
                        (
                            [LIST_ID], [PARAMETER_ID], [SELECTED_ITEM], [GROUP_Y], [GROUP_X]
                        )
                        VALUES
                        (
                            @SID, @PARAMETER_ID, @SELECTED_ITEM, @GROUP_Y, @GROUP_X
                        )
                    ";

                    // 主
                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@SID", _postData.Id));
                    p2.Add(new SqlParameter("@PARAMETER_ID", _postData.MainType));

                    if (_postData.MainFilter != null)
                        p2.Add(new SqlParameter("@SELECTED_ITEM", _postData.MainFilter));
                    else
                        p2.Add(new SqlParameter("@SELECTED_ITEM", _postData.MainInput));

                    p2.Add(new SqlParameter("@GROUP_Y", 1));
                    p2.Add(new SqlParameter("@GROUP_X", (object)DBNull.Value));

                    int t1 = baseDao.getExecuteNonQuery(tSQL, p2.ToArray());
                    t += t1;

                    // 次
                    List<SqlParameter> p3 = new List<SqlParameter>();
                    p3.Add(new SqlParameter("@SID", _postData.Id));
                    p3.Add(new SqlParameter("@PARAMETER_ID", _postData.SubType));

                    if (_postData.SubFilter != null)
                        p3.Add(new SqlParameter("@SELECTED_ITEM", _postData.SubFilter));
                    else
                        p3.Add(new SqlParameter("@SELECTED_ITEM", _postData.SubInput));

                    p3.Add(new SqlParameter("@GROUP_Y", (object)DBNull.Value));
                    p3.Add(new SqlParameter("@GROUP_X", 1));

                    int t2 = baseDao.getExecuteNonQuery(tSQL, p3.ToArray());
                    t += t2;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return t;
        }
        public CustomThemeManagementModel.CustomDBPost GetEditCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            CustomThemeManagementModel.CustomDBPost data = new CustomThemeManagementModel.CustomDBPost();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT [SYS_STATISTIC_LIST].*, [SYS_STATISTIC_CONTENT].PARAMETER_ID, [SYS_STATISTIC_CONTENT].SELECTED_ITEM, 
	                       [SYS_STATISTIC_CONTENT].GROUP_Y, [SYS_STATISTIC_CONTENT].GROUP_X, [SYS_STATISTIC_PARAMETER].[TYPE]
                    FROM [SYS_STATISTIC_LIST]
                    LEFT JOIN [SYS_STATISTIC_CONTENT] on [SYS_STATISTIC_CONTENT].[LIST_ID]=[SYS_STATISTIC_LIST].[SID]
                    LEFT JOIN [SYS_STATISTIC_PARAMETER] on [SYS_STATISTIC_PARAMETER].[SID]=[SYS_STATISTIC_CONTENT].[PARAMETER_ID]
                    WHERE [SYS_STATISTIC_LIST].[SID]=@SID
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.Id));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    string main = r["GROUP_Y"].ToString();
                    string sub = r["GROUP_X"].ToString();

                    if (main == "True")
                    {
                        data.Id = r["SID"].ToString();
                        data.Name = r["NAME"].ToString();
                        data.Note = r["NOTE"].ToString();
                        data.MainType = r["PARAMETER_ID"].ToString();

                        string tt = r["TYPE"].ToString();
                        if (tt == "3")
                        {
                            data.MainInput = r["SELECTED_ITEM"].ToString();
                        }
                        else
                        {
                            data.MainFilter = r["SELECTED_ITEM"].ToString();
                        }
                        data.MainParamType = tt;

                        data.LandClass = r["LAND_TYPE"].ToString();
                        data.Unit = r["UNIT"].ToString();
                    }
                    else if (sub == "True")
                    {
                        data.SubType = r["PARAMETER_ID"].ToString();

                        string tt = r["TYPE"].ToString();
                        if (tt == "3")
                        {
                            data.SubInput = r["SELECTED_ITEM"].ToString();
                        }
                        else
                        {
                            data.SubFilter = r["SELECTED_ITEM"].ToString();
                        }
                        data.SubParamType = tt;
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public int UpdateCustomStatus(CustomThemeManagementModel.CustomDBPost _postData)
        {
            int t = 0;

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    UPDATE [SYS_STATISTIC_LIST]
                    SET [STATUS]=@STATUS
                    WHERE [SID]=@SID;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.Id));
                p.Add(new SqlParameter("@STATUS", _postData.Status));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                t = trans;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return t;
        }
        public int DeleteTargetCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            int t = 0;

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    DELETE FROM [SYS_STATISTIC_LIST]
                    WHERE [SID]=@SID;
                    DELETE FROM [SYS_STATISTIC_CONTENT] 
                    WHERE [LIST_ID]=@SID;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.Id));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                t = trans;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return t;
        }
        public List<CustomThemeManagementModel.ComboItem> GetCustomComboList()
        {
            List<CustomThemeManagementModel.ComboItem> data = new List<CustomThemeManagementModel.ComboItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL += @"
                    SELECT * 
                    FROM [SYS_STATISTIC_LIST]
                    WHERE [STATUS]='1';
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    CustomThemeManagementModel.ComboItem tmp = new CustomThemeManagementModel.ComboItem();

                    tmp.Id = r["SID"].ToString();
                    tmp.Name = r["NAME"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public ComboData GetCustomComboData(CustomThemeManagementModel.CustomDBPost _postData)
        {
            ComboData data = new ComboData();
            data.Data = new List<NormalSearchItem>();

            try
            {
                string tSQL = string.Empty;
                tSQL += @"
                    SELECT [SYS_STATISTIC_LIST].*, [SYS_STATISTIC_CONTENT].PARAMETER_ID, [SYS_STATISTIC_CONTENT].SELECTED_ITEM, 
	                       [SYS_STATISTIC_CONTENT].GROUP_Y, [SYS_STATISTIC_CONTENT].GROUP_X, [SYS_STATISTIC_PARAMETER].[TYPE], [SYS_STATISTIC_PARAMETER].[PARAMETER]
                    FROM [SYS_STATISTIC_LIST]
                    LEFT JOIN [SYS_STATISTIC_CONTENT] on [SYS_STATISTIC_CONTENT].[LIST_ID]=[SYS_STATISTIC_LIST].[SID]
                    LEFT JOIN [SYS_STATISTIC_PARAMETER] on [SYS_STATISTIC_PARAMETER].[SID]=[SYS_STATISTIC_CONTENT].[PARAMETER_ID]
                    WHERE [SYS_STATISTIC_LIST].[SID]=@SID
                ";

                List<SqlParameter> param = new List<SqlParameter>();

                param.Add(new SqlParameter("@SID", _postData.Id));

                DataTable dt = baseDao.getDataTable(tSQL, param.ToArray());

                string MainType = string.Empty;
                string MainPtype = string.Empty;
                string MainSelect = string.Empty;
                string SubType = string.Empty;
                string SubPtype = string.Empty;
                string SubSelect = string.Empty;
                string LandClass = string.Empty;
                string Unit = string.Empty;

                foreach (DataRow r in dt.Rows)
                {
                    string main = r["GROUP_Y"].ToString();
                    string sub = r["GROUP_X"].ToString();

                    if (main == "True")
                    {
                        MainType = r["PARAMETER"].ToString();
                        MainPtype = r["TYPE"].ToString();
                        MainSelect = r["SELECTED_ITEM"].ToString();

                        LandClass = r["LAND_TYPE"].ToString();
                        Unit = r["UNIT"].ToString();
                    }
                    else if (sub == "True")
                    {
                        SubType = r["PARAMETER"].ToString();
                        SubPtype = r["TYPE"].ToString();
                        SubSelect = r["SELECTED_ITEM"].ToString();
                    }
                }

                string strSQL = string.Empty;
                strSQL += @"
                    SELECT * 
                    FROM [STATISTIC_VIEW] 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestring = "";

                if (MainType == "COUNTY_CODE")
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    if (MainSelect != "")
                    {
                        string[] cs = MainSelect.Split(',');

                        for (int i = 0; i < cs.Length; i++)
                        {
                            if (i != 0) wherestring += " OR ";

                            wherestring += " [STATISTIC_VIEW].[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                            SqlParameter tt = new SqlParameter("@COUNTY_CODE" + i, SqlDbType.Char, 1);
                            tt.Value = cs[i];
                            p.Add(tt);
                        }
                    }
                    else if (SubSelect != "")
                    {
                        string[] cs = SubSelect.Split(',');

                        for (int i = 0; i < cs.Length; i++)
                        {
                            if (i != 0) wherestring += " OR ";

                            wherestring += " [STATISTIC_VIEW].[COUNTY_CODE]=@COUNTY_CODE" + i + " ";

                            SqlParameter tt = new SqlParameter("@COUNTY_CODE" + i, SqlDbType.Char, 1);
                            tt.Value = cs[i];
                            p.Add(tt);
                        }
                    }

                    wherestring += " ) ";
                }
                if (MainType == "DIST" || SubType == "DIST")
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    if (MainSelect != "")
                    {
                        string[] cs = MainSelect.Split(',');

                        for (int i = 0; i < cs.Length; i++)
                        {
                            if (i != 0) wherestring += " OR ";

                            if (cs[i] == "ZZ")
                            {
                                wherestring += " [STATISTIC_VIEW].[DIST] IS NULL ";
                            }
                            else
                            {
                                wherestring += " [STATISTIC_VIEW].[DIST]=@DIST" + i + " ";

                                SqlParameter tt = new SqlParameter("@DIST" + i, SqlDbType.Char, 2);
                                tt.Value = cs[i];
                                p.Add(tt);
                            }
                        }
                    }
                    else if (SubSelect != "")
                    {
                        string[] cs = SubSelect.Split(',');

                        for (int i = 0; i < cs.Length; i++)
                        {
                            if (i != 0) wherestring += " OR ";

                            if (cs[i] == "ZZ")
                            {
                                wherestring += " [STATISTIC_VIEW].[DIST] IS NULL ";
                            }
                            else
                            {
                                wherestring += " [STATISTIC_VIEW].[DIST]=@DIST" + i + " ";

                                SqlParameter tt = new SqlParameter("@DIST" + i, SqlDbType.Char, 2);
                                tt.Value = cs[i];
                                p.Add(tt);
                            }
                        }
                    }

                    wherestring += " ) ";
                }
                if (MainType == "MANAGER" || SubType == "MANAGER")
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    if (MainSelect != "")
                        wherestring += " [STATISTIC_VIEW].[MANAGER] LIKE '%" + MainSelect + "%'";
                    else if (SubSelect != "")
                        wherestring += " [STATISTIC_VIEW].[MANAGER] LIKE '%" + SubSelect + "%'";

                    wherestring += " ) ";
                }
                if (SubType == "OWN")
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    string[] owns = SubType.Split(',');

                    for (int i = 0; i < owns.Length; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        wherestring += " [STATISTIC_VIEW].[OWN]=@OWN" + i + " ";

                        if (owns[i] == "1")
                        {
                            SqlParameter tt = new SqlParameter("@OWN" + i, SqlDbType.NVarChar, 4);
                            tt.Value = "國有";
                            p.Add(tt);
                        }
                        else if (owns[i] == "2")
                        {
                            SqlParameter tt = new SqlParameter("@OWN" + i, SqlDbType.NVarChar, 4);
                            tt.Value = "公有";
                            p.Add(tt);
                        }
                        else if (owns[i] == "3")
                        {
                            SqlParameter tt = new SqlParameter("@OWN" + i, SqlDbType.NVarChar, 4);
                            tt.Value = "私有";
                            p.Add(tt);
                        }
                    }

                    wherestring += " ) ";
                }
                bool needfindwkng = false;
                bool needfindpfid = false;
                bool needfindsen = false;
                bool nnedfindnull = false;
                if (SubType == "WKNG,PF_ID,SENEITIVE_LAND")
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    string[] landclasses = SubSelect.Split(',');

                    for (int i = 0; i < landclasses.Length; i++)
                    {
                        if (i != 0) wherestring += " OR ";

                        if (landclasses[i] == "1")
                        {
                            needfindwkng = true;
                            wherestring += " [STATISTIC_VIEW].[WKNG] IS NOT NULL ";
                        }
                        else if (landclasses[i] == "2")
                        {
                            needfindpfid = true;
                            wherestring += " [STATISTIC_VIEW].[PF_ID] IS NOT NULL ";
                        }
                        else if (landclasses[i] == "3")
                        {
                            needfindsen = true;
                            wherestring += " [STATISTIC_VIEW].[SENEITIVE_LAND] IS NOT NULL ";
                        }
                        else if (landclasses[i] == "4")
                        {
                            nnedfindnull = true;
                            wherestring += " ( [STATISTIC_VIEW].[WKNG] IS NULL AND [STATISTIC_VIEW].[PF_ID] IS NULL AND [STATISTIC_VIEW].[SENEITIVE_LAND] IS NULL ) ";
                        }
                    }

                    wherestring += " ) ";
                }
                if (LandClass != "2")
                {
                    if (wherestring != "")
                        wherestring += " AND ( ";
                    else
                        wherestring += " WHERE ( ";

                    wherestring += " [STATISTIC_VIEW].[FOREST_LAND] IS NOT NULL ";

                    wherestring += " ) ";
                }

                strSQL += wherestring + " AND [MANAGER] IS NOT NULL ";

                DataTable dtt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dtt.Rows)
                {
                    string countycode = r["COUNTY_CODE"].ToString();
                    string county = r["COUNTY_C"].ToString();
                    string dist = r["DNAME"].ToString();
                    string manager = r["MANAGER"].ToString();
                    string owner = r["OWN"].ToString();

                    if (dist == "")
                        dist = "其他";

                    double reg = 0;

                    if (r["REG_AREA"].ToString() != "")
                    {
                        reg = Convert.ToDouble(r["REG_AREA"].ToString());
                    }

                    int weight = 1;

                    if (needfindwkng == true && r["WKNG"].ToString() != "")
                    {
                        CustomThemeManagementModel.NormalSearchItem tmp = new CustomThemeManagementModel.NormalSearchItem();

                        tmp.CountyCode = countycode;
                        tmp.County = county;
                        tmp.Dist = dist;
                        tmp.Manager = manager;
                        tmp.Owner = owner;

                        tmp.RegArea = reg;
                        tmp.Weight = weight;

                        tmp.Type = "國有林事業區";

                        data.Data.Add(tmp);
                    }
                    if (needfindpfid == true && r["PF_ID"].ToString() != "")
                    {
                        CustomThemeManagementModel.NormalSearchItem tmp = new CustomThemeManagementModel.NormalSearchItem();

                        tmp.CountyCode = countycode;
                        tmp.County = county;
                        tmp.Dist = dist;
                        tmp.Manager = manager;
                        tmp.Owner = owner;

                        tmp.RegArea = reg;
                        tmp.Weight = weight;

                        tmp.Type = "保安林";

                        data.Data.Add(tmp);
                    }
                    if (needfindsen == true && r["SENEITIVE_LAND"].ToString() != "")
                    {
                        CustomThemeManagementModel.NormalSearchItem tmp = new CustomThemeManagementModel.NormalSearchItem();

                        tmp.CountyCode = countycode;
                        tmp.County = county;
                        tmp.Dist = dist;
                        tmp.Manager = manager;
                        tmp.Owner = owner;

                        tmp.RegArea = reg;
                        tmp.Weight = weight;

                        tmp.Type = "環境敏感區";

                        data.Data.Add(tmp);
                    }
                    if ((nnedfindnull == true) && (r["WKNG"].ToString() == "" && r["PF_ID"].ToString() == "" && r["SENEITIVE_LAND"].ToString() == ""))
                    {
                        CustomThemeManagementModel.NormalSearchItem tmp = new CustomThemeManagementModel.NormalSearchItem();

                        tmp.CountyCode = countycode;
                        tmp.County = county;
                        tmp.Dist = dist;
                        tmp.Manager = manager;
                        tmp.Owner = owner;

                        tmp.RegArea = reg;
                        tmp.Weight = weight;

                        tmp.Type = "其他";

                        data.Data.Add(tmp);
                    }
                }

                data.Unit = Unit;
                data.LandClass = LandClass;
                data.MainPtype = MainPtype;
                data.MainSelect = MainSelect;
                data.SubPtype = SubPtype;
                data.SubSelect = SubSelect;

                if (MainType == "COUNTY_CODE")
                    data.MainType = "county";
                else if (MainType == "DIST")
                    data.MainType = "dist";
                else if (MainType == "MANAGER")
                    data.MainType = "manager";

                if (SubType == "DIST")
                    data.SubType = "dist";
                else if (SubType == "MANAGER")
                    data.SubType = "manager";
                else if (SubType == "OWN")
                    data.SubType = "own";
                else if (SubType == "WKNG,PF_ID,SENEITIVE_LAND")
                    data.SubType = "type";
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
    }
}