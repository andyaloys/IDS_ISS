using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Contracts;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Authorize(Roles = "ISS-Admin, Iss-ProjectKlausul-Admin, Iss-ProjectKlausul-User, Iss-ProjectKlausulRef-Admin, Iss-ProjectKlausulRef-User, ISS-ProjectRef")]
    [Route("api/[controller]")]
    [ApiController]
    public class RawDataController : ControllerBase
    {
        private readonly IRawDataService rawdataService;
        //private readonly IFileService _fileService;
        private readonly ILogger<RawDataController> logger;

        public RawDataController(ILogger<RawDataController> logger, IRawDataService rawdataService)
        {
            this.rawdataService = rawdataService;
            //this._fileService = projectService;
            this.logger = logger;
        }

        [HttpGet("all")]
        public async Task<ActionResult> GetRawData(string? filter, Guid Id)
        {
            try
            {
                var result = rawdataService.GetRawData(User.Identity.Name, filter, Id);
                //return StatusCode(result.StatusCode, result);
                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }
        [HttpGet("listbb")]
        public async Task<ActionResult> GetListBluebook()
        {
            try
            {
                var result = rawdataService.GetListBluebook(User.Identity.Name);
                //return StatusCode(result.StatusCode, result);
                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

    }
}

