using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("BlueBook_Project", Schema = "iss")]
	public class BlueBookProject : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject{ get; set; }
        public Guid? IdBlueBook { get; set; }
             

    }
}

