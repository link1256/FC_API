using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class CustomThemeManagementModel
    {
        public class PostCustomTheme
        {
            public string Sid { get; set; }
            public string Name { get; set; }
            public string ChartType { get; set;}
            public string SearchItem { get; set; }
            public string DataUnit { get; set; }
            public string StatItem { get; set; }
            public string ItemCategory { get; set; }
        }
        public class CustomThemeTable
        {
            public string Sid { get; set; }
            public string Name { get; set; }
            public string Note { get; set; }
            public string Time { get; set; }
            public string State { get; set; }
            public string Unit { get; set; }
            public string LandType { get; set; }
        }
        public class CustomThemeItem
        {
            public string Sid { get; set; }
            public string Name { get; set; }
            public string ChartType { get; set; }
            public string SearchItem { get; set; }
            public string DataUnit { get; set; }
            public string StatItem { get; set; }
            public string ItemCategory { get; set; }
            public string UserName { get; set; }
            public string Time { get; set; }
        }
        public class Year
        {
            public string year { get; set; }
        }
        public class WorkShop
        {
            public string WorkId { get; set; }
            public string Name { get; set; }
            public string DistId { get; set; }
        }
        public class SearchTheme
        {
            public List<string> Year { get; set; } // 年度
            public List<string> County { get; set; } // 縣市
            public List<string> Town { get; set; } // 鄉鎮
            public List<string> Owner { get; set; } // 管理機關
            public List<string> Dist { get; set; } // 林區管理處
            public List<string> WorkShop { get; set; } // 工作管理站
            public List<string> OwnerClass { get; set; } // 所有權類別
            public List<string> Type { get; set; } // 林業管理項目
        }
        public class ResultTheme
        {
            public string Year { get; set; } // 年度
            public string County { get; set; } // 縣市
            public string Town { get; set; } // 鄉鎮
            public string Owner { get; set; } // 管理機關
            public string Dist { get; set; } // 林區管理處
            public string WorkShop { get; set; } // 工作管理站
            public string OwnerClass { get; set; } // 所有權類別
            public string Type { get; set; } // 林業管理項目
            public string AreaHa { get; set; } // 面積
            public string FmId { get; set; } // FmId
            public string CountyCode { get; set; }
            public string TownCode { get; set; }
            public string DistCode { get; set; }
            public string WorkCode { get; set; }
        }
        public class PostLandCode
        {
            public List<string> LandCode { get; set; }
        }
        public class LandCodeMap
        {
            public string LandCode { get; set; }
            public string CountyCode { get; set; }
            public string Wkt { get; set; }
        }
        public class CustomTheme
        {
            public string Sid { get; set; }
            public string Name { get; set; }
            public string ChartType { get; set; }
            public string SearchItem { get; set; }
            public string DataUnit { get; set; }
            public string StatItem { get; set; }
            public string ItemCategory { get; set; }
            public string X_name { get; set; }
            public string Y_name { get; set; }
        }
        public class ParameterListItem
        {
            public string Sid { get; set; }
            public string Name { get; set; }
            public string Parameter { get; set; }
            public string Type { get; set; }
            public string GroupY { get; set; }
            public string GroupX { get; set; }
        }
        public class PostNormalSearch
        {
            public string[] County { get; set; }
            public string[] Dist { get; set; }
            public string Manager { get; set; }
            public string[] Owner { get; set; }
            public string[] LandFromClass { get; set; }
            public string LandClass { get; set; }
        }
        public class NormalSearchItem
        {
            public string County { get; set; }
            public string CountyCode { get; set; }
            public string Dist { get; set; }
            public string Manager { get; set; }
            public string Owner { get; set; }
            public double RegArea { get; set; }
            public string Type { get; set; }
            public int Weight { get; set; }
        }
        public class CustomDBPost
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string Note { get; set; }
            public string MainType { get; set; }
            public string MainFilter { get; set; }
            public string MainInput { get; set; }
            public string MainParamType { get; set; }
            public string SubType { get; set; }
            public string SubFilter { get; set; }
            public string SubInput { get; set; }
            public string SubParamType { get; set; }
            public string LandClass { get; set; }
            public string Unit { get; set; }
            public string Status { get; set; }
        }
        public class ComboItem
        {
            public string Id { get; set; }
            public string Name { get; set; }
        }
        public class ComboData
        {
            public string LandClass { get; set; }
            public string Unit { get; set; }
            public string MainType { get; set; }
            public string MainPtype { get; set; }
            public string MainSelect { get; set; }
            public string SubType { get; set; }
            public string SubPtype { get; set; }
            public string SubSelect { get; set; }
            public List<NormalSearchItem> Data { get; set; }
        }
        public class CustomPivotTable
        {
            public string Html { get; set; }
            public string ExportType { get; set; }
        }
        public class tableElm
        {
            public List<trElm> thead { get; set; }
            public List<trElm> tbody { get; set; }
        }

        public class trElm
        {
            public List<thElm> ths { get; set; }
        }

        public class thElm
        {
            public bool isth { get; set; }
            public string colspan { get; set; }
            public string rowspan { get; set; }
            public string className { get; set; }
            public string value { get; set; }
        }
    }
}
