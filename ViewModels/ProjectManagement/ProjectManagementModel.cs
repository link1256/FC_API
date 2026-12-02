using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class ProjectManagementModel
    {
        public class DistListData //林管處列表用
        {
            public string DistId { get; set; } // 林管處編號
            public string DistName { get; set; } //管處名稱
        }
        public class WkngListData //事業區列表用
        {
            public string DistId { get; set; } // 林管處編號
            public string WkngName { get; set; } //事業區名稱
            public string Wid { get; set; } //事業區編號
        }
        public class PfidListData //保安林編號
        {
            public string DistId { get; set; } // 林管處編號
            public string Pfid { get; set; } // 保安林編號
        }
        public class ManagerListData //管理列表
        {
            public string Name { get; set; }
        }
        public class ForestData // 國有林事業區列表
        {
            public string Sid { get; set; } //異動編號
            public string Dist { get; set; }
            public string Area_ha { get; set; }
            public string Edition { get; set; }
            public string DistName { get; set; } //管處名稱
            public string Wkng { get; set; } //事業區編號
            public string WeildName { get; set; } //事業區名稱
            public string Cmpt { get; set; } //林班號碼
            public string Wkt { get; set; } // 84WKT
        }
        public class EarseData // 挖空的
        {
            public string Sid { get; set; } //異動編號
            public string Fcid { get; set; } //管處名稱
            public string Wkt { get; set; } // 84WKT
        }
        public class ProtectionNumber
        {
            public string Pfid { get; set; } //異動編號
        }
        public class ProtectionData
        {
            public string Sid { get; set; } //異動編號
            public string Dist { get; set; }
            public string Area_ha { get; set; }
            public string Edition { get; set; }
            public string Year { get; set; }
            public string DistName { get; set; } //管處名稱
            public string PfName { get; set; } //保安林種類名稱
            public string Pfid { get; set; } //保安林編號
            public string Wkt { get; set; } // 84WKT
        }
        public class RecreationData
        {
            public string Sid { get; set; } //異動編號
            public string DistName { get; set; } //管處名稱
            public string ReName { get; set; } //遊樂區名稱
            public string Wkt { get; set; } // 84WKT
        }
        public class ResearchData
        {
            public string Sid { get; set; } //異動編號
            public string Name { get; set; } //實驗林名稱
            public string Manager { get; set; } //管理單位
            public string Wkt { get; set; } // 84WKT
        }
        public class PostGetChangeForestData //新增異動取得國有林事業區列表
        {
            public string[] Dist { get; set; } //林管處編號
            public string[] Wid { get; set; } //事業區編號
            public string Cmpt { get; set; } //林班號
            public string Revision { get; set; } //修訂提示
        }
        public class PostGetChangeProtectionData
        {
            public string[] Dist { get; set; }  //林管處編號
            public string[] Pftype { get; set; } //保安林類型
            public string Revision { get; set; } //修訂提示
            public string Pfid { get; set; } //保安林編號
            public string Fmid { get; set; }
            public string Forest { get; set; }
        }
        public class PostAssociateOption
        {
            public string Find { get; set; }
            public string Fmid { get; set; }
            public string Type { get; set; }
            public string ShpName { get; set; }
            public string FileName { get; set; }
        }
        public class PostDistMapOption
        {
            public string Dist { get; set; }
            public string ShpName { get; set; }
            public string FileName { get; set; }
        }
        public class PostTypeMapOption
        {
            public string Type { get; set; }
            public string ShpName { get; set; }
            public string FileName { get; set; }
        }
        // 關聯項目的表格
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
            public string PmNo { get; set; } //母號
            public string PcNo { get; set; } //子號
            public string RegDate { get; set; }
            public string Own { get; set; }
            public string Manager { get; set; }
            public string HasNew { get; set; }
            public string Sec { get; set; }
            public string LandNo { get; set; }
            public string Unit { get; set; }
            public string Ratio { get; set; }
            public string Version { get; set; }
            public string OVersion { get; set; }
        }
        // 關聯項目的圖徵
        public class AssociateOptionMap
        {
            public string Fcid { get; set; }
            public string LandCode { get; set; }
            public string LandNo { get; set; }
            public string Wkt { get; set; }
        }
        public class AssociateOptionForest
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
            public string WkngName { get; set; }
            public string Cmpt { get; set; }
            public string RegDate { get; set; }
            public string Own { get; set; }
            public string Manager { get; set; }
            public string HasNew { get; set; }
            public string Sec { get; set; }
            public string LandNo { get; set; }
            public string Unit { get; set; }
            public string Ratio { get; set; }
            public string Version { get; set; }
            public string OVersion { get; set; }
            public string Wkt { get; set; }
        }
        public class PostDetailDataFind //尋找編輯資料用
        {
            public string id { get; set; } //編碼ID
            public string type { get; set; }
        }
        public class ForestDetailData //國有林事業區列表
        {
            public string Sid { get; set; } //異動編號
            public string Dist { get; set; }
            public string DistName { get; set; } //管處名稱
            public string WeildName { get; set; } //事業區名稱
            public string Wkng { get; set; }
            public string Cmpt { get; set; } //林班號碼
            public string Area_ha { get; set; }
            public string Edition { get; set; }
            public string UpdateTime { get; set; }
            public string Year { get; set; }
        }
        public class ProtectionDetailData //保安林列表
        {
            public string Sid { get; set; } //異動編號
            public string DistName { get; set; } //管處名稱
            public string PfName { get; set; } //保安林種類名稱
            public string Pfid { get; set; } //保安林編號
            public string Area_ha { get; set; }
            public string Edition { get; set; }
            public string Forest { get; set; }
            public string UpdateTime { get; set; }
            public string Dist { get; set; }
            public string Pid { get; set; }
            public string Year { get; set; }
        }
        public class RecreationDetailData
        {
            public string Sid { get; set; } //異動編號
            public string DistName { get; set; } //管處名稱
            public string Manager { get; set; } //管理單位
            public string ReName { get; set; } //遊樂區名稱
            public string ReName_EN { get; set; } //遊樂區名稱-英文
            public string Area_ha { get; set; } //面積
            public string Publish { get; set; }
            public string Edition { get; set; } //修訂資訊
            public string UpdateTime { get; set; }
        }
        public class ResearchDetailData
        {
            public string Sid { get; set; } //異動編號
            public string Manager { get; set; } //管理單位
            public string Name { get; set; } //名稱
            public string Note { get; set; } // 備註
            public string Area_ha { get; set; } //面積
            public string Edition { get; set; } //修訂資訊
            public string UpdateTime { get; set; }
        }
        public class PfTypeData
        {
            public string Pid { get; set; }
            public string PfTypeName { get; set; }
        }
        public class UpdataDetailData
        {
            public string id { get; set; }
            public string type { get; set; }
            public string area_ha { get; set; }
            public string edition { get; set; }
            public string manage { get; set; }
            public string name { get; set; }
            public string enname { get; set; }
            public string publish { get; set; }
            public string note { get; set; }
            public string subname { get; set; }
            public string announce { get; set; }
            public string date { get; set; }
            public string forest { get; set; }
            public string[] pid { get; set; }
        }
        public class PostFMOtherMangerList
        {
            public string option { get; set; }
            public string manager { get; set; }
        }
        public class FMOtherMangerListItem
        {
            public string value { get; set; }
            public string name { get; set; }
        }
        public class FMOtherDataListItem
        {
            public string sid { get; set; }
            public string typename { get; set; }
            public string manager { get; set; }
            public string name { get; set; }
            public string sub_name { get; set; }
            public string area_ha { get; set; }
            public string note { get; set; }
            public string edtion { get; set; }
            public string announce { get; set; }
            public string wkt { get; set; }
        }
        public class FMOtherDetailData
        {
            public string manager { get; set; }
            public string name { get; set; }
            public string sub_name { get; set; }
            public string area_ha { get; set; }
            public string note { get; set; }
            public string edtion { get; set; }
            public string announce { get; set; }
            public string date { get; set; }
            public string year { get; set; }
            public string month { get; set; }
        }
        public class FMProtectionTestData
        {
            public string dist { get; set; }
            public string manager { get; set; }
            public string pftype { get; set; }
            public string pftype_name { get; set; }
            public string pfid { get; set; }
            public string fmid { get; set; }
            public string year { get; set; }
            public string fristyear { get; set; }
            public int count { get; set; }
        }
        public class FMProtectionTestHistroyData
        {
            public string sid { get; set; }
            public string year { get; set; }
            public string type { get; set; }
            public string process { get; set; }
            public string undertaker { get; set; }
            public string note { get; set; }
            public string updatetime { get; set; }
            public string updateuser { get; set; }
        }
        public class PostEditFMProtectionTest
        {
            public string sid { get; set; }
            public string type { get; set; }
            public string fmid { get; set; }
            public string year { get; set; }
            public string note { get; set; }
            public string manage_user_id { get; set; }
            public string process { get; set; }
            public string ratio { get; set; }
            public string isother { get; set; }
            public string isbuffer { get; set; }
        }
        public class FMProtectionTestHistroyItem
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
            public string areaha { get; set; } //登記面積
            public string updatetime { get; set; } //更新時間
            public string ownertype { get; set; } //權別
            public string ownermanage { get; set; } //管理單位
            public string landno { get; set; }
            public string unit { get; set; }
            public string sec { get; set; }
            public string wkt { get; set; }
            public string epsg { get; set; }
        }
        public class FMProtectionLastHistroy
        {
            public string year { get; set; }
            public List<FMProtectionTestHistroyItem> hlist { get; set; }
            public List<FMProtectionTestHistroyItem> olist { get; set; }
        }
        public class PostUploadFMProtectionTest
        {
            public string sid { get; set; }
            public string fmid { get; set; }
            public string fileid { get; set; }
            public string filetype { get; set; }
            public IFormFileCollection files { get; set; }
        }
        public class FMProtectionTestHistroyMap
        {
            public List<string> nwkt { get; set; }
            public List<string> lwkt { get; set; }
        }
        public class PostFMProtectionProcessItem
        {
            public string sid { get; set; }
            public string county { get; set; }
            public string town { get; set; }
            public string landname { get; set; }
            public string landno { get; set; }
            public string areaha { get; set; }
            public string attr { get; set; }
        }
        public class FMProtectionFile
        {
            public string sid { get; set; }
            public string type { get; set; }
            public string filename { get; set; }
            public string savename { get; set; }
            public string path { get; set; }
        }
        public class FMProtectionListState
        {
            public string name { get; set; }
            public string format { get; set; }
            public string note { get; set; }
            public string order { get; set; }
            public string status { get; set; }
            public string template { get; set; }
        }
        public class FMProtectionDetailSHP
        {
            public string year { get; set; }
            public string pfid { get; set; }
            public string pid { get; set; }
            public string pf_c { get; set; }
            public string dist { get; set; }
            public string dist_c { get; set; }
            public string area_ha { get; set; }
            public string edtion { get; set; }
            public string wkt { get; set; }
            public string epsg { get; set; }
        }
        public class PostLandChangeCheckList
        {
            public string UserId { get; set; }
            public string[] County { get; set; }
            public string Town { get; set; }
            public string Sec { get; set; }
            public string Number1 { get; set; }
            public string Number2 { get; set; }
            public string Manage { get; set; }
            public string LandNo { get; set; }
            public string Note { get; set; }
            public string[] Zoning { get; set; }
            public string State { get; set; }
            public string ComState { get; set; }
            public int? Page { get; set; }
            public int? PageLength { get; set; }
        }
        public class LandChangeCheckItem
        {
            public string Id { get; set; }
            public string County { get; set; }
            public string Town { get; set; }
            public string Sec { get; set; }
            public string Number { get; set; }
            public string LandCode { get; set; }
            public string State { get; set; }
            public string ComState { get; set; }
            public string Note { get; set; }
            public string Over { get; set; }
        }
        public class DownloadVersion
        {
            public string text { get; set; }
            public string value { get; set; }
        }
        public class DownloadListTarget
        {
            public string sid { get; set; }
            public string county { get; set; }
            public string FileName { get; set; }
            public string ShpName { get; set; }
        }
        public class DownloadVersionList
        {
            public string Code { get; set; }
            public string County { get; set; }
            public string VersionText { get; set; }
            public string Text { get; set; }
            public string Version { get; set; }
        }
        public class AnnouncementFileList
        {
            public string Sid { get; set; }
            public string ClassName { get; set; }
            public string Name { get; set; }
            public string Note { get; set; }
            public string FileType { get; set; }
            public string Date { get; set; }
        }
    }
}
