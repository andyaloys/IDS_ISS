using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("project",Schema = "iss")]
	public class Project : BaseEntity
    {
		[Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
		public decimal? Duration { get; set; }
        public Guid? IdProgram { get; set; }
        public string? Remark { get; set; }
        public string? Goal { get; set; }
        public string? Scope { get; set; }
        public DateTime? D_la { get; set; }
        public string? KdProject { get; set; }


    }
}

