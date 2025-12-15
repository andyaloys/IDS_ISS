using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    [Table("VwCds", Schema = "iss")]
    public class VwCds : BaseCds
    {
        [Key]
        public Guid Id { get; set; }
        public string? ParentName { get; set; }
        public string? GrandParentName { get; set; }
    }
}

