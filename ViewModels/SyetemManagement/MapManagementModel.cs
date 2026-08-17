using System;

namespace Cadastral.ViewModels.SyetemManagement
{
    public class MapManagementModel
    {
        public class MapItem // 圖層列表用
        {
            public string Sid { get; set; }
            public string TypeName { get; set; }
            public bool Sensitive { get; set; }

            public string Type { get; set; }
            public string Year { get; set; }
            public string Month { get; set; }
            public string Name { get; set; }
            public string Count { get; set; }
            public int CreateUser { get; set; }
            public DateTime CreateTime { get; set; }
        }
    }
}
