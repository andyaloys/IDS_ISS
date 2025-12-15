using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwProjectEA", Schema = "iss")]
	public class VwProjectEA : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdKl { get; set; }
        public string? Remark { get; set; }
        public string? KLName { get; set; }

    }
}

