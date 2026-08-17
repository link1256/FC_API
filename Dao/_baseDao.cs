using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Cadastral.Extentions;

namespace Cadastral.Dao
{
    public class _baseDao
    {
        public string ConnectionString { get; set; }
        private readonly IConfiguration Configuration;
        public SqlConnection DbConn { get; set; }
        private const Int32 _ConnectionTimeout = 300;

        private static UserAccountInfo.UserInfo _UserAccount = null;
        private static IHttpContextAccessor _accessor;

        public _baseDao(IConfiguration config)
        {
            Configuration = config;
        }

        /// <summary>
        /// 設定目前登入的使用者
        /// </summary>
        /// <param name="userAccount"></param>
        public static void SetUserAccount(UserAccountInfo.UserInfo userAccount)
        {
            _UserAccount = userAccount;
        }

        /// <summary>
        /// 取得目錄登入的使用者
        /// </summary>
        /// <returns></returns>
        protected UserAccountInfo.UserInfo GetUserAccount()
        {
            return _UserAccount;
        }

        public string getDBConnectStr()
        {
            return new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["SQLCommandString"];
        }

        public _baseDao()
        {
            ConnectionString = getDBConnectStr();
            DbConn = new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// 設定Session
        /// </summary>
        /// <param name="httpContext"></param>
        public static void SetHttpContext(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public static void SetUserAuth(UserAccountInfo.UserInfo userAccount)
        {
            _UserAccount = userAccount;
            Bll._baseBll.SetUserAccount(_UserAccount);
        }

        public UserAccountInfo.UserInfo GetUser()
        {
            UserAccountInfo.UserInfo item = null;
            if (_accessor != null)
            {
                item = _accessor.HttpContext.Session.Get<UserAccountInfo.UserInfo>("USER_INFO");
            }
            else
            {
                item = _UserAccount;
            }
            return item;
        }

        #region 做資料查詢DataTable
        public DataTable getDataTable(string sql)
        {
            return getDataTable(sql, null);
        }
        #endregion

        #region
        public DataTable getDataTable(string sql, SqlParameter[] arg)
        {
            DataTable dt = null;

            string sqlConnStr = ConnectionString;
            string strSql = sql;

            using (SqlConnection conn = new SqlConnection(sqlConnStr))
            {
                conn.Open();
                using (SqlCommand command = new SqlCommand(strSql, conn))
                {
                    command.CommandText = sql;
                    command.CommandTimeout = 60000;
                    command.Parameters.Clear();
                    if (arg != null && arg.Length > 0)
                    {
                        command.Parameters.AddRange(arg);
                    }
                    using (SqlDataAdapter sda = new SqlDataAdapter(command))
                    {
                        dt = new DataTable();
                        try
                        {
                            sda.Fill(dt);
                        }
                        catch (Exception ex)
                        {
                            WriteLog(ex.ToString());
                        }
                        sda.Dispose();
                    }
                }
                conn.Close();
            }
            return dt;
        }
        #endregion

        #region//getExecuteNonQuery(T-SQL);傳入:strSql;回傳:更動的資料筆數int
        public Int32 getExecuteNonQuery(string sql, SqlParameter[] arg)
        {
            int count = 0;
            string sqlConnstr = ConnectionString;
            string strSql = sql;

            using (SqlConnection conn = new SqlConnection(sqlConnstr))
            {
                conn.Open();
                using (SqlCommand command = new SqlCommand(strSql, conn))
                {
                    command.CommandText = sql;
                    command.Parameters.Clear();
                    if (arg != null && arg.Length > 0)
                    {
                        command.Parameters.AddRange(arg);
                    }
                    try
                    {
                        count = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        WriteLog(ex.ToString());
                    }
                }
                conn.Close();
            }
            return count;

        }
        #endregion
        #region//getExecuteNonQuery(T-SQL);傳入:strSql;回傳:更動的資料筆數int
        public Int32 getExecuteNonQuery(String sqlString, params Dictionary<String, Object>[] param)
        {
            Int32 nRc = 0;

            try
            {
                string sqlConnstr = ConnectionString;
                using (SqlConnection conn = new SqlConnection(sqlConnstr))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = sqlString;
                        cmd.CommandTimeout = 30000;
                        cmd.Parameters.Clear();

                        if (param != null)
                        {
                            foreach (Dictionary<String, Object> obj in param)
                            {
                                AddParameters(cmd, obj);
                            }
                        }
                        try
                        {
                            Int32 nRows = cmd.ExecuteNonQuery();
                            nRc = nRows;
                        }
                        catch (Exception ex)
                        {
                            if (ex != null && ex.InnerException != null)
                            {
                                WriteLog("ExcuteNonQuery() : " + ex.InnerException.ToString());
                            }
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return nRc;
        }
        #endregion
        private Int64 AddParameters(SqlCommand cmd, Dictionary<String, Object> param)
        {
            Int64 nRc = 0;
            if (cmd != null && param != null && param.Count > 0)
            {
                foreach (String key in param.Keys)
                {
                    Object o = param[key];
                    if (o != null)
                    {
                        cmd.Parameters.AddWithValue(key, o);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue(key, DBNull.Value);
                    }
                    nRc++;
                }
            }
            return nRc;
        }
        public Int64 ExcuteByTransaction(String sqlString, params Dictionary<String, Object>[] param)
        {
            Int64 nRc = 0;
            try
            {
                string sqlConnstr = ConnectionString;
                using (SqlConnection conn = new SqlConnection(sqlConnstr))
                {

                    conn.Open();

                    SqlTransaction transaction;
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        transaction = conn.BeginTransaction("SampleTransaction");
                        cmd.CommandTimeout = _ConnectionTimeout;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = sqlString;
                        cmd.Transaction = transaction;
                        cmd.Parameters.Clear();

                        if (param != null)
                        {
                            foreach (Dictionary<String, Object> obj in param)
                            {
                                AddParameters(cmd, obj);
                                try
                                {
                                    Int32 nRows = cmd.ExecuteNonQuery();
                                    nRc = nRows;
                                }
                                catch (Exception ex)
                                {
                                    WriteLog(ex.ToString());
                                }
                                finally
                                {
                                    cmd.Parameters.Clear();
                                }
                            }
                        }
                        try
                        {
                            transaction.Commit();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception ex2)
                            {
                                WriteLog(ex2.ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteLog(ex.ToString());
            }
            return nRc;
        }

        //WriteLog
        public void WriteLog(String logMsg)
        {
            string ppath = System.AppDomain.CurrentDomain.BaseDirectory;
            string logPath = ppath + "/Log/Jerry/";
            String logFileName = DateTime.Now.Year.ToString() + int.Parse(DateTime.Now.Month.ToString()).ToString("00") + int.Parse(DateTime.Now.Day.ToString()).ToString("00") + ".txt";
            String nowTime = int.Parse(DateTime.Now.Hour.ToString()).ToString("00") + ":" + int.Parse(DateTime.Now.Minute.ToString()).ToString("00") + ":" + int.Parse(DateTime.Now.Second.ToString()).ToString("00");

            if (!Directory.Exists(logPath))
            {
                //建立資料夾
                Directory.CreateDirectory(logPath);
            }

            if (!File.Exists(logPath + "\\" + logFileName))
            {
                //建立檔案
                File.Create(logPath + "\\" + logFileName).Close();
            }

            using (StreamWriter sw = File.AppendText(logPath + "\\" + logFileName))
            {
                sw.WriteLine("--執行時間 " + nowTime + "--");
                sw.WriteLine(logMsg);
                sw.WriteLine();
                sw.WriteLine("-------------------------------");
                sw.WriteLine();
            }
        }
    }
}
