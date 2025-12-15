using System;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class BaseCds : BaseEntity
    {
        public int CgNo { get; set; }
        public string SysName { get; set; }
        public string? CdCode { get; set; }
        public string? Ud1 { get; set; }
        public string? Ud2 { get; set; }
        public string? Ud3 { get; set; }
        public Guid? IdParent { get; set; }
        [Column(TypeName = "decimal(21,6)")]
        public decimal? Udn1 { get; set; }
    }
}

