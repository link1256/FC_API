using System;
using System.Collections.Generic;

namespace Cadastral
{
    public class UserAccountInfo
    {
        public class PostLogin
        {
            public string account { get; set; }
            public string password { get; set; }
            public string guid { get; set; }
            public string type { get; set; } //登入方式 1: DB帳號 2: 單一簽入
            public string jwt { get; set; }
            public string Oid { get; set; } //機關的ID
            public string inputTest { get; set; } //使用主輸入驗證碼
            public string enyText { get; set; } //驗證碼加密後的字串
            public string getNewImg { get; set; } //重新取得驗證圖形
        }
        public class UserInfo
        {
            public string Sid { get; set; } //登入使用者的SID 用來記錄用
            public string Accountid { get; set; } //登入帳號
            public string Deptid { get; set; } //管處ID
            public string DeptName { get; set; } //管處名稱
            public string DepName { get; set; } //單位名稱
            public string Name { get; set; } //登入姓名
            public string GroupId { get; set; } //權限ID
            public string State { get; set; } //登入狀態
            public string LoginState { get; set; }
            public List<string> Access { get; set; }
        }
        public class PostVerifyCaptcha
        {
            public string inputTest { get; set; } //使用主輸入驗證碼
            public string enyText { get; set; } //驗證碼加密後的字串
            public string getNewImg { get; set; } //重新取得驗證圖形
        }
        public class ResLogin
        {
            public string CpatchImg { get; set; } // 驗證碼圖形
            public string VerifyType { get; set; } // 驗證是否成功
            public int? TryCount { get; set; } // 測試幾次
            public string EnyText { get; set; }
        }
        public class BasicAuthentication
        {
            public string ERROR_CODE { get; set; }
            public string PUBLIC_APP_SSO_TOKEN { get; set; }
            public string PRIVILEGED_APP_SSO_TOKEN { get; set; }
            public string PRIVATE_APP_SSO_TOKEN { get; set; }
            public string PUBLIC_APP_SSO_TOKEN_EXPIRY_DATE { get; set; }
            public string PRIVILEGED_APP_SSO_TOKEN_EXPIRY_DATE { get; set; }
            public string PRIVATE_APP_SSO_TOKEN_EXPIRY_DATE { get; set; }
        }
        public class NodeUuid
        {
            public string ERROR_CODE { get; set; }
            public string APP_USER_NODE_UUID { get; set; }
            public string APP_COMPANY_UUID { get; set; }
        }
        public class UserNode
        {
            public int ERROR_CODE { get; set; }
            public string APP_USER_NODE_UUID { get; set; }
            public UserNodeChild APP_USER_BASIC_PROFILE { get; set; }
            public string APP_USER_NODE_LAST_UPDATE_TIME { get; set; }
            public string APP_USER_NODE_LAST_UPDATE_TAG { get; set; }
        }
        public class UserNodeChild
        {
            public string APP_DEPT_NODE_UUID { get; set; }
            public string APP_USER_LOGIN_ID { get; set; }
            public string APP_USER_CHT_NAME { get; set; }
            public string APP_USER_EMAIL { get; set; }
            public int APP_USER_STATUS { get; set; }
            public string APP_USER_NODE_LAST_UPDATE_TIME { get; set; }
            public string APP_USER_NODE_LAST_UPDATE_TAG { get; set; }
        }
        public class DeptNode
        {
            public int ERROR_CODE { get; set; }
            public DeptChild APP_DEPT_BASIC_PROFILE { get; set; }
            public string APP_DEPT_NODE_LAST_UPDATE_TIME { get; set; }
            public string APP_DEPT_NODE_LAST_UPDATE_TAG { get; set; }
        }
        public class DeptChild
        {
            public int APP_DEPT_LEVEL_NO { get; set; }
            public string APP_DEPT_FULL_PATH { get; set; }
            public string APP_DEPT_NAME { get; set; }
            public string APP_DEPT_DESC { get; set; }
            public string APP_DEPT_CODE_NO { get; set; }
            public string APP_DEPT_STATUS { get; set; }
            public string APP_DEPT_NODE_LAST_UPDATE_TIME { get; set; }
            public string APP_DEPT_NODE_LAST_UPDATE_TAG { get; set; }
        }
        public class DeptNode2
        {
            public int ERROR_CODE { get; set; }
            public string[] APP_DEPT_NODE_UUID_LIST { get; set; }
            public childgdnpost[] APP_DEPT_BASIC_PROFILE_LIST { get; set; }
        }
        public class rbapost
        {
            public string APP_PRIVATE_ID { get; set; }
            public string APP_PRIVATE_PASSWD { get; set; }
        }
        public class gnupost
        {
            public string PRIVILEGED_APP_SSO_TOKEN { get; set; }
            public string PUBLIC_APP_USER_SSO_TOKEN_TO_QUERY { get; set; }
        }
        public class gunpost
        {
            public string PRIVILEGED_APP_SSO_TOKEN { get; set; }
            public string PUBLIC_APP_USER_SSO_TOKEN { get; set; }
            public string APP_USER_NODE_UUID { get; set; }
            public string APP_COMPANY_UUID { get; set; }
            public childgunpost APP_USER_BASIC_PROFILE { get; set; }
        }
        public class childgunpost
        {
            public string APP_DEPT_NODE_UUID { get; set; }
            public string APP_USER_LOGIN_ID { get; set; }
            public string APP_USER_CHT_NAME { get; set; }
            public string APP_USER_EMAIL { get; set; }
            public string APP_USER_STATUS { get; set; }
            public string APP_USER_NODE_LAST_UPDATE_TIME { get; set; }
            public string APP_USER_NODE_LAST_UPDATE_TAG { get; set; }
        }
        public class gdnpost
        {
            public string PRIVILEGED_APP_SSO_TOKEN { get; set; }
            public string APP_COMPANY_UUID { get; set; }
            public string APP_DEPT_NODE_UUID { get; set; }
            public childgdnpost APP_DEPT_BASIC_PROFILE { get; set; }
        }
        public class gdnpost2
        {
            public string PRIVILEGED_APP_SSO_TOKEN { get; set; }
            public string APP_COMPANY_UUID { get; set; }
            public string[] APP_DEPT_NODE_UUID_LIST { get; set; }
            public childgdnpost APP_DEPT_BASIC_PROFILE { get; set; }
        }
        public class childgdnpost
        {
            public int APP_DEPT_LEVEL_NO { get; set; }
            public string APP_DEPT_FULL_PATH { get; set; }
            public string APP_DEPT_NAME { get; set; }
            public string APP_DEPT_DESC { get; set; }
            public string APP_DEPT_CODE_NO { get; set; }
            public string APP_DEPT_STATUS { get; set; }
            public string APP_DEPT_NODE_LAST_UPDATE_TIME { get; set; }
            public string APP_DEPT_NODE_LAST_UPDATE_TAG { get; set; }
        }
    }
}
