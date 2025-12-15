using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("program",Schema = "iss")]
	public class Program : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public string Code { get; set; }
        public string? Name { get; set; }
        public string? Target { get; set; }
        public Guid? IdSector { get; set; }
        public string? Remark { get; set; }



    }
}

