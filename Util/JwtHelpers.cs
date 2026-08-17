using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading;
using Cadastral.ViewModels;
using Cadastral.Dao;
using System.Linq;

namespace Cadastral.Util
{
    public class JwtHelpers
    {
        private static String _LastError = "";

        private readonly IConfiguration Configuration;
        //private readonly IDataProtector _Protector;
        public JwtHelpers(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public static String LastError
        {
            get { return _LastError; }
        }

        public string GenerateToken(String strUse)
        {
            string serializeToken = null;
            if (strUse != null)
            {
                //String strJson = _Protector.Unprotect(strUse);
                //LoginViewModel login = JsonSerializer.Deserialize<LoginViewModel>(strJson);
                LoginViewModel login = JsonSerializer.Deserialize<LoginViewModel>(strUse);
                LoginViewModel newLVM = new LoginViewModel() {
                    time = DateTime.Now,
                    Username = login.Username,
                    IpAddress = login.IpAddress,
                    Roles = login.Roles,
                };
                newLVM.Password = login.Password.Copy();
                serializeToken = GenerateToken(newLVM);
                login.Password.Dispose();
                newLVM.Password.Dispose();
            }
            return serializeToken;
        }
        public string GenerateToken(LoginViewModel login)
        {
            string serializeToken = null;

            var issuer = Configuration.GetValue<string>("JwtSettings:Issuer");
            var signKey = Configuration.GetValue<string>("JwtSettings:SignKey");

            // 設定要加入到 JWT Token 中的聲明資訊(Claims)
            var claims = new List<Claim>();

            // 在 RFC 7519 規格中(Section#4)，總共定義了 7 個預設的 Claims，我們應該只用的到兩種！
            claims.Add(new Claim(JwtRegisteredClaimNames.Sub, login.Username)); // User.Identity.Name
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())); // JWT ID

            // 你可以自行擴充 "roles" 加入登入者該有的角色
            if (login.Roles != null)
            {
                foreach (String role in login.Roles)
                {
                    claims.Add(new Claim("roles", role));
                }
            }
            String strMemberData = JsonSerializer.Serialize<LoginViewModel>(login);
            claims.Add(new Claim("md", strMemberData));

            var userClaimsIdentity = new ClaimsIdentity(claims);

