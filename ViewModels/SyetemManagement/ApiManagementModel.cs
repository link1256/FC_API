using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class ApiManagementModel
    {
        public class ApiBase
        {
            public string ApplyTime { get; set; } // 申請時的伺服器時間
            public string ApplyGid { get; set; } // 申請流水號
        }
        public class ApiApply
        {
            public string ApplyNo { get; set; }
            public string ApplyName { get; set; }
            public string ApplyDep { get; set; }
            public string ApplyMail { get; set; }
            public string ApplyPhone { get; set; }
            public string Purpose { get; set; }
            public string ApplyStartDate { get; set; }
            public string ApplyEndDate { get; set; }
            public string ServiceName { get; set; }
            public string Ip1 { get; set; }
            public string Ip2 { get; set; }
            public string Ip3 { get; set; }
            public string Ip4 { get; set; }
            public string Ip5 { get; set; }
            public string ApplyTime { get; set; }
        }
        public class ApiApplySearch
        {
            public string Sid { get; set; }
            public string ApplyUserName { get; set; } //申請人名稱
            public string ApplyName { get; set; } //服務名稱
            public string ApplyStatus { get; set; } //審核狀態
            public string ServiceStatus { get; set; } //服務狀態
        }
        public class ApiListItem
        {
            public string Sid { get; set; }
            public string Name { get; set; }
            public string ApplyDep { get; set; }
            public string ApplyTime { get; set; }
            public string ApplyStatus { get; set; }
            public string ServiceStatus { get; set; }
        }
        public class ApplyItem
        {
            public string Sid { get; set; }
            public string ApplyNo { get; set; }
            public string ApplyName { get; set; }
            public string ApplyDep { get; set; }
            public string ApplyMail { get; set; }
            public string ApplyPhone { get; set; }
            public string Purpose { get; set; }
            public string ApplyStartDate { get; set; }
            public string ApplyEndDate { get; set; }
            public string ServiceName { get; set; }
            public string Ip1 { get; set; }
            public string Ip2 { get; set; }
            public string Ip3 { get; set; }
            public string Ip4 { get; set; }
            public string Ip5 { get; set; }
            public string ApplyTime { get; set; }
            public string UseStartTime { get; set; }
            public string UseEndTime { get; set; }
            public string ApplyStatus { get; set; }
            public string ServiceStatus { get; set; }
        }
        public class ReviewApplyApi
        {
            public string Sid { get; set; }
            public string UserStartDate { get; set; }
            public string UserEndDate { get; set; }
            public string ApplyStatus { get; set; }
            public string ServiceStatus { get; set; }
        }
        public class SearchApiPost
        {
            public string X { get; set; }
            public string Y { get; set; }
            public string EPSG { get; set; }
        }
        public class SearchApiResultItem
        {
            public string type { get; set; }
            public string name { get; set; }
            public string dist { get; set; }
            public string dist_name { get; set; }
            public string fm_type { get; set; }
            public string fm_name { get; set; }
        }
        public class ApiUseListItem // API服務列表
        {
            public string sid { get; set; }
            public string name { get; set; }
            public string time { get; set; }
            public string illustrate { get; set; }
            public string count { get; set; }
            public string api { get; set; }
            public List<ApiUseListSubItem> param { get; set; }
        }
        public class ApiUseListSubItem // API使用參數
        {
            public string name { get; set; }
            public string isRequired { get; set; }
            public string illustrate { get; set; }
            public string dvalue { get; set; }
        }
    }
}
