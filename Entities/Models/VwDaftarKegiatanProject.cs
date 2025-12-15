using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwDaftarKegiatanProject", Schema = "iss")]
	public class VwDaftarKegiatanProject : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject{ get; set; }
        public Guid? IdDaftarKegiatan { get; set; }
        public string? NamaProject { get; set; }
        public string? KLName { get; set; }
        public string? SectorName { get; set; }
        public decimal? Pinjaman { get; set; }
        public decimal? Hibah { get; set; }
        public decimal? Pendamping { get; set; }
        public Guid? IdProjectDana { get; set; }
        public string? Kurs { get; set; }
        public decimal? NilaiOriginal { get; set; }
        public string? LenderName { get; set; }



    }
}

