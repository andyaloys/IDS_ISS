using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Project_Activity", Schema = "iss")]
	public class ProjectActivity : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject { get; set; }
        public Guid? IdTahapan { get; set; }
        public Guid? IdAktivitas { get; set; }
        public Guid? IdStatus { get; set; }
        public DateTime? D_Aktivitas { get; set; }

        public string? Remark { get; set; }
        public virtual ICollection<Media>? Media { get; set; }


    }
}

