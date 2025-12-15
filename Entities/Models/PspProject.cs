using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Psp_Project", Schema = "iss")]
	public class PspProject : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject{ get; set; }
        public Guid? IdPsp { get; set; }
             

    }
}

