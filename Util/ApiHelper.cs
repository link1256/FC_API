using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Cadastral.Util
{
    public class ApiHelper
    {
        public static string _applicationId = "5e1b972c-ffe6-48b6-a85e-a314adde017a";
        public static string _appPWD = "forestland";

        private static HttpWebRequest CreateRequest(string url)
        {
            Uri _uri = new Uri(url);

            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(_uri);

            //將應用系統識別碼 及 密碼 用 「：」連接起來成為一個字串
            string _credString = string.Format("{0}:{1}", _applicationId, _appPWD);

            //將該字串轉為二進位資料
            Byte[] _credByte = Encoding.ASCII.GetBytes(_credString);

            //將前述的二進位資料轉換為 base64 字串格式
            string _credBase64 = Convert.ToBase64String(_credByte);

            //將前述的字串放進 http header
            request.Headers.Add("Authorization", "Basic " + _credBase64);

            //設定 contenttype 為 json
            request.ContentType = "application/json; charset=utf-8";

            //設定使用 post 方式發送要求
            request.Method = "POST";

            return request;
        }

        /// <summary>
        /// 呼叫API服務
        /// </summary>
        /// <param name="method">功能介面名稱</param>
        /// <param name="json">服務參數</param>
        /// <returns></returns>
		public static string Request(string _url, string method, string json)
        {
            string _result = "";

            try
            {
                //建立指定方法的 httprequest 物件
                /*HttpWebRequest request = CreateRequest(_url + "/" + method);
                request.Method = "POST";
                request.Headers.Add("Content-Encoding", "gzip");
                request.ContentType = "application/json";

                //將json資料寫進 httprequest的body中
                using (Stream requestStream = request.GetRequestStream())
                {
                    using (GZipStream gzipStream = new GZipStream(requestStream, CompressionMode.Compress))
                    {
                        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(json);
                        gzipStream.Write(buffer, 0, buffer.Length);
                    }
                };

                //取得API執行的結果
                var httpResponse = (HttpWebResponse)request.GetResponse();

                //取出回傳的資料內容
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    _result = streamReader.ReadToEnd();
                }; */

                //建立指定方法的 httprequest 物件
                HttpWebRequest request = CreateRequest(_url + "/" + method);

                //將json資料寫進 httprequest的body中
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                };

                //取得API執行的結果
                var httpResponse = (HttpWebResponse)request.GetResponse();

                //取出回傳的資料內容
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    _result = streamReader.ReadToEnd();
                };

                // WriteLog(_result);
            }
            catch (Exception ex)
            {
                WriteLog(ex.ToString());
            }

            return _result;
        }
        public static void WriteLog(String logMsg)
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
