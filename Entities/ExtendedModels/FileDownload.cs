using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.ExtendedModels
{
    public class FileDownload
    {
        public string Ext { get; set; }
        public string FileName { get; set; }
        public MemoryStream Memory { get; set; }
    }
}
