using Contracts;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize(Roles = "ISS-Admin, Iss-ProjectKlausul-Admin, Iss-ProjectKlausul-User, Iss-ProjectKlausulRef-Admin, Iss-ProjectKlausulRef-User, ISS-ProjectRef")]
    [Route("api/[controller]")]
    [ApiController]
    public class fileController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly ILogger<fileController> _logger;
        public fileController(IFileService fileService, ILogger<fileController> logger)
        {
            _fileService = fileService;
            _logger = logger;
        }

        [HttpGet("{id}/{tableId}")]
        public async Task<IActionResult> GetList(int tableId, string id)
        {
            return Ok(await _fileService.GetFilesAsync(tableId, id));
        }

        [HttpGet("{key}")]
        public async Task<IActionResult> GetById(string key)
        {
            try
            {
                var mediaStream = await _fileService.GetStreamFileAsync(key);
                return File(mediaStream.Memory, Media.MimeType(mediaStream.Ext), mediaStream.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }

        [HttpDelete("{key}")]
        public async Task<IActionResult> DeleteById(string key)
        {
            try
            {
                var result = await _fileService.DeleteFileAsync(User.Identity.Name, key);
                return StatusCode(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("{Error}", ex.Message);
                return StatusCode(500, new { Error = true, Message = "Internal Server Error", StatusCode = 500 });
            }
        }
    }
}
