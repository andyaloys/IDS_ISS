using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Project_Komponen", Schema = "iss")]
	public class ProjectKomponen : BaseEntity
    {
		[Key]
        public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public string? Komponen { get; set; }
        public decimal? Jumlah { get; set; }
       


    }
}

