using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace ForestCadastralRatio
{
    public class DBHelper
    {
        private static String _LastError = "";
        private const Int32 _ConnectionTimeout = 7200;

        public static String LastError
        {
            get { return _LastError; }
        }

        public static DataTable GetDataTable(String strConnectionString, String sqlString, String dataTableName, params Dictionary<String, Object>[] param)
        {
            DataTable dt = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandTimeout = _ConnectionTimeout;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = sqlString;
                        cmd.Parameters.Clear();

                        if (param != null)
                        {
                            foreach (Dictionary<String, Object> obj in param)
                            {
                                AddParameters(cmd, obj);
                            }
                        }
                        //_LastSQL = cmd.CommandAsSql();
                        try
                        {
                            dt = new DataTable(dataTableName);
                            dt.CaseSensitive = false;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                dt.Load(reader);
                            }
                            //using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                            //{
                            //    adapter.Fill(dt);
                            //}
                        }
                        catch (Exception ex)
                        {
                            dt = null;
                            _LastError = ex.Message;
                            // Console.WriteLine("GetDataTable() : " + ex.InnerException.ToString());
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                dt = null;
                _LastError = ex.Message;
                // Console.WriteLine(_LastError);
            }
            return dt;
        }

        public static DataSet GetDataSet(String connectionString, String sqlString, String tableName, params Dictionary<String, Object>[] param)
        {
            DataSet dsResult = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandTimeout = _ConnectionTimeout;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sqlString;
                    cmd.Parameters.Clear();

                    if (param != null)
                    {
                        foreach (Dictionary<String, Object> obj in param)
                        {
                            AddParameters(cmd, obj);
                        }
                    }
                    //_LastSQL = cmd.CommandAsSql();
                    try
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            dsResult = new DataSet(tableName);
                            if (dsResult != null)
                            {
                                if (adapter.Fill(dsResult) > 0)
                                {
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _LastError = ex.Message;
                        if (ex != null && ex.InnerException != null)
                        {
                            // Console.WriteLine("GetDataSet() : " + ex.InnerException.ToString());
                        }
                    }
                }
                conn.Close();
            }
            return dsResult;
        }

        public static Int32 ExcuteNonQuery(String strConnectionString, String sqlString, params Dictionary<String, Object>[] param)
        {
            Int32 nRc = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandTimeout = _ConnectionTimeout;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = sqlString;
                        cmd.Parameters.Clear();

                        if (param != null)
                        {
                            foreach (Dictionary<String, Object> obj in param)
                            {
                                AddParameters(cmd, obj);
                            }
                        }
                        //_LastSQL = cmd.CommandAsSql();
                        try
                        {
                            Int32 nRows = cmd.ExecuteNonQuery();
                            nRc = nRows;
                        }
                        catch (Exception ex)
                        {
                            _LastError = ex.Message;
                            if (ex != null && ex.InnerException != null)
                            {
                                // Console.WriteLine("ExcuteNonQuery() : " + ex.InnerException.ToString());
                            }
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                _LastError = ex.Message;
                // Console.WriteLine(_LastError);
            }
            return nRc;
        }

        public static Int32 ExcuteByTransaction(String connectionString, String sqlString, params Dictionary<String, Object>[] param)
        {
            Int32 nRc = 0;
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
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
                                    nRc += nRows;

                                }
                                catch (Exception ex)
                                {
                                    _LastError = ex.Message;
                                    // Console.WriteLine(_LastError);
                                }
                                finally
                                {
                                    cmd.Parameters.Clear();
                                }
                            }
                        }

                        //_LastSQL = cmd.CommandAsSql();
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
                                _LastError = ex2.Message;
                                // This catch block will handle any errors that may have occurred
                                // on the server that would cause the rollback to fail, such as
                                // a closed connection.
                                // Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                                // Console.WriteLine("  Message: {0}", ex2.Message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _LastError = ex.Message;
                // Console.WriteLine(_LastError);
            }
            return nRc;
        }

        public static Int32 BulkCopy(String connectionString, DataTable table, String tableName)
        {
            Int32 nRc = 0;
            try
            {
                using (SqlBulkCopy bulk = new SqlBulkCopy(connectionString, SqlBulkCopyOptions.KeepNulls))
                {

                    bulk.DestinationTableName = tableName;
                    bulk.WriteToServer(table);
                    nRc = table.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                _LastError = ex.Message;
                // Console.WriteLine(_LastError);
            }
            return nRc;
        }

        public static DataTable GetTableSchema(String strConnectionString, String strTableName)
        {
            DataTable dt = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    conn.Open();
                    dt = conn.GetSchema("Columns", new String[] { null, null, strTableName, null });

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                _LastError = ex.Message;
                dt = null;
                // Console.WriteLine(_LastError);
            }
            return dt;
        }

        private static Int32 AddParameters(SqlCommand cmd, Dictionary<String, Object> param)
        {
            Int32 nRc = 0;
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

        public static DataTable CreateDataTable(String strConnectionString, String strTable)
        {
            String strSQL = $"SELECT * FROM {strTable} WHERE 1 = 2; ";

            return DBHelper.GetDataTable(strConnectionString, strSQL, strTable, null);
        }
    }
}
