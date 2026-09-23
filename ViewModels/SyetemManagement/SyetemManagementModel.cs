using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class SyetemManagementModel
    {
        public class AccountSearch // 搜尋條件
        {
            public string Sno { get; set; }
            public string Name { get; set; } // 使用者名稱
            public string DepName { get; set; } // 單位名稱
            public string GroupId { get; set; } // 角色群組
            public string GroupName { get; set; } // 群組名稱
        }
        public class UserManage
        {
            public List<GroupItem> Groups { get; set; }
            public List<AccountItem> Accounts { get; set; }
            public List<DeptItem> Depts { get; set; }
        }
        public class GroupItem // 群組用
        {
            public string Sid { get; set; }
            public string Name { get; set; }
            public string Level { get; set; }

        }
        public class DeptItem // 單位用
        {
            public string Sid { get; set; }
            public string Did { get; set; }
            public string Name { get; set; }

        }
        public class AccountItem //ListItem
        {
            public string Sno { get; set; } // 序號
            public string Name { get; set; } // 使用者名稱
            public string Account { get; set; } // 帳號
            public string DepName { get; set; } // 單位名稱
            public string UnitName { get; set; } // 分署名稱
            public string GroupName { get; set; } // 角色群組
            public string UpdateTime { get; set; } //最後更新時間
            public string State { get; set; } // 狀態
        }
        public class AccountInfo
        {
            public string Sid { get; set; } // 更新用Sid
            public string Name { get; set; } // 使用者名稱
            public string Account { get; set; } // 帳號
            public string Password { get; set; } // 密碼
            public string DepName { get; set; } // 單位名稱
            public string Did { get; set; } // 單位資訊
            public string Mail { get; set; } // 電子信箱
            public string GroupId { get; set; } // 角色群組ID
        }
        public class FunctionItem
        {
            public string Sid { get; set; }
            public string Model { get; set; }
            public string SubClass { get; set; }
            public string ButtonName { get; set; }
            public string Level { get; set; }
        }
        public class GroupAccessSerach
        {
            public string Name { get; set; }
        }
        public class GroupAccess
        {
            public string Groupid { get; set; }
            public string Functionid { get; set; }
        }
        public class PostGroup // 新增Group用
        { 
            public string Name { get; set; } // 群組名稱
            public string Level { get; set; } // 預設等級
            public List<string> FunctionArray { get; set; } // 新增用功能模組
            public List<string> GroupIdArray { get; set; } // 編輯用群組範圍
            public List<string> FunctionArray2 { get; set; } // 編輯用功能模組
        }
        public class PostGroupUser
        {
            public string Groupid { get; set; }
        }
        public class GroupUser // 群組底下的使用者
        {
            public string Sid { get; set; }
            public string Name { get; set; }
        }
        public class PostUpdateGroupUser
        {
            public string FirstGid { get; set; } // 左邊GroupID
            public List<string> FirstGroupUserId { get; set; } // 左邊Group底下的使用者
            public string SecondGid { get; set; } // 右邊GroupID
            public List<string> SecondGroupUserId { get; set; } // 右邊Group底下的使用者
        }
        public class PostAnnFiles
        {
            public string sid { get; set; }
            public string type { get; set; }
            public string name { get; set; }
            public string note { get; set; }
            public string date { get; set; }
            public string status { get; set; }
            public IFormFileCollection files { get; set; }
        }
        public class EditAnnFiles
        {
            public string Sid { get; set; }
            public string Type { get; set; }
            public string Name { get; set; }
            public string Note { get; set; }
            public string Date { get; set; }
            public string Savename { get; set; }
            public string Path { get; set; }
        }
        public class AnnounItem
        {
            public string Sid { get; set; }
            public string Date { get; set; }

            public string Note { get; set; }
            public string Status { get; set; }
        }
    }
}
