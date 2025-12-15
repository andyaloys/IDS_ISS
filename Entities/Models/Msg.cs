using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
   //  [Table("Risiko", Schema = "rkn")]
    public class Msg 
    {
       

        public string msg { get; set; }
      

    }
}
