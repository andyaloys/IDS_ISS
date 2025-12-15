using Contracts;
using DevExpress.DataAccess.Excel;
using Entities;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace API.Controllers
{
    [Authorize(Roles = "ISS-Admin, ISS-Klausul-Admin, ISS-Klausul-User, Iss-ProjectKlausul-Admin, Iss-ProjectKlausul-User")]
    [Route("api/[controller]")]
    [ApiController]
    public class panduanProsedurFileController : ControllerBase
    {
        private readonly DataContext _context;
        
        //private readonly IFileService _fileService;
        private readonly ILogger<fileController> _logger;

        public panduanProsedurFileController(
            //IFileService fileService, 
            ILogger<fileController> logger,
            DataContext context)
        {
            //_fileService = fileService;
            _logger = logger;
            _context = new DataContext();
        }

        [EnableQuery]
        [HttpGet]
        //[HttpGet("odata/periodelap")]
        public ActionResult<IQueryable<PanduanProsedurFile>> Get()
        {
            return Ok(_context.PanduanProsedurFile);
        }

        [HttpGet("{id}")]
        public ActionResult GetById([FromRoute] int id)
        {
            var panduanProsedurFile = _context.PanduanProsedurFile.SingleOrDefault(d => d.Id == id);

            if (panduanProsedurFile == null)
            {
                return NotFound();
            }

            return Ok(panduanProsedurFile);
        }

        [HttpPost]
        public ActionResult Post([FromBody] PanduanProsedurFile PanduanProsedurFile)
        {
            PanduanProsedurFile newPanduanProsedurFile = new PanduanProsedurFile();

            newPanduanProsedurFile.NamaFile = PanduanProsedurFile.NamaFile; //perlu diupdate
            newPanduanProsedurFile.FileType = PanduanProsedurFile.FileType; //perlu diupdate        
            newPanduanProsedurFile.Keterangan = PanduanProsedurFile.Keterangan;
            newPanduanProsedurFile.CreatedBy = PanduanProsedurFile.CreatedBy; //perlu diupdate
            newPanduanProsedurFile.DCreated = DateTime.UtcNow.AddHours(7);
            newPanduanProsedurFile.UpdatedBy = PanduanProsedurFile.UpdatedBy; //perlu diupdate
            newPanduanProsedurFile.DLastUpdate = DateTime.UtcNow.AddHours(7);
            newPanduanProsedurFile.FileContent = PanduanProsedurFile.FileContent; //perlu diupdate             


            _context.PanduanProsedurFile.Add(newPanduanProsedurFile);

            _context.SaveChanges();

            return Ok(newPanduanProsedurFile);
        }

        [HttpPut("{Id}")]
        public ActionResult Put([FromRoute] int Id, [FromBody] PanduanProsedurFile updatedPanduanProsedurFile)
        {
            var panduanProsedurFile = _context.PanduanProsedurFile.SingleOrDefault(d => d.Id == Id);

            if (panduanProsedurFile == null)
            {
                return NotFound();
            }

            panduanProsedurFile.NamaFile = updatedPanduanProsedurFile.NamaFile; //perlu diupdate
            panduanProsedurFile.FileType = updatedPanduanProsedurFile.FileType; //perlu diupdate        
            panduanProsedurFile.Keterangan = updatedPanduanProsedurFile.Keterangan;
            panduanProsedurFile.CreatedBy = updatedPanduanProsedurFile.CreatedBy; //perlu diupdate
            //periodeLaporanFile.DCreated = DateTime.UtcNow.AddHours(7);
            panduanProsedurFile.UpdatedBy = updatedPanduanProsedurFile.UpdatedBy; //perlu diupdate
            panduanProsedurFile.DLastUpdate = DateTime.UtcNow.AddHours(7);
            panduanProsedurFile.FileContent = updatedPanduanProsedurFile.FileContent; //perlu diupdate  
            //klausulPerjanjianFile.IdPeriodeLaporan = updatedKlausulPerjanjianFile.IdPeriodeLaporan;

            _context.SaveChanges();

            return Ok(panduanProsedurFile);
        }

        [HttpDelete("{Id}")]
        public ActionResult Delete([FromRoute] int Id)
        {

            var panduanProsedurFile = _context.PanduanProsedurFile.SingleOrDefault(d => d.Id == Id);

            if (panduanProsedurFile != null)
            {
                _context.PanduanProsedurFile.Remove(panduanProsedurFile);
            }

            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

            return NoContent();


        }

        [Authorize(Roles = "ISS-Admin, ISS-Klausul-Admin, Iss-ProjectKlausul-Admin")]
        [Consumes("multipart/form-data")]
        [HttpPost]
        [Route("upload")]
        public async Task<ActionResult> PostPanduanProsedurFile([FromForm] IFormFile file)
        {
            PanduanProsedurFile _panduanProsedurFileExist = _context.PanduanProsedurFile.FirstOrDefault();
            

            if (file.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    file.CopyTo(ms);

                    if (_panduanProsedurFileExist != null)
                    {
                        _panduanProsedurFileExist.NamaFile = Path.GetFileName(file.FileName);
                        _panduanProsedurFileExist.FileType = file.ContentType;
                        _panduanProsedurFileExist.Keterangan = "";
                        _panduanProsedurFileExist.UpdatedBy = User.Identity.Name; //perlu diupdate
                        _panduanProsedurFileExist.DLastUpdate = DateTime.UtcNow.AddHours(7);
                        _panduanProsedurFileExist.FileContent = ms.ToArray(); //perlu diupdate
                                                                             //
                        _context.Entry(_panduanProsedurFileExist).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        PanduanProsedurFile newPanduanProsedurFile = new PanduanProsedurFile();

                        newPanduanProsedurFile.NamaFile = Path.GetFileName(file.FileName);
                        newPanduanProsedurFile.FileType = file.ContentType;
                        newPanduanProsedurFile.Keterangan = "";
                        newPanduanProsedurFile.CreatedBy = User.Identity.Name; //perlu diupdate
                        newPanduanProsedurFile.DCreated = DateTime.UtcNow.AddHours(7);
                        newPanduanProsedurFile.UpdatedBy = User.Identity.Name; //perlu diupdate
                        newPanduanProsedurFile.DLastUpdate = DateTime.UtcNow.AddHours(7);
                        newPanduanProsedurFile.FileContent = ms.ToArray(); //perlu diupdate                          

                        _context.PanduanProsedurFile.Add(newPanduanProsedurFile);
                        await _context.SaveChangesAsync();
                    }
                }                     
            }                       

            return Ok(new { file.FileName });
        }

        [Authorize(Roles = "ISS-Admin, ISS-Klausul-Admin, ISS-Klausul-User, Iss-ProjectKlausul-Admin, Iss-ProjectKlausul-User")]
        [HttpGet, DisableRequestSizeLimit]
        [Route("download")]
        public async Task<ActionResult> Download()
        {
            var _file = await _context.PanduanProsedurFile.FindAsync(1);
            return File(_file.FileContent, _file.FileType, _file.NamaFile);            
        }
    }    
}
