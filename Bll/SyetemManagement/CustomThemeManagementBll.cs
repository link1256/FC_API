using System;
using System.Collections.Generic;
using Cadastral.Dao.SyetemManagement;
using Microsoft.AspNetCore.Hosting;
using static Cadastral.CustomThemeManagementModel;
using Cadastral.Enums;
using StandardAddress_API.Util;
using System.Data;
using Newtonsoft.Json;
using System.Globalization;

namespace Cadastral.Bll.SyetemManagement
{
    public class CustomThemeManagementBll : _baseBll
    {
        CustomThemeManagementDao Dao;
        public CustomThemeManagementBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new CustomThemeManagementDao(webHostEnvironment);
        }
        public ApiResult InsertNewCustomSearch(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            string status = "ERROR";
            ApiResult Result = new ApiResult(new object());
            try
            {
                int t = Dao.InsertNewCustomSearch(_postData);

                if (t > 0) status = "OK";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }
            Result.Data = status;

            return Result;
        }
        public ApiResult UpdateCustomSearch(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            string status = "ERROR";
            ApiResult Result = new ApiResult(new object());
            try
            {
                int t = Dao.UpdateCustomSearch(_postData);

                if (t > 0) status = "OK";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }
            Result.Data = status;

            return Result;
        }
        public ApiResult DeleteCustomSearch(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            string status = "ERROR";
            ApiResult Result = new ApiResult(new object());
            try
            {
                int t = Dao.DeleteCustomSearch(_postData);

                if (t > 0) status = "OK";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }
            Result.Data = status;

            return Result;
        }
        public ApiResult GetCustomThemeTable(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<CustomThemeManagementModel.CustomThemeTable> data = Dao.GetCustomThemeTable(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetTargetCustomTheme(CustomThemeManagementModel.PostCustomTheme _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                CustomThemeManagementModel.CustomThemeItem data = Dao.GetTargetCustomTheme(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetYearList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {

            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetWorkShopList(CustomThemeManagementModel.WorkShop _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<CustomThemeManagementModel.WorkShop> data = Dao.GetWorkShopList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetSearchList(CustomThemeManagementModel.SearchTheme _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<CustomThemeManagementModel.ResultTheme> data = Dao.GetSearchList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetMapList(CustomThemeManagementModel.PostLandCode _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<CustomThemeManagementModel.LandCodeMap> data = Dao.GetMapList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetSearchMergePolygon(CustomThemeManagementModel.SearchTheme _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                string data = Dao.GetSearchMergePolygon(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetSearchMergePolygon2(CustomThemeManagementModel.SearchTheme _postData)
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<string> type = new List<string>();
                if (_postData.Type != null)
                    type = _postData.Type;
                else
                {
                    for (int i = 1; i <= 4; i++)
                    {
                        type.Add(i.ToString());
                    }
                }

                List<string> wkts = new List<string>();
                for (int i = 0; i < type.Count; i++)
                {
                    if (type[i] == "1")
                    {
                        string wkt = Dao.GetSearchForestMergePolygon(_postData);
                        wkts.Add(wkt);
                    }
                    else if (type[i] == "2")
                    {
                        string wkt = Dao.GetSearchProtectMergePolygon(_postData);
                        wkts.Add(wkt);
                    }
                    else if (type[i] == "3")
                    {
                        string wkt = Dao.GetSearchRecreationMergePolygon(_postData);
                        wkts.Add(wkt);
                    }
                    else if (type[i] == "4")
                    {
                        string wkt = Dao.GetSearchResearchMergePolygon(_postData);
                        wkts.Add(wkt);
                    }
                }

                string r = Dao.MergeWkts(wkts);

                Result.Data = r;

                // Result.Data = wkt;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetCustomThemeList()
        {
            ApiResult Result = new ApiResult(new object());
            try
            {
                List<CustomThemeManagementModel.CustomTheme> data = Dao.GetCustomThemeList();

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetStaticParameter()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<CustomThemeManagementModel.ParameterListItem> data = Dao.GetStaticParameter();

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetNormalSearch(CustomThemeManagementModel.PostNormalSearch _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<CustomThemeManagementModel.NormalSearchItem> data = Dao.GetNormalSearch(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult InsertIntoCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string status = "ERROR";

            try
            {
                int t = Dao.InsertIntoCustomSearch(_postData);

                if (t > 0) status = "OK";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = status;

            return Result;
        }
        public ApiResult EditToCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string status = "ERROR";

            try
            {
                int t = Dao.EditToCustomSearch(_postData);

                if (t > 0) status = "OK";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = status;

            return Result;
        }
        public ApiResult GetEditCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            ApiResult Result = new ApiResult(new object());
            
            try
            {
                CustomDBPost data = Dao.GetEditCustomSearch(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult UpdateCustomStatus(CustomThemeManagementModel.CustomDBPost _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string status = "ERROR";

            try
            {
                int t = Dao.UpdateCustomStatus(_postData);

                if (t > 0) status = "OK";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = status;

            return Result;
        }
        public ApiResult DeleteTargetCustomSearch(CustomThemeManagementModel.CustomDBPost _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string status = "ERROR";

            try
            {
                int t = Dao.DeleteTargetCustomSearch(_postData);

                if (t > 0) status = "OK";
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            Result.Data = status;

            return Result;
        }
        public ApiResult GetCustomComboList()
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<CustomThemeManagementModel.ComboItem> data = Dao.GetCustomComboList();

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public ApiResult GetCustomComboData(CustomThemeManagementModel.CustomDBPost _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                ComboData data = Dao.GetCustomComboData(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return Result;
        }
        public byte[] GetCustomTableExcel(CustomThemeManagementModel.CustomPivotTable _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                tableElm vv1 = JsonConvert.DeserializeObject<tableElm>(_postData.Html);

                DataTable data = new DataTable();

                List<String> columns = new List<String>();
                columns.Add("title");
                for (int i = 0; i < vv1.thead.Count; i++)
                {
                    for (int j = 0; j < vv1.thead[i].ths.Count; j++)
                    {
                        if (vv1.thead[i].ths[j].value != "")
                        {
                            columns.Add(vv1.thead[i].ths[j].value);
                        }
                    }
                }

                FromDataTable.CreateTableDefinition(data, "查詢結果", columns);

                for (int i = 0; i < vv1.tbody.Count; i++)
                {
                    DataRow tmp = data.NewRow();
                    for (int j = 0; j < vv1.tbody[i].ths.Count; j++)
                    {
                        if (vv1.tbody[i].ths[j].value != "")
                        {
                            tmp[j] = vv1.tbody[i].ths[j].value;
                        }
                    }
                    data.Rows.Add(tmp);
                }

                if (data != null)
                {
                    rc = FromDataTable.Export(data, outputType, sheetName);

                    data.Clear();
                    data.Dispose();
                    data = null;
                }
            }
            catch (Exception ex)
            {
                Dao.WriteLog(ex.ToString());
            }

            return rc;
        }
    }
}