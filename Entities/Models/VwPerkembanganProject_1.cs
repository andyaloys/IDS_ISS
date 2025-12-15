using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    [Table("VwPerkembanganProject_1", Schema = "iss")]

    [Keyless]
    public class VwPerkembanganProject_1
    {
        //public Guid? ProjectAcuan {  get; set; }
        public Guid IdProject { get; set; }
        public string? KdProject { get; set; }
        public string? ProjectName { get; set; }
        public string? EA { get; set; }
        public decimal? Pinjaman { get; set; }
        public string? Remark { get; set; }
        public int? Revisi { get; set; }
        public int? TabelId { get; set; }
        public Guid? IdTabel { get; set; }
        public int Tahun { get; set; }
        public string? Nama { get; set; }
        public Guid? IdBlueBook { get; set; }
    }
}
