using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("GreenBook_Project", Schema = "iss")]
	public class GreenBookProject : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject{ get; set; }
        public Guid? IdGreenBook { get; set; }
             

    }
}

