using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMFASEntities.Models
{
	[Table("VW_PROJECTLOAN_ISS", Schema = "LNKSASPEM")]
	public class VW_PROJECTLOAN_ISS
    {
        [Key]
		public string LOANID { get; set; }
		public string? REGISTER { get; set; }

        public string? NAME { get; set; }
        public string? LONG_NAME { get; set; }
        public DateTime? DATE_SIGNED { get; set; }
        public DateTime? DATE_EFFECTIVE { get; set; }
        public DateTime? DATE_DRAWING_LIMIT { get; set; }
        public decimal? AMT { get; set; }
        public string? CU_BASE { get; set; }
        public string? CREDITOR_NAME { get; set; }
		public string? CREDITOR_COUNTRY { get; set; }
        public string? STATUS { get; set; }       
        public string? KL { get; set; }
        public decimal? AMTDSB { get; set; }
       

    }
}

