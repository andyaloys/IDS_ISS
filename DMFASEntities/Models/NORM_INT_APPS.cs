using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("NORM_INT_APPS", Schema = "DMFAS")]
    public class NORM_INT_APPS
    {
        [Key]
        public int NIA_ID { get; set; }
        public string LO_NO { get; set; }
        public int TRA_NO { get; set; }
        public DateTime D_ST { get; set; }
        public int CG_INT_TYP { get; set; }
        public string? CD_INT_TYP { get; set; }
        public decimal PCENT { get; set; }
        public int CG_INT_M_DAYS { get; set; }
        public string? CD_INT_M_DAYS { get; set; }
        public int CG_INT_Y_DAYS { get; set; }
        public string? CD_INT_Y_DAYS { get; set; }
        public int CG_CONV_FACT { get; set; }
        public string? CD_CONV_FACT { get; set; }
        [ForeignKey("CG_INT_TYP, CD_INT_TYP")]
        public virtual CDS? INT_TYP { get; set; }
        [ForeignKey("CG_CONV_FACT, CD_CONV_FACT")]
        public virtual CDS? CONV_FACT { get; set; }
        [ForeignKey("CG_INT_Y_DAYS, CD_INT_Y_DAYS")]
        public virtual CDS? INT_Y_DAYS { get; set; }
        [ForeignKey("CG_INT_M_DAYS, CD_INT_M_DAYS")]
        public virtual CDS? INT_M_DAYS { get; set; }
    }
}
