using System;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Http;

namespace Cadastral.Bll
{
    // 定義邏輯定義層公用參數與方法
    public class _baseBll
    {
        protected static String _LastError = "";

        public JsonSerializerOptions jsonOptions;

        private static UserAccountInfo.UserInfo _UserAccount = null;
        private static string _enytext = "";

        private static IHttpContextAccessor _accessor;

        public _baseBll()
        {
            jsonOptions = new JsonSerializerOptions
            {
                // 設定unicode 編碼範圍
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            };
        }

        public static String LastError
        {
            get { return _LastError; }
        }

        /// <summary>
        /// 設定Session
        /// </summary>
        /// <param name="httpContext"></param>
        public static void SetHttpContext(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
            Dao._baseDao.SetHttpContext(accessor);
        }

        /// <summary>
        /// 設定目前登入的使用者
        /// </summary>
        /// <param name="userAccount"></param>
        public static void SetUserAccount(UserAccountInfo.UserInfo userAccount)
        {
            _UserAccount = userAccount;
            Dao._baseDao.SetUserAccount(_UserAccount);
        }

        public static void SetCaptcha(string s)
        {
            _enytext = s;
        }
        public static string GetCaptcha()
        {
            return _enytext;
        }

        /// <summary>
        /// 統一回傳接口
        /// </summary>
        public class ApiResult
        {
            /// <summary>
            /// 執行成功與否
            /// </summary>
            public bool IsSuccess { get; set; }
            /// <summary>
            /// 結果代碼
            /// </summary>
            public int Code { get; set; }
            /// <summary>
            /// 錯誤訊息
            /// </summary>
            public string Message { get; set; }
            /// <summary>
            /// 資料時間
            /// </summary>
            public DateTime DataTime { get; set; }
            /// <summary>
            /// 資料本體
            /// </summary>
            public object Data { get; set; }

            /// <summary>
            /// 建立成功結果
            /// </summary>
            /// <param name="_data"></param>
            public ApiResult(object _data)
            {
                Code = 200;
                IsSuccess = true;
                DataTime = DateTime.Now;
                Data = _data;
            }

            /// <summary>
            /// 建立失敗結果(非系統錯誤)
            /// </summary>
            /// <param name="_Code">錯誤代碼</param>
            /// <param name="_Message">驗證失敗相關訊息</param>
            public ApiResult(int _Code, string _Message)
            {
                Code = _Code;
                IsSuccess = false;
                DataTime = DateTime.Now;
                Data = null;
                Message = _Message;
            }
            /// <summary>
            /// 系統錯誤
            /// </summary>
            /// <param name="_Message">Ex訊息</param>
            public ApiResult(string _Message)
            {
                Code = _Message == ApiRequiredNotFound || _Message == SendEmailError ? (int)System.Net.HttpStatusCode.BadRequest : (int)System.Net.HttpStatusCode.InternalServerError;
                IsSuccess = false;
                DataTime = DateTime.Now;
                Data = null;
                Message = _Message;

                //要埋寄信功能，有到這裡一律要執行這段
            }
        }
        public static string ApiRequiredNotFound
        {
            get
            {
                return string.Format(@"傳送API時缺少必要參數！請重新確認規格");
            }
        }
        public static string LoginTimeOut
        {
            get
            {
                return string.Format(@"帳號登入時間已逾時，請重新登入再進行操作");
            }
        }
        public static string SendEmailError
        {
            get
            {
                return string.Format(@"系統在發送Email時發生異常，可能收不到相關信件！");
            }
        }

        protected ApiResult GetResult(Object obj)
        {
            var Result = new ApiResult(new object());
            try
            {
                var result = obj;
                var resultString = JsonSerializer.Serialize(result, jsonOptions);

                Result.Data = JsonSerializer.Deserialize(resultString, new object().GetType(), jsonOptions);
            }
            catch (Exception ex)
            {
                Result = new ApiResult(ex.Message);
            }
            finally
            {
            }

            return Result;
        }

        protected ApiResult GetResult(String jsonString)
        {
            var Result = new ApiResult(new object());
            try
            {
                Result.Data = JsonSerializer.Deserialize(jsonString, new object().GetType(), jsonOptions);
            }
            catch (Exception ex)
            {
                Result = new ApiResult(ex.Message);
            }
            finally
            {
            }

            return Result;
        }
    }
}
