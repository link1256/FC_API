using System;
using System.Collections.Generic;
using Cadastral.Dao.Centimeter;
using Microsoft.AspNetCore.Hosting;
using GeoAPI.Geometries;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using NetTopologySuite.IO.KML;
using System.IO;
using Microsoft.Extensions.Configuration;
using System.IO.Compression;
using System.Text;
using System.Data;
using Cadastral.Enums;
using StandardAddress_API.Util;

namespace Cadastral.Bll.Centimeter
{
    public class CentimeterBll : _baseBll
    {
        CentimeterDao Dao;
        public CentimeterBll(IWebHostEnvironment webHostEnvironment)
        {
            Dao = new CentimeterDao(webHostEnvironment);
        }
        public ApiResult GetAssociateOptionMaps(CentimeterModel.PostSearchList _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<CentimeterModel.AssociateOptionMap> data = Dao.GetAssociateOptionMaps(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {
                
            }

            return Result;
        }
        public ApiResult GetTargetLandInfo(CentimeterModel.PostSearchTarget _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                CentimeterModel.AssociateOption data = Dao.GetTargetLandInfo(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult UpdateLandInfo(CentimeterModel.PostUpdateTarget _postData)
        {
            ApiResult Result = new ApiResult(new object());
            string stauts = "-1";
            try
            {
                bool s = Dao.UpdateLandInfo(_postData);

                if (s == true) stauts = "1";
            }
            catch (Exception ex)
            {

            }

            Result.Data = stauts;

            return Result;
        }
        public ApiResult GetCentimeterRecordList(CentimeterModel.PostRecordSearch _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<CentimeterModel.RecordListItem> data = Dao.GetCentimeterRecordList(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
        }
        public ApiResult GetTopFMOptionMaps(CentimeterModel.PostFMSearch _postData)
        {
            ApiResult Result = new ApiResult(new object());

            try
            {
                List<CentimeterModel.AssociateOptionMap> data = Dao.GetTopFMOptionMaps(_postData);

                Result.Data = data;
            }
            catch (Exception ex)
            {

            }

            return Result;
            
        }
        public byte[] GetChangeSearchListExcel(CentimeterModel.PostRecordSearch _postData, string sheetName, FileTypeEnum outputType)
        {
            byte[] rc = null;

            try
            {
                List<CentimeterModel.RecordListItem> d = Dao.GetCentimeterRecordList(_postData);

                DataTable data = new DataTable();
                List<String> columns = new List<String>() {
                    "釐整日期",
                    "釐整人員",
                    "縣市",
                    "鄉鎮市區",
                    "地段",
                    "地號",
                    "地籍編碼",
                    "釐整前林區管理處",
                    "釐整前事業區",
                    "釐整前林班",
                    "釐整後林區管理處",
                    "釐整後事業區",
                    "釐整後林班"
                };

                FromDataTable.CreateTableDefinition(data, "圖徵異動列表", columns);

                foreach (CentimeterModel.RecordListItem r in d)
                {
                    DataRow tmp = data.NewRow();

                    tmp["釐整日期"] = r.UpdateTime;
                    tmp["釐整人員"] = r.UpdateUserName;
                    tmp["縣市"] = r.CountyName;
                    tmp["鄉鎮市區"] = r.TownName;
                    tmp["地段"] = r.LandName;
                    tmp["地號"] = r.LandNo;
                    tmp["地籍編碼"] = r.LandCode;
                    tmp["釐整前林區管理處"] = r.PreDistName;
                    tmp["釐整前事業區"] = r.PreWkngName;
                    tmp["釐整前林班"] = r.PreCmpt;
                    tmp["釐整後林區管理處"] = r.DistName;
                    tmp["釐整後事業區"] = r.WkngName;
                    tmp["釐整後林班"] = r.Cmpt;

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
                ex.ToString();
            }

            return rc;
        }
    }
}