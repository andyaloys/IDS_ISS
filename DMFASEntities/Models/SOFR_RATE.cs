using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMFASEntities.Models
{
	[Table("SOFR_RATE", Schema = "DMFASLNK")]
	public class SOFR_RATE
	{
		[Key]
		public DateTime D_EFF { get; set; }
		[Column("30DAY_AVG")]
		public decimal? M1_AVG { get; set; }
        [Column("90DAY_AVG")]
        public decimal? M3_AVG { get; set; }
        [Column("180DAY_AVG")]
        public decimal? M6_AVG { get; set; }
        public decimal SOFR_INDEX { get; set; }
		public string? CUR { get; set; }
	}
}

