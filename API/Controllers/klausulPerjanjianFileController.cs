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
    [Authorize(Roles = "ISS-Admin, ISS-Klausul-Admin, Iss-ProjectKlausul-Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class klausulPerjanjianFileController : ControllerBase
    {
        private readonly DataContext _context;
        List<KlausulPerjanjianTemp> listDataKlausulPerjanjianTemp = new List<KlausulPerjanjianTemp>();
        //private readonly IFileService _fileService;
        private readonly ILogger<fileController> _logger;

        public klausulPerjanjianFileController(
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
        public ActionResult<IQueryable<KlausulPerjanjianFile>> Get()
        {
            return Ok(_context.KlausulPerjanjianFile);
        }

        [HttpGet("{id}")]
        public ActionResult GetById([FromRoute] int id)
        {
            var klausulPerjanjianFile = _context.KlausulPerjanjianFile.SingleOrDefault(d => d.Id == id);

            if (klausulPerjanjianFile == null)
            {
                return NotFound();
            }

            return Ok(klausulPerjanjianFile);
        }

        [HttpPost]
        public ActionResult Post([FromBody] KlausulPerjanjianFile klausulPerjanjianFile)
        {
            KlausulPerjanjianFile newKlausulPerjanjianFile = new KlausulPerjanjianFile();

            newKlausulPerjanjianFile.NamaFile = klausulPerjanjianFile.NamaFile; //perlu diupdate
            newKlausulPerjanjianFile.FileType = klausulPerjanjianFile.FileType; //perlu diupdate        
            newKlausulPerjanjianFile.Keterangan = klausulPerjanjianFile.Keterangan;
            newKlausulPerjanjianFile.CreatedBy = klausulPerjanjianFile.CreatedBy; //perlu diupdate
            newKlausulPerjanjianFile.DCreated = DateTime.UtcNow.AddHours(7);
            newKlausulPerjanjianFile.UpdatedBy = klausulPerjanjianFile.UpdatedBy; //perlu diupdate
            newKlausulPerjanjianFile.DLastUpdate = DateTime.UtcNow.AddHours(7);
            newKlausulPerjanjianFile.FileContent = klausulPerjanjianFile.FileContent; //perlu diupdate             


            _context.KlausulPerjanjianFile.Add(newKlausulPerjanjianFile);

            _context.SaveChanges();

            return Ok(newKlausulPerjanjianFile);
        }

        [HttpPut("{Id}")]
        public ActionResult Put([FromRoute] int Id, [FromBody] KlausulPerjanjianFile updatedKlausulPerjanjianFile)
        {
            var klausulPerjanjianFile = _context.KlausulPerjanjianFile.SingleOrDefault(d => d.Id == Id);

            if (updatedKlausulPerjanjianFile == null)
            {
                return NotFound();
            }

            klausulPerjanjianFile.NamaFile = updatedKlausulPerjanjianFile.NamaFile; //perlu diupdate
            klausulPerjanjianFile.FileType = updatedKlausulPerjanjianFile.FileType; //perlu diupdate        
            klausulPerjanjianFile.Keterangan = updatedKlausulPerjanjianFile.Keterangan;
            klausulPerjanjianFile.CreatedBy = updatedKlausulPerjanjianFile.CreatedBy; //perlu diupdate
            //periodeLaporanFile.DCreated = DateTime.UtcNow.AddHours(7);
            klausulPerjanjianFile.UpdatedBy = updatedKlausulPerjanjianFile.UpdatedBy; //perlu diupdate
            klausulPerjanjianFile.DLastUpdate = DateTime.UtcNow.AddHours(7);
            klausulPerjanjianFile.FileContent = updatedKlausulPerjanjianFile.FileContent; //perlu diupdate  
            //klausulPerjanjianFile.IdPeriodeLaporan = updatedKlausulPerjanjianFile.IdPeriodeLaporan;

            _context.SaveChanges();

            return Ok(klausulPerjanjianFile);
        }

        [HttpDelete("{Id}")]
        public ActionResult Delete([FromRoute] int Id)
        {

            var klausulPerjanjianFile = _context.KlausulPerjanjianFile.SingleOrDefault(d => d.Id == Id);

            if (klausulPerjanjianFile != null)
            {
                _context.KlausulPerjanjianFile.Remove(klausulPerjanjianFile);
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

        [Consumes("multipart/form-data")]
        [HttpPost]
        [Route("upload")]
        public async Task<ActionResult> PostKlausulPerjanjianFile([FromForm] IFormFile file)
        {
            KlausulPerjanjianFile _klausulPerjanjianFileExist = _context.KlausulPerjanjianFile.FirstOrDefault();
            

            if (file.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    file.CopyTo(ms);

                    if (_klausulPerjanjianFileExist != null)
                    {
                        _klausulPerjanjianFileExist.NamaFile = Path.GetFileName(file.FileName);
                        _klausulPerjanjianFileExist.FileType = file.ContentType;
                        _klausulPerjanjianFileExist.Keterangan = "";
                        _klausulPerjanjianFileExist.UpdatedBy = User.Identity.Name; //perlu diupdate
                        _klausulPerjanjianFileExist.DLastUpdate = DateTime.UtcNow.AddHours(7);
                        _klausulPerjanjianFileExist.FileContent = ms.ToArray(); //perlu diupdate
                                                                             //
                        _context.Entry(_klausulPerjanjianFileExist).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        KlausulPerjanjianFile newKlausulPerjanjianFile = new KlausulPerjanjianFile();

                        newKlausulPerjanjianFile.NamaFile = Path.GetFileName(file.FileName);
                        newKlausulPerjanjianFile.FileType = file.ContentType;
                        newKlausulPerjanjianFile.Keterangan = "";
                        newKlausulPerjanjianFile.CreatedBy = User.Identity.Name; //perlu diupdate
                        newKlausulPerjanjianFile.DCreated = DateTime.UtcNow.AddHours(7);
                        newKlausulPerjanjianFile.UpdatedBy = User.Identity.Name; //perlu diupdate
                        newKlausulPerjanjianFile.DLastUpdate = DateTime.UtcNow.AddHours(7);
                        newKlausulPerjanjianFile.FileContent = ms.ToArray(); //perlu diupdate                          

                        _context.KlausulPerjanjianFile.Add(newKlausulPerjanjianFile);
                        await _context.SaveChangesAsync();
                    }
                }                     
            }

            KlausulPerjanjianFile _KlausulPerjanjianFileExist2 = _context.KlausulPerjanjianFile.FirstOrDefault();

            try
            {
                LoadExcelDataFromBlob(_KlausulPerjanjianFileExist2.FileContent);
            }
            catch (Exception ex)
            {

                var test = 1;

                return BadRequest(ex.Data);

            }

            var listCount = listDataKlausulPerjanjianTemp.Count();

            foreach (KlausulPerjanjianTemp dataKlausulPerjanjianTemp in listDataKlausulPerjanjianTemp)
            {
                _context.KlausulPerjanjianTemp.Add(dataKlausulPerjanjianTemp);
            }

            try
            {
                //hapus data temporary yang belum diproses save ke table klausul
                int deleteTemp = _context.Database.ExecuteSqlRaw("DELETE FROM iss.KlausulPerjanjianTemp WHERE Processed = 0");

                await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Data);
            }            

            return Ok(new { file.FileName });
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        public void LoadExcelDataFromBlob(byte[] excelData)
        {           

            using (var memoryStream = new MemoryStream(excelData)) // Create MemoryStream from byte array
            {
                using (var package = new ExcelPackage(memoryStream)) // EPPlus loads the Excel file
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0]; // Access the first sheet
                    var rowCount = worksheet.Dimension.End.Row; // Get the number of rows
                    var colCount = worksheet.Dimension.End.Column; // Get the number of columns                    

                    for (int row = 2; row <= rowCount; row++) // Iterate through rows
                    {
                        KlausulPerjanjianTemp dataKlausulPerjanjianTemp = new KlausulPerjanjianTemp();
                        dataKlausulPerjanjianTemp.AsOfDateString = DateTime.Now.ToString("yyyy-MM-dd");
                        dataKlausulPerjanjianTemp.Processed = 0;

                        for (int col = 1; col <= colCount; col++) // Iterate through columns
                        {                           

                            DateTime date = new DateTime();
                            //if (DateTime.TryParse(this.Parameters["parameter3"].Value.ToString(), out date)) // place the value of the Inbetriebnahme field here  
                            //    e.Value = "Is Valid";
                            //else
                            //    e.Value = "Not valid";

                            string cellValue = worksheet.Cells[row, col].Text; // Get the value in the cell
                            //Console.WriteLine($"Row {row}, Column {col}: {cellValue}");

                            if (col == 1) dataKlausulPerjanjianTemp.No = Convert.ToInt32(cellValue);
                            if (col == 2) dataKlausulPerjanjianTemp.FinancingSource = cellValue;
                            if (col == 3) dataKlausulPerjanjianTemp.Country = cellValue;
                            if (col == 4) dataKlausulPerjanjianTemp.Lender = cellValue;
                            if (col == 5) dataKlausulPerjanjianTemp.LegalCounsel = cellValue;
                            if (col == 6) dataKlausulPerjanjianTemp.ProjectName = cellValue;
                            if (col == 7) dataKlausulPerjanjianTemp.ExecutingAgency = cellValue;
                            if (col == 8) {
                                if (DateTime.TryParse(cellValue.ToString(), out date))
                                {
                                    dataKlausulPerjanjianTemp.SigningDate = date;
                                }
                            }
                            
                            if (col == 9) dataKlausulPerjanjianTemp.KlasifikasiKlausul = cellValue;
                            if (col == 10) dataKlausulPerjanjianTemp.KlasifikasiSubKlausul = cellValue;
                            if (col == 11) dataKlausulPerjanjianTemp.JudulKlausul = cellValue;
                            if (col == 12) dataKlausulPerjanjianTemp.IsiKlausul = cellValue;                           

                        }

                        listDataKlausulPerjanjianTemp.Add(dataKlausulPerjanjianTemp);

                    }

                }

            }
        }

        [HttpGet, DisableRequestSizeLimit]
        [Route("download")]
        public ActionResult Download()
        {
            var _file = _context.KlausulPerjanjianFile.FirstOrDefault();
            return File(_file.FileContent, _file.FileType, _file.NamaFile);
        }

        
        [HttpGet]
        [Route("cekvalid")]
        public ActionResult GetValid()
        {
            int result = 0;

            List<KlausulPerjanjianTemp> listKlausulPerjanjianTemp = _context.KlausulPerjanjianTemp.Where(x=>x.Processed == 0).ToList();

            if (listKlausulPerjanjianTemp.Count > 0)
            {               

               var listNoUrut = listKlausulPerjanjianTemp.Select(x => x.No).ToList();

               var checkNoUrutDuplikat = ListHasDuplicates(listNoUrut);                

               var cekSigningDateNull = ListHasNull(listKlausulPerjanjianTemp);

                if(!checkNoUrutDuplikat && !cekSigningDateNull)
                {
                    result = 1;
                }

            } 
            

            return Ok(result);
        }

        [HttpPost]
        [Route("updateklausul")]
        public async Task<ActionResult> PostUpdateData()
        {      
           
            List<KlausulPerjanjianTemp> listDataKlausulPerjanjianTemp = _context.KlausulPerjanjianTemp.Where(x=>x.Processed == 0).ToList();

            int items = _context.Database.ExecuteSqlRaw("DELETE FROM iss.KlausulPerjanjian");

            foreach (KlausulPerjanjianTemp dataKlausulPerjanjianTemp in listDataKlausulPerjanjianTemp)
            {
                KlausulPerjanjian newDataKlausulPerjanjian = new KlausulPerjanjian();

                newDataKlausulPerjanjian.No = dataKlausulPerjanjianTemp.No;
                newDataKlausulPerjanjian.FinancingSource = dataKlausulPerjanjianTemp.FinancingSource;
                newDataKlausulPerjanjian.Country = dataKlausulPerjanjianTemp.Country;
                newDataKlausulPerjanjian.Lender = dataKlausulPerjanjianTemp.Lender;
                newDataKlausulPerjanjian.LegalCounsel = dataKlausulPerjanjianTemp.LegalCounsel;
                newDataKlausulPerjanjian.ProjectName = dataKlausulPerjanjianTemp.ProjectName;
                newDataKlausulPerjanjian.ExecutingAgency = dataKlausulPerjanjianTemp.ExecutingAgency;
                newDataKlausulPerjanjian.SigningDate = dataKlausulPerjanjianTemp.SigningDate;
                newDataKlausulPerjanjian.KlasifikasiKlausul = dataKlausulPerjanjianTemp.KlasifikasiKlausul;
                newDataKlausulPerjanjian.KlasifikasiSubKlausul = dataKlausulPerjanjianTemp.KlasifikasiSubKlausul;
                newDataKlausulPerjanjian.JudulKlausul = dataKlausulPerjanjianTemp.JudulKlausul;
                newDataKlausulPerjanjian.IsiKlausul = dataKlausulPerjanjianTemp.IsiKlausul;
                newDataKlausulPerjanjian.CreatedBy = User.Identity.Name; //perlu diupdate                
                newDataKlausulPerjanjian.ModifiedBy = User.Identity.Name; //perlu diupdate                

                _context.KlausulPerjanjian.Add(newDataKlausulPerjanjian);
            }

            await _context.SaveChangesAsync();

            int items2 = _context.Database.ExecuteSqlRaw("UPDATE iss.KlausulPerjanjianTemp SET Processed =  1 WHERE Processed = 0");

            return Ok();
        }

        public static bool ListHasDuplicates(List<int> lst)
        {
            bool result = false;
            var distinctList = lst.Distinct().ToList();
            result = (lst.Count() == distinctList.Count());
            return !result;
        }

        public static bool ListHasNull(List<KlausulPerjanjianTemp> list)
        {
            bool result = false;

            var nullSigning  = list.Where(x=> String.IsNullOrEmpty(x.SigningDate.ToString())).Count();
            
            if(nullSigning > 0)
            {
                result = true;
            }            
            
            return !result;
        }

    }   
    
}
