using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Cadastral.Enums
{
    public enum FileTypeEnum
    {
        Unknowm = 0,
        csv = 1,
        txt = 2,
        xls = 3,
        xlsx = 4,
        ods = 5
    }
    public class JsonContent : StringContent
    {
        public JsonContent(object obj) :
            base(JsonConvert.SerializeObject(obj), System.Text.Encoding.UTF8, "application/json")
        { }
    }
}
