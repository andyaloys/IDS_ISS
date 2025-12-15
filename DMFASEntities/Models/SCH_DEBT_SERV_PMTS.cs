using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("SCH_DEBT_SERV_PMTS", Schema = "DMFAS")]
    public class SCH_DEBT_SERV_PMTS
    {
        [Key]
        public int SDSP_ID { get; set; }
        public string LO_NO { get; set; }
        public int TRA_NO { get; set; }
        public int CG_TRNS_TYP { get; set; }
        public string CD_TRNS_TYP { get; set; }
        public DateTime D_SCH { get; set; }
        public decimal AMT { get; set; }
        public decimal AMT_UNPAID { get; set; }
    }
}
