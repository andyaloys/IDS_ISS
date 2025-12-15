using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Project_Dsb", Schema = "iss")]
	public class ProjectDsb : BaseEntity
    {
		[Key]
        public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public string? Tahun { get; set; }
        public decimal? Jumlah { get; set; }
       


    }
}

