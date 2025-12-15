using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class RawData
    {
        public IEnumerable<ProjectResponse> Project { get; set; }
        public IEnumerable<string> Filter { get; set; }
        //public IEnumerable<string> Remark { get; set; }
        //public IEnumerable<double> Revisi { get; set; }
        //public IEnumerable<double> TabelId { get; set; }
        //public IEnumerable<Guid> IdTabel { get; set; }
        //public IEnumerable<string> Tahun { get; set; }
        //public IEnumerable<string> Nama { get; set; }
        public dynamic ResultData { get; set; }
    }
    public class ProjectResponse
    {
        //public Guid? ProjectAcuan { get; set; }
        public Guid IdProject { get; set; }
        public string? ProjectName { get; set; }
        public string? EA { get; set; }
        public string? KdProject { get; set; }
    }
    public class ParentResponse
    {
        public Guid? IdParent { get; set; }
    }
    public class LenderResponse
    {
        public string Lender { get; set; }
    }
}
