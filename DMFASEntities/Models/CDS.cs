using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("CDS", Schema = "DMFASVWS")]
    public class CDS
    {
        [Key, Column(Order = 0)]
        public int CG_NO { get; set; }
        [Key, Column(Order = 1)]
        public string CD_CODE { get; set; }
        public string? SYS_NAME { get; set; }
    }
}
