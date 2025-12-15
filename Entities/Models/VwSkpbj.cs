using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    [Table("VwSkpbj", Schema = "iss")]
    public class VwSkpbj : BaseEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string NoSurat { get; set; }
        public DateTime? TglSurat { get; set; }
        public string? NoKontrak { get; set; }
        public string? NamaBarang { get; set; }
        public Guid? IdPembayaran { get; set; }
        public string? AlamatSupplier { get; set; }
        public string? NmDept { get; set; }
        public string? NmUnit { get; set; }
        public string? StatusName { get; set; }

    }
}

