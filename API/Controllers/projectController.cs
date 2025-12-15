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
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
using Entities.Reports;
using DevExpress.XtraReports.UI;
using DocumentFormat.OpenXml.Spreadsheet;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Authorize(Roles = "ISS-Admin, Iss-ProjectKlausul-Admin, Iss-ProjectKlausul-User, Iss-ProjectKlausulRef-Admin, Iss-ProjectKlausulRef-User, ISS-ProjectRef")]
    [Route("api/[controller]")]
    [ApiController]
    public class projectController : ControllerBase
    {
        private readonly IProjectService projectService;
        //private readonly IFileService _fileService;
        private readonly ILogger<projectController> logger;

        public projectController(ILogger<projectController> logger, IProjectService projectService)
        {
            this.projectService = projectService;
            //this._fileService = projectService;
            this.logger = logger;
        }

        [HttpGet("overviewreport/{id}")]
        public async Task<ActionResult> ExportReport(string id, CancellationToken token)
        {
            try
            {
                XtraReport report = projectService.GenerateReport(User.Identity.Name, id, token);
                if (report == null) return StatusCode(500, new { Error = true, Message = "Not Found", StatusCode = 404 });
                byte[] byteResult = null;
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    report.ExportToPdf(memoryStream);
                    memoryStream.Flush();
                    memoryStream.Position = 0;
                    byteResult = memoryStream.ToArray();
                }
                return File(byteResult, "application/pdf", "Project Overview");
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpGet("query")]
        [EnableQuery]
        public ActionResult GetQuery()
        {
            try
            {
                var data = projectService.Query(User.Identity.Name);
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
                var result = await projectService.GetById(User.Identity.Name, id, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id,Project data, CancellationToken token)
        {
            try
            {
                if (id != data.Id.ToString()) return BadRequest();
                data.ModifiedBy = User.Identity.Name;
                var result = await projectService.Update(User.Identity.Name, data, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post(Project data, CancellationToken token)
        {
            try
            {
                data.CreatedBy = User.Identity.Name;
                data.ModifiedBy = data.CreatedBy;
                var result = await projectService.Create(User.Identity.Name, data, token);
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
                var result = await projectService.Delete(User.Identity.Name, id, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

       


    }
}

