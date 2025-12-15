using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwProjectActivity", Schema = "iss")]
	public class VwProjectActivity : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdTahapan { get; set; }
        public Guid? IdAktivitas { get; set; }
        public Guid? IdStatus { get; set; }
        public DateTime? D_Aktivitas { get; set; }

        public string? Remark { get; set; }
        public string? NamaTahapan { get; set; }
        public string? NamaAktivitas { get; set; }
        public string? Status { get; set; }


    }
}

