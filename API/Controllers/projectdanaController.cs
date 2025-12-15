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
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Authorize(Roles = "ISS-Admin, Iss-ProjectKlausul-Admin, Iss-ProjectKlausul-User, Iss-ProjectKlausulRef-Admin, Iss-ProjectKlausulRef-User, ISS-ProjectRef")]
    [Route("api/[controller]")]
    [ApiController]
    public class projectdanaController : ControllerBase
    {
        private readonly IProjectDanaService projectdanaService;
        //private readonly IFileService _fileService;
        private readonly ILogger<projectdanaController> logger;

        public projectdanaController(ILogger<projectdanaController> logger, IProjectDanaService projectdanaService)
        {
            this.projectdanaService = projectdanaService;
            //this._fileService = projectService;
            this.logger = logger;
        }

        [HttpGet("query")]
        [EnableQuery]
        public ActionResult GetQuery()
        {
            try
            {
                var data = projectdanaService.Query(User.Identity.Name);
                return Ok(data);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpGet("Querybbgbdk")]
        public ActionResult GetQuerybbgbdk()
        {
            try
            {
                var data = projectdanaService.Querybbgbdk(User.Identity.Name);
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
                var result = await projectdanaService.GetById(User.Identity.Name, id, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id,ProjectDana data, CancellationToken token)
        {
            try
            {
                if (id != data.Id.ToString()) return BadRequest();
                data.ModifiedBy = User.Identity.Name;
                var result = await projectdanaService.Update(User.Identity.Name, data, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> Post(ProjectDana data, CancellationToken token)
        //{
        //    try
        //    {
        //        data.CreatedBy = User.Identity.Name;
        //        data.ModifiedBy = data.CreatedBy;
        //        var result = await projectdanaService.Create(User.Identity.Name, data, token);
        //        return StatusCode(result.StatusCode, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("{Error}", ex.Message);
        //        return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> Post(List<ProjectDana> listData, CancellationToken token)
        {
            try
            {
                var result = await projectdanaService.InsertDana(User.Identity.Name, listData);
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
                var result = await projectdanaService.Delete(User.Identity.Name, id, token);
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

