using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("CD_NMS", Schema = "DMFASVWS")]
    public class CD_NMS
    {
        public int CG_NO { get; set; }
        public string CD_CODE { get; set; }
        public int LA_ID { get; set; }
        public string? NAME { get; set; }
    }
}
