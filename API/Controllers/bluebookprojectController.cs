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
    public class bluebookprojectController : ControllerBase
    {
        private readonly IBlueBookProjectService bluebookprojectService;
        //private readonly IFileService _fileService;
        private readonly ILogger<bluebookprojectController> logger;

        public bluebookprojectController(ILogger<bluebookprojectController> logger, IBlueBookProjectService bluebookprojectService)
        {
            this.bluebookprojectService = bluebookprojectService;
            //this._fileService = projectService;
            this.logger = logger;
        }

        [HttpGet("query")]
        [EnableQuery]
        public ActionResult GetQuery()
        {
            try
            {
                var data = bluebookprojectService.Query(User.Identity.Name);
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
                var result = await bluebookprojectService.GetById(User.Identity.Name, id, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id,BlueBookProject data, CancellationToken token)
        {
            try
            {
                if (id != data.Id.ToString()) return BadRequest();
                data.ModifiedBy = User.Identity.Name;
                var result = await bluebookprojectService.Update(User.Identity.Name, data, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> Post(BlueBookProject data, CancellationToken token)
        //{
        //    try
        //    {
        //        data.CreatedBy = User.Identity.Name;
        //        data.ModifiedBy = data.CreatedBy;
        //        var result = await bluebookprojectService.Create(User.Identity.Name, data, token);
        //        return StatusCode(result.StatusCode, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("{Error}", ex.Message);
        //        return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> Post(List<BlueBookProject> listData, CancellationToken token)
        {
            try
            {
                var result = await bluebookprojectService.InsertProject(User.Identity.Name, listData);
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
                var result = await bluebookprojectService.Delete(User.Identity.Name, id, token);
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

