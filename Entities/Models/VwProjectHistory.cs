using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwProjectHistory", Schema = "iss")]
	public class VwProjectHistory : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdParent { get; set; }
        public string? Remark { get; set; }
        public string? Parentname { get; set; }
        public string? Childname { get; set; }


    }
}

