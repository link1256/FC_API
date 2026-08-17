using System;
using System.Collections.Generic;
using System.Data;

namespace ForestCadastralRatio
{
    /// <summary>
    /// 處理 FM_GEO_DATA 及 FC_GEO_DATA, 找出相交的面積比例及相關聯的屬性 (FCM_CONNECTION)
    /// </summary>
    public class Project
    {
        public static bool RunProject(String strFile, Boolean bLogFileAppendDateTime, long? lMinSID, long? lMaxSID, long? tMinSID, long? tMaxSID)
        {
            bool status = false;

            // 載入要處理的設定內容
            Console.WriteLine($"讀取 {strFile} 的內容...");
            ProjectSetting setting = ProjectSetting.Load(strFile, bLogFileAppendDateTime);

            String strOut = "";

            // 檢查 ConnectionString, Source, Target 設定內容的正確性
            if (!setting.Prepare(out strOut))
            {
                setting.WriteLog(strOut);
                Console.WriteLine(strOut);
                return status;
            }

            // 建立 BulkCopy 用的 DataTable, 並檢查設定內容的正確性
            DataTable dtFcm = setting.CreateEmptyBulkOK(out strOut);
            if (dtFcm == null)
            {
                setting.WriteLog(strOut);
                Console.WriteLine(strOut);
                return status;
            }

            var paramSource = setting.GetSourceMinMaxSID();
            if (paramSource.minSID > paramSource.maxSID)
            {
                strOut = $"取得 {setting.Source.TableName} 的 {setting.Source.SID} 欄位值, 其範圍有誤.";
                Console.WriteLine(strOut);
                setting.WriteLog(strOut);
                return status;
            }

            var rangeTarget = setting.GetTargetMinMaxSID();
            if (rangeTarget.minSID > rangeTarget.maxSID)
            {
                strOut = $"取得 {setting.Target.TableName} 的 {setting.Target.SID} 欄位值, 其範圍有誤.";
                Console.WriteLine(strOut);
                setting.WriteLog(strOut);
                return status;
            }

            Supergeo.Tools.HiResTimer timer = new Supergeo.Tools.HiResTimer();
            Double dCalc = 0.0, dCalcPart = 0.0;
            Double dAddTo = 0.0, dAddToPart = 0.0;
            Double dWriteBatch = 0.0, dWriteBatchPart = 0.0;

            Boolean bFinish = false;

            long minSID = lMinSID == null ? paramSource.minSID : lMinSID.Value;
            long maxSID = lMaxSID == null ? paramSource.maxSID : lMaxSID.Value;
            // 挑選 Source 的判斷式是 > lLastSno
            long lLastSno = minSID - 1;

            long lSrcCount = 0L;
            long lFcmCount = 0L;

            TimeSpan tsAll = new TimeSpan(0);

            strOut = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            Console.WriteLine(strOut);
            setting.WriteLog(strOut);

            strOut = "開始處理";
            Console.WriteLine(strOut);
            setting.WriteLog(strOut);

            Int32 dotTag = 0;
            while (!bFinish)
            {
                DateTime dtStart = DateTime.Now;
                bFinish = true;

                long lFcmPart = 0;

                // 取出接下來尚未處理的 n 筆資料
                String strSQL = $"SELECT {setting.Source.SID} FROM {setting.Source.TableName} WHERE {setting.Source.SID} > @SID ORDER BY {setting.Source.SID}; ";

                List<Dictionary<String, Object>> selectList = new List<Dictionary<String, Object>>();
                Dictionary<String, Object> selectItem = new Dictionary<String, Object>();
                selectItem.Add("@SID", lLastSno);
                selectList.Add(selectItem);

                DataTable dt = DBHelper.GetDataTable(setting.ConnectionString, strSQL, "SOURCE_DATA", selectList.ToArray());
                if (dt.Rows != null && dt.Rows.Count > 0)
                {
                    // 如果還有資料需要處理
                    bFinish = false;

                    dCalcPart = 0.0;
                    dAddToPart = 0.0;
                    dWriteBatchPart = 0.0;

                    Console.Write(".");

                    // 批次 Source 資料的範圍
                    var rangeSource = setting.GetMinMax(dt, setting.Source.SID, minSID, maxSID);
                    // 記錄一下, 最後處理到哪一筆的資料
                    if (rangeSource.maxVal > lLastSno)
                        lLastSno = rangeSource.maxVal;
                    lSrcCount += rangeSource.count;

                    // 第一批 Target 資料的範圍
                    // long lMinTargetSid = rangeTarget.minSID - 1;
                    // long lMaxTargetSid = lMinTargetSid + (setting.TargetCount > 0 ? setting.TargetCount : rangeTarget.maxSID);
                    long lMinTargetSid = tMinSID == null ? (rangeTarget.minSID - 1) : tMinSID.Value;
                    long lMaxTargetSid = tMaxSID == null ? (lMinTargetSid + (setting.TargetCount > 0 ? setting.TargetCount : rangeTarget.maxSID)) : tMaxSID.Value;

                    while (lMinTargetSid < rangeTarget.maxSID)
                    {
                        Int64 counterAtPartialStart = timer.Value;

                        // Console 呈現進度...
                        dotTag = (dotTag + 1) % 4;
                        strOut = (dotTag % 4 == 1 ? "." : (dotTag % 4 == 2 ? "\\" : (dotTag % 4 == 3 ? "-" : "/")));
                        Console.Write("\b" + strOut);

                        // Log 寫出進度.
                        strOut = $" : {setting.Source.TableName}.{setting.Source.SID} = ({rangeSource.minVal}-{rangeSource.maxVal}), {setting.Target.TableName}.{setting.Target.SID} = ({lMinTargetSid}-{lMaxTargetSid})...";
                        setting.WriteLog(strOut, false);

                        try
                        {
                            Int64 counterAtCalcStart = timer.Value;

                            // 計算這一批資料.
                            DataTable dtFcmRatio = Project.GetByRange(setting,
                                rangeSource.minVal, rangeSource.maxVal,
                                lMinTargetSid, lMaxTargetSid);

                            dCalcPart += timer.End(counterAtCalcStart);

                            Int64 counterAtAddToStart = timer.Value;

                            // 過濾資料
                            lFcmPart += Project.Filter(setting, dtFcm, dtFcmRatio);

                            dAddToPart += timer.End(counterAtAddToStart);
                        }
                        catch (Exception ex)
                        { }

                        dCalc += dCalcPart;
                        dAddTo += dAddToPart;

                        Console.Write("\b");
                        Double dPartial = timer.End(counterAtPartialStart);

                        strOut = $"{dPartial:F1} ({dtFcm.Rows.Count})";
                        setting.WriteLog(strOut);

                        if (dtFcm.Rows.Count > 0)
                        {
                            Int64 counterAtWriteStart = timer.Value;

                            // 將這一批資料寫入 Connection Table
                            Int32 nWrite = DBHelper.BulkCopy(setting.ConnectionString, dtFcm, setting.Connection.TableName);
                            dWriteBatchPart = timer.End(counterAtWriteStart);
                            dWriteBatch += dWriteBatchPart;
                            if (nWrite <= 0)
                            {
                                String strMessage = DBHelper.LastError;
                                strOut = $"BulkCopy 失敗, LastSno : {lLastSno} : " + strMessage;
                                Console.WriteLine(strOut);
                                setting.WriteLog(strOut);
                            }

                            dtFcm.Rows.Clear();
                        }

                        // 下一批 Target 資料的範圍
                        lMinTargetSid += (setting.TargetCount > 0 ? setting.TargetCount : rangeTarget.maxSID);
                        lMaxTargetSid = lMinTargetSid + (setting.TargetCount > 0 ? setting.TargetCount : rangeTarget.maxSID);
                    }
                }
                // 過濾後的總量
                lFcmCount += lFcmPart;

                DateTime dtEnd = DateTime.Now;
                TimeSpan tsPart = dtEnd - dtStart;
                tsAll += tsPart;
                String strPart = tsPart.ToString(@"hh\:mm\:ss");
                String strAll = tsAll.ToString(@"hh\:mm\:ss");
                if (!bFinish)
                {
                    strOut = $"已處理 {lSrcCount} ({lFcmPart,8} / {lFcmCount,8}), 時 : {strPart} / {strAll}, 算 : {dCalcPart:F4} / {dCalc:F1}, 填 : {dAddToPart:F4} / {dAddTo:F1}, 寫 : {dWriteBatchPart:F4} / {dWriteBatch:F1}";
                    Console.WriteLine(strOut);
                    setting.WriteLog(strOut);
                }
                if (lLastSno >= maxSID)
                {
                    // 挑選 Source 的判斷式是 > lLastSno, 一旦到達最大數值, 表示已處理完成.
                    bFinish = true;
                }
            }
            strOut = $"處理結束 {tsAll}";
            Console.WriteLine(strOut);
            setting.WriteLog(strOut);

            strOut = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            Console.WriteLine(strOut);
            setting.WriteLog(strOut);

            status = true;

            return status;
        }
        /// <summary>
        /// 由 Source 及 Target 的特定範圍 SID, 計算與其相交地籍 (Target) 的面積比例
        /// </summary>
        /// <param name="setting">處理設定的物件</param>
        /// <param name="minSrcSid">來源資料表 的最小 SID</param>
        /// <param name="maxSrcSid">來源資料表 的最大 SID</param>
        /// <param name="minTgtSid">運算資料表 的最小 SID</param>
        /// <param name="maxTgtSid">運算資料表 的最大 SID</param>
        /// <returns>處理完成 CONNECTION 的 DataTable</returns>
        public static DataTable GetByRange(ProjectSetting setting,
            long minSrcSid, long maxSrcSid,
            long minTgtSid, long maxTgtSid)
        {
            DataTable dt = null;

            String strGeomValid = ".MakeValid()";
            if (setting.IsGeometryValid)
            {
                strGeomValid = "";
            }

            String strPercentage = "";
            if (setting.Connection.Percentage != null && String.Compare("%", setting.Connection.Percentage, true) == 0)
            {
                strPercentage = " * 100";
            }

            String strMappings = "";
            Dictionary<String, String> inners = setting.Connection.Mappings;
            foreach (String key in inners.Keys)
            {
                strMappings += inners[key] + " " + key + ", ";
            }

            String strSQL = $@"
SELECT {strMappings}
T.{setting.Target.Geometry}{strGeomValid}.STIntersection(S.{setting.Source.Geometry}{strGeomValid}).STArea() / T.{setting.Target.Geometry}{strGeomValid}.STArea() {strPercentage} {setting.Connection.RatioColumn} 
FROM {setting.Target.TableName} T, 
(
  -- 選取 Source 一部分資料筆
  SELECT * FROM {setting.Source.TableName}
  WHERE {setting.Source.SID} >= @minSrcSid AND {setting.Source.SID} <= @maxSrcSid
) S
WHERE 
-- 選取 Target 一部分資料筆
T.{setting.Target.SID} > @minTgtSid AND T.{setting.Target.SID} <= @maxTgtSid 
-- 排除完全在範圍外
AND NOT
   (
      T.{setting.Target.Envelope.MinX} > S.{setting.Source.Envelope.MaxX}
   OR T.{setting.Target.Envelope.MaxX} < S.{setting.Source.Envelope.MinX}
   OR T.{setting.Target.Envelope.MinY} > S.{setting.Source.Envelope.MaxY}
   OR T.{setting.Target.Envelope.MaxY} < S.{setting.Source.Envelope.MinY}
   )
-- 兩者有相交
AND T.{setting.Target.Geometry}{strGeomValid}.STIntersects(S.{setting.Source.Geometry}{strGeomValid}) = 1
";

            Dictionary<String, Object> sp = new Dictionary<String, Object>();
            sp.Add("@minSrcSid", minSrcSid);
            sp.Add("@maxSrcSid", maxSrcSid);
            sp.Add("@minTgtSid", minTgtSid);
            sp.Add("@maxTgtSid", maxTgtSid);

            Boolean bGot = false;
            Int32 nTried = 0;
            while (!bGot && nTried <= 3)
            {
                try
                {
                    dt = DBHelper.GetDataTable(setting.ConnectionString, strSQL, "CONNECTION", sp);
                    if (dt != null)
                    {
                        bGot = true;
                    }
                    else
                    {
                        nTried++;
                    }
                }
                catch (Exception ex)
                {
                    // _LastError = ex.Message;
                }
            }

            return dt;
        }

