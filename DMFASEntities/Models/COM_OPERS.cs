using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("COM_OPERS", Schema = "DMFAS")]
    public class COM_OPERS
    {
        [Key]
        public int COOP_ID { get; set; }
        [MaxLength(15)]
        public string LO_NO { get; set; }
        public DateTime D_DBR_VAL { get; set; }
        public int CG_TRNS_TYP { get; set; }
        [MaxLength(10)]
        public string CD_TRNS_TYP { get; set; }
        public int COOP_IDP { get; set; }
        public int CG_FEE_TYP { get; set; }
        [MaxLength(10)]
        public string CD_FEE_TYP { get; set; }
        public DateTime D_SCH { get; set; }
        public DateTime D_CRED_VAL { get; set; }
        [MaxLength(3)]
        public string CU_EFF { get; set; }
        public decimal AMT_CU_EFF { get; set; }
        public decimal AMT_CU_LOCAL { get; set; }
        public decimal AMT_CU_BASE { get; set; }
        public decimal AMT_CU_SDR { get; set; }
        public decimal AMT_CU_USD { get; set; }
        public decimal AMT_CU_EUR { get; set; }
        public DateTime D_LOCAL_EXCH_RTE { get; set; }
        public int CG_MEDIUM { get; set; }
        [MaxLength(10)]
        public string CD_MEDIUM { get; set; }
        [MaxLength(3)]
        public string? CU_EXCH_POOL { get; set; }
        [MaxLength(20)]
        public string? REF { get; set; }
        [MaxLength(240)]
        public string? REMARKS { get; set; }
        public int SCP_ID { get; set; }
        [MaxLength(10)]
        public string PMT_ORD_NO { get; set; }
    }
}
