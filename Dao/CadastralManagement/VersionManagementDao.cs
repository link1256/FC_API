using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;

namespace Cadastral.Dao.VersionManagement
{
    public class VersionManagementDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public VersionManagementDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public List<PostVersion.ItemVersion> GetVersionList()
        {
            List<PostVersion.ItemVersion> datalist = new List<PostVersion.ItemVersion>();

            try
            {
                string strSQL = string.Empty;
                    strSQL = string.Format(@"
                    SELECT * FROM [FCT_VERSION] ORDER BY [CREATETIME] DESC
                ");

                DataTable dt = baseDao.getDataTable(strSQL);
                int idx = 1;
                foreach (DataRow r in dt.Rows)
                {
                    PostVersion.ItemVersion tmp = new PostVersion.ItemVersion();
                    tmp.Sid = Int32.Parse(r["SID"].ToString());
                    tmp.No = idx++;
                    tmp.Year = Int32.Parse(r["YEAR"].ToString());
                    tmp.Month = Int32.Parse(r["MONTH"].ToString());
                    tmp.CreateTime = (DateTime)r["CREATETIME"];
                    tmp.SpaceCounty = 0;
                    tmp.SpaceCompare = 0;
                    tmp.SpaceChange = 0;
                    tmp.OwnerCompare = 0;
                    tmp.OwnerChange = 0;
                    tmp.UpdateTime = (DateTime)r["CREATETIME"];
                    tmp.UpdateName = "";

                    datalist.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            return datalist;
        }
        public string AddNewVersion(PostVersion.PostAddNewVersion _post)
        {
            string state = "error";

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO FCT_VERSION (YEAR, MONTH, NOTE, CREATETIME, MAINSTATE, OWNERSTATE)
                    VALUES (@YEAR, @MONTH, @NOTE, GETDATE(), @MAINSTATE, @OWNERSTATE)
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@YEAR", _post.year));
                p.Add(new SqlParameter("@MONTH", _post.month));
                p.Add(new SqlParameter("@NOTE", (object)DBNull.Value));
                p.Add(new SqlParameter("@MAINSTATE", (object)DBNull.Value));
                p.Add(new SqlParameter("@OWNERSTATE", (object)DBNull.Value));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (t > 0) state = "success";
            }
            catch (Exception ex)
            {
                state = "error";
            }

            return state;
        }
        public string DeleteVersion(PostVersion.PostDeleteVersion _post)
        {
            string state = "error";

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    DELETE FROM FCT_VERSION
                    WHERE SID=@SID;
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _post.sid));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (t > 0) state = "success";
            }
            catch (Exception ex)
            {
                state = "error";
            }

            return state;
        }
    }
}