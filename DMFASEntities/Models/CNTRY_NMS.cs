using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMFASEntities.Models
{
    [Table("CNTRY_NMS", Schema = "DMFASREF")]
    public class CNTRY_NMS
    {
        public int LA_ID { get; set; }
        public string CY_CODE { get; set; }
        public string NAME { get; set; }
    }
}

