using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
	[Table("Partisipan",Schema = "iss")]
	public class Partisipan : BaseEntity
    {
		[Key]
		public Guid Id { get; set; }
        public string Nama { get; set; }
        public string? Alamat { get; set; }
        public string? Tlp { get; set; }
        public string? Email { get; set; }
        public Guid? IdJenisPart { get; set; }
        public Guid? IdStatusPartisipan { get; set; }
        public Guid? IdCountry { get; set; }
        public string? Remark { get; set; }



    }
}

