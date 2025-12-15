using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("DaftarKegiatan", Schema = "iss")]
	public class DaftarKegiatan : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public string NamaSurat { get; set; }
        public string? NoSurat { get; set; }
        public DateTime? TglSurat { get; set; }
        public Guid? IdBlueBook { get; set; }
        public virtual ICollection<Media>? Media { get; set; }

    }
}

