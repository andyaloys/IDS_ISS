using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    [Table("Media", Schema = "iss")]
    public class Media
    {
        public Media()
        {
            this.CreatedDate = DateTime.UtcNow.AddHours(7);
        }
        [Key]
        [MaxLength(50)]
        public string Key { get; set; }
        [MaxLength(250)]
        public string FileName { get; set; }
        [MaxLength(100)]
        public string ContentType { get; set; }
        [MaxLength(10)]
        public string Ext { get; set; }
        [MaxLength(10)]
        public string Type { get; set; }
        public int TableId { get; set; }
        public Guid Id { get; set; }
        [MaxLength(30)]
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        [NotMapped]
        public string? Url { get; set; }
        public static string MediaType(string ext)
        {
            Dictionary<string, string> mediaType = new Dictionary<string, string>()
            {
                { ".png", "image" },
                { ".jpg", "image" },
                { ".jpeg", "image" },
                { ".pdf", "document" },
                { ".xlsx", "document" },
                { ".docx", "document"},
                { ".doc", "document"},
                { ".pptx", "document"},
                { ".ppt", "document"},
                {".mp4","video" }

            };
            return mediaType.ContainsKey(ext) ? mediaType[ext] : "other";
        }
        public static string MimeType(string ext)
        {
            Dictionary<string, string> mimeType = new Dictionary<string, string>
            {
                {".txt", "text/plain"},
                {".pdf", "application/pdf"},
                {".doc", "application/vnd.ms-word"},
                {".docx", "application/vnd.ms-word"},
                {".xls", "application/vnd.ms-excel"},
                {".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"},
                {".png", "image/png"},
                {".jpg", "image/jpeg"},
                {".jpeg", "image/jpeg"},
                {".gif", "image/gif"},
                {".csv", "text/csv"}
            };
            return mimeType.ContainsKey(ext) ? mimeType[ext] : "text/plain";
        }
    }
}
