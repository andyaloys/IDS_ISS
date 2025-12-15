using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwDaftarKegiatan", Schema = "iss")]
	public class VwDaftarKegiatan : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public string NamaSurat { get; set; }
        public string? NoSurat { get; set; }
        public DateTime? TglSurat { get; set; }
        public string? BBParent { get; set; }

    }
}

