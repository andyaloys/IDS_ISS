using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("TRA_VAR_NORM_RATES", Schema = "DMFAS")]
    public class TRA_VAR_NORM_RATES
    {
        [Key]
        public int TVNR_ID { get; set; }
        public string LO_NO { get; set; }
        public int TRA_NO { get; set; }
        public DateTime D_ST { get; set; }
        public DateTime D_ST_VAR_RTE { get; set; }
        public int CG_VAR_RTE_TYP { get; set; }
        public string? CD_VAR_RTE_TYP { get; set; }
        public decimal VAR_RTE_PCENT { get; set; }
        public int NIA_ID { get; set; }
    }
}
