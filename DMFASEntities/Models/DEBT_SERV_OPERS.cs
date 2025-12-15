using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("DEBT_SERV_OPERS", Schema = "DMFASVWS")]
    public class DEBT_SERV_OPERS
    {
        [Key]
        public int DSO_ID { get; set; }
        public string LO_NO { get; set; }
        public int TRA_NO { get; set; }
        public DateTime? D_CRED_VAL { get; set; }
        public DateTime D_DBR_VAL { get; set; }
        public int CG_TRNS_TYP { get; set; }
        public string? CD_TRNS_TYP { get; set; }
        public DateTime D_SCH { get; set; }
        public string? CU_EFF { get; set; }
        public decimal AMT_CU_EFF { get; set; }
        public decimal AMT_CU_LOCAL { get; set; }
        public decimal AMT_CU_USD { get; set; }
        public decimal AMT_CU_BASE { get; set; }
        public string? REF { get; set; }
        public int SDSP_ID { get; set; }
        [NotMapped]
        public string TRNS_TYP { 
            get {
                if (CD_TRNS_TYP.StartsWith("1")) return "Principal";
                return "Interest";
            } 
        }
    }
}
