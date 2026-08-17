using Cadastral.Bll.UserAccount;
using Cadastral.Extentions;
using Cadastral.Util;
using Cadastral.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cadastral.Controllers.UserAccount
{
    [Authorize]
    [Route("api/[controller]")]
    public class UserAccountController : BaseController
    {
        private readonly JwtHelpers _jwt;
        private readonly PasswordHasher _hash;
        UserAccountBll Bll;

        // 20251030
        private static readonly IConfiguration _config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        // private static readonly X509Certificate2 clientCert = new X509Certificate2(_config["OneAccess:PFX"], _config["OneAccess:PASS"]);
        private static readonly HttpClientHandler handler = new HttpClientHandler()
        {
            ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
        };

        private static readonly HttpClient httpClient = new HttpClient(handler);
        public UserAccountController(IWebHostEnvironment env, IHttpContextAccessor accessor,
            HtmlEncoder htmlEncoder, JavaScriptEncoder javascriptEncoder, UrlEncoder urlEncoder, IConfiguration configuration, JwtHelpers jwt)
            : base(env, accessor, htmlEncoder, javascriptEncoder, urlEncoder)
        {
            _jwt = jwt;
            _hash = new PasswordHasher();
            Bll = new UserAccountBll();
        }

        [AllowAnonymous]
        [HttpGet]
        [HttpPost]
        [Route("LoginCheck")]
        public Bll._baseBll.ApiResult LoginCheck([FromForm]UserAccountInfo.PostLogin _postData)
        {
            return Bll.LoginCheck(_postData);
        }

        [AllowAnonymous]
        [HttpPost]
        [HttpGet]
        [Route("SignIn")]
        public ActionResult SignIn([FromForm]UserAccountInfo.PostLogin _postData)
        {
            try
            {
                string remoteip = HttpContext.Connection.RemoteIpAddress.ToString(); // 取得使用者IP
                Bll.WriteLog("使用者登入IP:" + remoteip);

                string username = _postData.account;
                string password = _postData.password;
                string guid = _postData.guid;

                BaseController.SetUserAuth(null);
                Guid s_guid = HttpContext.Session.Get<Guid>("USER_LOGIN_GUID");

                if (_postData.type == "3")
                {
                    String qString = _postData.jwt;

                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadToken(qString);
                    var tokenS = jsonToken as JwtSecurityToken;
                    
                    // 取得Cookie的TOKEN
                    String ctoken = tokenS.Payload["PUBLIC_APP_USER_SSO_TOKEN"] as string;
                    if (ctoken == null || ctoken == "")
                    {
                        return BadRequest("取得登入身分失敗，請確認是否成功登入公務入口網。");
                    }

                    Bll.WriteLog("Token3:" + ctoken);

                    string appurl = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("OneAccess")["URL"];
                    string p_id = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("OneAccess")["PRIVATE_ID"];
                    string p_pw = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("OneAccess")["PRIVATE_PASSWD"];

                    // 進行應用系統身分認證
                    UserAccountInfo.rbapost jpost = new UserAccountInfo.rbapost();
                    jpost.APP_PRIVATE_ID = p_id;
                    jpost.APP_PRIVATE_PASSWD = p_pw;

                    String jstr = JsonSerializer.Serialize(jpost);

                    Bll.WriteLog("postjson:" + jstr);

                    String appstr = SendRequest(appurl + "/app/request_basic_authentication/", jstr).Result;
                    Bll.WriteLog("1:" + appstr);
                    UserAccountInfo.BasicAuthentication aobj = (UserAccountInfo.BasicAuthentication)JsonSerializer.Deserialize(appstr, new UserAccountInfo.BasicAuthentication().GetType(), jsonOptions);

                    if (aobj.ERROR_CODE != "0")
                    {
                        return BadRequest("Get App Code Response Error:" + aobj.ERROR_CODE);
                    }

                    // 取得使用者內部代碼
                    UserAccountInfo.gnupost upost = new UserAccountInfo.gnupost();
                    upost.PRIVILEGED_APP_SSO_TOKEN = aobj.PRIVILEGED_APP_SSO_TOKEN;
                    upost.PUBLIC_APP_USER_SSO_TOKEN_TO_QUERY = ctoken;

                    String ustr = JsonSerializer.Serialize(upost);

                    String uidstr = SendRequest(appurl + "/app_user/get_node_uuid/", ustr).Result;
                    Bll.WriteLog("2:" + uidstr);
                    UserAccountInfo.NodeUuid uobj = (UserAccountInfo.NodeUuid)JsonSerializer.Deserialize(uidstr, new UserAccountInfo.NodeUuid().GetType(), jsonOptions);

                    if (uobj.ERROR_CODE != "0")
                    {
                        return BadRequest("Get The Inner Code Response Error:" + uobj.ERROR_CODE);
                    }

                    // 取回單一人員節點屬性
                    UserAccountInfo.childgunpost chnpost = new UserAccountInfo.childgunpost();
                    chnpost.APP_DEPT_NODE_UUID = "";
                    chnpost.APP_USER_LOGIN_ID = "";
                    chnpost.APP_USER_CHT_NAME = "";
                    chnpost.APP_USER_EMAIL = "";
                    chnpost.APP_USER_STATUS = "";
                    chnpost.APP_USER_NODE_LAST_UPDATE_TIME = "";
                    chnpost.APP_USER_NODE_LAST_UPDATE_TAG = "";

                    UserAccountInfo.gunpost npost = new UserAccountInfo.gunpost();
                    npost.PRIVILEGED_APP_SSO_TOKEN = aobj.PRIVILEGED_APP_SSO_TOKEN;
                    npost.PUBLIC_APP_USER_SSO_TOKEN = ctoken;
                    npost.APP_USER_NODE_UUID = uobj.APP_USER_NODE_UUID;
                    npost.APP_COMPANY_UUID = uobj.APP_COMPANY_UUID;
                    npost.APP_USER_BASIC_PROFILE = chnpost;

                    String nstr = JsonSerializer.Serialize(npost);

                    String unodestr = SendRequest(appurl + "/org_tree_surrogate/get_user_node/", nstr).Result;
                    Bll.WriteLog("3:" + unodestr);
                    UserAccountInfo.UserNode unodeobj = (UserAccountInfo.UserNode)JsonSerializer.Deserialize(unodestr, new UserAccountInfo.UserNode().GetType(), jsonOptions);

                    if (unodeobj.ERROR_CODE != 0)
                    {
                        return BadRequest("Get User Server Response Error:" + unodeobj.ERROR_CODE);
                    }

                    // 取回人員的所屬單位
                    UserAccountInfo.childgdnpost chdpost = new UserAccountInfo.childgdnpost();
                    chdpost.APP_DEPT_LEVEL_NO = 0;
                    chdpost.APP_DEPT_FULL_PATH = "";
                    chdpost.APP_DEPT_NAME = "";
                    chdpost.APP_DEPT_DESC = "";
                    chdpost.APP_DEPT_CODE_NO = "";
                    chdpost.APP_DEPT_STATUS = "";
                    chdpost.APP_DEPT_NODE_LAST_UPDATE_TIME = "";
                    chdpost.APP_DEPT_NODE_LAST_UPDATE_TAG = "";

                    UserAccountInfo.gdnpost dpost = new UserAccountInfo.gdnpost();
                    dpost.PRIVILEGED_APP_SSO_TOKEN = aobj.PRIVILEGED_APP_SSO_TOKEN;
                    dpost.APP_COMPANY_UUID = uobj.APP_COMPANY_UUID;
                    dpost.APP_DEPT_NODE_UUID = unodeobj.APP_USER_BASIC_PROFILE.APP_DEPT_NODE_UUID;
                    dpost.APP_DEPT_BASIC_PROFILE = chdpost;

                    String dstr = JsonSerializer.Serialize(dpost);

                    String depnodestr = SendRequest(appurl + "/org_tree/get_dept_node/", dstr).Result;
                    Bll.WriteLog("4:" + depnodestr);
                    UserAccountInfo.DeptNode depnodeobj = (UserAccountInfo.DeptNode)JsonSerializer.Deserialize(depnodestr, new UserAccountInfo.DeptNode().GetType(), jsonOptions);

                    if (depnodeobj.ERROR_CODE != 0)
                    {
                        return BadRequest("Get Dept Server Response Error:" + depnodeobj.ERROR_CODE);
                    }

                    // 嘗試取部門結點
                    String[] deppath = depnodeobj.APP_DEPT_BASIC_PROFILE.APP_DEPT_FULL_PATH.Split(',');

                    Bll.WriteLog("5:" + deppath[0]);
                    UserAccountInfo.childgdnpost chdpost2 = new UserAccountInfo.childgdnpost();
                    chdpost2.APP_DEPT_LEVEL_NO = 0;
                    chdpost2.APP_DEPT_FULL_PATH = "";
                    chdpost2.APP_DEPT_NAME = "";
                    chdpost2.APP_DEPT_DESC = "";
                    chdpost2.APP_DEPT_CODE_NO = "";
                    chdpost2.APP_DEPT_STATUS = "";
                    chdpost2.APP_DEPT_NODE_LAST_UPDATE_TIME = "";
                    chdpost2.APP_DEPT_NODE_LAST_UPDATE_TAG = "";

                    UserAccountInfo.gdnpost2 dpost2 = new UserAccountInfo.gdnpost2();
                    dpost2.PRIVILEGED_APP_SSO_TOKEN = aobj.PRIVILEGED_APP_SSO_TOKEN;
                    dpost2.APP_COMPANY_UUID = uobj.APP_COMPANY_UUID;
                    dpost2.APP_DEPT_NODE_UUID_LIST = [deppath[0]];
                    dpost2.APP_DEPT_BASIC_PROFILE = chdpost;

                    String dstr2 = JsonSerializer.Serialize(dpost2);

                    String depnodestr2 = SendRequest(appurl + "/org_tree/get_dept_nodes/", dstr2).Result;
                    Bll.WriteLog("6:" + depnodestr2);

                    UserAccountInfo.DeptNode2 depnodeobj2 = (UserAccountInfo.DeptNode2)JsonSerializer.Deserialize(depnodestr2, new UserAccountInfo.DeptNode2().GetType(), jsonOptions);

                    if (depnodeobj2.ERROR_CODE != 0)
                    {
                        return BadRequest("Get DeptTrees Server Response Error:" + depnodeobj2.ERROR_CODE);
                    }

                    String depname = depnodeobj2.APP_DEPT_BASIC_PROFILE_LIST[0].APP_DEPT_NAME;
                    Bll.WriteLog("7:" + depname);

                    _postData.account = unodeobj.APP_USER_BASIC_PROFILE.APP_USER_LOGIN_ID;
                    _postData.password = unodeobj.APP_USER_BASIC_PROFILE.APP_USER_LOGIN_ID;

                    UserAccountInfo.UserInfo data = Bll.SignInUpdate(_postData, unodeobj.APP_USER_BASIC_PROFILE.APP_USER_CHT_NAME, depnodeobj.APP_DEPT_BASIC_PROFILE.APP_DEPT_NAME, depname, depnodeobj.APP_DEPT_BASIC_PROFILE.APP_DEPT_CODE_NO, _postData.Oid);

                    // 建立使用者
                    String oneaccess = unodeobj.APP_USER_BASIC_PROFILE.APP_USER_LOGIN_ID;
                    SecureString passwordHash = new NetworkCredential("", _hash.Create(oneaccess)).SecurePassword;
                    // TODO : 檢查使用者.
                    String ip = Request.HttpContext.Connection.RemoteIpAddress != null ? Request.HttpContext.Connection.RemoteIpAddress.ToString() : "";
                    LoginViewModel login = new LoginViewModel(oneaccess, passwordHash, ip);

                    if (data.LoginState == "OK")
                    {
                        HttpContext.Session.Clear();
                        BaseController.SetUserAuth(data);
                        HttpContext.Session.Set<UserAccountInfo.UserInfo>("USER_INFO", data);
                        HttpContext.Session.Set("KeepAlive", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));
                        Response.Headers.Add("charset", "utf-8");

                        string strJwt = _jwt.GenerateToken(login);
                        return Content(strJwt, "text/plain");
                    }
                    else
                    {
                        return BadRequest("帳號或密碼驗證失敗");
                    }
                }
                else if (_postData.type != null && _postData.type == "2") // 單一簽入
                {
                    // 取得Cookie的TOKEN
                    String ctoken = HttpContext.Request.Cookies["PUBLIC_APP_USER_SSO_TOKEN"] as String;
                    if (ctoken == null || ctoken == "")
                    {
                        return BadRequest("取得登入身分失敗，請確認是否成功登入公務入口網。");
                    }

                    Bll.WriteLog("Token2:" + ctoken);

                    string appurl = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("OneAccess")["URL"];
                    string p_id = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("OneAccess")["PRIVATE_ID"];
                    string p_pw = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("OneAccess")["PRIVATE_PASSWD"];

                    // 進行應用系統身分認證
                    UserAccountInfo.rbapost jpost = new UserAccountInfo.rbapost();
                    jpost.APP_PRIVATE_ID = p_id;
                    jpost.APP_PRIVATE_PASSWD = p_pw;

                    String jstr = JsonSerializer.Serialize(jpost);

                    String appstr = SendRequest(appurl + "/app/request_basic_authentication/", jstr).Result;
                    Bll.WriteLog("1:" + appstr);
                    UserAccountInfo.BasicAuthentication aobj = (UserAccountInfo.BasicAuthentication)JsonSerializer.Deserialize(appstr, new UserAccountInfo.BasicAuthentication().GetType(), jsonOptions);

                    if (aobj.ERROR_CODE != "0")
                    {
                        return BadRequest("Get App Code Response Error:" + aobj.ERROR_CODE);
                    }

                    // 取得使用者內部代碼
                    UserAccountInfo.gnupost upost = new UserAccountInfo.gnupost();
                    upost.PRIVILEGED_APP_SSO_TOKEN = aobj.PRIVILEGED_APP_SSO_TOKEN;
                    upost.PUBLIC_APP_USER_SSO_TOKEN_TO_QUERY = ctoken;

                    String ustr = JsonSerializer.Serialize(upost);

                    String uidstr = SendRequest(appurl + "/app_user/get_node_uuid/", ustr).Result;
                    Bll.WriteLog("2:" + uidstr);
                    UserAccountInfo.NodeUuid uobj = (UserAccountInfo.NodeUuid)JsonSerializer.Deserialize(uidstr, new UserAccountInfo.NodeUuid().GetType(), jsonOptions);

                    if (uobj.ERROR_CODE != "0")
                    {
                        return BadRequest("Get The Inner Code Response Error:" + uobj.ERROR_CODE);
                    }

                    // 取回單一人員節點屬性
                    UserAccountInfo.childgunpost chnpost = new UserAccountInfo.childgunpost();
                    chnpost.APP_DEPT_NODE_UUID = "";
                    chnpost.APP_USER_LOGIN_ID = "";
                    chnpost.APP_USER_CHT_NAME = "";
                    chnpost.APP_USER_EMAIL = "";
                    chnpost.APP_USER_STATUS = "";
                    chnpost.APP_USER_NODE_LAST_UPDATE_TIME = "";
                    chnpost.APP_USER_NODE_LAST_UPDATE_TAG = "";

                    UserAccountInfo.gunpost npost = new UserAccountInfo.gunpost();
                    npost.PRIVILEGED_APP_SSO_TOKEN = aobj.PRIVILEGED_APP_SSO_TOKEN;
                    npost.PUBLIC_APP_USER_SSO_TOKEN = ctoken;
                    npost.APP_USER_NODE_UUID = uobj.APP_USER_NODE_UUID;
                    npost.APP_COMPANY_UUID = uobj.APP_COMPANY_UUID;
                    npost.APP_USER_BASIC_PROFILE = chnpost;

                    String nstr = JsonSerializer.Serialize(npost);

                    String unodestr = SendRequest(appurl + "/org_tree_surrogate/get_user_node/", nstr).Result;
                    Bll.WriteLog("3:" + unodestr);
                    UserAccountInfo.UserNode unodeobj = (UserAccountInfo.UserNode)JsonSerializer.Deserialize(unodestr, new UserAccountInfo.UserNode().GetType(), jsonOptions);

                    if (unodeobj.ERROR_CODE != 0)
                    {
                        return BadRequest("Get User Server Response Error:" + unodeobj.ERROR_CODE);
                    }

                    // 取回人員的所屬單位
                    UserAccountInfo.childgdnpost chdpost = new UserAccountInfo.childgdnpost();
                    chdpost.APP_DEPT_LEVEL_NO = 0;
                    chdpost.APP_DEPT_FULL_PATH = "";
                    chdpost.APP_DEPT_NAME = "";
                    chdpost.APP_DEPT_DESC = "";
                    chdpost.APP_DEPT_CODE_NO = "";
                    chdpost.APP_DEPT_STATUS = "";
                    chdpost.APP_DEPT_NODE_LAST_UPDATE_TIME = "";
                    chdpost.APP_DEPT_NODE_LAST_UPDATE_TAG = "";

                    UserAccountInfo.gdnpost dpost = new UserAccountInfo.gdnpost();
                    dpost.PRIVILEGED_APP_SSO_TOKEN = aobj.PRIVILEGED_APP_SSO_TOKEN;
                    dpost.APP_COMPANY_UUID = uobj.APP_COMPANY_UUID;
                    dpost.APP_DEPT_NODE_UUID = unodeobj.APP_USER_BASIC_PROFILE.APP_DEPT_NODE_UUID;
                    dpost.APP_DEPT_BASIC_PROFILE = chdpost;

                    String dstr = JsonSerializer.Serialize(dpost);

                    String depnodestr = SendRequest(appurl + "/org_tree/get_dept_node/", dstr).Result;
                    Bll.WriteLog("4:" + depnodestr);
                    UserAccountInfo.DeptNode depnodeobj = (UserAccountInfo.DeptNode)JsonSerializer.Deserialize(depnodestr, new UserAccountInfo.DeptNode().GetType(), jsonOptions);

                    if (depnodeobj.ERROR_CODE != 0)
                    {
                        return BadRequest("Get Dept Server Response Error:" + depnodeobj.ERROR_CODE);
                    }

                    // 嘗試取部門結點
                    String[] deppath = depnodeobj.APP_DEPT_BASIC_PROFILE.APP_DEPT_FULL_PATH.Split(',');

                    Bll.WriteLog("5:" + deppath[0]);
                    UserAccountInfo.childgdnpost chdpost2 = new UserAccountInfo.childgdnpost();
                    chdpost2.APP_DEPT_LEVEL_NO = 0;
                    chdpost2.APP_DEPT_FULL_PATH = "";
                    chdpost2.APP_DEPT_NAME = "";
                    chdpost2.APP_DEPT_DESC = "";
                    chdpost2.APP_DEPT_CODE_NO = "";
                    chdpost2.APP_DEPT_STATUS = "";
                    chdpost2.APP_DEPT_NODE_LAST_UPDATE_TIME = "";
                    chdpost2.APP_DEPT_NODE_LAST_UPDATE_TAG = "";

                    UserAccountInfo.gdnpost2 dpost2 = new UserAccountInfo.gdnpost2();
                    dpost2.PRIVILEGED_APP_SSO_TOKEN = aobj.PRIVILEGED_APP_SSO_TOKEN;
                    dpost2.APP_COMPANY_UUID = uobj.APP_COMPANY_UUID;
                    dpost2.APP_DEPT_NODE_UUID_LIST = [deppath[0]];
                    dpost2.APP_DEPT_BASIC_PROFILE = chdpost;

                    String dstr2 = JsonSerializer.Serialize(dpost2);

                    String depnodestr2 = SendRequest(appurl + "/org_tree/get_dept_nodes/", dstr2).Result;
                    Bll.WriteLog("6:" + depnodestr2);

                    UserAccountInfo.DeptNode2 depnodeobj2 = (UserAccountInfo.DeptNode2)JsonSerializer.Deserialize(depnodestr2, new UserAccountInfo.DeptNode2().GetType(), jsonOptions);

                    if (depnodeobj2.ERROR_CODE != 0)
                    {
                        return BadRequest("Get DeptTrees Server Response Error:" + depnodeobj2.ERROR_CODE);
                    }

                    String depname = depnodeobj2.APP_DEPT_BASIC_PROFILE_LIST[0].APP_DEPT_NAME;
                    Bll.WriteLog("7:" + depname);

                    _postData.account = unodeobj.APP_USER_BASIC_PROFILE.APP_USER_LOGIN_ID;
                    _postData.password = unodeobj.APP_USER_BASIC_PROFILE.APP_USER_LOGIN_ID;

                    UserAccountInfo.UserInfo data = Bll.SignInUpdate(_postData, unodeobj.APP_USER_BASIC_PROFILE.APP_USER_CHT_NAME, depnodeobj.APP_DEPT_BASIC_PROFILE.APP_DEPT_NAME, depname, depnodeobj.APP_DEPT_BASIC_PROFILE.APP_DEPT_CODE_NO, _postData.Oid);

                    // 建立使用者
                    String oneaccess = unodeobj.APP_USER_BASIC_PROFILE.APP_USER_LOGIN_ID;
                    SecureString passwordHash = new NetworkCredential("", _hash.Create(oneaccess)).SecurePassword;
                    // TODO : 檢查使用者.
                    String ip = Request.HttpContext.Connection.RemoteIpAddress != null ? Request.HttpContext.Connection.RemoteIpAddress.ToString() : "";
                    LoginViewModel login = new LoginViewModel(oneaccess, passwordHash, ip);

                    if (data.LoginState == "OK")
                    {
                        HttpContext.Session.Clear();
                        BaseController.SetUserAuth(data);
                        HttpContext.Session.Set<UserAccountInfo.UserInfo>("USER_INFO", data);
                        HttpContext.Session.Set("KeepAlive", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));
                        Response.Headers.Add("charset", "utf-8");

                        string strJwt = _jwt.GenerateToken(login);
                        return Content(strJwt, "text/plain");
                    }
                    else
                    {
                        return BadRequest("帳號或密碼驗證失敗");
                    }
                }
                else if (_postData.type != null && _postData.type == "1" &&
                    username != null && password != null && username.Length > 0 && password.Length > 0)
                {
                    string checkVerifyCaptcha = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("VerifyCaptcha")["Check"];

                    int? trycount = HttpContext.Session.Get<int>("trycount");
                    String ldate = HttpContext.Session.Get<String>("LockDate");
                    if (trycount >= 5 && ldate != null && DateTime.Parse(ldate) < DateTime.Now) // 解除鎖定
                    {
                        trycount = 0;
                        HttpContext.Session.Set("LockDate", null);
                    }
                    int? trycount2 = HttpContext.Session.Get<int>("trycount2");
                    String ldate2 = HttpContext.Session.Get<String>("LockDate2");
                    if (trycount2 >= 5 && ldate2 != null && DateTime.Parse(ldate2) < DateTime.Now) // 解除鎖定
                    {
                        trycount2 = 0;
                        HttpContext.Session.Set("LockDate2", null);
                    }

                    if (checkVerifyCaptcha != "false")
                    {
                        // 不是單一簽入的情況下才檢查
                        Bll._baseBll.ApiResult r = Bll.VerifyCaptcha(_postData, trycount);
                        UserAccountInfo.ResLogin d = r.Data as UserAccountInfo.ResLogin;
                        HttpContext.Session.Set("trycount", d.TryCount);

                        if (d.TryCount >= 5 && ldate == null) // 如果輸入錯超過5次 設定鎖定時間
                        {
                            HttpContext.Session.Set("LockDate", DateTime.Now.AddMinutes(5).ToString("yyyy/MM/dd HH:mm:ss.fff"));
                            return Content(JsonSerializer.Serialize(r), "text/json");
                        }
                        else if (d.VerifyType != "1")
                        {
                            return Content(JsonSerializer.Serialize(r), "text/json");
                        }
                    }
                    else
                    {
                        // 沒有啟用驗證碼的情況下 仍然要限制嘗試次數
                        if (trycount >= 5 && ldate != null)
                        {
                            return BadRequest("您已超過嘗試輸入帳號密碼次數，請等待5分鐘後再試");
                        }
                    }

                    if (trycount2 >= 5 && ldate2 != null)
                    {
                        return BadRequest("您已超過嘗試輸入帳號密碼次數，請等待5分鐘後再試");
                    }

                    // 建立使用者
                    SecureString passwordHash = new NetworkCredential("", _hash.Create(password)).SecurePassword;
                    // TODO : 檢查使用者.
                    String ip = Request.HttpContext.Connection.RemoteIpAddress != null ? Request.HttpContext.Connection.RemoteIpAddress.ToString() : "";
                    LoginViewModel login = new LoginViewModel(username, passwordHash, ip);

                    //DB 登入檢查
                    UserAccountInfo.UserInfo data = Bll.SignInCheck(_postData);

                    if (data.LoginState == "OK")
                    {
                        HttpContext.Session.Clear();
                        BaseController.SetUserAuth(data);
                        HttpContext.Session.Set<UserAccountInfo.UserInfo>("USER_INFO", data);
                        HttpContext.Session.Set("KeepAlive", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));
                        Response.Headers.Add("charset", "utf-8");

                        string strJwt = _jwt.GenerateToken(login);
                        return Content(strJwt, "text/plain");
                    }
                    else
                    {
                        trycount2 = trycount2 + 1;
                        if (trycount2 >= 5 && ldate2 == null) // 如果輸入錯超過5次 設定鎖定時間
                        {
                            HttpContext.Session.Set("LockDate2", DateTime.Now.AddMinutes(5).ToString("yyyy/MM/dd HH:mm:ss.fff"));
                        }

                        HttpContext.Session.Set("trycount2", trycount2);
                        return BadRequest("帳號或密碼驗證失敗" + trycount2.ToString() + "次");
                    }
                }
                else if (s_guid != null && guid == s_guid.ToString()) //單一嵌入預留
                {
                    return BadRequest("發生其他錯誤，請通知管理員");
                }
            }
            catch (Exception ex)
            {
                Bll.WriteLog(ex.ToString());
            }

            return BadRequest("發生其他錯誤，請通知管理員");
        }
        /*private string SendRequest(string url, string requestJson)
        {
            string d = "";

            try
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string pfx = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("OneAccess")["PFX"];
                string pas = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("OneAccess")["PASS"];

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(url);

                byte[] bytes;
                bytes = System.Text.Encoding.ASCII.GetBytes(requestJson);
                request.ContentType = "application/json";
                request.Method = "POST";
                request.PreAuthenticate = true;
                request.KeepAlive = true;
                request.ClientCertificates.Add(new System.Security.Cryptography.X509Certificates.X509Certificate2(pfx, pas));

                Stream requestStream = request.GetRequestStream();
                requestStream.Write(bytes, 0, bytes.Length);
                requestStream.Close();
                HttpWebResponse response;
                response = (HttpWebResponse)request.GetResponse();
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    Stream responseStream = response.GetResponseStream();
                    string responseStr = new StreamReader(responseStream).ReadToEnd();
                    return responseStr;
                }

                return null;
            }
            catch (Exception ex)
            {
                Bll.WriteLog(ex.ToString());
            }

            return d;
        }*/
        public async Task<string> SendRequest(string url, string requestJson)
        {
            try
            {
                var content = new StringContent(requestJson, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                Bll.WriteLog(ex.ToString());
                return string.Empty;
            }
        }
        /// <summary>
        /// MD5加密字符串（32位大寫）
        /// </summary>
        /// <param name="source">源字符串</param>
        /// <returns>加密後的字符串</returns>
        private static string MD5(string source)
        {
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            byte[] bytes = Encoding.UTF8.GetBytes(source);
            string result = BitConverter.ToString(md5.ComputeHash(bytes));
            return result.Replace("-", "");
        }

        [AllowAnonymous]
        [HttpPost]
        [HttpGet]
        [Route("SignOut")]
        public void SignOut()
        {
            HttpContext.Session.Clear();
            BaseController.SetUserAuth(null);
        }

        [AllowAnonymous]
        [HttpPost]
        [HttpGet]
        [Route("Refresh")]
        public ActionResult Refresh([FromHeader] string Authorization)
        {
            var jwt = Authorization;
            var token = jwt.ToString().Substring(jwt.ToString().IndexOf(" ") + 1);

            String strJwt = token;
            JwtSecurityToken jwtToken;
            if (_jwt.ValidateToken(token, out jwtToken))
            {
                if (jwtToken != null)
                {
                    String strMemberData = jwtToken.Claims.FirstOrDefault(p => p.Type == "md").Value;
                    try
                    {
                        HttpContext.Session.Set("KeepAlive", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff"));
                        strJwt = _jwt.GenerateToken(strMemberData);
                    }
                    catch (Exception ex) { _LastError = ex.Message; }
                }
            }
            if (strJwt != null)
            {
                Response.Headers.Add("charset", "utf-8");
                // Response.Headers.Add("cache-control", "no-cache");
                return Content(strJwt, "text/plain");
            }
            return BadRequest();
        }

        [AllowAnonymous]
        [HttpPost]
        [HttpGet]
        [Route("GetLoginUser")]
        public Bll._baseBll.ApiResult GetLoginUser()
        {
            return Bll.GetLoginUser();
        }
        [AllowAnonymous]
        [HttpPost]
        [HttpGet]
        [Route("VerifyCaptcha")]
        public Bll._baseBll.ApiResult VerifyCaptcha([FromForm] UserAccountInfo.PostLogin _postData)
        {
            try
            {
                int? trycount = HttpContext.Session.Get<int>("trycount");
                Bll._baseBll.ApiResult r = Bll.VerifyCaptcha(_postData, trycount);

                UserAccountInfo.ResLogin d = r.Data as UserAccountInfo.ResLogin;
                HttpContext.Session.Set("trycount", d.TryCount);

                return r;
            }
            catch (Exception ex)
            {
                Bll.WriteLog(ex.ToString());
                return new Bll._baseBll.ApiResult(500, "系統發生錯誤，請聯絡管理員");
            }
        }
        [AllowAnonymous]
        [HttpPost]
        [HttpGet]
        [Route("GetVersion")]
        public Bll._baseBll.ApiResult GetVersion()
        {
            return Bll.GetVersion();
        }
    }
}
