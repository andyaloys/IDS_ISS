using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    [Table("Cds", Schema = "iss")]
    public class Cds : BaseCds
    {
        [Key]
        public Guid Id { get; set; }
    }
}

