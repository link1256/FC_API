using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cadastral.Bll.UserAccount;
using Microsoft.AspNetCore.Hosting;
using Cadastral.Util;
using Cadastral.ViewModels;
using Cadastral.Extentions;
using System.Security;
using Microsoft.AspNetCore.Http;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Cadastral.Enums;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Cadastral.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        HtmlEncoder _htmlEncoder;
        JavaScriptEncoder _javaScriptEncoder;
        UrlEncoder _urlEncoder;

        protected static String _LastError = "";
        private static UserAccountInfo.UserInfo _UserAccount = null;
        private static string _enytext = "";
        private static IHttpContextAccessor _accessor;
        protected JsonSerializerOptions jsonOptions;

        public static String LastError
        {
            get { return _LastError; }
        }

        public static void SetUserAuth(UserAccountInfo.UserInfo userAccount)
        {
            _UserAccount = userAccount;
            Bll._baseBll.SetHttpContext(_accessor);
            Bll._baseBll.SetUserAccount(_UserAccount);
        }

        public static void SetCaptcha(string s)
        {
            _enytext = s;
            Bll._baseBll.SetCaptcha(s);
        }

        public string GetCaptcha()
        {
            return _enytext;
        }

        public UserAccountInfo.UserInfo GetUser()
        {
            return _UserAccount;
        }

        protected UserAccountInfo.UserInfo GetUserAccount()
        {
            return _UserAccount;
        }

        public BaseController(IWebHostEnvironment env, IHttpContextAccessor accessor,
            HtmlEncoder htmlEncoder, JavaScriptEncoder javascriptEncoder, UrlEncoder urlEncoder)
        {
            _htmlEncoder = htmlEncoder;
            _javaScriptEncoder = javascriptEncoder;
            _urlEncoder = urlEncoder;
            if (_accessor == null)
            {
                _accessor = accessor;
            }
            jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                PropertyNameCaseInsensitive = false,
                ReadCommentHandling = JsonCommentHandling.Disallow,
                AllowTrailingCommas = false,
            };
        }

        protected String HtmlEncode(String src)
        {
            return _htmlEncoder.Encode(src);
        }

        protected String JavaScriptEncode(String src)
        {
            return _javaScriptEncoder.Encode(src);
        }

        protected String UrlEncode(String src)
        {
            return _urlEncoder.Encode(src);
        }

        protected ActionResult Download(byte[] fileContent, FileTypeEnum fileType, String fileMain)
        {
            String strNow = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            String fileName = $"{fileMain}_{strNow}";

            String mimeContent = "text/plain";
            if (fileType == FileTypeEnum.xls)
            {
                mimeContent = "application/vnd.ms-excel";
                fileName += ".xls";
            }
            else if (fileType == FileTypeEnum.xlsx)
            {
                mimeContent = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                fileName += ".xlsx";
            }
            else if (fileType == FileTypeEnum.csv)
            {
                mimeContent = "text/csv";
                fileName += ".csv";
            }
            else if (fileType == FileTypeEnum.txt)
            {
                mimeContent = "text/plain";
                fileName += ".txt";
            }
            else if (fileType == FileTypeEnum.ods)
            {
                mimeContent = "application/vnd.oasis.opendocument.spreadsheet";
                fileName += ".ods";
            }

            return File(fileContent, mimeContent, fileName);
        }
    }
}
