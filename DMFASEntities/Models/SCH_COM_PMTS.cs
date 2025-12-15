using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("SCH_COM_PMTS", Schema = "DMFAS")]
    public class SCH_COM_PMTS
    {
        [Key]
        public int SCP_ID { get; set; }
        [MaxLength(15)]
        public string LO_NO { get; set; }
        public int CG_TRNS_TYP { get; set; }
        [MaxLength(10)]
        public string CD_TRNS_TYP { get; set; }
        public DateTime D_SCH { get; set; }
        public int CG_FEE_TYP { get; set; }
        [MaxLength(10)]
        public string CD_FEE_TYP { get; set; }
        public decimal AMT { get; set; }
        public decimal AMT_UNPAID { get; set; }
        public decimal AMT_ORDERED_UNPAID { get; set; }
        [MaxLength(3)]
        public string CU_PMT { get; set; }
        public int COPA_ID { get; set; }
        [MaxLength(15)]
        public string TRA_LO_NO { get; set; }
        public int? TRA_NO { get; set; }
        public int CG_SCH_PMT_STAT { get; set; }
        [MaxLength(10)]
        public string CD_SCH_PMT_STAT { get; set; }
        public int? SSY_ID { get; set; }
    }
}
