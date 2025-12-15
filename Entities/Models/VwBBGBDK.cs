using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwBBGBDK", Schema = "iss")]
	public class VwBBGBDK 
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? Idbbgbdk { get; set; }

        public string Name { get; set; }
        public int TabelId { get; set; }
      


    }
}

