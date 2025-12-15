using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("PARTS", Schema = "DMFAS")]
    public class PARTS
    {
        [Key]
        public int PA_ID { get; set; }
        public string? NAME { get; set; }
        public string? SHORT_NAME { get; set; }
        public string? CY_CODE { get; set; }
        public string? CY_TYPE { get; set; }
        [ForeignKey("PA_ID")]
        public virtual ICollection<M_REKENING> M_REKENING { get; set; }
    }
}
