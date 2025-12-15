using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("LOAN_PART", Schema = "DMFAS")]
    public class LOAN_PART
    {
        [Key]
        public int LP_ID { get; set; }
        public string LO_NO { get; set; }
        public int PA_ID { get; set; }
        public int CG_PARTYP { get; set; }
        public string? CD_PARTYP { get; set; }
        [ForeignKey("CG_PARTYP, CD_PARTYP")]
        public virtual CDS? PARTYP { get; set; }
        [ForeignKey("PA_ID")]
        public virtual PARTS? PARTS { get; set; }
    }
}
