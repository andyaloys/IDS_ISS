using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Skpbj",Schema = "iss")]
	public class Skpbj : BaseEntity
	{
		[Key]
		public Guid Id { get; set; }
		public string NoSurat { get; set; }
		public DateTime? TglSurat { get; set; }
        public string? Hal { get; set; }
        public string? NamaBarang { get; set; }
        public string? NoKontrak { get; set; }
        public DateTime? TglKontrak { get; set; }
        public decimal NilaiPenawaran { get; set; }
        public decimal EqNilaiPenawaran { get; set; }
        public decimal KebutuhanPinjaman { get; set; }
        public string? Supplier { get; set; }
        public string? UraianBarang { get; set; }
        public Guid? IdCountry { get; set; }
        public decimal LocalContent { get;set; }
        public decimal NonLocalContent { get; set; }
        public Guid? IdMekanisme { get; set; }
        public decimal JangkaWaktuKontrak { get; set; }
        public decimal AvailabilityPeriod { get; set; }
        public Guid? IdCurr { get; set; }
        public Guid? IdPembayaran { get; set; }
        public string? AlamatSupplier { get; set; }
        public virtual ICollection<Media>? Media { get; set; }


    }
}

