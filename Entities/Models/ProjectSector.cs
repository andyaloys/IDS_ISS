using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Project_Sector", Schema = "iss")]
	public class ProjectSector : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdSector { get; set; }
        public string? Remark { get; set; }
       

    }
}

