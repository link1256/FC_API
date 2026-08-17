using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class PostVersion
    {
        public class PostAddNewVersion
        {
            public string year { get; set; }
            public string month { get; set; }
        }
        public class PostDeleteVersion
        {
            public string sid { get; set; }
        }
        public class ItemVersion
        {
            public int Sid { get; set; } //流水號
            public int No { get; set; } //序號
            public int Year { get; set; } //年度
            public int Month { get; set; } //月份
            public DateTime CreateTime { get; set; } //建立時間
            public int SpaceCounty { get; set; } //空間縣市
            public int SpaceCompare { get; set; } //空間比對
            public int SpaceChange { get; set; } //空間異動
            public int OwnerCompare { get; set; } //權屬比對
            public int OwnerChange { get; set; } //權屬異動
            public DateTime UpdateTime { get; set; } //最後更新時間
            public string UpdateName { get; set; } //最後更新人員
        }
    }
}
