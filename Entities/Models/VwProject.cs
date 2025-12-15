using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("VwProject", Schema = "iss")]
	public class VwProject : BaseEntity
    {
		[Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
		public decimal? Duration { get; set; }
        public Guid? IdProgram { get; set; }
        public string? Remark { get; set; }
        public string? Goal { get; set; }
        public string? Scope { get; set; }
        public DateTime? D_la { get; set; }
        public string? KLName { get; set; }
        public string? SectorName { get; set; }
        public string? KdProject { get; set; }

        public DateTime? tglubah { get; set; }
        public string? diubaholeh { get; set; }
        public string? tab { get; set; }


    }
}

