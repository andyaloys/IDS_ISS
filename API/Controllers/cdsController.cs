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
    [Authorize(Roles = "ISS-Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class cdsController : ControllerBase
    {
        private readonly ICdsService cdsService;
        private readonly ILogger<cdsController> logger;
        public cdsController(ICdsService cdsService, ILogger<cdsController> logger)
        {
            this.cdsService = cdsService;
            this.logger = logger;
        }

        [HttpGet("query")]
        [EnableQuery]
        public ActionResult GetQuery()
        {
            try
            {
                var data = cdsService.Query(User.Identity.Name);
                return Ok(data);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpGet]
        public ActionResult GetChild(int cgno, string id)
        {
            try
            {
                var data = cdsService.GetChildCds(User.Identity.Name, cgno, id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        //[HttpGet("active/query")]
        //[EnableQuery]
        //public ActionResult GetQueryActive()
        //{
        //    try
        //    {
        //        var data = cdsService.QueryActive();
        //        return Ok(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("{Error}", ex.Message);
        //        return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
        //    }
        //}

        [HttpGet("{id}")]
        public async Task<ActionResult> GetId(string id, CancellationToken token)
        {
            try
            {
                var result = await cdsService.GetById(User.Identity.Name, id, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, Cds data, CancellationToken token)
        {
            try
            {
                if (id != data.Id.ToString()) return BadRequest();
                data.ModifiedBy = User.Identity.Name;
                var result = await cdsService.Update(User.Identity.Name, data, token);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post(Cds data, CancellationToken token)
        {
            try
            {
                data.CreatedBy = User.Identity.Name;
                data.ModifiedBy = data.CreatedBy;
                var result = await cdsService.Create(User.Identity.Name, data, token);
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
                var result = await cdsService.Delete(User.Identity.Name, id, token);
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

