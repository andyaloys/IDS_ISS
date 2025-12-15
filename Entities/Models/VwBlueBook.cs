using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwBlueBook", Schema = "iss")]
	public class VwBlueBook : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public string Name { get; set; }
        public int Revisi { get; set; }
        public string? Tahun { get; set; }
        public Guid? IdKlasifikasi { get; set; }
        public string? Klasifikasi { get; set; }
        public string? BBParent { get; set; }


    }
}

