using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    [Table("VwPerkembanganProject_1_Ext", Schema = "iss")]

    [Keyless]
    public class VwPerkembanganProject_1_Ext
    {
        public Guid IdProject { get; set; }
        public string? NamaTahapan { get; set; }
        public string? NamaAktivitas { get; set; }
        public DateTime? D_Aktivitas { get; set; }
        public string? Remark { get; set; }
    }
}
