using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwProjectIA", Schema = "iss")]
	public class VwProjectIA : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdSatker { get; set; }
        public string? Remark { get; set; }
        public string? SatkerName { get; set; }

    }
}

