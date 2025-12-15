using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwProjectSector", Schema = "iss")]
	public class VwProjectSector : BaseEntity
    {
		[Key]
        public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdSector { get; set; }
        public string? Remark { get; set; }
        public string? SectorName { get; set; }

    }
}

