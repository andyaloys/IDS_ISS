using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMFASEntities.Models
{
	[Table("LOAN_TRANCHES", Schema = "DMFASVWS")]
	public class LOAN_TRANCHES
	{
		public string LOAN_ID { get; set; }
		public int TRANCHE_NO { get; set; }
        public string? CREDITOR_NAME { get; set; }
		public string? CREDITOR_COUNTRY { get; set; }
        public string? TRANCHE_CURRENCY { get; set; }
		public string? PURPOSE { get; set; }
        public string? INTEREST_RATE_TYPE { get; set; }
        public DateTime? PRINCIPAL_LAST_PMT { get; set; }
        public string? STATUS { get; set; }
        public string? LONG_NAME { get; set; }
        public DateTime? DATE_SIGNED { get; set; }
        public DateTime? DATE_EFFECTIVE { get; set; }
        public DateTime? DATE_DRAWING_LIMIT { get; set; }
        public decimal? LOAN_AMOUNT { get; set; }
        public string? LOAN_BASE_CURRENCY { get; set; }
    }
}

