using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;

namespace ForestCadastralRatio
{
    /// <summary>
    /// 處理林務地籍的設定內容
    /// </summary>
    public class ProjectSetting
    {
        public Boolean LogToFile { get; set; } = false;
        public String LogFile { get; set; } = "";
        public String ConnectionString { get; set; }
        public Int32 BatchCount { get; set; } = 100;
        public Int64 TargetCount { get; set; } = 10000;
        public Boolean IsGeometryValid { get; set; } = false;
        public MainTable Source { get; set; }
        public MainTable Target { get; set; }
        public ConnectionTable Connection { get; set; }

        public class ConnectionTable
        {
            public Double Greater { get; set; } = Double.NaN;
            public String Percentage { get; set; } = "";
            public String TableName { get; set; }
            public String RatioColumn { get; set; }
            public Dictionary<String, String> Mappings { get; set; }
        }

        public class MainTable
        {
            public String TableName { get; set; }
            public String SID { get; set; }
            public String Geometry { get; set; }
            public EnvelopeColumn Envelope { get; set; }
        }

        public class EnvelopeColumn
        {
            public String MinX { get; set; }
            public String MaxX { get; set; }
            public String MinY { get; set; }
            public String MaxY { get; set; }
        }

        /// <summary>
        /// 載入設定檔
        /// </summary>
        /// <param name="strJsonFile">設定檔 .json</param>
        /// <param name="bLogFileAppendDateTime">記錄檔名是否要附加上目前時間</param>
        /// <returns>設定內容</returns>
        public static ProjectSetting Load(String strJsonFile, Boolean bLogFileAppendDateTime = false)
        {
            ProjectSetting obj = new ProjectSetting();

            String strBaseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var builder = new ConfigurationBuilder().SetBasePath(strBaseDirectory);
            if (builder != null)
            {
                builder.AddJsonFile(strJsonFile);
                var config = builder.Build();
                if (config != null)
                {
                    var strLogFile = config.GetValue<String>("LogFile");
                    if (strLogFile != null)
                    {
                        obj.LogFile = strLogFile.Trim();
                        if (bLogFileAppendDateTime)
                        {
                            String strExt = Path.GetExtension(obj.LogFile);
                            obj.LogFile = Path.ChangeExtension(Path.ChangeExtension(obj.LogFile, null) + DateTime.Now.ToString("_yyyyMMdd_HHmmss"), strExt);
                        }
                    }
                    var strConnectionString = config.GetValue<String>("ConnectionString");
                    if (strConnectionString != null)
                    {
                        obj.ConnectionString = strConnectionString.Trim();
                    }
                    var nBatchCount = config.GetValue<Int32?>("BatchCount");
                    if (nBatchCount != null && nBatchCount.HasValue)
                    {
                        obj.BatchCount = nBatchCount.Value;
                    }
                    var nTargetCount = config.GetValue<Int64?>("TargetCount");
                    if (nTargetCount != null && nTargetCount.HasValue)
                    {
                        obj.TargetCount = nTargetCount.Value;
                    }
                    var bIsGeometryValid = config.GetValue<Boolean?>("IsGeometryValid");
                    if (bIsGeometryValid != null && bIsGeometryValid.HasValue)
                    {
                        obj.IsGeometryValid = bIsGeometryValid.Value;
                    }
                    
                    ConnectionTable connection = new ConnectionTable();
                    obj.Connection = connection;

                    if (config.GetSection("Source") != null)
                    {
                        MainTable table = new MainTable();
                        var strTable = config.GetValue<String>("Source:TableName");
                        if (strTable != null)
                        {
                            table.TableName = strTable.Trim();
                        }
                        var strSID = config.GetValue<String>("Source:SID");
                        if (strSID != null)
                        {
                            table.SID = strSID.Trim();
                        }
                        var strGeometry = config.GetValue<String>("Source:Geometry");
                        if (strGeometry != null)
                        {
                            table.Geometry = strGeometry.Trim();
                        }
                        if (config.GetSection("Source:Envelope") != null)
                        {
                            EnvelopeColumn enve = new EnvelopeColumn();
                            var strMinX = config.GetValue<String>("Source:Envelope:Xmin");
                            if (strMinX != null)
                            {
                                enve.MinX = strMinX.Trim();
                            }
                            var strMaxX = config.GetValue<String>("Source:Envelope:Xmax");
                            if (strMaxX != null)
                            {
                                enve.MaxX = strMaxX.Trim();
                            }
                            var strMinY = config.GetValue<String>("Source:Envelope:Ymin");
                            if (strMinY != null)
                            {
                                enve.MinY = strMinY.Trim();
                            }
                            var strMaxY = config.GetValue<String>("Source:Envelope:Ymax");
                            if (strMaxY != null)
                            {
                                enve.MaxY = strMaxY.Trim();
                            }
                            table.Envelope = enve;
                        }
                        obj.Source = table;
                    }
                    if (config.GetSection("Target") != null)
                    {
                        MainTable table = new MainTable();
                        var strTable = config.GetValue<String>("Target:TableName");
                        if (strTable != null)
                        {
                            table.TableName = strTable.Trim();
                        }
                        var strSID = config.GetValue<String>("Target:SID");
                        if (strSID != null)
                        {
                            table.SID = strSID.Trim();
                        }
                        var strGeometry = config.GetValue<String>("Target:Geometry");
                        if (strGeometry != null)
                        {
                            table.Geometry = strGeometry.Trim();
                        }
                        if (config.GetSection("Target:Envelope") != null)
                        {
                            EnvelopeColumn enve = new EnvelopeColumn();
                            var strMinX = config.GetValue<String>("Target:Envelope:Xmin");
                            if (strMinX != null)
                            {
                                enve.MinX = strMinX.Trim();
                            }
                            var strMaxX = config.GetValue<String>("Target:Envelope:Xmax");
                            if (strMaxX != null)
                            {
                                enve.MaxX = strMaxX.Trim();
                            }
                            var strMinY = config.GetValue<String>("Target:Envelope:Ymin");
                            if (strMinY != null)
                            {
                                enve.MinY = strMinY.Trim();
                            }
                            var strMaxY = config.GetValue<String>("Target:Envelope:Ymax");
                            if (strMaxY != null)
                            {
                                enve.MaxY = strMaxY.Trim();
                            }
                            table.Envelope = enve;
                        }
                        obj.Target = table;
                    }
                    if (config.GetSection("Connection") != null)
                    {
                        var strPercentage = config.GetValue<String>("Connection:Percentage");
                        if (strPercentage != null)
                        {
                            connection.Percentage = strPercentage.Trim();
                        }
                        var strGreater = config.GetValue<String>("Connection:KeepGreater");
                        if (strGreater != null)
                        {
                            if (Double.TryParse(strGreater, out Double dV))
                            {
                                connection.Greater = dV;
                            }
                        }
                        var strTable = config.GetValue<String>("Connection:TableName");
                        if (strTable != null)
                        {
                            connection.TableName = strTable.Trim();
                        }
                        var strOutput = config.GetValue<String>("Connection:Output");
                        if (strOutput != null)
                        {
                            Dictionary<String, String> mappings = new Dictionary<string, string>();
                            String[] parts = strOutput.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length > 0)
                            {
                                foreach (String part in parts)
                                {
                                    String[] defs = part.Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries);
                                    if (defs.Length > 0)
                                    {
                                        String strCol = defs[0].Trim();
                                        String strVal = "null";
                                        if (defs.Length == 2)
                                        {
                                            strVal = defs[1].Trim();
                                            if (strVal.StartsWith("Source.", StringComparison.OrdinalIgnoreCase))
                                            {
                                                strVal = strVal.Replace("Source.", "S.");
                                            }
                                            else if (strVal.StartsWith("Target.", StringComparison.OrdinalIgnoreCase))
                                            {
                                                strVal = strVal.Replace("Target.", "T.");
                                            }
                                        }
                                        if (String.Compare("RATIO", strVal, true) == 0)
                                        {
                                            connection.RatioColumn = strCol;
                                        }
                                        else
                                        {
                                            mappings.Add(strCol, strVal);
                                        }
                                    }
                                }
                            }
                            connection.Mappings = mappings;
                        }
                    }
                }
            }
            return obj;
        }

        /// <summary>
        /// 寫出文字到記錄檔
        /// </summary>
        /// <param name="strText">文字內容</param>
        /// <param name="bAppendNewLine">是否要加上換行字元</param>
        public void WriteLog(String strText, Boolean bAppendNewLine = true)
        {
            if (LogToFile)
            {
                File.AppendAllText(LogFile, strText + (bAppendNewLine ? "\r\n" : ""));
            }
        }

        /// <summary>
        /// 取得目前資料表內的資料筆數及最大最小值
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="strCol">判定值的欄位名稱</param>
        /// <returns>count : 數量, minVal : 最小值, maxVal : 最大值</returns>
        public (long count, long minVal, long maxVal) GetMinMax(DataTable dt, String strCol, 
            long minSID, long maxSID)
        {
            long count = 0L;
            long lMinVal = long.MaxValue;
            long lMaxVal = long.MinValue;
            if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    try
                    {
                        long sno = Convert.ToInt64(dr[strCol]);
                        if (sno >= minSID && sno <= maxSID)
                        {
                            if (sno < lMinVal)
                                lMinVal = sno;
                            if (sno > lMaxVal)
                                lMaxVal = sno;
                            count++;
                        }
                    }
                    catch (Exception ex)
                    { }
                }
            }
            return (count, lMinVal, lMaxVal);
        }

        /// <summary>
        /// 取得 Source 資料表的 SID 最大最小值
        /// </summary>
        /// <returns>minSID : 最小的 SID, maxSID : 最大的 SID</returns>
        public (long minSID, long maxSID) GetSourceMinMaxSID()
        {
            long min = long.MaxValue;
            long max = long.MinValue;

            String strSQL = $@"
SELECT MIN({Source.SID}) MINSID, MAX({Source.SID}) MAXSID FROM {Source.TableName};
";
            try
            {
                DataTable dt = DBHelper.GetDataTable(ConnectionString, strSQL, "SOURCE", null);
                if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                {
                    min = Convert.ToInt64(dt.Rows[0][0]);
                    max = Convert.ToInt64(dt.Rows[0][1]);
                }
            }
            catch (Exception ex)
            {
                // _LastError = ex.Message;
            }
            return (min, max);
        }

        /// <summary>
        /// 取得 Target 資料表的 SID 最大最小值
        /// </summary>
        /// <returns>minSID : 最小的 SID, maxSID : 最大的 SID</returns>
        public (long minSID, long maxSID) GetTargetMinMaxSID()
        {
            long min = long.MaxValue;
            long max = long.MinValue;

            String strSQL = $@"
SELECT MIN({Target.SID}) MINSID, MAX({Target.SID}) MAXSID FROM {Target.TableName};
";
            try
            {
                DataTable dt = DBHelper.GetDataTable(ConnectionString, strSQL, "TARGET", null);
                if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                {
                    min = Convert.ToInt64(dt.Rows[0][0]);
                    max = Convert.ToInt64(dt.Rows[0][1]);
                }
            }
            catch (Exception ex)
            {
                // _LastError = ex.Message;
            }
            return (min, max);
        }

        /// <summary>
        /// 判斷 連線字串、Source、Target 資料設定的正確性
        /// </summary>
        /// <param name="strOut">回傳的錯誤訊息</param>
        /// <returns>設定內容是否正確</returns>
        public Boolean Prepare(out String strOut)
        {
            strOut = "";
            Boolean bOK = true;

            LogToFile = false;
            String strLogFile = LogFile;
            if (strLogFile != null && strLogFile.Length > 0)
            {
                if (File.Exists(strLogFile))
                {
                    try
                    {
                        File.Delete(strLogFile);
                    }
                    catch (Exception ex)
                    { }
                }
                try
                {
                    File.AppendAllText(strLogFile, "");
                    LogToFile = true;
                }
                catch (Exception ex)
                { }
            }
            if (LogToFile)
            {
                strOut = $"輸出處理記錄至 {strLogFile}.";
            }
            else
            {
                strOut = "未指定輸出記錄檔案.";
            }

            if (ConnectionString != null && ConnectionString.Length > 0 &&
                Connection.TableName != null && Connection.TableName.Length > 0 &&
                Source.TableName != null && Source.TableName.Length > 0 &&
                Target.TableName != null && Target.TableName.Length > 0)
            {
                List<String> lstMissingColumns;

                if (bOK)
                {
                    // 檢查來源資料表
                    Boolean bIsOK = IsSourceOK(out lstMissingColumns);
                    if (!bIsOK)
                    {
                        String strMissingColumns = string.Join(",", lstMissingColumns);
                        strOut = $"來源資料表 {Source.TableName} 有欄位不存在 : {strMissingColumns}";
                        bOK = false;
                    }
                }

                if (bOK)
                {
                    // 檢查運算資料表
                    Boolean bIsOK = IsTargetOK(out lstMissingColumns);
                    if (!bIsOK)
                    {
                        String strMissingColumns = string.Join(",", lstMissingColumns);
                        strOut = $"運算資料表 {Source.TableName} 有欄位不存在 : {strMissingColumns}";
                        bOK = false;
                    }
                }
            }
            else
            {
                strOut = $"未指定 連線字串/來源資料表/運算資料表/輸出的資料表";
                bOK = false;
            }

            return bOK;
        }

        /// <summary>
        /// 建立供回寫的 Connection Table, 並檢查設定內容的正確性 
        /// </summary>
        /// <param name="strOut">回傳的錯誤訊息</param>
        /// <returns>空的 Connection 資料表</returns>
        public DataTable CreateEmptyBulkOK(out String strOut)
        {
            strOut = "";

            // 建 BulkCopy 用的空 DataTable
            DataTable dtFcm = DBHelper.CreateDataTable(ConnectionString, Connection.TableName);

            List<String> lstMissingColumns;

            // 檢查輸出的資料表
            Boolean bIsOK = IsConnectionOK(dtFcm, out lstMissingColumns);
            if (!bIsOK)
            {
                String strMissingColumns = string.Join(",", lstMissingColumns);
                strOut = $"輸出的資料表 {Connection.TableName} 有欄位不存在 : {strMissingColumns}";
                dtFcm = null;
            }

            return dtFcm;
        }

        private Boolean IsSourceOK(out List<String> lstMissingColumns)
        {
            lstMissingColumns = new List<String>();
            Boolean bIsOK = false;

            DataTable dt = DBHelper.GetTableSchema(this.ConnectionString, this.Source.TableName);
            Int32 nTable = dt.Columns["TABLE_NAME"].Ordinal;
            Int32 nColumn = dt.Columns["COLUMN_NAME"].Ordinal;

            List<String> Columns = new List<String>();
            foreach (DataRow r in dt.Rows)
            {
                String strTable = Convert.ToString(r[nTable]);
                if (strTable != null && String.Compare(strTable, this.Source.TableName, true) == 0)
                {
                    Columns.Add(Convert.ToString(r[nColumn]));
                }
            }

            //DataTable dt = DBHelper.CreateDataTable(this.ConnectionString, this.Source.TableName);
            if (dt != null && dt.Columns != null && dt.Columns.Count > 0)
            {
                bIsOK = true;
                if (!Columns.Contains(this.Source.SID))
                {
                    if (!lstMissingColumns.Contains(this.Source.SID))
                    {
                        lstMissingColumns.Add(this.Source.SID);
                    }
                    bIsOK = false;
                }
                if (!Columns.Contains(this.Source.Geometry))
                {
                    if (!lstMissingColumns.Contains(this.Source.Geometry))
                    {
                        lstMissingColumns.Add(this.Source.Geometry);
                    }
                    bIsOK = false;
                }
                if (!Columns.Contains(this.Source.Envelope.MinX))
                {
                    if (!lstMissingColumns.Contains(this.Source.Envelope.MinX))
                    {
                        lstMissingColumns.Add(this.Source.Envelope.MinX);
                    }
                    bIsOK = false;
                }
                if (!Columns.Contains(this.Source.Envelope.MaxX))
                {
                    if (!lstMissingColumns.Contains(this.Source.Envelope.MaxX))
                    {
                        lstMissingColumns.Add(this.Source.Envelope.MaxX);
                    }
                    bIsOK = false;
                }
                if (!Columns.Contains(this.Source.Envelope.MinY))
                {
                    if (!lstMissingColumns.Contains(this.Source.Envelope.MinY))
                    {
                        lstMissingColumns.Add(this.Source.Envelope.MinY);
                    }
                    bIsOK = false;
                }
                if (!Columns.Contains(this.Source.Envelope.MaxY))
                {
                    if (!lstMissingColumns.Contains(this.Source.Envelope.MaxY))
                    {
                        lstMissingColumns.Add(this.Source.Envelope.MaxY);
                    }
                    bIsOK = false;
                }
                foreach (String inKey in this.Connection.Mappings.Keys)
                {
                    String strCol = this.Connection.Mappings[inKey];
                    if (strCol.StartsWith("Source.", StringComparison.OrdinalIgnoreCase))
                    {
                        strCol = strCol.Replace("Source.", "", StringComparison.OrdinalIgnoreCase);
                        if (!Columns.Contains(strCol))
                        {
                            if (!lstMissingColumns.Contains(strCol))
                            {
                                lstMissingColumns.Add(strCol);
                            }
                            bIsOK = false;
                        }
                    }
                }
            }
            return bIsOK;
        }

        private Boolean IsTargetOK(out List<String> lstMissingColumns)
        {
            lstMissingColumns = new List<String>();
            Boolean bIsOK = false;

            DataTable dt = DBHelper.GetTableSchema(this.ConnectionString, this.Target.TableName);
            Int32 nTable = dt.Columns["TABLE_NAME"].Ordinal;
            Int32 nColumn = dt.Columns["COLUMN_NAME"].Ordinal;

            List<String> Columns = new List<String>();
            foreach (DataRow r in dt.Rows)
            {
                String strTable = Convert.ToString(r[nTable]);
                if (strTable != null && String.Compare(strTable, this.Target.TableName, true) == 0)
                {
                    Columns.Add(Convert.ToString(r[nColumn]));
                }
            }

            //DataTable dt = DBHelper.CreateDataTable(this.ConnectionString, this.Target.TableName);
            if (dt != null && dt.Columns != null && dt.Columns.Count > 0)
            {
                bIsOK = true;
                if (!Columns.Contains(this.Target.SID))
                {
                    if (!lstMissingColumns.Contains(this.Target.SID))
                    {
                        lstMissingColumns.Add(this.Target.SID);
                    }
                    bIsOK = false;
                }
                if (!Columns.Contains(this.Target.Geometry))
                {
                    if (!lstMissingColumns.Contains(this.Target.Geometry))
                    {
                        lstMissingColumns.Add(this.Target.Geometry);
                    }
                    bIsOK = false;
                }
                if (!Columns.Contains(this.Target.Envelope.MinX))
                {
                    if (!lstMissingColumns.Contains(this.Target.Envelope.MinX))
                    {
                        lstMissingColumns.Add(this.Target.Envelope.MinX);
                    }
                    bIsOK = false;
                }
                if (!Columns.Contains(this.Target.Envelope.MaxX))
                {
                    if (!lstMissingColumns.Contains(this.Target.Envelope.MaxX))
                    {
                        lstMissingColumns.Add(this.Target.Envelope.MaxX);
                    }
                    bIsOK = false;
                }
                if (!Columns.Contains(this.Target.Envelope.MinY))
                {
                    if (!lstMissingColumns.Contains(this.Target.Envelope.MinY))
                    {
                        lstMissingColumns.Add(this.Target.Envelope.MinY);
                    }
                    bIsOK = false;
                }
                if (!Columns.Contains(this.Target.Envelope.MaxY))
                {
                    if (!lstMissingColumns.Contains(this.Target.Envelope.MaxY))
                    {
                        lstMissingColumns.Add(this.Target.Envelope.MaxY);
                    }
                    bIsOK = false;
                }
                foreach (String inKey in this.Connection.Mappings.Keys)
                {
                    String strCol = this.Connection.Mappings[inKey];
                    if (strCol.StartsWith("Target.", StringComparison.OrdinalIgnoreCase))
                    {
                        strCol = strCol.Replace("Target.", "", StringComparison.OrdinalIgnoreCase);
                        if (!Columns.Contains(strCol))
                        {
                            if (!lstMissingColumns.Contains(strCol))
                            {
                                lstMissingColumns.Add(strCol);
                            }
                            bIsOK = false;
                        }
                    }
                }
            }
            return bIsOK;
        }

        private Boolean IsConnectionOK(DataTable dtFcm, out List<String> lstMissingColumns)
        {
            lstMissingColumns = new List<String>();
            Boolean bIsOK = false;
            if (dtFcm != null && dtFcm.Columns != null && dtFcm.Columns.Count > 0)
            {
                bIsOK = true;
                foreach (String inKey in this.Connection.Mappings.Keys)
                {
                    if (!dtFcm.Columns.Contains(inKey))
                    {
                        if (!lstMissingColumns.Contains(inKey))
                        {
                            lstMissingColumns.Add(inKey);
                        }
                        bIsOK = false;
                    }
                }
            }
            return bIsOK;
        }

    }
}
