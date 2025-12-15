using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("TRA_DEBT_SERV_PATS",Schema = "DMFAS")]
    public class TRA_DEBT_SERV_PATS
    {
        [Key]
        public int TDSP_ID { get; set; }
        public string LO_NO { get; set; }
        public int TRA_NO { get; set; }
        public int CG_PAT_TYP { get; set; }
        public string? CD_PAT_TYP { get; set; }
        public DateTime? D_ST { get; set; }
        public DateTime? D_END { get; set; } = null;
        public int CG_PERDCTY { get; set; }
        public string? CD_PERDCTY { get; set; }
        public decimal? AMT { get; set; }
        public DateTime? D_CUT_OFF { get; set; }
        [ForeignKey("CG_PAT_TYP, CD_PAT_TYP")]
        public virtual CDS? PAT_TYP { get; set; }
        [ForeignKey("CG_PERDCTY, CD_PERDCTY")]
        public virtual CDS? PERDCTY { get; set; }
    }
}
