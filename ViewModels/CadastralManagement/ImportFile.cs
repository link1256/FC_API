using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class PortFiles
    {
        public class PostFileState
        {
            public string name { get; set; }
        }
        public class ItemFileState
        {
            public int No { get; set; }
            public string Name { get; set; }
            public double MegaByte { get; set; }
            public bool Completeness { get; set; }
            public DateTime LastWriteTime { get; set; }
        }
        public class YearMonth
        {
            public string Sid { get; set; }
            public string Year { get; set; }
            public string Month { get; set; }
        }
        public class InfoExportVersion
        {
            public string Year { get; set; }
            public string Month { get; set; }
            public List<ItemExportVersion> Versionlist { get; set; }
        }
        public class ItemExportVersion
        {
            public string VersionId { get; set; }
            public string FileName { get; set; }
            public string CityName { get; set; }
            public string Amount { get; set; }
            public string UserName { get; set; }
            public DateTime ExecutionTime { get; set; }
        }
        public class PostTargetCity
        {
            public string Filename { get; set; }
        }
        public class ItemPrasingFile
        {
            public string City { get; set; }
            public int NewVersionNum { get; set; }
            public int OldVersionNum { get; set; }
            public string SpentTime { get; set; }
            public List<CompareList> CompareLists { get; set; }
        }
        public class CompareList
        {
            public int No { get; set; }
            public string CityCode { get; set; } //縣市碼
            public string TownCode { get; set; } //鄉鎮碼
            public string UnitCode { get; set; } //事所碼
            public string PmNo { get; set; } //宗地母
            public string PcNo { get; set; } //宗地子
            public string ScNo { get; set; } //段碼
            public string ScCode { get; set; } //小段碼
            public string ScNoExt { get; set; } //段延碼
            public string LandCode { get; set; } //段號
            public string LandNo { get; set; } //地號 
            public string RegDate { get; set; } //登日期
            public string RegCode { get; set; } //登因碼
            // public string LcCode { get; set; } //地目碼
            // public string LgCode { get; set; } //等則碼
            public string RegArea { get; set; } //登面積
            public string Zoning { get; set; } //使分碼
            public string LcLass { get; set; } //使類碼
            public string AlValue { get; set; } //公告值
            public string AlPrice { get; set; } //公告價
            public string BuildDate { get; set; } //轉檔日
            public string CityName { get; set; }
            public string TownName { get; set; }
            public string LandName { get; set; }
            public int Epsg { get; set; }
            public string WktString84 { get; set; } // WKT84座標
            public string WktString97 { get; set; } // WKT97座標
            public string State { get; set; }
        }
        public class DicObject
        {
            public string TString { get; set; }
            public bool HasSearch { get; set; }
            public string CityCode { get; set; } //縣市碼
            public string TownCode { get; set; } //鄉鎮碼
            public string UnitCode { get; set; } //事所碼
            public string PmNo { get; set; } //宗地母
            public string PcNo { get; set; } //宗地子
            public string ScNo { get; set; } //段碼
            public string ScCode { get; set; } //小段碼
            public string ScNoExt { get; set; } //段延碼
            public string LandCode { get; set; } //段號
            public string LandNo { get; set; } //地號 
            public string RegDate { get; set; } //登日期
            public string RegCode { get; set; } //登因碼
            // public string LcCode { get; set; } //地目碼
            // public string LgCode { get; set; } //等則碼
            public string RegArea { get; set; } //登面積
            public string Zoning { get; set; } //使分碼
            public string LcLass { get; set; } //使類碼
            public string AlValue { get; set; } //公告值
            public string AlPrice { get; set; } //公告價
            public string BuildDate { get; set; } //轉檔日
            public string CityName { get; set; }
            public string TownName { get; set; }
            public string LandName { get; set; }
            public string Wkt84String { get; set; }
            public string Wkt97String { get; set; }
            public int Epsg { get; set; }
        }
        public class OtherData
        {
            public string optmap { get; set; } // 圖資項目
            public string year { get; set; } // 版本年份
            public string month { get; set; } // 版本月份
            public IFormFileCollection zips { get; set; } //上傳檔案
            public IFormFileCollection files { get; set; } //上傳檔案
            public string name { get; set; }
            public string sub { get; set; }
            public string date { get; set; }
            public string ann { get; set; }
            public string ha { get; set; }
            public string manager { get; set; }
            public string note { get; set; }
            public string edition { get; set; }
            public string isOverWrite { get; set; }
        }
        public class CheckBackOtherData
        {
            public int DataCount { get; set; } // 讀出來的Shp筆數
            public List<string> Cols { get; set; } // 讀出來的Shp欄位
            public bool hasversion { get; set; } // 判斷是否要上傳的版存在
        }
        public class OtherType
        {
            public string sid { get; set; }
            public string name { get; set; }
        }
    }
}
