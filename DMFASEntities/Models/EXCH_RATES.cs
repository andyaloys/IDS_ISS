using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMFASEntities.Models
{
    [Table("EXCH_RATES", Schema = "DMFAS")]
    public class EXCH_RATES
	{
		public DateTime D_EFF { get; set; }
		public string CU_CODE { get; set; }
		public decimal RATE { get; set; }
		public decimal LOCAL_BASE_RATE { get; set; }
	}
}

