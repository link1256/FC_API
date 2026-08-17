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
using System.Text.RegularExpressions;

namespace Cadastral.Dao.ChangeEvent
{
    public class ChangeEventDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ChangeEventDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public class Filedata
        {
            public DataTable table { get; set; }
            public bool filecolerror { get; set; }
            public List<string> erroritems { get; set; }
        }

        public List<ChangeEventModel.ContainerTable> GetContainerTable(ChangeEventModel.PostQueryContainer _postData)
        {
            List<ChangeEventModel.ContainerTable> data = new List<ChangeEventModel.ContainerTable>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_FORESTRY_LIST].*,  [US_ACCOUNT].[USER_NAME], [FM_C_DIST].[NAME] as deptName
                    FROM [FMT_FORESTRY_LIST]
                    INNER JOIN [US_ACCOUNT] on [US_ACCOUNT].[SID]=[FMT_FORESTRY_LIST].[CREATE_USERID]
                    LEFT JOIN [FM_C_DIST] on [FM_C_DIST].[DID]=[FMT_FORESTRY_LIST].[DID]
                    WHERE 1=1 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                string addwhere = "";
                if (_postData.Year != null)
                {
                    addwhere += " AND (SUBSTRING([UID], 1, 3) = @YEAR) ";
                    p.Add(new SqlParameter("@YEAR", _postData.Year));
                }
                if (_postData.Uid != null)
                {
                    addwhere += " AND ([UID] = @UID) ";
                    p.Add(new SqlParameter("@UID", _postData.Uid));
                }
                if (_postData.KeyWord != null)
                {
                    addwhere += " AND ([TITLE] LIKE '%' + @KEYWORD + '%') ";
                    p.Add(new SqlParameter("@KEYWORD", _postData.KeyWord));
                }
                if (_postData.Status != null)
                {
                    addwhere += " AND ([CHECK_STATUS] = @STATUS) ";
                    p.Add(new SqlParameter("@STATUS", _postData.Status));
                }

                strSQL += addwhere;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ChangeEventModel.ContainerTable tmp = new ChangeEventModel.ContainerTable();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Uid = r["UID"].ToString();
                    tmp.Title = r["TITLE"].ToString();
                    tmp.UserName = r["USER_NAME"].ToString();
                    tmp.UpdateTime = r["UPDATETIME"].ToString();
                    tmp.DeptName = r["deptName"].ToString();

                    bool add = false;
                    if (_postData.Did == "" || _postData.Did == "00")
                        add = true;
                    else if (_postData.Did == r["DID"].ToString())
                        add = true;

