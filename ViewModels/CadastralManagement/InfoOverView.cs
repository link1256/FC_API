using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class InfoOverViewModel
    {
        // 下拉縣市資料
        public class CountyData
        {
            public string Name { get; set; }
            public string Code { get; set; }
        }
        // 下拉鄉鎮資料
        public class TownData
        {
            public string Name { get; set; }
            public string Code { get; set; }
            public string County { get; set; }
        }
        // 下拉地段選單
        public class LandData
        {
            public string Sec { get; set; }
            public string Sec_sub { get; set; }
            public string Sec_code { get; set; }
            public string Unit { get; set; }
            public string County { get; set; }
        }
        // 查詢結果選單
        public class QueryLandData
        {
            public string Sid { get; set; }
            public string CountyName { get; set; }
            public string TownName { get; set; }
            public string LandName { get; set; }
            public string Pm_pc { get; set; }
            public string Wkt { get; set; }
            public string Status { get; set; }
        }
        // 查詢用Post
        public class PostQuery
        {
            public string Sid { get; set; }
            public string CountyCode { get; set; }
            public string TownCode { get; set; }
            public string LandCode { get; set; }
            public string PmNo { get; set; }
            public string PcNo { get; set; }
            public string LandNo { get; set; }
            public string MultiLandNo { get; set; }
            public string SearchX { get; set; }
            public string SearchY { get; set; }
            public string FileName { get; set; }
            public string ShpName { get; set; }
            public string Manager { get; set; }
            public string[] Zoning { get; set; }
            public string Wkng { get; set; }
        }
        public class PostQuery2
        {
            public string[] Sid { get; set; }
            public string FileName { get; set; }
            public string ShpName { get; set; }
        }
        public class QuerySingleData
        {
            public LandBaseInfo BaseData { get; set; }
            public BaseQueryMap BaseMap { get; set; }
            public List<OwnerInfo> OwnerData { get; set; }
            public List<AssociateForestData> ForestData { get; set; }
            public List<AssociateProtectionData> ProtectionData { get; set; }
            public List<AssociateRecreationData> RecreationData { get; set; }
            public List<AssociateResearchData> ResearchData { get; set; }
            public List<AssociateGreenMeshBelt> GreenMeshBelt { get; set; }
            public List<AssociateGreenNetworkFocus> GreenNetworkFocus { get; set; }
            public bool IsForsetLand { get; set; }
        }
        // 標示部資料
        public class LandBaseInfo
        {
            public string LandCode { get; set; } //地籍編碼
            public string Area_ha { get; set; } //登記面積
            public string RegDate { get; set; } //登記日期
            public string RegName { get; set; } //登記類型
            public string ZoningName { get; set; } //使用分區
            public string LcLassName { get; set; } //使用類別
            public string IsUrban { get; set; } //都市計畫區
            public string UrbanType { get; set; } //都市計畫類別
            public string AlValue { get; set; } //公告現值
            public string AlPrice { get; set; } //公告地價
            public string Ver { get; set; } //地籍版本
            public string OVer { get; set; }
            public string County { get; set; }
            public string Town { get; set; }
            public string Unit { get; set; }
            public string UnitCode { get; set; }
            public string Sec { get; set; }
            public string LandNo { get; set; }
        }
        // 權部用
        public class OwnerInfo
        {
            public string Own { get; set; } // 權屬類型
            public string OwnerName { get; set; } // 所有權人
            public string Manager { get; set; } // 管理單位
            public string SourceName { get; set; } // 資料來源
            public string Ver { get; set; }// 版本
            public string Ratios { get; set; }
            public string Ratiom { get; set; }
        }
        // 關聯國有事業林區
        public class AssociateForestData
        {
            public string Sid { get; set; }
            public string DistName { get; set; } //管處名稱
            public string WeildName { get; set; } //事業區名稱
            public string Cmpt { get; set; } //林班號碼
            public string HasNew { get; set; }
            public string Ratio { get; set; }
            public string Wkt { get; set; }
        }
        // 關聯保安林
        public class AssociateProtectionData
        {
            public string Sid { get; set; } //異動編號
            public string DistName { get; set; } //管處名稱
            public string PfName { get; set; } //保安林種類名稱
            public string Pfid { get; set; } //保安林編號
            public string HasNew { get; set; }
            public string Ratio { get; set; }
            public string Wkt { get; set; }
        }
        // 關聯森林遊樂區
        public class AssociateRecreationData
        {
            public string Sid { get; set; } //異動編號
            public string DistName { get; set; } //管處名稱
            public string ReName { get; set; } //遊樂區名稱
            public string HasNew { get; set; }
            public string Ratio { get; set; }
            public string Wkt { get; set; }
        }
        // 關聯實驗林
        public class AssociateResearchData
        {
            public string Sid { get; set; } //異動編號
            public string Name { get; set; } //實驗林名稱
            public string FName { get; set; }
            public string Manager { get; set; } //管理單位
            public string HasNew { get; set; }
            public string Ratio { get; set; }
            public string Wkt { get; set; }
        }
        // 關聯綠網軸帶
        public class AssociateGreenMeshBelt
        {
            public string Sid { get; set; } //異動編號
            public string Name { get; set; } //綠網軸帶名稱
            public string FName { get; set; }
            public string Manager { get; set; } //管理單位
            public string HasNew { get; set; }
            public string Ratio { get; set; }
            public string Wkt { get; set; }
        }
        // 關聯綠網關注區
        public class AssociateGreenNetworkFocus
        {
            public string Sid { get; set; } //異動編號
            public string Name { get; set; } //綠網關注區名稱
            public string FName { get; set; }
            public string Manager { get; set; } //管理單位
            public string HasNew { get; set; }
            public string Ratio { get; set; }
            public string Wkt { get; set; }
        }
        // FC_MAIN_DATA選中的圖徵
        public class BaseQueryMap
        {
            public string Sid { get; set; }
            public string Mapping { get; set; }
            public string Wkt { get; set; }
        }
        public class BaseQueryMaps
        {
            public List<BaseQueryMap> baseMap { get; set; }
            public List<BaseQueryMap> assMap { get; set; }
        }
        public class WktsToShp
        {
            public string Sid { get; set; }
            public string FileName { get; set; }
            public string ShpName { get; set; }
            public string County { get; set; }
            public string Town { get; set; }
            public string LandCode { get; set; }
            public string Sec { get; set; }
            public string LandNo { get; set; }
            public string RegArea { get; set; }
            public string Unit { get; set; }
            public string Manager { get; set; }
            public string Owner { get; set; }
            public string Landnodash { get; set; }
            public string Version { get; set; }
            public string OVersion { get; set; }
            public string RegDate { get; set; }
            public string LclassName { get; set; }
            public string ZoningName { get; set; }
            public string IsUrban { get; set; }
            public string UrbanType { get; set; }
            public string[] Wkts { get; set; }
            public ProjectManagementModel.ForestDetailData ForestDetail { get; set; }
            public ProjectManagementModel.ProtectionDetailData ProtectionDetail { get; set; }
            public ProjectManagementModel.FMOtherDetailData OtherDetail { get; set; }
        }
        public class PostOwner
        {
            public string Unit { get; set; } //事務所代碼
            public string Sec { get; set; } //段號
            public string No { get; set; } //地號
        }
        public class PostAssociateOption
        {
            public string Find { get; set; }
            public string Fmid { get; set; }
            public string Type { get; set; }
            public string ShpName { get; set; }
            public string FileName { get; set; }
        }
        public class AssociateOption
        {
            public string Fcid { get; set; } //FC編號
            public string LandCode { get; set; } //地籍編碼
            public string CityName { get; set; } //縣市名稱
            public string TownName { get; set; } //鄉鎮名稱
            public string LandName { get; set; } //地段名稱
            public string RegArea { get; set; } //登記面積
            public string ZoningName { get; set; } //使用分區
            public string LclassName { get; set; } //使用分類
            public string IsUrban { get; set; }
            public string UrbanType { get; set; }
            public string PmNo { get; set; } //母號
            public string PcNo { get; set; } //子號
            public string RegDate { get; set; }
            public string Own { get; set; }
            public string Manager { get; set; }
            public string HasNew { get; set; }
            public string Sec { get; set; }
            public string LandNo { get; set; }
            public string Unit { get; set; }
            public string Wkt { get; set; }
            public string Ratio { get; set; }
            public string Version { get; set; }
            public string OVersion { get; set; }
        }
        public class ExportShpItem
        {
            public string LandCode { get; set; }
            public string County { get; set; }
            public string Town { get; set; }
            public string Unit { get; set; }
            public string LandName { get; set; }
            public string LandNo { get; set; }
            public string PmNo { get; set; }
            public string PcNo { get; set; }
            public string AreaHA { get; set; }
            public string Manage { get; set; }
            public string RegDate { get; set; }
            public string ZoningName { get; set; }
            public string LclassName { get; set; }
            public string IsUrban { get; set; }
            public string UrbanType { get; set; }
            public string Version { get; set; }
            public string OVersion { get; set; }
            public string Own { get; set; }
            public string BuildDate { get; set; }
            public string Wkt { get; set; }
        }
        public class FcZoingItem
        {
            public string Name { get; set; }
            public string Code { get; set; }
        }
        public class FromFileReqRes
        {
            public List<InfoOverViewModel.QueryLandData> dlist { get; set; }
            public List<InfoOverViewModel.QueryLandData> ulist { get; set; }
            public int CorrectCount { get; set; }
            public int ErrorCount { get; set; }
        }
        public class BatchImportResult
        {
            public List<QueryLandData> dlist { get; set; }
            public List<BatchImportRow> ulist { get; set; }
            public int CorrectCount { get; set; }
            public int ErrorCount { get; set; }
        }
        public class BatchImportRow
        {
            public int ExcelRow { get; set; }
            public string CountyName { get; set; }
            public string TownName { get; set; }
            public string LandName { get; set; }
            public string Pm_pc { get; set; }
            public string Status { get; set; }
            public string MatchDetail { get; set; }
        }
        public class PostFcNotification
        {
            public string Fcid { get; set; }
        }
        public class FcNotificationList
        {
            public List<FcNotificationItem> List { get; set; }
            public int TotalCount { get; set; }
        }
        public class FcNotificationItem
        {
            public string Sid { get; set; }
            public string Fcid { get; set; }
            public string CreateTime { get; set; }
            public string UserName { get; set; }
            public string Note { get; set; }
            public string LandCode { get; set; }
            public bool CanEdit { get; set; }
        }
        public class PostUploadFMProtectionTest
        {
            public string sid { get; set; }
            public string fmid { get; set; }
            public string fileid { get; set; }
            public string filetype { get; set; }
            public string checkratio { get; set; }
            public IFormFileCollection files { get; set; }
        }
        public class PostFMProtectionLand
        {
            public string sid { get; set; }
        }
        public class FMProtectionLandList
        {
            public List<FMLandAreaItem> List { get; set; }
            public List<FMLandAreaItem> UploadList { get; set; }
        }
        public class FMLandAreaItem
        {
            public string sid { get; set; }
            public string status { get; set; } //地籍狀態
            public string attr { get; set; } //清冊屬性
            public string landcode { get; set; } //地籍編碼
            public string ratio { get; set; } //面積比例
            public string cityname { get; set; } //縣市
            public string townname { get; set; } //鄉鎮
            public string landname { get; set; } //地段
            public string pm_no { get; set; } //母號
            public string pc_no { get; set; } //子號
            public string zoingname { get; set; } //使用分區
            public string lclassname { get; set; } //使用類別
            public string isUrban { get; set; }
            public string urbanType { get; set; }
            public string areaha { get; set; } //登記面積
            public string regdate { get; set; } //更新時間
            public string ownertype { get; set; } //權別
            public string ownermanage { get; set; } //管理單位
            public string landno { get; set; }
            public string unit { get; set; }
            public string unitName { get; set; }
            public string over { get; set; }
            public string ver { get; set; }
            public string sec { get; set; }
            public string wkt { get; set; }
            public string wkt97 { get; set; }
            public string epsg { get; set; }
        }
    }
}

