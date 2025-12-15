using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Project_Lokasi", Schema = "iss")]
	public class ProjectLokasi : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdProvinsi { get; set; }
        public Guid? idKota { get; set; }
        public string? Remark { get; set; }
       

    }
}

