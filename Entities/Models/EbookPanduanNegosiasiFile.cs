using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    [Table("EbookPanduanNegosiasiFile", Schema = "iss")]
    public class EbookPanduanNegosiasiFile
    {
        [Key]
        public int Id { get; set; }
        public string NamaFile { get; set; }
        public string? FileType { get; set; }
        public string? Keterangan { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime DCreated { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime DLastUpdate { get; set; }
        public byte[] FileContent { get; set; } 

    }
}
