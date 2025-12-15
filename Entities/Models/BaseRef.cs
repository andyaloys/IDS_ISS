using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class BaseRef
    {
        [Key]
        public string Value { get; set; }
        public string Name { get; set; }
    }
}