        /// <summary>
        /// 過濾資料筆的內容, 將符合條件的資料加入 BulkCopy 用的資料表
        /// </summary>
        /// <param name="setting">處理設定的物件</param>
        /// <param name="dtFcm">BulkCopy 用的 DataTable</param>
        /// <param name="dtFcmRatio">計算完成的 DataTable</param>
        /// <returns>過濾後, 符合條件的資料筆數</returns>
        public static long Filter(ProjectSetting setting, DataTable dtFcm, DataTable dtFcmRatio)
        {
            long lFcmPart = 0;
            if (dtFcmRatio != null && dtFcmRatio.Rows != null && dtFcmRatio.Rows.Count > 0)
            {
                // 面積比例的設定及欄位 Ordinal
                Double dGreater = !Double.IsNaN(setting.Connection.Greater) ? setting.Connection.Greater : 0.0;
                Int32 nRatioColOrdinal = dtFcmRatio.Columns[setting.Connection.RatioColumn].Ordinal;

                foreach (DataRow row in dtFcmRatio.Rows)
                {
                    Double dRatio = Convert.ToDouble(row[nRatioColOrdinal]);
                    if ((dGreater >= 0.5 && dRatio >= dGreater) || (dGreater == 0.0 && dRatio >= 0.5))
                    {
                        lFcmPart++;
                        AddTo(dtFcm, row);
                    }
                }
            }
            return lFcmPart;
        }

        /// <summary>
        /// 將處理結果的 DataRow 新增至 DataTable 的 DataRow
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <param name="table"></param>
        /// <param name="row"></param>
        /// <param name="strPostfix"></param>
        /// <returns></returns>
        private static DataRow AddTo(DataTable table, DataRow srcRow = null)
        {
            DataRow row = null;
            if (table != null && srcRow != null)
            {
                row = table.NewRow();

                DataColumnCollection srcCols = srcRow.Table.Columns;
                DataColumnCollection tgtCols = table.Columns;

                foreach (DataColumn col in tgtCols)
                {
                    if (srcCols.Contains(col.ColumnName))
                    {
                        row[col] = srcRow[col.ColumnName];
                    }
                    else
                    {
                        row[col] = DBNull.Value;
                    }
                }
                table.Rows.Add(row);
            }

            return row;
        }

    }
}
