using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMFASEntities.Models
{
    [Table("HIST_DEBT_SERVS", Schema = "DMFASVWS")]
    public class HIST_DEBT_SERVS
	{
        public string LO_NO { get; set; }
        public int? TRA_NO { get; set; }
        public int? CG_TRNS_TYP { get; set; }
        public string? CD_TRNS_TYP { get; set; }
        public decimal AMT_CU_BASE { get; set; }
    }
}

