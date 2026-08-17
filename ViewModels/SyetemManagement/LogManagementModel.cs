using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class LogManagementModel
    {
        public class PostLog
        {
            public string Model { get; set; } //操作的功能ID
            public string SubClass { get; set; } 
            public string ButtomName { get; set; } 
            public string SubTitle { get; set; }
            public string DataType { get; set; } //下載資料LOG會帶檔案的附檔名
        }
        public class LogSearch
        {
            public string Name { get; set; } // 使用者名稱
            public string DepName { get; set; } // 單位名稱
            public string Groupid { get; set; } // 角色群組
            public string SearchAction { get; set; } // 操作行為
            public string Function { get; set; } // 功能模組
            public string IsDownload { get; set; }
            public string ExportType { get; set; }
        }
        public class FunctionItem
        {
            public string Sid { get; set; }
            public string Modal { get; set; }
            public string Sub { get; set; }
            public string Buttom { get; set; }
        }
        public class LogItem
        {
            public string Sid { get; set; }
            public string Account { get; set; }
            public string UserName { get; set; } // 使用者名稱
            public string DepName { get; set; } // 單位名稱
            public string UnitName { get; set; }
            public string GroupName { get; set; } // 群組名稱
            public string FunctionName { get; set; } // 功能模組
            public string Action { get; set; } // 操作行為
            public string Ip { get; set; }
            public string Time { get; set; } //操作時間
        }
        public class DownloadLogItem
        {
            public string Sid { get; set; }
            public string UserName { get; set; } // 使用者名稱
            public string DepName { get; set; } // 單位名稱
            public string UnitName { get; set; }
            public string GroupName { get; set; } // 群組名稱
            public string FunctionName { get; set; } // 功能模組
            public string DataType { get; set; } // 檔案類型
            public string Ip { get; set; }
            public string Time { get; set; } //操作時間
        }
    }
}
