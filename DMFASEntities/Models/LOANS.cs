using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("LOANS", Schema = "DMFAS")]
    public class LOANS
    {
        [Key]
        public string LO_NO { get; set; }
        public string? CRED_REF { get; set; }
        public string? CU_BASE { get; set; }
        public decimal AMT { get; set; }
        public DateTime D_SIGN { get; set; }
        public DateTime D_DRAW_LIM { get; set; }
        public DateTime D_EFF { get; set; }
        public DateTime D_EFF_LIM { get; set; }
        public string? NAME { get; set; }
        public string? LONG_NAME { get; set; }
        public int CG_LO_STATUS { get; set; }
        public string? CD_LO_STATUS { get; set; }
        public int CG_UD13 { get; set; }
        public string? CD_UD13 { get; set; }
        public int CG_DUR_CAT { get; set; }
        public string? CD_DUR_CAT { get; set; }
        public string? UD1 { get; set; }
        public string? UD6 { get; set; }
        [ForeignKey("LO_NO")]
        public virtual ICollection<LOAN_PART> LOAN_PART { get; set; }
        [ForeignKey("LO_NO")]
        public virtual ICollection<TRANCHES> TRANCHES { get; set; }
        [ForeignKey("CG_LO_STATUS, CD_LO_STATUS")]
        public virtual CDS? LO_STATUS { get; set; }
        [ForeignKey("CG_DUR_CAT, CD_DUR_CAT")]
        public virtual CDS? DUR_CAT { get; set; }
        [ForeignKey("CG_UD13, CD_UD13")]
        public virtual CDS? SEC_TYP { get; set; }
    }
}
