using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class CentimeterModel
    {
        public class PostSearchList
        {
            public string Type { get; set; }
            public List<string> Sid { get; set; } // 要查的林班相關資訊
        }
        // 關聯項目的圖徵
        public class AssociateOptionMap
        {
            public string Sid { get; set; }
            public string Fmid { get; set; }
            public string Fcid { get; set; }
            public string Wkt { get; set; }
        }
        public class PostSearchTarget
        {
            public string Sid { get; set; }
        }
        public class AssociateOption
        {
            public string Sid { get; set; } //流水號
            public string LandCode { get; set; } //地籍編碼
            public string CityName { get; set; } //縣市名稱
            public string TownName { get; set; } //鄉鎮名稱
            public string LandName { get; set; } //地段名稱
            public string DistCode { get; set; }
            public string WkngCode { get; set; }
            public string PmNo { get; set; } //母號
            public string PcNo { get; set; } //子號
            public string DistName { get; set; }
            public string WeildName { get; set; }
            public string Cmpt { get; set; }
        }
        public class PostUpdateTarget
        {
            public string Sid { get; set; }
            public string Distid{ get; set; }
            public string Wkngid { get; set; }
            public string Cmpt { get; set; }
            public string Userid { get; set; }
        }
        public class PostRecordSearch
        {
            public string Start { get; set; }
            public string End { get; set; }
            public string County { get; set; } //縣市
            public string Town { get; set; } //鄉鎮
            public string Sec { get; set; } //地段碼
            public string LandNo1 { get; set; } //地號1
            public string LandNo2 { get; set; } //地號2
            public string LandCode { get; set; } //地籍編碼
            public string Dist { get; set; } //林管處
            public string Wkng { get; set; } //事業區
            public string Cmpt { get; set; } //林班
        }
        public class RecordListItem
        {
            public string UpdateTime { get; set; } //釐整時間
            public string UpdateUserName { get; set; } //釐整人員
            public string CountyName { get; set; }
            public string TownName { get; set; }
            public string LandName { get; set; }
            public string LandNo { get; set; }
            public string LandCode { get; set; }
            public string PreDistName { get; set; }
            public string PreWkngName { get; set;}
            public string PreCmpt { get; set; }
            public string DistName { get; set; }
            public string WkngName { get; set; }
            public string Cmpt { get; set; }
        }
        public class PostFMSearch
        {
            public string Xmax { get; set; }
            public string Xmin { get; set; }
            public string Ymax { get; set; }
            public string Ymin { get; set; }
        }
    }
}
