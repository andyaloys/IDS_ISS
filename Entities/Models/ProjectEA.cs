using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Project_EA", Schema = "iss")]
	public class ProjectEA : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdKl { get; set; }
        public string? Remark { get; set; }
       

    }
}

