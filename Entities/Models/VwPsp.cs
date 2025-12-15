using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwPsp", Schema = "iss")]
	public class VwPsp : BaseEntity
    {
		[Key]
        public Guid Id { get; set; }
        public string? Tahun { get; set; }
        public string? NoDokumen { get; set; }
        public DateTime? TglDokumen { get; set; }
        public DateTime? MasaBerlaku { get; set; }
        public string? BBParent { get; set; }

    }
}

