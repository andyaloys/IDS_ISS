using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Contracts;
using Entities;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers.Odata
{
    [Authorize(Roles = "ISS-Admin, ISS-Klausul-Admin, ISS-Klausul-User, Iss-ProjectKlausul-Admin, Iss-ProjectKlausul-User")]
    //[Route("odata/[controller]")]
    //[ApiController]
    public class klausulPerjanjianTempOdataController : ODataController
    {
        //private readonly IGreenBookService greenbookService;
        //private readonly IFileService _fileService;
        private readonly ILogger<klausulPerjanjianTempOdataController> logger;
        private readonly DataContext _context;

        public klausulPerjanjianTempOdataController (
            ILogger<klausulPerjanjianTempOdataController> logger
            //, IGreenBookService greenbookService
            , DataContext context )
        {
            //this.greenbookService = greenbookService;
            //this._fileService = projectService;
            this.logger = logger;
            _context = context;
        }

        [EnableQuery]
        public ActionResult<IQueryable<KlausulPerjanjianTemp>> Get()
        {
          return Ok(_context.KlausulPerjanjianTemp.Where(x => x.Processed == 0));
        }

        //[HttpGet("query")]
        //[EnableQuery]
        //public ActionResult GetQuery()
        //{
        //    try
        //    {
        //        var data = greenbookService.Query(User.Identity.Name);
        //        return Ok(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("{Error}", ex.Message);
        //        return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
        //    }
        //}

        //[HttpGet("{id}")]
        //public async Task<ActionResult> GetId(string id, CancellationToken token)
        //{
        //    try
        //    {
        //        var result = await greenbookService.GetById(User.Identity.Name, id, token);
        //        return StatusCode(result.StatusCode, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("{Error}", ex.Message);
        //        return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
        //    }
        //}

        //[HttpPut("{id}")]
        //public async Task<IActionResult> Put(string id,GreenBook data, CancellationToken token)
        //{
        //    try
        //    {
        //        if (id != data.Id.ToString()) return BadRequest();
        //        data.ModifiedBy = User.Identity.Name;
        //        var result = await greenbookService.Update(User.Identity.Name, data, token);
        //        return StatusCode(result.StatusCode, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("{Error}", ex.Message);
        //        return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
        //    }
        //}

        //[HttpPost]
        //public async Task<IActionResult> Post(GreenBook data, CancellationToken token)
        //{
        //    try
        //    {
        //        data.CreatedBy = User.Identity.Name;
        //        data.ModifiedBy = data.CreatedBy;
        //        var result = await greenbookService.Create(User.Identity.Name, data, token);
        //        return StatusCode(result.StatusCode, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("{Error}", ex.Message);
        //        return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
        //    }
        //}

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(string id, CancellationToken token)
        //{
        //    try
        //    {
        //        var result = await greenbookService.Delete(User.Identity.Name, id, token);
        //        return StatusCode(result.StatusCode, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("{Error}", ex.Message);
        //        return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
        //    }
        //}      


    }
}

