using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityEntities.Models
{
    [Table("VwUserRole", Schema = "identity")]
    public class VwUserRole
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid AppId { get; set; }
        public string AppName { get; set; }
        public string RoleName { get; set; }
        public string? SubRoleName { get; set; }
        public string UserName { get; set; }
        public string? Code { get; set; }
        public string? Ud1 { get; set; }
    }
}
