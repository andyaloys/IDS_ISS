using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace Entities.Models
{
    [Table("KlausulPerjanjianTemp", Schema = "iss")]    
    public class KlausulPerjanjianTemp
    {
        public KlausulPerjanjianTemp()
        {
            this.CreatedDate = DateTime.UtcNow.AddHours(7);
            ModifiedDate = this.CreatedDate;
        }        
        [Key]
        public int No { get; set; }
        public string? FinancingSource { get; set; }
        public string? Country { get; set; }
        public string? Lender { get; set; }
        public string? LegalCounsel { get; set; }
        public string? ProjectName { get; set; }
        public string? ExecutingAgency { get; set; }
        public DateTime? SigningDate { get; set; }
        public string? KlasifikasiKlausul { get; set; }
        public string? KlasifikasiSubKlausul { get; set; }
        public string? JudulKlausul { get; set; }
        public string? IsiKlausul { get; set; }        
        public string? CreatedBy { get; set; }        
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? AsOfDateString { get; set; }
        public int? Processed { get; set; }
    }
}

