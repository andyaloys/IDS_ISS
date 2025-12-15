using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities.Models
{
    [Table("M_REKENING", Schema = "LNKSASPEM")]
    public class M_REKENING
    {
        [Key]
        public int REK_ID { get; set; }
        public string? KEPADA { get; set; }
        public string? KODE_NEGARA { get; set; }
        public string? CURR { get; set; }
        public string? ACC_NO { get; set; }
        public string? ACC_CD { get; set; }
        public string? ALM { get; set; }
        public int PA_ID { get; set; }
        public string? ALAMAT { get; set; }
        public string? IM_ACC { get; set; }
        public string? IM_BIC_BANK { get; set; }
        public string? IM_BANK_NAME { get; set; }
        public string? BEN_ACC { get; set; }
        public string? BEN_BIC_BANK { get; set; }
        public string? BEN_BANK_NAME { get; set; }
        public string? CUST_ACC { get; set; }
        public string? CUST_BIC_BANK { get; set; }
        public string? CUST_BANK_NAME { get; set; }
        public int ACTIVE { get; set; }
    }
}
