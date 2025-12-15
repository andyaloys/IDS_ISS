using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("GreenBook", Schema = "iss")]
	public class GreenBook : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Tahun { get; set; }
        public Guid? IdKlasifikasi { get; set; }
        public int Revisi { get; set; }
        public Guid? IdBlueBook { get; set; }
        public virtual ICollection<Media>? Media { get; set; }

    }
}

