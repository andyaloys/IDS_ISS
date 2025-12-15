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
    public class ebookPanduanNegosiasiFileController : ControllerBase
    {
        private readonly DataContext _context;
        
        //private readonly IFileService _fileService;
        private readonly ILogger<fileController> _logger;

        public ebookPanduanNegosiasiFileController(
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
        public ActionResult<IQueryable<EbookPanduanNegosiasiFile>> Get()
        {
            return Ok(_context.EbookPanduanNegosiasiFile);
        }

        [HttpGet("{id}")]
        public ActionResult GetById([FromRoute] int id)
        {
            var ebookPanduanNegosiasiFile = _context.EbookPanduanNegosiasiFile.SingleOrDefault(d => d.Id == id);

            if (ebookPanduanNegosiasiFile == null)
            {
                return NotFound();
            }

            return Ok(ebookPanduanNegosiasiFile);
        }

        [HttpPost]
        public ActionResult Post([FromBody] EbookPanduanNegosiasiFile ebookPanduanNegosiasiFile)
        {
            EbookPanduanNegosiasiFile newEbookPanduanNegosiasiFile = new EbookPanduanNegosiasiFile();

            newEbookPanduanNegosiasiFile.NamaFile = ebookPanduanNegosiasiFile.NamaFile; //perlu diupdate
            newEbookPanduanNegosiasiFile.FileType = ebookPanduanNegosiasiFile.FileType; //perlu diupdate        
            newEbookPanduanNegosiasiFile.Keterangan = ebookPanduanNegosiasiFile.Keterangan;
            newEbookPanduanNegosiasiFile.CreatedBy = ebookPanduanNegosiasiFile.CreatedBy; //perlu diupdate
            newEbookPanduanNegosiasiFile.DCreated = DateTime.UtcNow.AddHours(7);
            newEbookPanduanNegosiasiFile.UpdatedBy = ebookPanduanNegosiasiFile.UpdatedBy; //perlu diupdate
            newEbookPanduanNegosiasiFile.DLastUpdate = DateTime.UtcNow.AddHours(7);
            newEbookPanduanNegosiasiFile.FileContent = ebookPanduanNegosiasiFile.FileContent; //perlu diupdate             


            _context.EbookPanduanNegosiasiFile.Add(newEbookPanduanNegosiasiFile);

            _context.SaveChanges();

            return Ok(newEbookPanduanNegosiasiFile);
        }

        [HttpPut("{Id}")]
        public ActionResult Put([FromRoute] int Id, [FromBody] EbookPanduanNegosiasiFile updatedEbookPanduanNegosiasiFile)
        {
            var ebookPanduanNegosiasiFile = _context.EbookPanduanNegosiasiFile.SingleOrDefault(d => d.Id == Id);

            if (ebookPanduanNegosiasiFile == null)
            {
                return NotFound();
            }

            ebookPanduanNegosiasiFile.NamaFile = updatedEbookPanduanNegosiasiFile.NamaFile; //perlu diupdate
            ebookPanduanNegosiasiFile.FileType = updatedEbookPanduanNegosiasiFile.FileType; //perlu diupdate        
            ebookPanduanNegosiasiFile.Keterangan = updatedEbookPanduanNegosiasiFile.Keterangan;
            ebookPanduanNegosiasiFile.CreatedBy = updatedEbookPanduanNegosiasiFile.CreatedBy; //perlu diupdate
            //periodeLaporanFile.DCreated = DateTime.UtcNow.AddHours(7);
            ebookPanduanNegosiasiFile.UpdatedBy = updatedEbookPanduanNegosiasiFile.UpdatedBy; //perlu diupdate
            ebookPanduanNegosiasiFile.DLastUpdate = DateTime.UtcNow.AddHours(7);
            ebookPanduanNegosiasiFile.FileContent = updatedEbookPanduanNegosiasiFile.FileContent; //perlu diupdate  
            //klausulPerjanjianFile.IdPeriodeLaporan = updatedKlausulPerjanjianFile.IdPeriodeLaporan;

            _context.SaveChanges();

            return Ok(ebookPanduanNegosiasiFile);
        }

        [HttpDelete("{Id}")]
        public ActionResult Delete([FromRoute] int Id)
        {

            var ebookPanduanNegosiasiFile = _context.EbookPanduanNegosiasiFile.SingleOrDefault(d => d.Id == Id);

            if (ebookPanduanNegosiasiFile != null)
            {
                _context.EbookPanduanNegosiasiFile.Remove(ebookPanduanNegosiasiFile);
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
        public async Task<ActionResult> PostEbookPanduanNegosiasiFile([FromForm] IFormFile file)
        {
            EbookPanduanNegosiasiFile _ebookPanduanNegosiasiFileExist = _context.EbookPanduanNegosiasiFile.FirstOrDefault();
            

            if (file.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    file.CopyTo(ms);

                    if (_ebookPanduanNegosiasiFileExist != null)
                    {
                        _ebookPanduanNegosiasiFileExist.NamaFile = Path.GetFileName(file.FileName);
                        _ebookPanduanNegosiasiFileExist.FileType = file.ContentType;
                        _ebookPanduanNegosiasiFileExist.Keterangan = "";
                        _ebookPanduanNegosiasiFileExist.UpdatedBy = User.Identity.Name; //perlu diupdate
                        _ebookPanduanNegosiasiFileExist.DLastUpdate = DateTime.UtcNow.AddHours(7);
                        _ebookPanduanNegosiasiFileExist.FileContent = ms.ToArray(); //perlu diupdate
                                                                             //
                        _context.Entry(_ebookPanduanNegosiasiFileExist).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        EbookPanduanNegosiasiFile newEbookPanduanNegosiasiFile = new EbookPanduanNegosiasiFile();

                        newEbookPanduanNegosiasiFile.NamaFile = Path.GetFileName(file.FileName);
                        newEbookPanduanNegosiasiFile.FileType = file.ContentType;
                        newEbookPanduanNegosiasiFile.Keterangan = "";
                        newEbookPanduanNegosiasiFile.CreatedBy = User.Identity.Name; //perlu diupdate
                        newEbookPanduanNegosiasiFile.DCreated = DateTime.UtcNow.AddHours(7);
                        newEbookPanduanNegosiasiFile.UpdatedBy = User.Identity.Name; //perlu diupdate
                        newEbookPanduanNegosiasiFile.DLastUpdate = DateTime.UtcNow.AddHours(7);
                        newEbookPanduanNegosiasiFile.FileContent = ms.ToArray(); //perlu diupdate                          

                        _context.EbookPanduanNegosiasiFile.Add(newEbookPanduanNegosiasiFile);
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
            var _file = await _context.EbookPanduanNegosiasiFile.FindAsync(1);
            return File(_file.FileContent, _file.FileType, _file.NamaFile);
            //return File(_file.FileContent, "application/octet-stream", _file.NamaFile);
        }

        //[HttpGet, DisableRequestSizeLimit]
        //[Route("download")]
        //public async Task<ActionResult> Download()
        //{
        //    var _file = await _context.EbookPanduanNegosiasiFile.FindAsync(1);

        //    if (_file == null)
        //    {
        //        return NotFound();  // Return 404 if file not found
        //    }

        //    var contentType = _file.FileType ?? "application/octet-stream";
        //    var fileBytes = _file.FileContent;

        //    // Return the file as a stream
        //    var stream = new MemoryStream(fileBytes);

        //    return new FileStreamResult(stream, contentType)
        //    {
        //        FileDownloadName = _file.NamaFile  // Optional: Set the filename when downloading
        //    };

        //    //return File(_file.FileContent, _file.FileType, _file.NamaFile);
        //    //return File(_file.FileContent, "application/octet-stream", _file.NamaFile);
        //}


    }    

    //[HttpGet("{key}")]
    //public async Task<IActionResult> GetById(string key)
    //{
    //    try
    //    {
    //        var mediaStream = await _fileService.GetStreamFileAsync(key);
    //        return File(mediaStream.Memory, Media.MimeType(mediaStream.Ext), mediaStream.FileName);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError("{Error}", ex.Message);
    //        return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
    //    }
    //}

    //[HttpDelete("{key}")]
    //public async Task<IActionResult> DeleteById(string key)
    //{
    //    try
    //    {
    //        var result = await _fileService.DeleteFileAsync(User.Identity.Name, key);
    //        return StatusCode(result);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError("{Error}", ex.Message);
    //        return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
    //    }
    //}
}