            // 建立一組對稱式加密的金鑰，主要用於 JWT 簽章之用
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signKey));

            // HmacSha256 有要求必須要大於 128 bits，所以 key 不能太短，至少要 16 字元以上yurpa
            // https://stackoverflow.com/questions/47279947/idx10603-the-algorithm-hs256-requires-the-securitykey-keysize-to-be-greater
            var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

            // 建立 SecurityTokenDescriptor
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = issuer,
                Subject = userClaimsIdentity,
                SigningCredentials = signingCredentials
            };

            // 產出所需要的 JWT securityToken 物件，並取得序列化後的 Token 結果(字串格式)
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
                serializeToken = tokenHandler.WriteToken(securityToken);
            }
            catch (Exception ex)
            {
                _LastError = ex.Message;
            }
            return serializeToken;
        }

        public bool ValidateToken(string jwtToken, out JwtSecurityToken token)
        {
            Boolean bRc = false;
            token = null;
            if (jwtToken != null && jwtToken.Length > 0)
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                SecurityToken validatedToken;
                var validationParameters = GetValidationParameters(Configuration);
                try
                {
                    ClaimsPrincipal principal = tokenHandler.ValidateToken(jwtToken, validationParameters, out validatedToken);
                    token = tokenHandler.ReadJwtToken(jwtToken);
                    bRc = true;
                }
                catch (Exception ex)
                {
                    _LastError = ex.Message;
                }
            }
            return bRc;
        }

        public static TokenValidationParameters GetValidationParameters(IConfiguration conf)
        {
            var Dao = new _baseDao();
            // var ComSysSetList = Dao.Db.ComSysSet.AsEnumerable().ToList();
            // var time = ComSysSetList.FirstOrDefault();
            // var expireMinutes = (time != null) ? time.SysLogoutTime : 1;

            return new TokenValidationParameters
            {
                // 透過這項宣告，就可以從 "sub" 取值並設定給 User.Identity.Name
                NameClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier",
                // 透過這項宣告，就可以從 "roles" 取值，並可讓 [Authorize] 判斷角色
                RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role",

                // 一般我們都會驗證 Issuer
                ValidateIssuer = true,
                ValidIssuer = conf.GetValue<string>("JwtSettings:Issuer"),

                // 通常不太需要驗證 Audience
                ValidateAudience = false,
                //ValidAudience = "JwtAuthDemo", // 不驗證就不需要填寫

                // 一般我們都會驗證 Token 的有效期間
                ValidateLifetime = false,

                // 如果 Token 中包含 key 才需要驗證，一般都只有簽章而已
                ValidateIssuerSigningKey = false,

                // 從 IConfiguration 取得
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(conf.GetValue<string>("JwtSettings:SignKey"))),

                // ClockSkew = TimeSpan.FromMinutes(expireMinutes)
            };
        }



        // Api token use
        public string GenerateAPIToken(ApiKeyVM apiKey)
        {
            string serializeToken = null;

            var issuer = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("APIJwtSettings")["Issuer"];
            var signKey = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("APIJwtSettings")["SignKey"];
            // get timeout by table
            // var ComSysSetList = Dao.Db.ComSysSet.AsEnumerable().ToList();
            // var time = ComSysSetList.FirstOrDefault();
            // var expireMinutes = (time != null) ? time.SysLogoutTime : 1;
            // var expireMinutes = Configuration.GetValue<int>("TimeoutMinutes");

            // 設定要加入到 JWT Token 中的聲明資訊(Claims)
            var claims = new List<Claim>();

            // 在 RFC 7519 規格中(Section#4)，總共定義了 7 個預設的 Claims，我們應該只用的到兩種！
            //claims.Add(new Claim(JwtRegisteredClaimNames.Iss, issuer));
            claims.Add(new Claim(JwtRegisteredClaimNames.Sub, apiKey.Username)); // User.Identity.Name
            //claims.Add(new Claim(JwtRegisteredClaimNames.Aud, "The Audience"));
            //claims.Add(new Claim(JwtRegisteredClaimNames.Exp, DateTimeOffset.UtcNow.AddMinutes(30).ToUnixTimeSeconds().ToString()));
            //claims.Add(new Claim(JwtRegisteredClaimNames.Nbf, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())); // 必須為數字
            //claims.Add(new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())); // 必須為數字
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())); // JWT ID

            // 網路上常看到的這個 NameId 設定是多餘的
            //claims.Add(new Claim(JwtRegisteredClaimNames.NameId, userName));

            // 這個 Claim 也以直接被 JwtRegisteredClaimNames.Sub 取代，所以也是多餘的
            //claims.Add(new Claim(ClaimTypes.Name, userName));

            // 你可以自行擴充 "roles" 加入登入者該有的角色
            if (apiKey.Roles != null)
            {
                foreach (String role in apiKey.Roles)
                {
                    claims.Add(new Claim("roles", role));
                }
            }
            String strMemberData = JsonSerializer.Serialize<ApiKeyVM>(apiKey);
            claims.Add(new Claim("md", strMemberData));

            var userClaimsIdentity = new ClaimsIdentity(claims);

            // 建立一組對稱式加密的金鑰，主要用於 JWT 簽章之用
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signKey));

            // HmacSha256 有要求必須要大於 128 bits，所以 key 不能太短，至少要 16 字元以上yurpa
            // https://stackoverflow.com/questions/47279947/idx10603-the-algorithm-hs256-requires-the-securitykey-keysize-to-be-greater
            var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

            // 建立 SecurityTokenDescriptor
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = issuer,
                //Audience = issuer, // 由於你的 API 受眾通常沒有區分特別對象，因此通常不太需要設定，也不太需要驗證
                //NotBefore = DateTime.Now, // 預設值就是 DateTime.Now
                //IssuedAt = DateTime.Now, // 預設值就是 DateTime.Now
                Subject = userClaimsIdentity,
                // Expires = DateTime.Now.AddMinutes(expireMinutes),
                SigningCredentials = signingCredentials
            };

            // 產出所需要的 JWT securityToken 物件，並取得序列化後的 Token 結果(字串格式)
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
                serializeToken = tokenHandler.WriteToken(securityToken);
            }
            catch (Exception ex)
            {
                _LastError = ex.Message;
            }
            return serializeToken;
        }

        public bool ValidateAPIToken(string jwtToken, out JwtSecurityToken token)
        {
            Boolean bRc = false;
            token = null;
            if (jwtToken != null && jwtToken.Length > 0)
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                SecurityToken validatedToken;
                var validationParameters = GetAPIValidationParameters(Configuration);
                try
                {
                    ClaimsPrincipal principal = tokenHandler.ValidateToken(jwtToken, validationParameters, out validatedToken);
                    token = tokenHandler.ReadJwtToken(jwtToken);
                    bRc = true;
                }
                catch (Exception ex)
                {
                    _LastError = ex.Message;
                }
            }
            { }
            return bRc;
        }

        public static TokenValidationParameters GetAPIValidationParameters(IConfiguration conf)
        {
            return new TokenValidationParameters
            {
                // 透過這項宣告，就可以從 "sub" 取值並設定給 User.Identity.Name
                NameClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier",
                // 透過這項宣告，就可以從 "roles" 取值，並可讓 [Authorize] 判斷角色
                RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role",

                // 一般我們都會驗證 Issuer
                ValidateIssuer = true,
                ValidIssuer = conf.GetValue<string>("APIJwtSettings:Issuer"),

                // 通常不太需要驗證 Audience
                ValidateAudience = false,
                //ValidAudience = "JwtAuthDemo", // 不驗證就不需要填寫

                // 一般我們都會驗證 Token 的有效期間
                ValidateLifetime = true,

                // 如果 Token 中包含 key 才需要驗證，一般都只有簽章而已
                ValidateIssuerSigningKey = false,

                // 從 IConfiguration 取得
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(conf.GetValue<string>("APIJwtSettings:SignKey")))
            };
        }
    }
}
