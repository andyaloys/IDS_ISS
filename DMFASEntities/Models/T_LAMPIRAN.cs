using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("T_LAMPIRAN", Schema = "LNKSASPEM")]
    public class T_LAMPIRAN
    {
        [Key]
        public int LAMPIRAN_ID { get; set; }
        [ForeignKey("T_SPM")]
        public int SPM_ID { get; set; }
        public int ROW_ID { get; set; }
        public decimal AMT_BAYAR { get; set; }
        public int TABLE_ID { get; set; }
        public int EXPORT { get; set; }
        public string? LO_NO { get; set; }
        public int TRA_NO { get; set; }
        public DateTime D_SCH { get; set; }
        public string? CD_TRNS_TYP { get; set; }
        public virtual T_SPM T_SPM { get; set; }
    }
}
