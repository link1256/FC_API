using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class ChangeEventModel
    {
        public class ContainerTable //異動列表
        {
            public string Sid { get; set; }
            public string Uid { get; set; } //編碼ID
            public string Title { get; set; } //異動名稱
            public string UserName { get; set; }
            public string UpdateTime { get; set; }
            public string DeptName { get; set; }
        }
        public class PostFind //尋找異動Post用
        {
            public string Uid { get; set; } //編碼ID
        }
        public class ChangeEventInfo //單筆資料內容
        {
            public string Uid { get; set; } //識別碼
            public string CreateUserName { get; set; } //建立者
            public string CreateTime { get; set; } //建立時間
            public string DistName { get; set; } //所屬單位
            public string Title { get; set; } //案由
            public string ChangeType { get; set; } //異動類型
            public string ChangeTypeSub { get; set; } //異動類型-副
            public string Fnumber { get; set; } //農委會會函公文文號
            public string Fdate { get; set; } //農委會會函發文日期
            public string Snumber { get; set; } //同意撥用函公文文號
            public string Sdate { get; set; } //同意撥用函發文日期
            public string UpdateUserName { get; set; } //最後編輯者ID
            public string UpdateTime { get; set; } //最後編輯時間
            public string Sent { get; set; } //是否送審狀態
            public string CheckUserName { get; set; } //負責審核ID
            public string CheckTime { get; set; } //負責審核時間
            public string CancelUserName { get; set; } //取消異動人員
            public string CancelTime { get; set; } //取消異動時間
            public string CancelNote { get; set; } //取消異動原因
            public string DeptName { get; set; }
            public List<File> Files { get; set; } //檔案List
        }
        public class File //檔案列表用
        {
            public string FileId { get; set; }
            public string Filename { get; set; }
            public string Savename { get; set; }
            public string FilePath { get; set; }
        }
        public class PostInsertNewChangeInfo //新增異動資料
        {
            public string CreateUserId { get; set; } //使用者SID
            public string Title { get; set; } //標題
            public string ChangeType { get; set; } //異動類型
            public string ChangeTypeSub { get; set; } //異動類型-副
            public string Deptid { get; set; } //使用者管處ID
            public string Did { get; set; } //使用者管處ID
            public string Fnumber { get; set; } //農委會會函公文文號
            public string Fdate { get; set; } //農委會會函發文日期
            public string Snumber { get; set; } //同意撥用函公文文號
            public string Sdate { get; set; } //同意撥用函發文日期
            public string CreateTime { get; set; } //建立時間
            public string CreateTime2 { get; set; } //建立時間2
            public IFormFileCollection files { get; set; }
        }
        public class PostEditChangeInfo //編輯異動資料
        {
            public string UpdataUid { get; set; } //編輯的異動資料ID
            public string UpdateUserId { get; set; } //使用者SID
            public string Title { get; set; } //案由
            public string Dep { get; set; } //申請單位
            public string ChangeType { get; set; } // 異動類型
            public string ChangeTypeSub { get; set; } // 異動類型-副
            public IFormFileCollection files { get; set; } //新上傳用檔案
            public List<string> deletefiles { get; set; } //刪除舊有檔案
            public string Sent { get; set; } //送審用
        }
        public class PostGetChangeForestData //新增異動取得國有林事業區列表
        {
            public string Dist { get; set; } //林管處編號
            public string Wid { get; set; } //事業區編號
            public string Revision { get; set; } //修訂提示
        }
        public class ChangeForestData //國有林事業區列表
        {
            public string Sid { get; set; } //異動編號
            public string DistName { get; set; } //管處名稱
            public string WeildName { get; set; } //事業區名稱
            public string Cmpt { get; set; } //林班號碼
            public string Wkt { get; set; } // 84WKT
        }
        public class PostGetChangeProtectionData //保安林列表
        {
            public string Dist { get; set; } //林管處編號
            public string Pfid { get; set; } //保安林編號
            public string Revision { get; set; } //修訂提示
        }
        public class ChangeProtectionData //保安林列表
        {
            public string Sid { get; set; } //異動編號
            public string DistName { get; set; } //管處名稱
            public string PfName { get; set; } //保安林種類名稱
            public string Pfid { get; set; } //保安林編號
            public string Wkt { get; set; } // 84WKT
        }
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
        public class PostEditDataFind //尋找編輯資料用
        {
            public string id { get; set; } //編碼ID
            public string type { get; set; }
        }
        public class ForestData //國有林事業區列表
        {
            public string Sid { get; set; } //異動編號
            public string Dist { get; set; }
            public string DistName { get; set; } //管處名稱
            public string Wkng { get; set; }
            public string WeildName { get; set; } //事業區名稱
            public string Edition { get; set; }
            public string Cmpt { get; set; } //林班號碼
            public string Area_ha { get; set; }
            public string Wkt { get; set; } // 84WKT
            public string Wkt97 { get; set; } // 97WKT
            public string UpdateTime { get; set; }
        }
        public class ProtectionData //保安林列表
        {
            public string Sid { get; set; } //異動編號
            public string Dist { get; set; }
            public string DistName { get; set; } //管處名稱
            public string PfType { get; set; } //
            public string PfName { get; set; } //保安林種類名稱
            public string Pfid { get; set; } //保安林編號
            public string Area_ha { get; set; }
            public string Edition { get; set; }
            public string Wkt { get; set; } // 84WKT
            public string Wkt97 { get; set; } // 97WKT
            public string UpdateTime { get; set; }
        }
        public class PostExportFile
        {
            public string wkt { get; set; }
        }
        public class NewChangeMaps
        {
            public string SId { get; set; } //異動列表變動目標
            public string FmtId { get; set; } // 異動列表ID
            public string FmId { get; set; } // 選擇的圖資ID
            public string TypeId { get; set; } // 圖資類型
            public string Wkng { get; set; }
            public string Cmpt { get; set; }
            public string Dist { get; set; }
            public string Area_ha { get; set; }
            public string Edition { get; set; }
            public string Pfid { get; set; }
            public string Pftype { get; set; }
            public string Wkt { get; set; }
        }
        public class PostQueryContainer
        {
            public string Year { get; set; } // 年度
            public string Uid { get; set; } // 識別碼
            public string Did { get; set; }
            public string KeyWord { get; set; } //標題關鍵字
            public string Status { get; set; } // 狀態
        }
        public class PfTypeData
        {
            public string Pid { get; set; }
            public string PfTypeName { get; set; }
        }
        public class NewChangeMapTableItem
        {
            public string Sid { get; set; }
            public string FmtId { get; set; } // 異動列表ID
            public string FmId { get; set; } // 選擇的圖資ID
            public string TypeId { get; set; } // 圖資類型
            public string EditType { get; set; } // 編輯模式
            public string Wkt { get; set; }
        }
        public class PostApply
        {
            public string Sid { get; set; }
            public string Userid { get; set; }
            public string Fnumber { get; set; } //農委會委函
            public string Fdate { get; set; } // 公文時間
            public string Snumber { get; set; } // 同意撥用函
            public string Sdate { get; set; } // 公文時間
            public string Note { get; set; } // 說明備註
        }
        public class ExportFile
        {
            public string ContainerId { get; set; } // 批次上傳的CONTAINER
            public string Type { get; set; } // 事業區內 OR 非事業區內
            public IFormFileCollection files { get; set; }
        }
        public class PostSearchLandCode
        {
            public string County { get; set; }
            public string Town { get; set; }
            public string LandName { get; set; }
            public string LandNo { get; set; }
            public string AreaHa { get; set; }
            public string ContainerId { get; set; }
            public string Type { get; set; }
        }
        public class HasLandCodeItem // 有找到LANDCODE情況
        {
            public string ForestName { get; set; } //事業區
            public string DistName { get; set; } //林管處
            public string Cmpt { get; set; } //林班
        }
        public class PostitionData
        {
            public string CountyName { get; set; }
            public string TownName { get; set; }
            public string CountyCode { get; set; }
            public string TownCode { get; set; }
        }
        public class LandCodeData
        {
            public string LandCode { get; set; }
            public string PmNo { get; set; }
            public string PcNo { get; set; }
            public string SecCode { get; set; }
            public string SecName { get; set; }
        }
        public class SearchLandList
        {
            public string ContainerId { get; set; }
            public string Type { get; set; }
            public string ShpName { get; set; }
            public string FileName { get; set; }
        }
        public class LandListItem
        {
            public string Sno { get; set; } // Sno
            public string County { get; set; } // 縣市
            public string Town { get; set; } // 鄉鎮
            public string LandName { get; set; } // 地段
            public string LandNo { get; set; } // 地號
            public string LandCode { get; set; } // 地籍編碼
            public string AreaHa { get; set; } // 面積
            public string Dist { get; set; } // 林區管理處
            public string Wkng { get; set; } // 事業區
            public string Cmpt { get; set; }// 林班
            public string Mapping { get; set; } // 空間位置狀態
        }
        public class UploadGeo
        {
            public string LandListId { get; set; } // 目標ID
            public string Wkt { get; set; } // 目標WKT
        }
        public class PostBaseQuery
        {
            public List<string> Sid { get; set; }
        }
        public class PostSearchQuery
        {
            public string Year { get; set; } //年度
            public string County { get; set; } //縣市
            public string Town { get; set; } //鄉鎮
            public string Sec { get; set; } //地段碼
            public string LandNo1 { get; set; } //地號1
            public string LandNo2 { get; set; } //地號2
            public string LandCode { get; set; } //地籍編碼
            public string Dep { get; set; } //用地機關
            public string Dist { get; set; } //林管處
            public string Wkng { get; set; } //事業區
            public string Cmpt { get; set; } //林班
            public string State { get; set; } //狀態
            public string Uid { get; set; }
            public string Unit { get; set; }
            public string Startdate { get; set; }
            public string Enddate { get; set; }
            public string Land { get; set; }
            public string ChangeType { get; set; } //異動類型
            public string ChangeTypeSub { set; get; } //異動類型細項
        }
        public class SearchListItem
        {
            public string ContainerId { get; set; } //UID
            public string Year { get; set; } //年度
            public string Dep { get; set; } //用地機關
            public string ChangeType { get; set; } //異動類型
            public string ChangeTypeSub { get; set; } //異動類型-細項
            public string FarmNo { get; set; } //農委會同意函文號
            public string ForestNo { get; set; } //林務局同意撥用函文號
            public string County { get; set; } //縣市
            public string Town { get; set; } //鄉鎮
            public string LandName { get; set; } //地段
            public string LandNo { get; set; } //地號
            public string LandCode { get; set; } //地籍編碼
            public string AreaHa { get; set; } //面積
            public string DistName { get; set; } //林管處
            public string WkngName { get; set; } //事業區
            public string Cmpt { get; set; } //林班
        }
        public class CancelPost
        {
            public string SId { get; set; } //異動列表變動目標
            public string CancelUserid { get; set;}
            public string CancelDate { get; set; }
            public string CancelNote { get; set; }
        }
        public class ChangeData
        {
            public string UID { get; set; } // 流水代碼
            public string CreateTime { get; set; } // 建立時間
            public string Dep { get; set; } // 用地機關
            public string CreateUser { get; set; } // 建立者
            public string ChangeType { get; set; } // 異動類型
            public string ChangeTypeSub { get; set; } // 異動類型
            public string CheckNote { get; set; } // 案由
            public List<File> Files { get; set; } //檔案List
        }
    }
}
