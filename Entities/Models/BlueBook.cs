using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("BlueBook", Schema = "iss")]
	public class BlueBook : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public string Name { get; set; }
        public int Revisi { get; set; }
        public string? Tahun { get; set; }
        public Guid? IdKlasifikasi { get; set; }
        public virtual ICollection<Media>? Media { get; set; }
        public Guid? IdParent { get; set; }
    }
}

