using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cadastral.Bll.ImportFile;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Cadastral.Bll.SyetemManagement;

namespace Cadastral.Controllers.SyetemManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class MapManagementController : Controller
    {
        MapManagementBll Bll;
        private readonly IWebHostEnvironment _env;

        public MapManagementController(IWebHostEnvironment webHostEnvironment)
        {
            _env = webHostEnvironment;
            Bll = new MapManagementBll(webHostEnvironment);
        }
        [AllowAnonymous]
        [HttpGet]
        [Route("GetMapList")]
        public Bll._baseBll.ApiResult GetMapList()
        {
            return Bll.GetMapList();
        }
    }
}
