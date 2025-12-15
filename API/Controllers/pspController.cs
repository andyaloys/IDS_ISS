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
    public class pspController : ControllerBase
    {
        private readonly IPspService pspService;
        private readonly IFileService _fileService;
        private readonly ILogger<pspController> logger;

        public pspController(ILogger<pspController> logger, IFileService fileService, IPspService pspService)
        {
            this.pspService = pspService;
            this._fileService = fileService;
            this.logger = logger;
        }

        [HttpGet("query")]
        [EnableQuery]
        public ActionResult GetQuery()
        {
            try
            {
                var data = pspService.Query(User.Identity.Name);
                return Ok(data);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetId(string id, CancellationToken token)
        {
            try
            {
                var result = await pspService.GetById(User.Identity.Name, id, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id,Psp data, CancellationToken token)
        {
            try
            {
                if (id != data.Id.ToString()) return BadRequest();
                data.ModifiedBy = User.Identity.Name;
                var result = await pspService.Update(User.Identity.Name, data, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post(Psp data, CancellationToken token)
        {
            try
            {
                data.CreatedBy = User.Identity.Name;
                data.ModifiedBy = data.CreatedBy;
                var result = await pspService.Create(User.Identity.Name, data, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id, CancellationToken token)
        {
            try
            {
                var result = await pspService.Delete(User.Identity.Name, id, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpPost("file/{id}")]
        [DisableRequestSizeLimit, RequestFormLimits(MultipartBodyLengthLimit = int.MaxValue, ValueLengthLimit = int.MaxValue)]
        public async Task<IActionResult> Post(string id, IFormCollection formData)
        {
            try
            {
                var statusCode = await _fileService.UploadFileAsync(User.Identity.Name, 4, id, formData);
                return StatusCode(statusCode);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }



    }
}

