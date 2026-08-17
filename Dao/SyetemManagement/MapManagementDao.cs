using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Cadastral.ViewModels.SyetemManagement;
using Microsoft.AspNetCore.Mvc;

namespace Cadastral.Dao.SyetemManagement
{
    public class MapManagementDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public MapManagementDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public List<MapManagementModel.MapItem> GetMapList()
        {
            List<MapManagementModel.MapItem> data = new List<MapManagementModel.MapItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                     SELECT B.SID,B.TYPE, B.MYEAR, B.MMONTH ,A.NAME AS TypeName,A.SENSITIVE,C.CCOUNT, B.NAME
                     FROM [FM_C_OTHER_TYPE] AS A 
                     LEFT OUTER JOIN 
                     (SELECT MAX(YEAR) AS MYEAR,MAX(MONTH) AS MMONTH,MAX(SID) AS SID, MAX(NAME) AS NAME, TYPE FROM [FM_OTHER_VALID] GROUP BY TYPE) AS B ON A.SID = B.TYPE LEFT OUTER JOIN
                     (SELECT COUNT(*) AS CCOUNT,VALID_VER FROM [FM_OTHER_DATA] GROUP BY VALID_VER) AS C ON B.SID = C.VALID_VER
                     ORDER BY B.TYPE
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                string whereStr = "";

                strSQL += whereStr;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    MapManagementModel.MapItem tmp = new MapManagementModel.MapItem();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["NAME"].ToString();
                    tmp.Month = r["MMONTH"].ToString();
                    tmp.Year = r["MYEAR"].ToString();
                    tmp.Sensitive = bool.Parse(r["SENSITIVE"].ToString());
                    // tmp.CreateUser = int.Parse(r["CREATE_USER"].ToString());
                    // tmp.CreateTime = DateTime.Parse(r["CREATE_TIME"].ToString());
                    tmp.Type = r["TYPE"].ToString();
                    tmp.TypeName = r["TypeName"].ToString();
                    tmp.Count = r["CCOUNT"].ToString() == "" ? "0" : r["CCOUNT"].ToString();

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
