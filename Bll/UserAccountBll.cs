using Cadastral.Dao.UserAccount;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cadastral.Bll.UserAccount
{
    public class UserAccountBll : _baseBll
    {
        UserAccountDao Dao;
        CaptchaUtils Cap;
        public UserAccountBll()
        {
            Dao = new UserAccountDao();
            Cap = new CaptchaUtils();
        }
        public ApiResult LoginCheck(UserAccountInfo.PostLogin _post)
        {
            ApiResult Result = new ApiResult(new object());
            UserAccountInfo.UserInfo data = Dao.LoginCheck(_post, false);
            Result.Data = data;

            return Result;
        }
        public UserAccountInfo.UserInfo SignInCheck(UserAccountInfo.PostLogin _post)
        {
            UserAccountInfo.UserInfo data = Dao.LoginCheck(_post, true);
            return data;
        }
        public UserAccountInfo.UserInfo SignInUpdate(UserAccountInfo.PostLogin _post, string Name, string DeptName, string DepName, string DeptId, string Oid)
        {
            UserAccountInfo.UserInfo data = Dao.SignInUpdate(_post, Name, DeptName, DepName, DeptId, Oid);
            return data;
        }
        public ApiResult GetLoginUser()
        {
            ApiResult Result = new ApiResult(new object());
            UserAccountInfo.UserInfo data = Dao.GetUser();
            Result.Data = data;

            return Result;
        }
        public ApiResult GetVersion()
        {
            ApiResult Result = new ApiResult(new object());

            string version = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("SystemSetting")["Version"];
            
            Result.Data = version;
            return Result;
        }
        public ApiResult VerifyCaptcha(UserAccountInfo.PostLogin _post, int? trycount)
        {
            ApiResult Result = new ApiResult(new object());

            UserAccountInfo.ResLogin d = new UserAccountInfo.ResLogin();

            int? tc = (trycount == null ? 0 : trycount);
            if (_post.getNewImg == "1") // 僅作圖片回傳
            {
                string rtext = Cap.GenerateRandomText(4);
                string img = Cap.GenerateCaptchaImageDataUrl(rtext);

                string enytext = MD5(rtext);

                d.CpatchImg = img;
                d.VerifyType = "-1";
                d.TryCount = tc;
                d.EnyText = enytext;

                // _baseBll.SetCaptcha(enytext);
            }
            else // 驗證驗證碼
            {
                string itext = MD5(_post.inputTest);
                string stext = _post.enyText;

                if (tc >= 5)
                {
                    d.VerifyType = "-1"; // 超過測試次數
                    d.TryCount = tc;
                }
                else if (itext != stext)
                {
                    d.VerifyType = "0"; //驗證失敗
                    d.TryCount = tc + 1;

                    string rtext = Cap.GenerateRandomText(4);
                    string img = Cap.GenerateCaptchaImageDataUrl(rtext);

                    string enytext = MD5(rtext);

                    d.CpatchImg = img;
                    d.EnyText = enytext;
                    // _baseBll.SetCaptcha(enytext);
                }
                else
                {
                    d.TryCount = 0;
                    d.VerifyType = "1"; //驗證成功
                    // _baseBll.SetCaptcha("");
                }
            }

            Result.Data = d;

            return Result;
        }
        /// <summary>
        /// MD5加密字符串（32位大写）
        /// </summary>
        /// <param name="source">源字符串</param>
        /// <returns>加密后的字符串</returns>
        private static string MD5(string source)
        {
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            byte[] bytes = Encoding.UTF8.GetBytes(source);
            string result = BitConverter.ToString(md5.ComputeHash(bytes));
            return result.Replace("-", "");
        }
        //WriteLog
        public void WriteLog(String logMsg)
        {
            string ppath = System.AppDomain.CurrentDomain.BaseDirectory;
            string logPath = ppath + "/Log/Jerry/";
            String logFileName = DateTime.Now.Year.ToString() + int.Parse(DateTime.Now.Month.ToString()).ToString("00") + int.Parse(DateTime.Now.Day.ToString()).ToString("00") + ".txt";
            String nowTime = int.Parse(DateTime.Now.Hour.ToString()).ToString("00") + ":" + int.Parse(DateTime.Now.Minute.ToString()).ToString("00") + ":" + int.Parse(DateTime.Now.Second.ToString()).ToString("00");

            if (!Directory.Exists(logPath))
            {
                //建立資料夾
                Directory.CreateDirectory(logPath);
            }

            if (!File.Exists(logPath + "\\" + logFileName))
            {
                //建立檔案
                File.Create(logPath + "\\" + logFileName).Close();
            }

            using (StreamWriter sw = File.AppendText(logPath + "\\" + logFileName))
            {
                sw.WriteLine("--執行時間 " + nowTime + "--");
                sw.WriteLine(logMsg);
                sw.WriteLine();
                sw.WriteLine("-------------------------------");
                sw.WriteLine();
            }
        }
    }
}