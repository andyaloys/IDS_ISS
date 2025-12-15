using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("T_SPM", Schema = "LNKSASPEM")]
    public class T_SPM
    {
        [Key]
        public int SPM_ID { get; set; }
        public int SPM_BATCH_ID { get; set; }
        public int DIPA_DETAIL_ID { get; set; }
        public string NO_SPM { get; set; }
        public int CG_TRNS_TYP { get; set; }
        public string CD_TRNS_TYP { get; set; }
        public string URAIAN { get; set; }
        [ForeignKey("SPM_ID")]
        public virtual ICollection<T_LAMPIRAN> T_LAMPIRAN { get; set; }
    }
}
