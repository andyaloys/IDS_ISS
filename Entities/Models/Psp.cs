using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Psp", Schema = "iss")]
	public class Psp : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public string? Tahun { get; set; }
        public string? NoDokumen { get; set; }
        public DateTime? TglDokumen { get; set; }
        public DateTime? MasaBerlaku { get; set; }
        public Guid? IdBlueBook { get; set; }
        public virtual ICollection<Media>? Media { get; set; }

    }
}

