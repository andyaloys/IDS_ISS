using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Project_Dana", Schema = "iss")]
	public class ProjectDana : BaseEntity
    {
		[Key]
        public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdPartisipan { get; set; }
        public decimal? Pinjaman { get; set; }
        public decimal? Hibah { get; set; }
        public decimal? Pendamping { get; set; }
        public string? Remark { get; set; }
        public int? TabelId { get; set; }
        public Guid? IdTabel { get; set; }
        public Guid? IdCurr { get; set; }
        public decimal? NilaiOriginal { get; set; }

    }
}

