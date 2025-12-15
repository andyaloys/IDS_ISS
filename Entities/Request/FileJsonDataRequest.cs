using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Request
{
    public class FileJsonDataRequest
    {
        public string FileName { get; set; }
        //public string ContentType { get; set; }
        public string FileContent { get; set; }
    }
}
