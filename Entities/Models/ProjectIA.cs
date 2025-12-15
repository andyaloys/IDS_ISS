using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Project_IA", Schema = "iss")]
	public class ProjectIA : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdSatker { get; set; }
        public string? Remark { get; set; }
       

    }
}

