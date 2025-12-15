using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class BaseEntity
    {
        public BaseEntity()
        {
            this.CreatedDate = DateTime.UtcNow.AddHours(7);
            ModifiedDate = this.CreatedDate;
        }

        [MaxLength(30)]
        public string? CreatedBy { get; set; }
        [MaxLength(30)]
        public string? ModifiedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