                    if (add == true)
                        data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public ChangeEventModel.ChangeEventInfo GetTargetChangeEventInfo(ChangeEventModel.PostFind _post)
        {
            ChangeEventModel.ChangeEventInfo data = new ChangeEventModel.ChangeEventInfo();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT fmt.*, cr.[USER_NAME] as CreateName, up.[USER_NAME] as UpdateName, ch.[USER_NAME] as CheckName, fmt.[C_DIST_DID] as DistName, cel.[USER_NAME] as CancelName, ds.[NAME] as deptName
                    FROM [FMT_FORESTRY_LIST] as fmt
                    LEFT JOIN [US_ACCOUNT] as cr on cr.[SID] = fmt.[CREATE_USERID] 
                    LEFT JOIN [US_ACCOUNT] as up on up.[SID] = fmt.[UPDATE_USERID]
                    LEFT JOIN [US_ACCOUNT] as ch on ch.[SID] = fmt.[CHECK_USERID]
                    LEFT JOIN [US_ACCOUNT] as cel on cel.[SID] = fmt.[CANCEL_USERID]
                    LEFT JOIN [FM_C_DIST] as ds on ds.[DID] = fmt.[DID]
                    WHERE fmt.[SID]=@UID;
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@UID", _post.Uid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    data.Uid = r["UID"].ToString();
                    data.CreateUserName = r["CreateName"].ToString();
                    data.CreateTime = r["CREATETIME"].ToString();
                    data.DistName = r["DistName"].ToString();
                    data.Title = r["TITLE"].ToString();
                    data.UpdateUserName = r["UpdateName"].ToString();
                    data.UpdateTime = r["UPDATETIME"].ToString();
                    data.Sent = r["CHECK_STATUS"].ToString();
                    data.ChangeType = r["CHANGE_TYPE"].ToString();
                    data.ChangeTypeSub = r["CHANGE_TYPE_SUB"].ToString();
                    data.CheckUserName = r["CheckName"].ToString();
                    data.CheckTime = r["CHECKTIME"].ToString();
                    data.Fnumber = r["FARM_NO"].ToString();
                    data.Fdate = r["FARMTIME"].ToString();
                    data.Snumber = r["FOREST_NO"].ToString();
                    data.Sdate = r["FORESTTIME"].ToString();
                    data.CancelUserName = r["CancelName"].ToString();
                    data.CancelTime = r["CANCELTIME"].ToString();
                    data.CancelNote = r["CANCEL_NOTE"].ToString();
                    data.DeptName = r["deptName"].ToString();

                    // 取得對應的檔案資料
                    string fSQL = string.Empty;
                    fSQL = string.Format(@"
                        SELECT * FROM [FMT_FORESTRY_FILE]
                        WHERE [LIST_ID]=@UID;
                    ");

                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@UID", r["SID"].ToString()));

                    DataTable dt2 = baseDao.getDataTable(fSQL, p2.ToArray());

                    List<ChangeEventModel.File> files = new List<ChangeEventModel.File>();
                    foreach (DataRow r2 in dt2.Rows)
                    {
                        ChangeEventModel.File f = new ChangeEventModel.File();
                        f.FilePath = r2["PATH"].ToString();
                        f.Filename = r2["FILENAME"].ToString();
                        f.Savename = r2["SAVENAME"].ToString();
                        f.FileId = r2["SID"].ToString();

                        files.Add(f);
                    }
                    data.Files = files;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public String InsertContainer(ChangeEventModel.PostInsertNewChangeInfo _postData)
        {
            String targetSid;

            try
            {
                //取得當天數量+1 作為新的一筆的流水號
                string tSQL = string.Format(@"
                    SELECT (COUNT(SID) + 1) as maxnum FROM FMT_FORESTRY_LIST WHERE [CREATETIME] >= @STARTDATE AND [CREATETIME] <= @ENDDATE 
                ");

                DateTime stime = Convert.ToDateTime(_postData.CreateTime2); //起始時間
                DateTime etime = Convert.ToDateTime(_postData.CreateTime2).AddDays(1); //起始時間

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("STARTDATE", stime));
                p.Add(new SqlParameter("ENDDATE", etime));

                DataTable dt = baseDao.getDataTable(tSQL, p.ToArray());
                targetSid = dt.Rows[0]["maxnum"].ToString();
                if (targetSid == "") targetSid = "1";

                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO [FMT_FORESTRY_LIST]
                    (
                        [UID], [DID], [TITLE], [CREATE_USERID], [CREATETIME], [CHANGE_TYPE], [CHANGE_TYPE_SUB], [C_DIST_DID], [UPDATE_USERID], [UPDATETIME]
                        ,[CHECK_USERID], [CHECKTIME], [CHECK_STATUS]
                    )
                    VALUES
                    (
                        @UID, @DID, @TITLE, @CREATE_USERID, @CREATETIME, @CHANGE_TYPE, @CHANGE_TYPE_SUB, @C_DIST_DID, @UPDATE_USERID, GETDATE()
                        , null, null, 0
                    )
                ");

                // 組合UID
                String UID = "";
                String CDateString = _postData.CreateTime;
                String[] sp1 = CDateString.Split(" ");

                if (sp1.Length > 1)
                {
                    String[] sp2 = sp1[0].Split("/");
                    if (sp2.Length > 2)
                    {
                        String ty = (Int32.Parse(sp2[0]) - 1911).ToString(); //年份轉成民國年
                        UID = ty + sp2[1] + sp2[2] + targetSid.PadLeft(3, '0'); //民國年月日 + SID三位(沒滿補0)
                    }
                }

                if (UID.Length == 10) // UID必須滿足才能正常處理進資料庫
                {
                    List<SqlParameter> p2 = new List<SqlParameter>();

                    p2.Add(new SqlParameter("@UID", UID));
                    p2.Add(new SqlParameter("@DID", _postData.Did));
                    p2.Add(new SqlParameter("@TITLE", _postData.Title));
                    p2.Add(new SqlParameter("@CREATE_USERID", _postData.CreateUserId));
                    p2.Add(new SqlParameter("@CREATETIME", Convert.ToDateTime(_postData.CreateTime)));
                    p2.Add(new SqlParameter("@CHANGE_TYPE", _postData.ChangeType));
                    p2.Add(new SqlParameter("@CHANGE_TYPE_SUB", _postData.ChangeTypeSub));
                    p2.Add(new SqlParameter("@C_DIST_DID", _postData.Deptid));
                    p2.Add(new SqlParameter("@UPDATE_USERID", _postData.CreateUserId));

                    int t = baseDao.getExecuteNonQuery(strSQL, p2.ToArray());
                    if (t != 1) targetSid = "-1";

                    tSQL = string.Format(@"
                        SELECT MAX(SID) as maxnum FROM FMT_FORESTRY_LIST 
                    ");

                    List<SqlParameter> p3 = new List<SqlParameter>();
                    DataTable dt2 = baseDao.getDataTable(tSQL, p3.ToArray());
                    targetSid = dt2.Rows[0]["maxnum"].ToString();
                    if (targetSid == "") targetSid = "1";
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
                targetSid = "-1";
            }

            return targetSid;
        }
        public bool SaveChangeEventFiles(string UID, IFormFileCollection files, string out_path)
        {
            bool status = false;
            out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];

            try
            {
                string targetSid;
                string tSQL = string.Format(@"
                    SELECT SID FROM FMT_FORESTRY_LIST WHERE [SID]=@UID
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("UID", UID));

                DataTable dt = baseDao.getDataTable(tSQL, p.ToArray());

                if (dt.Rows.Count > 0) //必須有找Sid
                {
                    targetSid = dt.Rows[0]["SID"].ToString();

                    String strSQL = @"
                        INSERT INTO [FMT_FORESTRY_FILE] 
                        (
                            [LIST_ID], [FILENAME], [SAVENAME], [PATH], [UPLOADTIME] 
                        )
                        VALUES 
                        (
                            @CONTAINER_ID, @FILENAME, @SAVENAME, @PATH, GETDATE()
                        );
                    ";

                    List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                    int idx = 0;

                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            Dictionary<String, Object> param = new Dictionary<String, Object>();

                            string ftype = Path.GetExtension(file.FileName);
                            if (ftype == ".zip" || ftype == ".doc" || ftype == ".docx" || ftype == ".odt" || ftype == ".pdf" || ftype == ".jpg" || ftype == ".png")
                            {
                                string in_path = $"Files\\Temp\\";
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

                                string extension = System.IO.Path.GetExtension(filename);
                                string myUniqueFileName = string.Format(@"{0}" + extension, Guid.NewGuid());

                                param.Add("@CONTAINER_ID", targetSid);
                                param.Add("@FILENAME", filename);
                                param.Add("@SAVENAME", myUniqueFileName);
                                param.Add("@PATH", path);

                                paramList.Add(param);

                                if ((idx != 0 && idx % 100 == 0) || (idx + 1) == files.Count)
                                {
                                    baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                                    paramList = new List<Dictionary<String, Object>>();
                                }

                                using (var stream = new FileStream(Path.Combine(path, myUniqueFileName), FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                };
                            }

                            idx++;
                        }
                    }
                    status = true;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool UpdateContainer(ChangeEventModel.PostEditChangeInfo _postData)
        {
            bool state = false;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [FMT_FORESTRY_LIST]
                    SET [TITLE]=@TITLE, [C_DIST_DID]=@DEP, [CHANGE_TYPE]=@CHANGE_TYPE, [CHANGE_TYPE_SUB]=@CHANGE_TYPE_SUB, [UPDATE_USERID]=@UPDATE_USERID, [UPDATETIME]=GETDATE()
                    WHERE [SID]=@UID
                ");

                List<SqlParameter> p2 = new List<SqlParameter>();
                p2.Add(new SqlParameter("@UID", _postData.UpdataUid));
                p2.Add(new SqlParameter("@TITLE", _postData.Title));
                p2.Add(new SqlParameter("@DEP", _postData.Dep));
                p2.Add(new SqlParameter("@CHANGE_TYPE", _postData.ChangeType));
                p2.Add(new SqlParameter("@CHANGE_TYPE_SUB", _postData.ChangeTypeSub));
                p2.Add(new SqlParameter("@UPDATE_USERID", _postData.UpdateUserId));
                // p2.Add(new SqlParameter("@FARM_NO", _postData.Fnumber));
                // p2.Add(new SqlParameter("@FARMTIME", _postData.Fdate));
                // p2.Add(new SqlParameter("@FOREST_NO", _postData.Snumber));
                // p2.Add(new SqlParameter("@FORESTTIME", _postData.Sdate));

                int t = baseDao.getExecuteNonQuery(strSQL, p2.ToArray());

                if (t == 1) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return state;
        }
        public bool SaveUpdateChangeEventFiles(ChangeEventModel.PostEditChangeInfo _postData, String _path)
        {
            bool state = false;

            try
            {
                string out_path = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ShpFolderPath")["Path"];
                // 有要新增的 新檔案
                string targetSid;
                string tSQL = string.Format(@"
                    SELECT SID FROM FMT_FORESTRY_LIST WHERE SID=@UID
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("UID", _postData.UpdataUid));

                DataTable dt = baseDao.getDataTable(tSQL, p.ToArray());

                if (dt.Rows.Count > 0 && _postData.files != null) //必須有找Sid
                {
                    targetSid = dt.Rows[0]["SID"].ToString();

                    String strSQL = @"
                        INSERT INTO [FMT_FORESTRY_FILE]
                        (
                            [LIST_ID], [FILENAME], [SAVENAME], [PATH], [UPLOADTIME]
                        )
                        VALUES
                        (
                            @CONTAINER_ID, @FILENAME, @SAVENAME, @PATH, GETDATE()
                        );
                    ";

                    List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                    int idx = 0;

                    foreach (var file in _postData.files)
                    {
                        if (file.Length > 0)
                        {
                            Dictionary<String, Object> param = new Dictionary<String, Object>();

                            string ftype = Path.GetExtension(file.FileName);
                            if (ftype == ".zip" || ftype == ".doc" || ftype == ".docx" || ftype == ".odt" || ftype == ".pdf" || ftype == ".jpg" || ftype == ".png")
                            {
                                string in_path = $"Files\\Temp\\";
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

                                string extension = System.IO.Path.GetExtension(filename);
                                string myUniqueFileName = string.Format(@"{0}" + extension, Guid.NewGuid());

                                param.Add("@CONTAINER_ID", targetSid);
                                param.Add("@FILENAME", filename);
                                param.Add("@SAVENAME", myUniqueFileName);
                                param.Add("@PATH", path);

                                paramList.Add(param);

                                if ((idx != 0 && idx % 100 == 0) || (idx + 1) == _postData.files.Count)
                                {
                                    baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                                    paramList = new List<Dictionary<String, Object>>();
                                }

                                using (var stream = new FileStream(Path.Combine(path, myUniqueFileName), FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                };
                            }

                            idx++;
                        }
                    }
                }
                // 有要刪除的檔案
                if (_postData.deletefiles != null)
                {
                    if (_postData.deletefiles[0] != null)
                    {
                        string[] sp = _postData.deletefiles[0].Split(',');
                        String strSQL = @"
                            DELETE FROM [FMT_FORESTRY_FILE]
                            WHERE [SID]=@SID
                        ";
                        List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                        int idx = 0;
                        foreach (var r in sp)
                        {
                            Dictionary<String, Object> param = new Dictionary<String, Object>();

                            param.Add("@SID", r);
                            paramList.Add(param);

                            if ((idx != 0 && idx % 100 == 0) || (idx + 1) == _postData.deletefiles.Count)
                            {
                                baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                                paramList = new List<Dictionary<String, Object>>();
                            }
                        }
                    }
                }

                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return state;
        }
        public bool DeleteChangeEventInfo(ChangeEventModel.PostEditChangeInfo _postData)
        {
            bool state = false;

            try
            {
                string strSQL = string.Empty;

                // 刪除所有相關的
                strSQL = string.Format(@"
                    DELETE FROM [FMT_FORESTRY_FILE]
                    WHERE [LIST_ID]=(SELECT TOP 1 [SID] FROM [FMT_FORESTRY_LIST] WHERE [LIST_ID]=@UID);
                    DELETE FROM [FMT_FORESTRY_OTHERLAND_GEO]
                    WHERE [OTHER_ID]=(SELECT TOP 1 [SID] FROM [FMT_FORESTRY_OTHERLAND] WHERE [LIST_ID]=@UID);
                    DELETE FROM [FMT_FORESTRY_OTHERLAND] 
                    WHERE [LIST_ID]=@UID;
                    DELETE FROM [FMT_FORESTRY_LIST]
                    WHERE [SID]=@UID;
                ");

                List<SqlParameter> p2 = new List<SqlParameter>();
                p2.Add(new SqlParameter("@UID", _postData.UpdataUid));

                int t = baseDao.getExecuteNonQuery(strSQL, p2.ToArray());

                if (t > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return state;
        }
        public bool SentChangeEventInfo(ChangeEventModel.PostEditChangeInfo _postData)
        {
            bool state = false;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [FMT_FORESTRY_LIST]
                    SET [CHECK_STATUS] = 1
                    WHERE [SID]=@UID
                ");

                List<SqlParameter> p2 = new List<SqlParameter>();
                p2.Add(new SqlParameter("@UID", _postData.UpdataUid));

                int t = baseDao.getExecuteNonQuery(strSQL, p2.ToArray());

                if (t == 1) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return state;
        }
        public List<ChangeEventModel.ChangeForestData> GetChangeForestData(ChangeEventModel.PostGetChangeForestData _postData)
        {
            List<ChangeEventModel.ChangeForestData> data = new List<ChangeEventModel.ChangeForestData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FM_FORESTRY_DATA].*, [FM_C_WKNG].NAME as WeildName, [FM_C_DIST].[NAME] as DistName, [FM_GEO_DATA].[SHAPE97].STAsText() as WKT 
                    FROM [FM_FORESTRY_DATA] 
                    LEFT JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID] = 1 AND [FM_GEO_DATA].[FM_ID] = [FM_FORESTRY_DATA].[SID] 
                    LEFT JOIN [FM_C_WKNG] on [FM_C_WKNG].WID = [FM_FORESTRY_DATA].WKNG AND [FM_C_WKNG].DIST = [FM_FORESTRY_DATA].DIST 
                    LEFT JOIN [FM_C_DIST] on [FM_C_DIST].DID = [FM_FORESTRY_DATA].DIST 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                string whereSQL = string.Empty;
                if (_postData.Dist != null) //條件管理處編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    whereSQL += " [FM_FORESTRY_DATA].[DIST] = @DIST ";

                    p.Add(new SqlParameter("@DIST", _postData.Dist));
                }
                if (_postData.Wid != null) //條件事業區編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    else whereSQL += " AND ";
                    whereSQL += " [FM_FORESTRY_DATA].[WKNG] = @WKNG ";

                    p.Add(new SqlParameter("@WKNG", _postData.Wid));
                }
                if (_postData.Revision != null) //修訂提示
                {
                }

                strSQL += whereSQL;
                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ChangeEventModel.ChangeForestData tmp = new ChangeEventModel.ChangeForestData();
                    tmp.Sid = r["SID"].ToString();
                    tmp.DistName = r["DistName"].ToString();
                    tmp.WeildName = r["WeildName"].ToString();
                    tmp.Cmpt = r["CMPT"].ToString();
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
        public List<ChangeEventModel.ChangeProtectionData> GetChangeProtectionData(ChangeEventModel.PostGetChangeProtectionData _postData)
        {
            List<ChangeEventModel.ChangeProtectionData> data = new List<ChangeEventModel.ChangeProtectionData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FM_PROTECTION_DATA].*, [FM_C_DIST].NAME as DistName, FM_C_PFTYPE.NAME as PfName, [FM_GEO_DATA].[SHAPE97].STAsText() as WKT 
                        FROM [FM_PROTECTION_DATA]
                        LEFT JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID] = 2 AND [FM_GEO_DATA].[FM_ID] = [FM_PROTECTION_DATA].[SID] 
                        LEFT JOIN [FM_C_PFTYPE] on [FM_C_PFTYPE].PID = [FM_PROTECTION_DATA].PFTYPE 
                        LEFT JOIN [FM_C_DIST] on [FM_C_DIST].DID = [FM_PROTECTION_DATA].DIST 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                string whereSQL = string.Empty;
                if (_postData.Dist != null) //條件管理處編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    whereSQL += " [FM_PROTECTION_DATA].[DIST] = @DIST ";

                    p.Add(new SqlParameter("@DIST", _postData.Dist));
                }
                if (_postData.Pfid != null) //條件保安林編號
                {
                    if (whereSQL == "") whereSQL += " WHERE ";
                    else whereSQL += " AND ";
                    whereSQL += " [FM_PROTECTION_DATA].[PF_ID] = @PF_ID ";

                    p.Add(new SqlParameter("@PF_ID", _postData.Pfid));
                }
                if (_postData.Revision != null) //修訂提示
                {
                }

                strSQL += whereSQL;
                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ChangeEventModel.ChangeProtectionData tmp = new ChangeEventModel.ChangeProtectionData();
                    tmp.Sid = r["SID"].ToString();
                    tmp.DistName = r["DistName"].ToString();
                    tmp.Pfid = r["PF_ID"].ToString();
                    tmp.PfName = r["PfName"].ToString();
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
        public List<ChangeEventModel.DistListData> GetDistList()
        {
            List<ChangeEventModel.DistListData> data = new List<ChangeEventModel.DistListData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * 
                    FROM [FM_C_DIST]
                ");

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    ChangeEventModel.DistListData tmp = new ChangeEventModel.DistListData();
                    tmp.DistId = r["DID"].ToString();
                    tmp.DistName = r["NAME"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<ChangeEventModel.WkngListData> GetWkngList()
        {
            List<ChangeEventModel.WkngListData> data = new List<ChangeEventModel.WkngListData>();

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
                    ChangeEventModel.WkngListData tmp = new ChangeEventModel.WkngListData();
                    tmp.DistId = r["DIST"].ToString();
                    tmp.WkngName = r["NAME"].ToString();
                    tmp.Wid = r["WID"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<ChangeEventModel.PfidListData> GetPfidList()
        {
            List<ChangeEventModel.PfidListData> data = new List<ChangeEventModel.PfidListData>();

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
                    ChangeEventModel.PfidListData tmp = new ChangeEventModel.PfidListData();
                    tmp.DistId = r["DIST"].ToString();
                    tmp.Pfid = r["PF_ID"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public ChangeEventModel.ForestData GetEditForestData(ChangeEventModel.PostEditDataFind _postData)
        {
            ChangeEventModel.ForestData data = new ChangeEventModel.ForestData();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT ffd.*,  fcd.[Name] as DistName, fcw.[NAME] as WeildName, fgd.[SHAPE84].STAsText() as WKT, fgd.[SHAPE97].STAsText() as WKT97 
                    FROM [FM_FORESTRY_DATA] as ffd 
                    LEFT JOIN [FM_C_DIST] as fcd on fcd.[DID] = ffd.[DIST] 
                    LEFT JOIN [FM_C_WKNG] as fcw on fcw.[DIST] = ffd.[DIST] AND fcw.[WID] = ffd.[WKNG] 
                    LEFT JOIN [FM_GEO_DATA] as fgd on fgd.[FM_ID] = ffd.[SID] AND fgd.TYPE_ID = 1 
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
                    data.Wkng = r["WKNG"].ToString();
                    data.WeildName = r["WeildName"].ToString();
                    data.Cmpt = r["CMPT"].ToString();
                    data.Area_ha = r["AREA_HA"].ToString();
                    data.Edition = r["EDITION"].ToString();
                    data.Wkt = r["WKT"].ToString();
                    data.Wkt97 = r["WKT97"].ToString();
                    data.UpdateTime = r["UPDATETIME"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public ChangeEventModel.ProtectionData GetEditProtectionData(ChangeEventModel.PostEditDataFind _postData)
        {
            ChangeEventModel.ProtectionData data = new ChangeEventModel.ProtectionData();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT fpd.*,  fcd.[Name] as DistName, fcp.NAME as PfName, fgd.[SHAPE84].STAsText() as WKT, fgd.[SHAPE97].STAsText() as WKT97 
                        FROM [FM_PROTECTION_DATA] as fpd 
                        LEFT JOIN [FM_C_DIST] as fcd on fcd.[DID] = fpd.[DIST] 
                        LEFT JOIN [FM_C_PFTYPE] as fcp on fcp.[PID] = fpd.[PFTYPE] 
                        LEFT JOIN [FM_GEO_DATA] as fgd on fgd.[FM_ID] = fpd.[SID] AND fgd.TYPE_ID = 2 
                    WHERE fpd.[SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.id));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    data.Sid = r["SID"].ToString();
                    data.Dist = r["Dist"].ToString();
                    data.DistName = r["DistName"].ToString();
                    data.PfType = r["PFTYPE"].ToString();
                    data.PfName = r["PfName"].ToString();
                    data.Pfid = r["PF_ID"].ToString();
                    data.Area_ha = r["AREA_HA"].ToString();
                    data.Edition = r["EDITION"].ToString();
                    data.Wkt = r["WKT"].ToString();
                    data.Wkt97 = r["WKT97"].ToString();
                    data.UpdateTime = r["UPDATETIME"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        // 新增異動圖資
        public bool InsertNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            bool status = false;

            if (_postData.TypeId == null) return status;

            try
            {
                if (_postData.TypeId == "1") // FM_FORESTRY_DATA 事業林
                {
                    string tSQL = @"
                        INSERT INTO [FM_FORESTRY_DATA]
                        (
                            [WKNG], [CMPT], [DIST], [AREA_HA], [EDITION], [UPDATETIME], [FMT_ID_CREATE]
                        )
                        VALUES
                        (
                            @WKNG, @CMPT, @DIST, @AREA_HA, @EDITION, GETDATE(), @FMT_ID_CREATE
                        )
                    ";

                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@WKNG", _postData.Wkng == null ? (object)DBNull.Value : _postData.Wkng));
                    p2.Add(new SqlParameter("@CMPT", _postData.Cmpt == null ? (object)DBNull.Value : _postData.Cmpt));
                    p2.Add(new SqlParameter("@DIST", _postData.Dist == null ? (object)DBNull.Value : _postData.Dist));
                    p2.Add(new SqlParameter("@AREA_HA", _postData.Area_ha == null ? (object)DBNull.Value : _postData.Area_ha));
                    p2.Add(new SqlParameter("@EDITION", _postData.Edition == null ? (object)DBNull.Value : _postData.Edition));
                    p2.Add(new SqlParameter("@FMT_ID_CREATE", _postData.FmtId));

                    int g = baseDao.getExecuteNonQuery(tSQL, p2.ToArray());

                    // FMT_RELATION
                    string strSQL = @"
                        INSERT INTO [FMT_RELATION] 
                        (
                            [FMT_ID], [TYPE_ID], [NEW_FM_ID], [EDITTYPE]
                        )
                        VALUES
                        (
                            @FMT_ID, @TYPE_ID, (SELECT MAX([SID]) FROM [FM_FORESTRY_DATA]), @EDITTYPE
                        )
                    ";

                    List<SqlParameter> p = new List<SqlParameter>();

                    p.Add(new SqlParameter("@FMT_ID", _postData.FmtId));
                    p.Add(new SqlParameter("@TYPE_ID", _postData.TypeId));
                    p.Add(new SqlParameter("@EDITTYPE", 1));

                    int n = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                }
                else if (_postData.TypeId == "2") // FM_PROTECTION_DATA 保安林
                {
                    string nSQL = @"
                        INSERT INTO [FM_PROTECTION_DATA]
                        (
                            [PF_ID], [PFTYPE], [DIST], [AREA_HA], [EDITION], [UPDATETIME], [FMT_ID_CREATE]
                        )
                        VALUES
                        (
                            @PF_ID, @PFTYPE, @DIST, @AREA_HA, @EDITION, GETDATE(), @FMT_ID_CREATE
                        )
                    ";

                    List<SqlParameter> p3 = new List<SqlParameter>();
                    p3.Add(new SqlParameter("@PF_ID", _postData.Pfid == null ? (object)DBNull.Value : _postData.Pfid));
                    p3.Add(new SqlParameter("@PFTYPE", _postData.Pftype == null ? (object)DBNull.Value : _postData.Pftype));
                    p3.Add(new SqlParameter("@DIST", _postData.Dist == null ? (object)DBNull.Value : _postData.Dist));
                    p3.Add(new SqlParameter("@AREA_HA", _postData.Area_ha == null ? (object)DBNull.Value : _postData.Area_ha));
                    p3.Add(new SqlParameter("@EDITION", _postData.Edition == null ? (object)DBNull.Value : _postData.Edition));
                    p3.Add(new SqlParameter("@FMT_ID_CREATE", _postData.FmtId));

                    int g = baseDao.getExecuteNonQuery(nSQL, p3.ToArray());

                    // FMT_RELATION
                    string strSQL = @"
                        INSERT INTO [FMT_RELATION] 
                        (
                            [FMT_ID], [TYPE_ID], [NEW_FM_ID], [EDITTYPE]
                        )
                        VALUES
                        (
                            @FMT_ID, @TYPE_ID, (SELECT MAX([SID]) FROM [FM_PROTECTION_DATA]), @EDITTYPE
                        )
                    ";

                    List<SqlParameter> p = new List<SqlParameter>();

                    p.Add(new SqlParameter("@FMT_ID", _postData.FmtId));
                    p.Add(new SqlParameter("@TYPE_ID", _postData.TypeId));
                    p.Add(new SqlParameter("@EDITTYPE", 1));

                    int n = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                }

                // FM_GEO_DATA
                string gSQL = string.Empty;

                if (_postData.TypeId == "1")
                {
                    gSQL += @"
                        INSERT INTO [FM_GEO_DATA]
                        (
                            [TYPE_ID], [FM_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], 
                            [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                        )
                        VALUES
                        (
                            1, (SELECT MAX([SID]) FROM FM_FORESTRY_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, GETDATE(), null, @XMIN84, 
                            @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                        )
                    ";
                }
                else if (_postData.TypeId == "2")
                {
                    gSQL += @"
                        INSERT INTO [FM_GEO_DATA]
                        (
                            [TYPE_ID], [FM_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], 
                            [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                        )
                        VALUES
                        (
                            2, (SELECT MAX([SID]) FROM FM_PROTECTION_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, GETDATE(), null, @XMIN84, 
                            @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                        )
                    ";
                }

                GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                WKTReader wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                Geometry geometry = wktReader.Read(_postData.Wkt); //讀進來3826
                geometry.SRID = 3826;

                Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(geometry);

                List<SqlParameter> param = new List<SqlParameter>();
                param.Add(new SqlParameter("@EPSG", "3826"));
                param.Add(new SqlParameter("@SHAPE84", wgs84.AsText().Replace("Z", "")));
                param.Add(new SqlParameter("@SHAPE97", geometry.AsText().Replace("Z", "")));

                param.Add(new SqlParameter("@XMIN84", wgs84.EnvelopeInternal.MinX));
                param.Add(new SqlParameter("@XMAX84", wgs84.EnvelopeInternal.MaxX));
                param.Add(new SqlParameter("@YMIN84", wgs84.EnvelopeInternal.MinY));
                param.Add(new SqlParameter("@YMAX84", wgs84.EnvelopeInternal.MaxY));

                param.Add(new SqlParameter("@XMIN97", geometry.EnvelopeInternal.MinX));
                param.Add(new SqlParameter("@XMAX97", geometry.EnvelopeInternal.MaxX));
                param.Add(new SqlParameter("@YMIN97", geometry.EnvelopeInternal.MinY));
                param.Add(new SqlParameter("@YMAX97", geometry.EnvelopeInternal.MaxY));

                int nf = baseDao.getExecuteNonQuery(gSQL, param.ToArray());

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        // 編輯異動圖資
        public bool EditNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            bool status = false;

            if (_postData.TypeId == null) return status;

            try
            {
                if (_postData.TypeId == "1") // FM_FORESTRY_DATA 事業林
                {
                    string tSQL = @"
                        INSERT INTO [FM_FORESTRY_DATA]
                        (
                            [WKNG], [CMPT], [DIST], [AREA_HA], [EDITION], [UPDATETIME], [FMT_ID_CREATE]
                        )
                        VALUES
                        (
                            @WKNG, @CMPT, @DIST, @AREA_HA, @EDITION, GETDATE(), @FMT_ID_CREATE
                        )
                    ";

                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@WKNG", _postData.Wkng == null ? (object)DBNull.Value : _postData.Wkng));
                    p2.Add(new SqlParameter("@CMPT", _postData.Cmpt == null ? (object)DBNull.Value : _postData.Cmpt));
                    p2.Add(new SqlParameter("@DIST", _postData.Dist == null ? (object)DBNull.Value : _postData.Dist));
                    p2.Add(new SqlParameter("@AREA_HA", _postData.Area_ha == null ? (object)DBNull.Value : _postData.Area_ha));
                    p2.Add(new SqlParameter("@EDITION", _postData.Edition == null ? (object)DBNull.Value : _postData.Edition));
                    p2.Add(new SqlParameter("@FMT_ID_CREATE", _postData.FmtId));

                    int g = baseDao.getExecuteNonQuery(tSQL, p2.ToArray());

                    //舊有資料更新 FMT_ID_DESTORY
                    string fSQL = @"
                        UPDATE [FM_FORESTRY_DATA]
                        SET [FMT_ID_DESTORY]=@FMT_ID
                        WHERE SID=@FM_ID
                    ";

                    List<SqlParameter> pp2 = new List<SqlParameter>();
                    pp2.Add(new SqlParameter("@FMT_ID", _postData.FmtId));
                    pp2.Add(new SqlParameter("@FM_ID", _postData.FmId));

                    int q = baseDao.getExecuteNonQuery(fSQL, pp2.ToArray());

                    // FMT_RELATION
                    string strSQL = @"
                        INSERT INTO [FMT_RELATION] 
                        (
                            [FMT_ID], [TYPE_ID], [NEW_FM_ID], [OLD_FM_ID], [EDITTYPE]
                        )
                        VALUES
                        (
                            @FMT_ID, @TYPE_ID, (SELECT MAX([SID]) FROM [FM_FORESTRY_DATA]), @OLD_FM_ID, @EDITTYPE
                        )
                    ";
                    List<SqlParameter> p = new List<SqlParameter>();

                    p.Add(new SqlParameter("@FMT_ID", _postData.FmtId));
                    p.Add(new SqlParameter("@TYPE_ID", _postData.TypeId));
                    p.Add(new SqlParameter("@OLD_FM_ID", _postData.FmId));
                    p.Add(new SqlParameter("@EDITTYPE", 2));

                    int n = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                }
                else if (_postData.TypeId == "2") // FM_PROTECTION_DATA 保安林
                {
                    string nSQL = @"
                        INSERT INTO [FM_PROTECTION_DATA]
                        (
                            [PF_ID], [PFTYPE], [DIST], [AREA_HA], [EDITION], [UPDATETIME], [FMT_ID_CREATE]
                        )
                        VALUES
                        (
                            @PF_ID, @PFTYPE, @DIST, @AREA_HA, @EDITION, GETDATE(), @FMT_ID_CREATE
                        )
                    ";

                    List<SqlParameter> p3 = new List<SqlParameter>();
                    p3.Add(new SqlParameter("@PF_ID", _postData.Pfid == null ? (object)DBNull.Value : _postData.Pfid));
                    p3.Add(new SqlParameter("@PFTYPE", _postData.Pftype == null ? (object)DBNull.Value : _postData.Pftype));
                    p3.Add(new SqlParameter("@DIST", _postData.Dist == null ? (object)DBNull.Value : _postData.Dist));
                    p3.Add(new SqlParameter("@AREA_HA", _postData.Area_ha == null ? (object)DBNull.Value : _postData.Area_ha));
                    p3.Add(new SqlParameter("@EDITION", _postData.Edition == null ? (object)DBNull.Value : _postData.Edition));
                    p3.Add(new SqlParameter("@FMT_ID_CREATE", _postData.FmtId));

                    int g = baseDao.getExecuteNonQuery(nSQL, p3.ToArray());

                    //舊有資料更新 FMT_ID_DESTORY
                    string fSQL = @"
                        UPDATE [FM_PROTECTION_DATA]
                        SET [FMT_ID_DESTORY]=@FMT_ID
                        WHERE SID=@FM_ID
                    ";

                    List<SqlParameter> pp2 = new List<SqlParameter>();
                    pp2.Add(new SqlParameter("@FMT_ID", _postData.FmtId));
                    pp2.Add(new SqlParameter("@FM_ID", _postData.FmId));

                    int q = baseDao.getExecuteNonQuery(fSQL, pp2.ToArray());

                    // FMT_RELATION
                    string strSQL = @"
                        INSERT INTO [FMT_RELATION] 
                        (
                            [FMT_ID], [TYPE_ID], [NEW_FM_ID], [OLD_FM_ID], [EDITTYPE]
                        )
                        VALUES
                        (
                            @FMT_ID, @TYPE_ID, (SELECT MAX([SID]) FROM [FM_PROTECTION_DATA]), @OLD_FM_ID, @EDITTYPE
                        )
                    ";
                    List<SqlParameter> p = new List<SqlParameter>();

                    p.Add(new SqlParameter("@FMT_ID", _postData.FmtId));
                    p.Add(new SqlParameter("@TYPE_ID", _postData.TypeId));
                    p.Add(new SqlParameter("@OLD_FM_ID", _postData.FmId));
                    p.Add(new SqlParameter("@EDITTYPE", 2));

                    int n = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                }

                // FM_GEO_DATA
                string gSQL = string.Empty;

                if (_postData.TypeId == "1")
                {
                    gSQL += @"
                        INSERT INTO [FM_GEO_DATA]
                        (
                            [TYPE_ID], [FM_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], 
                            [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                        )
                        VALUES
                        (
                            1, (SELECT MAX([SID]) FROM FM_FORESTRY_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, GETDATE(), null, @XMIN84, 
                            @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                        )
                    ";
                }
                else if (_postData.TypeId == "2")
                {
                    gSQL += @"
                        INSERT INTO [FM_GEO_DATA]
                        (
                            [TYPE_ID], [FM_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], 
                            [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                        )
                        VALUES
                        (
                            2, (SELECT MAX([SID]) FROM FM_PROTECTION_DATA), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, GETDATE(), null, @XMIN84, 
                            @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                        )
                    ";
                }

                GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                WKTReader wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                Geometry geometry = wktReader.Read(_postData.Wkt); //讀進來3826
                geometry.SRID = 3826;

                Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(geometry);

                List<SqlParameter> param = new List<SqlParameter>();
                param.Add(new SqlParameter("@EPSG", "3826"));
                param.Add(new SqlParameter("@SHAPE84", wgs84.AsText().Replace("Z", "")));
                param.Add(new SqlParameter("@SHAPE97", geometry.AsText().Replace("Z", "")));

                param.Add(new SqlParameter("@XMIN84", wgs84.EnvelopeInternal.MinX));
                param.Add(new SqlParameter("@XMAX84", wgs84.EnvelopeInternal.MaxX));
                param.Add(new SqlParameter("@YMIN84", wgs84.EnvelopeInternal.MinY));
                param.Add(new SqlParameter("@YMAX84", wgs84.EnvelopeInternal.MaxY));

                param.Add(new SqlParameter("@XMIN97", geometry.EnvelopeInternal.MinX));
                param.Add(new SqlParameter("@XMAX97", geometry.EnvelopeInternal.MaxX));
                param.Add(new SqlParameter("@YMIN97", geometry.EnvelopeInternal.MinY));
                param.Add(new SqlParameter("@YMAX97", geometry.EnvelopeInternal.MaxY));

                int nf = baseDao.getExecuteNonQuery(gSQL, param.ToArray());

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        // 刪除異動圖資
        public bool DeleteNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            bool status = false;

            try
            {
                // FMT_RELATION
                string strSQL = @"
                    INSERT INTO [FMT_RELATION] 
                    (
                        [FMT_ID], [TYPE_ID], [NEW_FM_ID], [OLD_FM_ID], [EDITTYPE]
                    )
                    VALUES
                    (
                        @FMT_ID, @TYPE_ID, @FM_ID, @FM_ID, @EDITTYPE
                    )
                ";
                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@FMT_ID", _postData.FmtId));
                p.Add(new SqlParameter("@TYPE_ID", _postData.TypeId));
                p.Add(new SqlParameter("@FM_ID", _postData.FmId));
                p.Add(new SqlParameter("@EDITTYPE", 3));

                int n = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (_postData.TypeId == "1") // FM_FORESTRY_DATA 事業林
                {
                    //舊有資料更新 FMT_ID_DESTORY
                    string fSQL = @"
                        UPDATE [FM_FORESTRY_DATA]
                        SET [FMT_ID_DESTORY]=@FMT_ID
                        WHERE SID=@FM_ID
                    ";

                    List<SqlParameter> pp2 = new List<SqlParameter>();
                    pp2.Add(new SqlParameter("@FMT_ID", _postData.FmtId));
                    pp2.Add(new SqlParameter("@FM_ID", _postData.FmId));

                    int q = baseDao.getExecuteNonQuery(fSQL, pp2.ToArray());
                }
                else if (_postData.TypeId == "2") // FM_PROTECTION_DATA 保安林
                {
                    //舊有資料更新 FMT_ID_DESTORY
                    string fSQL = @"
                        UPDATE [FM_PROTECTION_DATA]
                        SET [FMT_ID_DESTORY]=@FMT_ID
                        WHERE SID=@FM_ID
                    ";

                    List<SqlParameter> pp2 = new List<SqlParameter>();
                    pp2.Add(new SqlParameter("@FMT_ID", _postData.FmtId));
                    pp2.Add(new SqlParameter("@FM_ID", _postData.FmId));

                    int q = baseDao.getExecuteNonQuery(fSQL, pp2.ToArray());
                }

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        // 審核異動圖資
        public bool AuditChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            return false;
        }
        // 取得查詢年度
        public List<String> GetFindYearList()
        {
            List<String> data = new List<String>();

            try
            {
                string strSQL = @"
                    SELECT DISTINCT SUBSTRING([UID], 1, 3) as [YEAR] FROM [FMT_FORESTRY_LIST]
                ";

                DataTable dt = baseDao.getDataTable(strSQL);
                foreach (DataRow r in dt.Rows)
                {
                    data.Add(r["YEAR"].ToString());
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        // 取得保安林類型
        public List<ChangeEventModel.PfTypeData> GetPfTypeList()
        {
            List<ChangeEventModel.PfTypeData> data = new List<ChangeEventModel.PfTypeData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM [FM_C_PFTYPE] 
                ");

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    ChangeEventModel.PfTypeData tmp = new ChangeEventModel.PfTypeData();
                    tmp.Pid = r["PID"].ToString();
                    tmp.PfTypeName = r["NAME"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        // 取得異動列表
        public List<ChangeEventModel.NewChangeMapTableItem> GetNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            List<ChangeEventModel.NewChangeMapTableItem> data = new List<ChangeEventModel.NewChangeMapTableItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FMT_RELATION].*, [FM_GEO_DATA].[SHAPE84].STAsText() as WKT 
                    FROM [FMT_RELATION] 
                    LEFT JOIN [FM_GEO_DATA] ON [FMT_RELATION].[TYPE_ID]=[FM_GEO_DATA].[TYPE_ID] AND [FMT_RELATION].[NEW_FM_ID]=[FM_GEO_DATA].[FM_ID] 
                    WHERE [FMT_ID]=@FMT_ID
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@FMT_ID", _postData.FmtId));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());
                foreach (DataRow r in dt.Rows)
                {
                    ChangeEventModel.NewChangeMapTableItem tmp = new ChangeEventModel.NewChangeMapTableItem();
                    tmp.Sid = r["SID"].ToString();
                    tmp.FmtId = r["FMT_ID"].ToString();
                    tmp.FmId = r["NEW_FM_ID"].ToString();
                    tmp.TypeId = r["TYPE_ID"].ToString();
                    tmp.EditType = r["EDITTYPE"].ToString();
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
        // 更新異動圖資
        public bool UpdateNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            bool status = false;

            if (_postData.TypeId == null) return status;
            try
            {
                // 國有事業林區
                if (_postData.TypeId == "1")
                {
                    string tSQL = @"
                        UPDATE [FM_FORESTRY_DATA]
                        SET [WKNG]=@WKNG, [CMPT]=@CMPT, [DIST]=@DIST, [AREA_HA]=@AREA_HA, [EDITION]=@EDITION, UPDATETIME=GETDATE()
                        WHERE SID=@SID
                    ";

                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@WKNG", _postData.Wkng == null ? (object)DBNull.Value : _postData.Wkng));
                    p2.Add(new SqlParameter("@CMPT", _postData.Cmpt == null ? (object)DBNull.Value : _postData.Cmpt));
                    p2.Add(new SqlParameter("@DIST", _postData.Dist == null ? (object)DBNull.Value : _postData.Dist));
                    p2.Add(new SqlParameter("@AREA_HA", _postData.Area_ha == null ? (object)DBNull.Value : _postData.Area_ha));
                    p2.Add(new SqlParameter("@EDITION", _postData.Edition == null ? (object)DBNull.Value : _postData.Edition));
                    p2.Add(new SqlParameter("@SID", _postData.FmId));

                    int g = baseDao.getExecuteNonQuery(tSQL, p2.ToArray());
                }
                else if (_postData.TypeId == "2") // 保安林
                {
                    string nSQL = @"
                        UPDATE [FM_PROTECTION_DATA]
                        SET [PF_ID]=@PF_ID, [PFTYPE]=@PFTYPE, [DIST]=@DIST, [AREA_HA]=@AREA_HA, [EDITION]=@EDITION, [UPDATETIME]=GETDATE()
                        WHERE SID=@SID
                    ";

                    List<SqlParameter> p3 = new List<SqlParameter>();
                    p3.Add(new SqlParameter("@PF_ID", _postData.Pfid == null ? (object)DBNull.Value : _postData.Pfid));
                    p3.Add(new SqlParameter("@PFTYPE", _postData.Pftype == null ? (object)DBNull.Value : _postData.Pftype));
                    p3.Add(new SqlParameter("@DIST", _postData.Dist == null ? (object)DBNull.Value : _postData.Dist));
                    p3.Add(new SqlParameter("@AREA_HA", _postData.Area_ha == null ? (object)DBNull.Value : _postData.Area_ha));
                    p3.Add(new SqlParameter("@EDITION", _postData.Edition == null ? (object)DBNull.Value : _postData.Edition));
                    p3.Add(new SqlParameter("@SID", _postData.FmId));

                    int g = baseDao.getExecuteNonQuery(nSQL, p3.ToArray());
                }

                // FM_GEO_DATA
                string gSQL = string.Empty;
                gSQL += @"
                    UPDATE [FM_GEO_DATA]
                    SET [SHAPE84]=geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), [SHAPE97]=geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), [EPSG]=@EPSG, [CREATETIME]=GETDATE(), [XMIN84]=@XMIN84,
                        [XMAX84]=@XMAX84, [YMIN84]=@YMIN84, [YMAX84]=@YMAX84, [XMIN97]=@XMIN97, [XMAX97]=@XMAX97, [YMIN97]=@YMIN97, [YMAX97]=@YMAX97 
                    WHERE [TYPE_ID]=@TYPE_ID AND [FM_ID]=@FM_ID 
                ";

                GeometryFactory geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                WKTReader wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                Geometry geometry = wktReader.Read(_postData.Wkt); //讀進來3826
                geometry.SRID = 3826;

                Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(geometry);

                List<SqlParameter> param = new List<SqlParameter>();
                param.Add(new SqlParameter("@EPSG", "3826"));
                param.Add(new SqlParameter("@SHAPE84", wgs84.AsText().Replace("Z", "")));
                param.Add(new SqlParameter("@SHAPE97", geometry.AsText().Replace("Z", "")));

                param.Add(new SqlParameter("@XMIN84", wgs84.EnvelopeInternal.MinX));
                param.Add(new SqlParameter("@XMAX84", wgs84.EnvelopeInternal.MaxX));
                param.Add(new SqlParameter("@YMIN84", wgs84.EnvelopeInternal.MinY));
                param.Add(new SqlParameter("@YMAX84", wgs84.EnvelopeInternal.MaxY));

                param.Add(new SqlParameter("@XMIN97", geometry.EnvelopeInternal.MinX));
                param.Add(new SqlParameter("@XMAX97", geometry.EnvelopeInternal.MaxX));
                param.Add(new SqlParameter("@YMIN97", geometry.EnvelopeInternal.MinY));
                param.Add(new SqlParameter("@YMAX97", geometry.EnvelopeInternal.MaxY));

                param.Add(new SqlParameter("@TYPE_ID", _postData.TypeId));
                param.Add(new SqlParameter("@FM_ID", _postData.FmId));

                int nf = baseDao.getExecuteNonQuery(gSQL, param.ToArray());

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        // 還原異動圖資
        public bool ResetNewChangeMaps(ChangeEventModel.NewChangeMaps _postData)
        {
            bool status = false;

            try
            {
                string strSQL = @"
                    SELECT * FROM [FMT_RELATION]
                    WHERE [SID]=@SID
                ";

                List<SqlParameter> param = new List<SqlParameter>();
                param.Add(new SqlParameter("@SID", _postData.SId));

                DataTable dt = baseDao.getDataTable(strSQL, param.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow target = dt.Rows[0];
                    string fmtid = target["FMT_ID"].ToString();
                    string fmid = target["NEW_FM_ID"].ToString();
                    string ofmid = target["OLD_FM_ID"].ToString();
                    string edittype = target["EDITTYPE"].ToString();
                    string typeid = target["TYPE_ID"].ToString();
                    string tablename = "";
                    if (typeid == "1")
                    {
                        tablename = "FM_FORESTRY_DATA";
                    }
                    else if (typeid == "2")
                    {
                        tablename = "FM_FORESTRY_DATA";
                    }

                    if (edittype == "1") // 新增
                    {
                        string sSQL = String.Format(@"
                            DELETE FROM {0}
                            WHERE [SID]=@SID
                        ", tablename);
                        List<SqlParameter> p = new List<SqlParameter>();
                        p.Add(new SqlParameter("@SID", fmid));

                        int n = baseDao.getExecuteNonQuery(sSQL, p.ToArray());

                        // 刪除編輯的新增的FM_GEO_DATA
                        string nSQL = @"
                            DELETE FROM [FM_GEO_DATA]
                            WHERE [TYPE_ID]=@TYPE_ID AND [FM_ID]=@FM_ID 
                        ";

                        List<SqlParameter> p2 = new List<SqlParameter>();
                        p2.Add(new SqlParameter("@TYPE_ID", typeid));
                        p2.Add(new SqlParameter("@FM_ID", fmid));

                        int q = baseDao.getExecuteNonQuery(nSQL, p2.ToArray());
                    }
                    else if (edittype == "2") // 編修
                    {
                        string eSQL = String.Format(@"
                            DELETE FROM {0}
                            WHERE [SID]=@SID;
                            UPDATE {0} 
                            SET [FMT_ID_DESTORY] = null 
                            WHERE [SID]=@OLD_SID;
                        ", tablename);

                        List<SqlParameter> p3 = new List<SqlParameter>();
                        p3.Add(new SqlParameter("@SID", fmid));
                        p3.Add(new SqlParameter("@OLD_SID", ofmid));

                        int w = baseDao.getExecuteNonQuery(eSQL, p3.ToArray());

                        // 刪除編輯的新增的FM_GEO_DATA
                        string nSQL = @"
                            DELETE FROM [FM_GEO_DATA]
                            WHERE [TYPE_ID]=@TYPE_ID AND [FM_ID]=@FM_ID 
                        ";

                        List<SqlParameter> p2 = new List<SqlParameter>();
                        p2.Add(new SqlParameter("@TYPE_ID", typeid));
                        p2.Add(new SqlParameter("@FM_ID", fmid));

                        int q = baseDao.getExecuteNonQuery(nSQL, p2.ToArray());
                    }
                    else if (edittype == "3") // 刪除
                    {
                        // 還原刪除填寫的FMT_ID_DESTORY
                        string eSQL = String.Format(@"
                            UPDATE {0} 
                            SET [FMT_ID_DESTORY] = null 
                            WHERE [SID]=@OLD_SID;
                        ", tablename);

                        List<SqlParameter> p3 = new List<SqlParameter>();
                        p3.Add(new SqlParameter("@OLD_SID", ofmid));

                        int w = baseDao.getExecuteNonQuery(eSQL, p3.ToArray());
                    }

                    // 最終刪除FMT_RELATION
                    string gSQL = @"
                        DELETE FROM [FMT_RELATION]
                        WHERE [SID]=@SID
                    ";
                    List<SqlParameter> p5 = new List<SqlParameter>();
                    p5.Add(new SqlParameter("@SID", _postData.SId));

                    int h = baseDao.getExecuteNonQuery(gSQL, p5.ToArray());
                }

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        // 通過異動
        public bool SubmitApply(ChangeEventModel.PostApply _postData)
        {
            bool status = false;

            try
            {
                string strSQL = @"
                    UPDATE [FMT_FORESTRY_LIST] 
                    SET [CHECK_USERID]=@CHECK_USERID, [CREATETIME]=GETDATE(), [CHECK_STATUS]=3, [CHECK_NOTE]=@CHECK_NOTE,
                        [FARM_NO]=@FARM_NO, [FARMTIME]=@FARMTIME, [FOREST_NO]=@FOREST_NO, [FORESTTIME]=@FORESTTIME
                    WHERE [SID]=@SID
                ";

                List<SqlParameter> param = new List<SqlParameter>();
                param.Add(new SqlParameter("@SID", _postData.Sid));
                param.Add(new SqlParameter("@CHECK_USERID", _postData.Userid));
                param.Add(new SqlParameter("@CHECK_NOTE", _postData.Note == null ? (object)DBNull.Value : _postData.Note));
                param.Add(new SqlParameter("@FARM_NO", _postData.Fnumber == null ? (object)DBNull.Value : _postData.Fnumber));
                param.Add(new SqlParameter("@FARMTIME", _postData.Fdate == null ? (object)DBNull.Value : _postData.Fdate));
                param.Add(new SqlParameter("@FOREST_NO", _postData.Snumber == null ? (object)DBNull.Value : _postData.Snumber));
                param.Add(new SqlParameter("@FORESTTIME", _postData.Sdate == null ? (object)DBNull.Value : _postData.Sdate));

                int h = baseDao.getExecuteNonQuery(strSQL, param.ToArray());

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        // 返還修正
        public bool RejectApply(ChangeEventModel.PostApply _postData)
        {
            bool status = false;

            try
            {
                string strSQL = @"
                    UPDATE [FMT_FORESTRY_LIST] 
                    SET [CHECK_STATUS]=2
                    WHERE [SID]=@SID
                ";

                List<SqlParameter> param = new List<SqlParameter>();
                param.Add(new SqlParameter("@SID", _postData.Sid));

                int h = baseDao.getExecuteNonQuery(strSQL, param.ToArray());

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        // 找到新增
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
        // 上傳筆數的LANDCODE
        public ChangeEventModel.LandCodeData FindLandCode2(ChangeEventModel.PostSearchLandCode _postData)
        {
            ChangeEventModel.LandCodeData data = new ChangeEventModel.LandCodeData();
            try
            {
                string strSQL = @"
                    SELECT DISTINCT [UNIT_CODE] as LANDCODE, [SEC], [SEC_C], [SEC_C_SUB]
                    FROM [FC_C_SEC_CODE_NOREPEAT] 
                    WHERE [COUNTY] = @COUNTY AND [TOWN] = @TOWN AND [SEC] = @SEC AND [ABANDON] = 0;
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@COUNTY", _postData.County));
                p.Add(new SqlParameter("@TOWN", _postData.Town));
                p.Add(new SqlParameter("@SEC", _postData.LandName));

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
                        data.SecName = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    }
                    else if (_postData.LandNo.Length == 8)
                    {
                        data.LandCode = r["LANDCODE"].ToString() + r["SEC"].ToString() + _postData.LandNo;
                        data.SecCode = r["SEC"].ToString();
                        data.PmNo = _postData.LandNo[0].ToString() + _postData.LandNo[1].ToString() + _postData.LandNo[2].ToString() + _postData.LandNo[3].ToString();
                        data.PcNo = _postData.LandNo[4].ToString() + _postData.LandNo[5].ToString() + _postData.LandNo[6].ToString() + _postData.LandNo[7].ToString();
                        data.SecName = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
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
        // 查找LANDCODE是否存在 FCM_CONNECTION
        public DataTable CheckHasLandCode(string landcode)
        {
            DataTable dt = new DataTable();

            try
            {
                string strSQL = @"
                    SELECT DISTINCT TOP 1 [FC_NOW_LAND_TEMP_84].[SID] as FcId, [REG_AREA]
                    FROM [FC_NOW_LAND_TEMP_84] 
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
        // 查找事業區
        public DataTable CheckHasDist(string landcode)
        {
            DataTable dt = new DataTable();

            try
            {
                string strSQL = @"
                    SELECT DISTINCT TOP 1 [FC_MAIN_DATA].[SID] as FcId, [FM_C_DIST].[NAME] as DistName, [FM_C_WKNG].[NAME] as WkngName, [FM_FORESTRY_DATA].[CMPT] as Cmpt, [FCM_CONNECTION].[FC_RATIO] as FcRatio, [FC_MAIN_DATA].[REG_AREA] as AreaHa 
                    FROM [FC_MAIN_DATA] 
                    INNER JOIN [FCM_CONNECTION] on [FCM_CONNECTION].[FC_ID]=[FC_MAIN_DATA].[SID] 
                    INNER JOIN [FM_FORESTRY_DATA] on [FM_FORESTRY_DATA].[SID] = [FCM_CONNECTION].[FM_ID] 
                    INNER JOIN [FM_C_DIST] on [FM_C_DIST].[DID] = [FM_FORESTRY_DATA].[DIST]
                    INNER JOIN [FM_C_WKNG] on [FM_C_WKNG].[WID] = [FM_FORESTRY_DATA].[WKNG] and [FM_C_WKNG].[DIST] = [FM_FORESTRY_DATA].[DIST] 
                    WHERE [FC_MAIN_DATA].[LAND_CODE]=@LAND_CODE and [FCM_CONNECTION].[FM_TYPE] = 1 
                    ORDER BY FcRatio DESC;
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
        // 單筆上傳功能
        public int ExportOneForest(ChangeEventModel.PostSearchLandCode _postData)
        {
            int status = -1;
            try
            {
                // 檢查輸入是否重複
                bool isrepeat = CheckInputRepeat(_postData);
                if (isrepeat == true)
                {
                    return 2;
                }

                DateTime nowdate = DateTime.Now;

                StringBuilder strSQL = new StringBuilder();
                Dictionary<string, object> param = new Dictionary<string, object>();

                DataTable hasland = new DataTable();

                string type = _postData.Type;

                int count = 0;
                strSQL.AppendLine(String.Format(@"
                    INSERT INTO [FMT_FORESTRY_OTHERLAND] ([LIST_ID], [FC_ID], [TYPE], [COUNTY_CODE], [TOWN_CODE], [PM_NO], [PC_NO], [SC_NO], [SC_NAME], [AREA], [LAND_CODE], [MAPPING], [UPDATETIME], [DESTROYTIME])
                    VALUES (@CONTAINER_ID, @FC_ID_{0}, @TYPE_{0}, @COUNTY_CODE_{0}, @TOWN_CODE_{0}, @PM_NO_{0}, @PC_NO_{0}, @SC_NO_{0}, @SC_NAME_{0}, @AREA_{0}, @LAND_CODE_{0}, @MAPPING_{0}, @UPDATETIME, null)
                ", count));

                param.Add("@CONTAINER_ID", _postData.ContainerId);
                param.Add("@UPDATETIME", nowdate);

                ChangeEventModel.PostSearchLandCode tmp = new ChangeEventModel.PostSearchLandCode();
                tmp.County = _postData.County;
                tmp.Town = _postData.Town;
                tmp.LandName = _postData.LandName;
                tmp.LandNo = FormatLandCode(_postData.LandNo);
                tmp.AreaHa = _postData.AreaHa;

                // 取得縣市 鄉鎮 編碼
                ChangeEventModel.PostitionData pd = GetPositionData(tmp.County, tmp.Town);

                param.Add("@COUNTY_CODE_" + count, pd.CountyCode);
                param.Add("@TOWN_CODE_" + count, pd.TownCode);

                ChangeEventModel.LandCodeData landdata = FindLandCode(tmp); // 找 LANDCODE 是否存在
                if (landdata.LandCode != "" && landdata.LandCode != null) // 有組出 LANDCODE 判斷是否存在系統內
                {
                    param.Add("@PM_NO_" + count, landdata.PmNo);
                    param.Add("@PC_NO_" + count, landdata.PcNo);
                    param.Add("@SC_NO_" + count, landdata.SecCode);
                    param.Add("@SC_NAME_" + count, landdata.SecName);
                    param.Add("@LAND_CODE_" + count, landdata.LandCode);

                    hasland = CheckHasLandCode(landdata.LandCode);

                    if (hasland.Rows.Count > 0) //有找到 landcode
                    {
                        // 有找到的話 填資料庫的AREA
                        param.Add("@AREA_" + count, hasland.Rows[0]["REG_AREA"].ToString());

                        param.Add("@MAPPING_" + count, 1);

                        // 檢查事業區
                        hasland = CheckHasDist(landdata.LandCode);
                        if (hasland.Rows.Count == 0) //沒有找到事業區時
                        {
                            type = "2";
                            param.Add("@FC_ID_" + count, DBNull.Value);
                        }
                        else
                        {
                            param.Add("@FC_ID_" + count, hasland.Rows[0]["FcId"].ToString());
                        }
                    }
                    else // 沒有找到 landcode
                    {
                        // 沒找到的話 填使用者的AREA
                        param.Add("@AREA_" + count, tmp.AreaHa);
                        param.Add("@MAPPING_" + count, 0);
                        param.Add("@FC_ID_" + count, DBNull.Value);
                    }
                }
                else // 沒有組出 LANDCODE 的情況
                {
                    param.Add("@PM_NO_" + count, landdata.PmNo);
                    param.Add("@PC_NO_" + count, landdata.PcNo);
                    param.Add("@SC_NO_" + count, landdata.SecCode);
                    param.Add("@SC_NAME_" + count, landdata.SecName);
                    param.Add("@LAND_CODE_" + count, "-");

                    param.Add("@FC_ID_" + count, DBNull.Value);
                    param.Add("@MAPPING_" + count, 0);

                    // 沒找到的話 填使用者的AREA
                    param.Add("@AREA_" + count, tmp.AreaHa);
                }

                param.Add("@TYPE_" + count, type);

                int t = baseDao.getExecuteNonQuery(strSQL.ToString(), param);

                // 有找到LandCode將對應的圖徵匯入
                if (hasland.Rows.Count > 0 && type == "1")
                {
                    string tSQL = @" 
                        SELECT [SHAPE84].STAsText() as Shp84, [SHAPE97].STAsText() as Shp97, [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97], [EPSG] 
                        FROM [FC_GEO_DATA] WHERE [FC_ID]=@FCID 
                    ";

                    List<SqlParameter> p = new List<SqlParameter>();

                    p.Add(new SqlParameter("@FCID", hasland.Rows[0]["FcId"].ToString()));

                    DataTable dt = baseDao.getDataTable(tSQL, p.ToArray());

                    string iSQL = @"
                        INSERT INTO [FMT_FORESTRY_OTHERLAND_GEO]([OTHER_ID], [SHAPE84], [SHAPE97], [EPSG], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97], [UPDATETIME])
                        VALUES ((SELECT MAX([SID]) FROM FMT_FORESTRY_OTHERLAND), geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97, GETDATE())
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

                status = 1;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool CheckInputRepeat(ChangeEventModel.PostSearchLandCode _postData)
        {
            bool rline = false;

            try
            {
                string strSQL = @"
                    SELECT [FMT_FORESTRY_OTHERLAND].[SID], [FC_C_COUNTY].[COUNTY_C] as CountyName, [FC_C_TOWN].[TOWN_C] as TownName, [FMT_FORESTRY_OTHERLAND].[SC_NAME] as LandName, ([FMT_FORESTRY_OTHERLAND].[PM_NO] + '-' + [FMT_FORESTRY_OTHERLAND].[PC_NO]) as LandNo, 
                           [FMT_FORESTRY_OTHERLAND].[LAND_CODE] as LandCode, [FMT_FORESTRY_OTHERLAND].[AREA] as AreaHa, [FMT_FORESTRY_OTHERLAND].[MAPPING] as Mapping 
                    FROM [FMT_FORESTRY_OTHERLAND] 
                    INNER JOIN [FC_C_COUNTY] on [FC_C_COUNTY].[COUNTY] = [FMT_FORESTRY_OTHERLAND].[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] on [FC_C_TOWN].[TOWN] = [FMT_FORESTRY_OTHERLAND].[TOWN_CODE] and [FC_C_TOWN].[COUNTY] = [FMT_FORESTRY_OTHERLAND].[COUNTY_CODE] 
                    
                    WHERE [FMT_FORESTRY_OTHERLAND].[LIST_ID]=@CONTAINER_ID 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@CONTAINER_ID", _postData.ContainerId));

                DataTable ndt = baseDao.getDataTable(strSQL, p.ToArray());

                bool isrepeat = false;
                
                foreach (DataRow r2 in ndt.Rows)
                {
                    // 判斷是否有重複
                    if (_postData.County == r2["CountyName"].ToString() && _postData.Town == r2["TownName"].ToString() &&
                        _postData.LandName == r2["LandName"].ToString() && FormatLandCode(_postData.LandNo) == r2["LandNo"].ToString())
                    {
                        isrepeat = true;
                        break;
                    }
                }

                if (isrepeat == true) rline = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return rline;
        }
        // 批次上傳功能
        public Filedata ExportLandList(ChangeEventModel.ExportFile _postData, string out_path)
        {
            Filedata data = null;
            try
            {
                String filepath = ExportFileSave(_postData, out_path);
                Filedata d = ReadExcelAsTableNPOI(filepath);
                data = d;

                // 檢查代碼及統一換成代碼表
                CheckandSetCode(d.table);

                // 檢查是否有重複資料
                CheckExportRepeat(d.table, _postData);

                data.erroritems = new List<string>();

                DataTable dt = d.table;

                DateTime nowdate = DateTime.Now;

                // 找到匯入前最大的SID
                string tSQL = @"
                    SELECT MAX([SID]) as MaxSid FROM FMT_FORESTRY_OTHERLAND
                ";

                DataTable mdt = baseDao.getDataTable(tSQL);

                StringBuilder strSQL = new StringBuilder();

                Dictionary<string, object> param = new Dictionary<string, object>();

                param.Add("@CONTAINER_ID", _postData.ContainerId);
                param.Add("@UPDATETIME", nowdate);
                param.Add("@TYPE", _postData.Type);

                int tcount = 0;
                int count = 0;
                foreach (DataRow r in dt.Rows)
                {
                    if (r["NeedInsert"].ToString() == "0")
                    {
                        data.erroritems.Add((tcount + 3).ToString());
                        tcount++;
                        // 無效輸入判定為不檢查
                        continue;
                    }

                    string type = _postData.Type;
                    string ismove = r["IsMove"].ToString();

                    ChangeEventModel.PostSearchLandCode tmp = new ChangeEventModel.PostSearchLandCode();
                    tmp.County = r["County"].ToString();
                    tmp.Town = r["Town"].ToString();
                    tmp.LandName = r["LandName"].ToString();
                    tmp.LandNo = FormatLandCode(r["LandNo"].ToString());
                    tmp.AreaHa = r["AreaHa"].ToString();

                    strSQL.AppendLine(String.Format(@"
                        INSERT INTO [FMT_FORESTRY_OTHERLAND] ([LIST_ID], [TYPE], [COUNTY_CODE], [TOWN_CODE], [PM_NO], [PC_NO], [SC_NO], [SC_NAME], [AREA], [LAND_CODE], [MAPPING], [UPDATETIME], [DESTROYTIME])
                        VALUES (@CONTAINER_ID, @TYPE_{0}, @COUNTY_CODE_{0}, @TOWN_CODE_{0}, @PM_NO_{0}, @PC_NO_{0}, @SC_NO_{0}, @SC_NAME_{0}, @AREA_{0}, @LAND_CODE_{0}, @MAPPING_{0}, @UPDATETIME, null)
                    ", count));

                    param.Add("@COUNTY_CODE_" + count, tmp.County);
                    param.Add("@TOWN_CODE_" + count, tmp.Town);
                    
                    ChangeEventModel.LandCodeData landdata = FindLandCode2(tmp); // 找 LANDCODE 是否存在
                    if (landdata.LandCode != "") // 有組出 LANDCODE 判斷是否存在系統內
                    {
                        param.Add("@PM_NO_" + count, landdata.PmNo);
                        param.Add("@PC_NO_" + count, landdata.PcNo);
                        param.Add("@SC_NO_" + count, landdata.SecCode);
                        param.Add("@SC_NAME_" + count, landdata.SecName);
                        param.Add("@LAND_CODE_" + count, landdata.LandCode);

                        DataTable hasland = CheckHasLandCode(landdata.LandCode);
                        if (hasland.Rows.Count > 0) //有找到 landcode
                        {
                            param.Add("@MAPPING_" + count, 1);

                            // 整筆移出時代入資料庫登記面積
                            if (ismove == "1")
                                tmp.AreaHa = hasland.Rows[0]["REG_AREA"].ToString();

                            // 檢查事業區
                            hasland = CheckHasDist(landdata.LandCode);
                            if (hasland.Rows.Count == 0) //沒有找到事業區時
                            {
                                type = "2";
                            }
                        }
                        else // 沒有找到 landcode
                        {
                            param.Add("@MAPPING_" + count, 0);
                        }
                    }
                    else // 沒有組出 LANDCODE 的情況
                    {
                        param.Add("@MAPPING_" + count, 0);
                    }

                    param.Add("@AREA_" + count, tmp.AreaHa);
                    param.Add("@TYPE_" + count, type);

                    if ((count != 0 && count % 100 == 0) || (tcount + 1 == dt.Rows.Count))
                    {
                        int t = baseDao.getExecuteNonQuery(strSQL.ToString(), param);
                        
                        strSQL = new StringBuilder();
                        param = new Dictionary<string, object>();
                        param.Add("@CONTAINER_ID", _postData.ContainerId);
                        param.Add("@TYPE", _postData.Type);
                        param.Add("@UPDATETIME", nowdate);
                    }

                    tcount++;
                    count++;
                }

                if (param.Count > 3)
                {
                    int t = baseDao.getExecuteNonQuery(strSQL.ToString(), param);

                    param = new Dictionary<string, object>();
                    param.Add("@CONTAINER_ID", _postData.ContainerId);
                    param.Add("@TYPE", _postData.Type);
                    param.Add("@UPDATETIME", nowdate);
                }

                // 找出此次批次匯入有Mapping的
                string pSQL = @"
                    SELECT [SID], [LAND_CODE] 
                    FROM [FMT_FORESTRY_OTHERLAND] 
                    WHERE [FMT_FORESTRY_OTHERLAND].[SID] > @SID AND [MAPPING]=1
                ";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", mdt.Rows[0]["MaxSid"].ToString()));

                DataTable pdt = baseDao.getDataTable(pSQL, p.ToArray());

                foreach (DataRow r in pdt.Rows)
                {
                    DataTable dd = CheckHasLandCode(r["LAND_CODE"].ToString());

                    string nSQL = @" 
                        SELECT [SHAPE84].STAsText() as Shp84, [SHAPE97].STAsText() as Shp97, [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97], [EPSG] 
                        FROM [FC_GEO_DATA] WHERE [FC_ID]=@FCID 
                    ";

                    List<SqlParameter> p3 = new List<SqlParameter>();

                    p3.Add(new SqlParameter("@FCID", dd.Rows[0]["FcId"].ToString()));

                    DataTable ndt = baseDao.getDataTable(nSQL, p3.ToArray());

                    string iSQL = @"
                        INSERT INTO [FMT_FORESTRY_OTHERLAND_GEO]([OTHER_ID], [SHAPE84], [SHAPE97], [EPSG], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97], [UPDATETIME])
                        VALUES (@SID, geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97, GETDATE())
                    ";

                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@SID", r["SID"].ToString()));
                    p2.Add(new SqlParameter("@SHAPE84", ndt.Rows[0]["Shp84"].ToString()));
                    p2.Add(new SqlParameter("@SHAPE97", ndt.Rows[0]["Shp97"].ToString()));
                    p2.Add(new SqlParameter("@EPSG", ndt.Rows[0]["EPSG"].ToString()));
                    p2.Add(new SqlParameter("@XMIN84", ndt.Rows[0]["XMIN84"].ToString()));
                    p2.Add(new SqlParameter("@XMAX84", ndt.Rows[0]["XMAX84"].ToString()));
                    p2.Add(new SqlParameter("@YMIN84", ndt.Rows[0]["YMIN84"].ToString()));
                    p2.Add(new SqlParameter("@YMAX84", ndt.Rows[0]["YMAX84"].ToString()));
                    p2.Add(new SqlParameter("@XMIN97", ndt.Rows[0]["XMIN97"].ToString()));
                    p2.Add(new SqlParameter("@XMAX97", ndt.Rows[0]["XMAX97"].ToString()));
                    p2.Add(new SqlParameter("@YMIN97", ndt.Rows[0]["YMIN97"].ToString()));
                    p2.Add(new SqlParameter("@YMAX97", ndt.Rows[0]["YMAX97"].ToString()));

                    int t2 = baseDao.getExecuteNonQuery(iSQL.ToString(), p2.ToArray());
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public void CheckandSetCode(DataTable dt)
        {
            foreach (DataRow r in dt.Rows)
            {
                string county = r["County"].ToString();
                string town = r["Town"].ToString();
                string sec = r["LandName"].ToString();

                // 判斷是否縣市是否要取代碼
                Match countychk = Regex.Match(county, @"^[A-Za-z]+$");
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
                Match townchk = Regex.Match(town, @"^[0-9]+$");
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
                Match secchk = Regex.Match(sec, @"^[0-9]+$");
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
        public void CheckExportRepeat(DataTable dt, ChangeEventModel.ExportFile _postData)
        {
            try
            {
                string strSQL = @"
                    SELECT [FMT_FORESTRY_OTHERLAND].[SID], [FC_C_COUNTY].[COUNTY], [FC_C_TOWN].[TOWN], [FMT_FORESTRY_OTHERLAND].[SC_NO], ([FMT_FORESTRY_OTHERLAND].[PM_NO] + '-' + [FMT_FORESTRY_OTHERLAND].[PC_NO]) as LandNo, 
                           [FMT_FORESTRY_OTHERLAND].[LAND_CODE] as LandCode, [FMT_FORESTRY_OTHERLAND].[AREA] as AreaHa, [FMT_FORESTRY_OTHERLAND].[MAPPING] as Mapping 
                    FROM [FMT_FORESTRY_OTHERLAND] 
                    INNER JOIN [FC_C_COUNTY] on [FC_C_COUNTY].[COUNTY] = [FMT_FORESTRY_OTHERLAND].[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] on [FC_C_TOWN].[TOWN] = [FMT_FORESTRY_OTHERLAND].[TOWN_CODE] and [FC_C_TOWN].[COUNTY] = [FMT_FORESTRY_OTHERLAND].[COUNTY_CODE] 
                    
                    WHERE [FMT_FORESTRY_OTHERLAND].[LIST_ID]=@CONTAINER_ID 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@CONTAINER_ID", _postData.ContainerId));

                DataTable ndt = baseDao.getDataTable(strSQL, p.ToArray());

                int count = 1;
                foreach (DataRow r in dt.Rows)
                {
                    if (r["NeedInsert"].ToString() == "0") // 無效輸入判定為不檢查
                        continue;
                    foreach (DataRow r2 in ndt.Rows)
                    {
                        // 判斷是否有重複
                        if (r["County"].ToString() == r2["COUNTY"].ToString() && r["Town"].ToString() == r2["TOWN"].ToString() &&
                            r["LandName"].ToString() == r2["SC_NO"].ToString() && FormatLandCode(r["LandNo"].ToString()) == r2["LandNo"].ToString())
                        {
                            // Repeat設定為不輸入資料庫
                            r["NeedInsert"] = "0";
                        }
                    }
                    count++;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }
        }
        public String ExportFileSave(ChangeEventModel.ExportFile _postData, string out_path)
        {
            String fname = "";
            foreach (var file in _postData.files)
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
                if (DataCellCount != 6)
                {
                    filedata.filecolerror = true;
                    filedata.table = table;

                    return filedata;
                }

                int cellCount = 6; // 讀取欄位
                table.Columns.Add(new DataColumn("County"));
                table.Columns.Add(new DataColumn("Town"));
                table.Columns.Add(new DataColumn("LandName"));
                table.Columns.Add(new DataColumn("LandNo"));
                table.Columns.Add(new DataColumn("IsMove"));
                table.Columns.Add(new DataColumn("AreaHa"));
                table.Columns.Add(new DataColumn("NeedInsert"));

                //略過第零列(標題列)，一直處理至最後一列
                int errorline = -1;
                for (int i = (sheet.FirstRowNum + 2); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null)
                    {
                        errorline = i;
                        break;
                    }
                    DataRow dataRow = table.NewRow();
                    //依先前取得的欄位數逐一設定欄位內容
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

                    if (dataRow[0].ToString() == "" || dataRow[1].ToString() == "" || dataRow[2].ToString() == "" || dataRow[3].ToString() == "" || dataRow[4].ToString() == "")
                    {
                        dataRow[6] = "0"; // 必填項為空 不進資料庫
                    }
                    else
                    {
                        dataRow[6] = "1"; // 預設正常進資料庫
                    }

                    table.Rows.Add(dataRow);
                }

                filedata.filecolerror = true;
                filedata.table = table;

                return filedata;
            }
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

        // 取得地籍列表
        public List<ChangeEventModel.LandListItem> GetChangeLandList(ChangeEventModel.SearchLandList _postData)
        {
            List<ChangeEventModel.LandListItem> data = new List<ChangeEventModel.LandListItem>();

            try
            {
                if (_postData.ContainerId == null) return data;

                string strSQL = @"
                    SELECT [FMT_FORESTRY_OTHERLAND].[SID], [FC_C_COUNTY].[COUNTY_C] as CountyName, [FC_C_TOWN].[TOWN_C] as TownName, [FMT_FORESTRY_OTHERLAND].[SC_NAME] as LandName, ([FMT_FORESTRY_OTHERLAND].[PM_NO] + '-' + [FMT_FORESTRY_OTHERLAND].[PC_NO]) as LandNo, 
                           [FMT_FORESTRY_OTHERLAND].[LAND_CODE] as LandCode, [FMT_FORESTRY_OTHERLAND].[AREA] as AreaHa, [FMT_FORESTRY_OTHERLAND].[MAPPING] as Mapping 
                    FROM [FMT_FORESTRY_OTHERLAND] 
                    INNER JOIN [FC_C_COUNTY] on [FC_C_COUNTY].[COUNTY] = [FMT_FORESTRY_OTHERLAND].[COUNTY_CODE] 
                    INNER JOIN [FC_C_TOWN] on [FC_C_TOWN].[TOWN] = [FMT_FORESTRY_OTHERLAND].[TOWN_CODE] and [FC_C_TOWN].[COUNTY] = [FMT_FORESTRY_OTHERLAND].[COUNTY_CODE] 
                    WHERE [FMT_FORESTRY_OTHERLAND].[LIST_ID] = @containerid and [FMT_FORESTRY_OTHERLAND].[TYPE] = @type 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@containerid", _postData.ContainerId));
                p.Add(new SqlParameter("@type", _postData.Type));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ChangeEventModel.LandListItem tmp = new ChangeEventModel.LandListItem();
                    tmp.Sno = r["SID"].ToString();
                    tmp.County = r["CountyName"].ToString();
                    tmp.Town = r["TownName"].ToString();
                    tmp.LandName = r["LandName"].ToString();
                    tmp.LandNo = r["LandNo"].ToString();
                    tmp.LandCode = r["LandCode"].ToString();
                    tmp.Mapping = r["Mapping"].ToString();

                    tmp.AreaHa = Convert.ToDecimal(r["AreaHa"].ToString()).ToString("#0.00");

                    // 判斷是否需要找林班事業區
                    if (tmp.Mapping == "1") // 原本的系統就有地籍
                    {
                        DataTable hasland = CheckHasDist(tmp.LandCode);
                        if (hasland.Rows.Count > 0)
                        {
                            DataRow r1 = hasland.Rows[0];
                            tmp.Dist = r1["DistName"].ToString();
                            tmp.Wkng = r1["WkngName"].ToString();
                            tmp.Cmpt = r1["Cmpt"].ToString();
                        }
                    }
                    else if (tmp.Mapping == "2") // 有上傳地籍可以找林班事業區
                    {
                        DataTable Dist = GetLandDistInfo(tmp.Sno);
                        if (Dist.Rows.Count > 0)
                        {
                            DataRow r1 = Dist.Rows[0];
                            tmp.Dist = r1["DistName"].ToString();
                            tmp.Wkng = r1["WkngName"].ToString();
                            tmp.Cmpt = r1["Cmpt"].ToString();
                        }
                        else
                        {
                            tmp.Cmpt = "-";
                            tmp.Dist = "-";
                            tmp.Wkng = "-";
                        }
                    }
                    else if (tmp.Mapping == "0") // 沒有上傳也沒有找到地籍
                    {
                        tmp.Cmpt = "-";
                        tmp.Dist = "-";
                        tmp.Wkng = "-";
                    }

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        // 取得所有圖徵
        public List<InfoOverViewModel.BaseQueryMap> GetChangeLandMaps(ChangeEventModel.SearchLandList _postData)
        {
            List<InfoOverViewModel.BaseQueryMap> data = new List<InfoOverViewModel.BaseQueryMap>();

            try
            {
                string strSQL = @"
                    SELECT [FMT_FORESTRY_OTHERLAND_GEO].[OTHER_ID], [FMT_FORESTRY_OTHERLAND_GEO].[SHAPE84].STAsText() as WKT, [FMT_FORESTRY_OTHERLAND].[TYPE]
                    FROM [FMT_FORESTRY_OTHERLAND] 
                    INNER JOIN [FMT_FORESTRY_OTHERLAND_GEO] on [FMT_FORESTRY_OTHERLAND_GEO].[OTHER_ID] = [FMT_FORESTRY_OTHERLAND].[SID] 
                    WHERE [FMT_FORESTRY_OTHERLAND].[LIST_ID] = @containerid and [FMT_FORESTRY_OTHERLAND].[TYPE] = 1
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@containerid", _postData.ContainerId));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.BaseQueryMap tmp = new InfoOverViewModel.BaseQueryMap();

                    tmp.Sid = r["OTHER_ID"].ToString();
                    tmp.Mapping = r["TYPE"].ToString();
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
        // 取得異動關聯圖徵
        public List<InfoOverViewModel.BaseQueryMap> GetChangeAssociateLandMaps(ChangeEventModel.SearchLandList _postData)
        {
            List<InfoOverViewModel.BaseQueryMap> data = new List<InfoOverViewModel.BaseQueryMap>();

            try
            {
                string strSQL = @"
                    SELECT [FM_GEO_DATA].[SID], [FM_FORESTRY_LIST].[FM_ID] as fmid, [FM_GEO_DATA].[SHAPE84].STAsText() as WKT, [FMT_FORESTRY_OTHERLAND].[TYPE]
                    FROM [FMT_FORESTRY_OTHERLAND] 
                    INNER JOIN [FM_FORESTRY_LIST] on [FM_FORESTRY_LIST].[FC_ID] = [FMT_FORESTRY_OTHERLAND].[FC_ID]　
                    INNER JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID] = 1 AND [FM_FORESTRY_LIST].[FM_ID]=[FM_GEO_DATA].[FM_ID]
                    WHERE [FMT_FORESTRY_OTHERLAND].[LIST_ID] = @containerid and [FMT_FORESTRY_OTHERLAND].[TYPE] = 1
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@containerid", _postData.ContainerId));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    bool ishas = data.Exists((f) => f.Sid == r["fmid"].ToString());
                    if (ishas == true) continue;

                    InfoOverViewModel.BaseQueryMap tmp = new InfoOverViewModel.BaseQueryMap();

                    tmp.Sid = r["fmid"].ToString();
                    tmp.Mapping = r["TYPE"].ToString();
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
        public DataTable GetLandDistInfo(string listsno)
        {
            DataTable data = new DataTable();

            try
            {
                string strSQL = @"
                    SELECT DISTINCT TOP 1  [FM_C_DIST].[NAME] as DistName, [FM_C_WKNG].[NAME] as WkngName, [FM_FORESTRY_DATA].[CMPT] as Cmpt, [FCM_CONNECTION].[FC_RATIO]
                    FROM [FMT_FORESTRY_LAND]

                    INNER JOIN [FCM_CONNECTION] on [FCM_CONNECTION].[FC_ID]=[FMT_FORESTRY_LAND].[SID] and [FMT_FORESTRY_LAND].[FM_TYPE]=1
                    INNER JOIN [FM_FORESTRY_DATA] on [FCM_CONNECTION].[FM_ID]=[FM_FORESTRY_DATA].[SID]
                    INNER JOIN [FM_C_DIST] on [FM_C_DIST].[DID]=[FM_FORESTRY_DATA].[DIST]
                    INNER JOIN [FM_C_WKNG] on [FM_C_WKNG].[WID]=[FM_FORESTRY_DATA].[WKNG] and [FM_C_WKNG].[DIST]=[FM_FORESTRY_DATA].[DIST]

                    WHERE [FMT_FORESTRY_LAND].[SID]=@listsno 
                    ORDER BY [FCM_CONNECTION].[FC_RATIO] DESC;
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@listsno", listsno));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                data = dt;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public bool UploadTargetLandList(ChangeEventModel.UploadGeo _postData)
        {
            bool status = false;

            try
            {
                string strSQL = @"
                    DELETE FROM [FMT_FORESTRY_OTHERLAND_GEO] 
                    WHERE [OTHER_ID]=@LandList;
                    
                    INSERT INTO [FMT_FORESTRY_OTHERLAND_GEO] 
                    ( 
                        [OTHER_ID], [SHAPE84], [SHAPE97], [EPSG], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97], [UPDATETIME] 
                    )
                    VALUES
                    (
                        @LandList, geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97, GETDATE()
                    );

                    UPDATE [FMT_FORESTRY_OTHERLAND]
                    SET [MAPPING]='2'
                    WHERE [SID]=@LandList;
                ";

                var geomFactory = new GeometryFactory(new PrecisionModel(), 3826);
                var wktReader = new WKTReader(geomFactory);
                wktReader.IsOldNtsCoordinateSyntaxAllowed = false; // WKT Read要設定這個 告訴程式這個WKT不包含Z值

                var geometry = wktReader.Read(_postData.Wkt);
                IPolygon geomPolygon = geometry as IPolygon;

                var attributesTable = new AttributesTable();
                attributesTable.Add("SID", 0);

                var feature = new Feature(geometry, attributesTable);
                feature.Geometry.SRID = 3826;

                Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@LandList", _postData.LandListId));

                p.Add(new SqlParameter("@SHAPE84", strWGS84.Replace("Z", "")));
                p.Add(new SqlParameter("@SHAPE97", strWKT.Replace("Z", "")));

                p.Add(new SqlParameter("@EPSG", 3826));

                p.Add(new SqlParameter("@XMIN84", wgs84.EnvelopeInternal.MinX));
                p.Add(new SqlParameter("@XMAX84", wgs84.EnvelopeInternal.MaxX));
                p.Add(new SqlParameter("@YMIN84", wgs84.EnvelopeInternal.MinY));
                p.Add(new SqlParameter("@YMAX84", wgs84.EnvelopeInternal.MaxY));

                p.Add(new SqlParameter("@XMIN97", feature.Geometry.EnvelopeInternal.MinX));
                p.Add(new SqlParameter("@XMAX97", feature.Geometry.EnvelopeInternal.MaxX));
                p.Add(new SqlParameter("@YMIN97", feature.Geometry.EnvelopeInternal.MinY));
                p.Add(new SqlParameter("@YMAX97", feature.Geometry.EnvelopeInternal.MaxY));

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                string tSQL = @"
                    SELECT MAX([SID]) as maxsid FROM [FMT_FORESTRY_OTHERLAND_GEO];
                ";
                DataTable dt = baseDao.getDataTable(tSQL);

                int tindex = Int32.Parse(dt.Rows[0]["maxsid"].ToString());
                UpdateLandConnection(tindex - 1, tindex);

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public bool DeleteLandList(ChangeEventModel.PostBaseQuery _postData)
        {
            bool status = false;

            try
            {
                if (_postData.Sid.Count == 0)
                {
                    return status;
                }

                string strSQL = @"
                    DELETE FROM [FMT_FORESTRY_OTHERLAND]
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                string wstring = @"";
                int count = 0;
                foreach (string r in _postData.Sid)
                {
                    if (wstring == "")
                        wstring += " WHERE ";
                    else
                        wstring += " OR ";

                    wstring += " [SID]=@SID_" + count + " ";

                    p.Add(new SqlParameter("@SID_" + count, r));

                    count++;
                }

                strSQL += wstring;

                int t = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                string tSQL = @"
                    DELETE FROM [FMT_FORESTRY_OTHERLAND_GEO]
                ";

                List<SqlParameter> p2 = new List<SqlParameter>();

                string wstring2 = @"";
                int count2 = 0;
                foreach (string r in _postData.Sid)
                {
                    if (wstring2 == "")
                        wstring2 += " WHERE ";
                    else
                        wstring2 += " OR ";

                    wstring2 += " [OTHER_ID]=@SID_" + count2 + " ";

                    p2.Add(new SqlParameter("@SID_" + count2, r));

                    count2++;
                }

                tSQL += wstring2;


                int t2 = baseDao.getExecuteNonQuery(tSQL, p2.ToArray());

                status = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        // 更新CONNECTION表
        public bool UpdateLandConnection(int startindx, int endindex)
        {
            bool status = false;

            try
            {
                bool UpdateLand = Project.RunProject("LandConnection.json", true, null, null, startindx, endindex);

                status = UpdateLand;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public ChangeEventModel.UploadGeo GetTargetLandMap(ChangeEventModel.UploadGeo _postData)
        {
            ChangeEventModel.UploadGeo data = new ChangeEventModel.UploadGeo();

            try
            {
                string strSQL = @"
                    SELECT TOP 1 [OTHER_ID], [SHAPE97].STAsText() as WKT 
                    FROM [FMT_FORESTRY_OTHERLAND_GEO] 
                    WHERE [OTHER_ID]=@LandListId
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@LandListId", _postData.LandListId));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    data.LandListId = dt.Rows[0]["OTHER_ID"].ToString();
                    data.Wkt = dt.Rows[0]["WKT"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.BaseQueryMap> GetBaseQueryMap(ChangeEventModel.PostBaseQuery _postData)
        {
            List<InfoOverViewModel.BaseQueryMap> data = new List<InfoOverViewModel.BaseQueryMap>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FC_ID], [SHAPE97].STAsText() as WKT 
                    FROM [FC_GEO_DATA]
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                string where = " WHERE ";
                int i = 0;
                foreach (string r in _postData.Sid)
                {
                    if (i != 0)
                        where += " OR ";

                    p.Add(new SqlParameter("@SID_" + i, r));

                    where += " [FC_ID] = @SID_" + i + " ";

                    i++;
                }

                if (where != " WHERE ")
                    strSQL += where;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.BaseQueryMap tmp = new InfoOverViewModel.BaseQueryMap();

                    tmp.Sid = r["FC_ID"].ToString();
                    tmp.Wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            return data;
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
        // 取得異動統計列表
        public List<ChangeEventModel.SearchListItem> GetChangeSearchList(ChangeEventModel.PostSearchQuery _postData)
        {
            List<ChangeEventModel.SearchListItem> data = new List<ChangeEventModel.SearchListItem>();

            try
            {
                string strSQL = @"
                    SELECT [FMT_FORESTRY_OTHERLAND].*, SUBSTRING([FMT_FORESTRY_LIST].[UID], 1, 3) as [YEAR], [FMT_FORESTRY_LIST].[C_DIST_DID], [FMT_FORESTRY_LIST].[CHANGE_TYPE], [FMT_FORESTRY_LIST].[CHANGE_TYPE_SUB], [FMT_FORESTRY_LIST].[FARM_NO],
                           [FMT_FORESTRY_LIST].[FOREST_NO], [FC_C_TOWN].[TOWN_C], [FC_C_COUNTY].[COUNTY_C], [FMT_FORESTRY_OTHERLAND].[SC_NAME], [FMT_FORESTRY_OTHERLAND].[PM_NO], [FMT_FORESTRY_OTHERLAND].[PC_NO], [FMT_FORESTRY_OTHERLAND].[LAND_CODE], [FMT_FORESTRY_OTHERLAND].[AREA],
                           [FMT_FORESTRY_OTHERLAND].[MAPPING], [FMT_FORESTRY_LIST].[SID] as CONTAINER_ID
                    FROM [FMT_FORESTRY_LIST]
                    LEFT JOIN [FMT_FORESTRY_OTHERLAND] on [FMT_FORESTRY_LIST].[SID] = [FMT_FORESTRY_OTHERLAND].[LIST_ID] 
                    LEFT JOIN [FC_C_COUNTY] on [FC_C_COUNTY].[COUNTY] = [FMT_FORESTRY_OTHERLAND].[COUNTY_CODE] 
                    LEFT JOIN [FC_C_TOWN] on [FC_C_TOWN].[TOWN] = [FMT_FORESTRY_OTHERLAND].[TOWN_CODE] AND [FC_C_TOWN].[COUNTY] = [FMT_FORESTRY_OTHERLAND].[COUNTY_CODE] 
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                string wherestr = "WHERE [FMT_FORESTRY_LIST].[CHECK_STATUS] is not null";
                if (_postData.State != null && _postData.State != "-1")
                {
                    wherestr = "WHERE [FMT_FORESTRY_LIST].[CHECK_STATUS]=@CheckStatus ";
                    p.Add(new SqlParameter("@CheckStatus", _postData.State));
                }

                if (_postData.Year != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " SUBSTRING([FMT_FORESTRY_LIST].[UID], 1, 3)=@Year ";
                    p.Add(new SqlParameter("@YEAR", _postData.Year));

                    wherestr += " ) ";
                }
                if (_postData.County != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_OTHERLAND].[COUNTY_CODE]=@County ";
                    p.Add(new SqlParameter("@County", _postData.County));

                    wherestr += " ) ";
                }
                if (_postData.Town != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_OTHERLAND].[TOWN_CODE]=@Town ";
                    p.Add(new SqlParameter("@Town", _postData.Town));

                    wherestr += " ) ";
                }
                if (_postData.Sec != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_OTHERLAND].[SC_NO]=@Sec ";
                    p.Add(new SqlParameter("@Sec", _postData.Sec));

                    wherestr += " ) ";
                }
                if (_postData.LandNo1 != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_OTHERLAND].[PM_NO]=@LandNo1 ";
                    p.Add(new SqlParameter("@LandNo1", _postData.LandNo1));

                    wherestr += " ) ";
                }
                if (_postData.LandNo2 != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_OTHERLAND].[PC_NO]=@LandNo2 ";
                    p.Add(new SqlParameter("@LandNo2", _postData.LandNo2));

                    wherestr += " ) ";
                }
                if (_postData.LandCode != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_OTHERLAND].[LAND_CODE]=@LandCode ";
                    p.Add(new SqlParameter("@LandCode", _postData.LandCode));

                    wherestr += " ) ";
                }
                if (_postData.Dep != null)
                {
                    wherestr += " AND ( ";
                    
                    wherestr += " [FMT_FORESTRY_LIST].[C_DIST_DID]=@Dep ";
                    p.Add(new SqlParameter("@Dep", _postData.Dep));

                    wherestr += " ) ";
                }
                if (_postData.Uid != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_LIST].[UID]=@ChangeType ";
                    p.Add(new SqlParameter("@ChangeType", _postData.Uid));

                    wherestr += " ) ";
                }
                if (_postData.Unit != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_LIST].[DID]=@Unit ";
                    p.Add(new SqlParameter("@Unit", _postData.Unit));

                    wherestr += " ) ";
                }
                if (_postData.Startdate != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_LIST].[CREATETIME]>=@Startdate ";
                    p.Add(new SqlParameter("@Startdate", _postData.Startdate));

                    wherestr += " ) ";
                }
                if (_postData.Enddate != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_LIST].[CREATETIME]<=@Enddate ";
                    p.Add(new SqlParameter("@Enddate", _postData.Enddate));

                    wherestr += " ) ";
                }
                if (_postData.Land != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_LIST].[TITLE]=@Land ";
                    p.Add(new SqlParameter("@Land", _postData.Land));

                    wherestr += " ) ";
                }
                if (_postData.ChangeType != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_LIST].[CHANGE_TYPE]=@ChangeType ";
                    p.Add(new SqlParameter("@ChangeType", _postData.ChangeType));

                    wherestr += " ) ";
                }
                if (_postData.ChangeTypeSub != null)
                {
                    wherestr += " AND ( ";

                    wherestr += " [FMT_FORESTRY_LIST].[CHANGE_TYPE_SUB]=@ChangeTypeSub ";
                    p.Add(new SqlParameter("@ChangeTypeSub", _postData.ChangeTypeSub));

                    wherestr += " ) ";
                }

                strSQL += wherestr;

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ChangeEventModel.SearchListItem tmp = new ChangeEventModel.SearchListItem();
                    // 判斷是否需要找林班事業區
                    if (r["MAPPING"].ToString() == "1") // 原本的系統就有地籍
                    {
                        DataTable hasland = CheckHasDist(r["LAND_CODE"].ToString());
                        if (hasland.Rows.Count > 0)
                        {
                            DataRow r1 = hasland.Rows[0];
                            tmp.DistName = r1["DistName"].ToString();
                            tmp.WkngName = r1["WkngName"].ToString();
                            tmp.Cmpt = r1["Cmpt"].ToString();
                        }
                        else
                        {
                            tmp.Cmpt = "-";
                            tmp.DistName = "-";
                            tmp.WkngName = "-";
                        }
                    }
                    else if (r["MAPPING"].ToString() == "2") // 有上傳地籍可以找林班事業區
                    {
                        DataTable Dist = GetLandDistInfo(r["SID"].ToString());
                        if (Dist.Rows.Count > 0)
                        {
                            DataRow r1 = Dist.Rows[0];
                            tmp.DistName = r1["DistName"].ToString();
                            tmp.WkngName = r1["WkngName"].ToString();
                            tmp.Cmpt = r1["Cmpt"].ToString();
                        }
                        else
                        {
                            tmp.Cmpt = "-";
                            tmp.DistName = "-";
                            tmp.WkngName = "-";
                        }
                    }
                    else if (r["MAPPING"].ToString() == "0") // 沒有上傳也沒有找到地籍
                    {
                        tmp.Cmpt = "-";
                        tmp.DistName = "-";
                        tmp.WkngName = "-";
                    }

                    if (_postData.Dist != null)
                    {
                        if (_postData.Dist != tmp.DistName)
                            continue;
                    }
                    if (_postData.Wkng != null)
                    {
                        if (_postData.Wkng != tmp.WkngName)
                            continue;
                    }
                    if (_postData.Cmpt != null)
                    {
                        if (_postData.Cmpt != tmp.Cmpt)
                            continue;
                    }

                    tmp.ContainerId = r["CONTAINER_ID"].ToString();
                    tmp.Year = r["YEAR"].ToString();
                    tmp.Dep = r["C_DIST_DID"].ToString();
                    tmp.ChangeType = r["CHANGE_TYPE"].ToString();
                    tmp.ChangeTypeSub = r["CHANGE_TYPE_SUB"].ToString();
                    tmp.FarmNo = r["FARM_NO"].ToString();
                    tmp.ForestNo = r["FOREST_NO"].ToString();
                    tmp.County = r["COUNTY_C"].ToString();
                    tmp.Town = r["TOWN_C"].ToString();
                    tmp.LandName = r["SC_NAME"].ToString();
                    tmp.LandNo = r["PM_NO"].ToString() + "-" + r["PC_NO"].ToString();
                    tmp.LandCode = r["LAND_CODE"].ToString();
                    tmp.AreaHa = r["AREA"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            return data;
        }
        public bool CancelChangeEvnet(ChangeEventModel.CancelPost _postData)
        {
            bool success = false;

            try
            {
                string strSQL = @"
                    UPDATE [FMT_FORESTRY_LIST] 
                    SET [CHECK_STATUS]=4, [CANCEL_USERID]=@CANCEL_USERID, [CANCELTIME]=@CANCELTIME, [CANCEL_NOTE]=@CANCEL_NOTE 
                    WHERE [SID]=@SID
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postData.SId));
                p.Add(new SqlParameter("@CANCEL_USERID", _postData.CancelUserid));
                p.Add(new SqlParameter("@CANCELTIME", _postData.CancelDate));
                p.Add(new SqlParameter("@CANCEL_NOTE", _postData.CancelNote));

                baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                success = true;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            return success;
        }
        public String GetAreaHa(ChangeEventModel.PostSearchLandCode _postData)
        {
            String result = "-1";

            try
            {
                ChangeEventModel.PostSearchLandCode tmp = new ChangeEventModel.PostSearchLandCode();
                tmp.County = _postData.County;
                tmp.Town = _postData.Town;
                tmp.LandName = _postData.LandName;
                tmp.LandNo = FormatLandCode(_postData.LandNo);
                tmp.AreaHa = _postData.AreaHa;

                // 取得縣市 鄉鎮 編碼
                ChangeEventModel.PostitionData pd = GetPositionData(tmp.County, tmp.Town);

                ChangeEventModel.LandCodeData landdata = FindLandCode(tmp); // 找 LANDCODE 是否存在

                DataTable hasland = new DataTable();

                if (landdata.LandCode != "" && landdata.LandCode != null) // 有組出 LANDCODE 判斷是否存在系統內
                {
                    hasland = CheckHasLandCode(landdata.LandCode);

                    if (hasland.Rows.Count > 0) //有找到 landcode
                    {
                        result = hasland.Rows[0]["REG_AREA"].ToString();

                        /* DataTable haszone = new DataTable();
                        // 檢查事業區
                        haszone = CheckHasDist(landdata.LandCode);
                        if (haszone.Rows.Count == 0) // 沒有找到事業區時
                        {
                            // 用landCode找資料庫裏面的登記面積
                            result = hasland.Rows[0]["REG_AREA"].ToString();
                        }
                        else // 有找到事業區
                        {
                            result = haszone.Rows[0]["AreaHa"].ToString();
                        } */
                    }
                    else // 沒有找到 landcode
                    {
                        
                    }
                }
                else // 沒有組出 LANDCODE 的情況
                {
                    
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            return result;
        }
        public ChangeEventModel.ChangeData GetChangeData(ChangeEventModel.PostSearchQuery _postData)
        {
            ChangeEventModel.ChangeData result = new ChangeEventModel.ChangeData();

            try
            {
                string strSQL = @"
                    SELECT DISTINCT [FMT_FORESTRY_LIST].*, [US_ACCOUNT].[USER_NAME] as UserName
                    FROM [FMT_FORESTRY_LIST]
                    INNER JOIN [FCM_CONNECTION] on [FMT_FORESTRY_LIST].[CREATE_USERID]=[FCM_CONNECTION].[USER_ID]
                    INNER JOIN [FC_MAIN_DATA] on [FC_MAIN_DATA].[SID]=[FCM_CONNECTION].[FC_ID]
                    INNER JOIN [US_ACCOUNT] on [US_ACCOUNT].[SID]=[FMT_FORESTRY_LIST].[CREATE_USERID]

                    WHERE [FC_MAIN_DATA].[LAND_CODE]=@LANDCODE AND CHECK_STATUS='3'
                ";

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@LANDCODE", _postData.LandCode));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[dt.Rows.Count - 1];

                    result.UID = r["UID"].ToString();
                    result.CreateTime = r["CREATETIME"].ToString();
                    result.Dep = r["C_DIST_DID"].ToString();
                    result.CreateUser = r["UserName"].ToString();
                    result.ChangeType = r["CHANGE_TYPE"].ToString();
                    result.ChangeTypeSub = r["CHANGE_TYPE_SUB"].ToString();
                    result.CheckNote = r["CHECK_NOTE"].ToString();

                    // 取得對應的檔案資料
                    string fSQL = string.Empty;
                    fSQL = string.Format(@"
                        SELECT * FROM [FMT_FORESTRY_FILE]
                        WHERE [LIST_ID]=@UID;
                    ");

                    List<SqlParameter> p2 = new List<SqlParameter>();
                    p2.Add(new SqlParameter("@UID", r["SID"].ToString()));

                    DataTable dt2 = baseDao.getDataTable(fSQL, p2.ToArray());

                    List<ChangeEventModel.File> files = new List<ChangeEventModel.File>();
                    foreach (DataRow r2 in dt2.Rows)
                    {
                        ChangeEventModel.File f = new ChangeEventModel.File();
                        f.FilePath = r2["PATH"].ToString();
                        f.Filename = r2["FILENAME"].ToString();
                        f.Savename = r2["SAVENAME"].ToString();
                        f.FileId = r2["SID"].ToString();

                        files.Add(f);
                    }

                    result.Files = files;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            return result;
        }
    }
}