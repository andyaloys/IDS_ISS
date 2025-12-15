using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("DaftarKegiatan_Project", Schema = "iss")]
	public class DaftarKegiatanProject : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public Guid? IdProject{ get; set; }
        public Guid? IdDaftarKegiatan { get; set; }
             

    }
}

