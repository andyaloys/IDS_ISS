using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("TRANCHES", Schema = "DMFAS")]
    public class TRANCHES
    {
        [Key,Column(Order = 0)]
        public string LO_NO { get; set; }
        [Key, Column(Order = 1)]
        public int TRA_NO { get; set; }
        public string CU_BASE { get; set; }
        public decimal AMT { get; set; }
        [ForeignKey("LO_NO,TRA_NO")]
        public virtual ICollection<SCH_DEBT_SERV_PMTS> SCH_DEBT_SERV_PMTS { get; set; }
        [ForeignKey("LO_NO,TRA_NO")]
        public virtual ICollection<DEBT_SERV_OPERS> DEBT_SERV_OPERS { get; set; }
        [ForeignKey("LO_NO,TRA_NO")]
        public virtual ICollection<DSB_TRANS> DSB_TRANS { get; set; }
        [ForeignKey("LO_NO,TRA_NO")]
        public virtual ICollection<TRA_DEBT_SERV_PATS> TRA_DEBT_SERV_PATS { get; set; }
        [ForeignKey("LO_NO,TRA_NO")]
        public virtual ICollection<NORM_INT_APPS> NORM_INT_APPS { get; set; }

    }
}
