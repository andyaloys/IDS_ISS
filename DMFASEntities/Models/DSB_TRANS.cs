using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("DSB_TRANS",Schema = "DMFASVWS")]
    public class DSB_TRANS
    {
        [Key]
        public int DT_ID { get; set; }
        public string LO_NO { get; set; }
        public int TRA_NO { get; set; }
        public DateTime D_CRED_VAL { get; set; }
        public int CG_TRNS_TYP { get; set; }
        public string? CD_TRNS_TYP { get; set; }
        public int DT_IDP { get; set; }
        public DateTime D_DBR_VAL { get; set; }
        public string? CU_EFF { get; set; }
        public decimal AMT_CU_EFF { get; set; }
        public decimal AMT_CU_BASE { get; set; }
        public decimal AMT_CU_LOCAL { get; set; }
        public decimal AMT_CU_USD { get; set; }
    }
}
