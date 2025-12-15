using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.ExtendedModels
{
    public record APIResponse(int StatusCode, string Message = "", string ApiVersion = "1.0", object Data = null);
    public record APISingleResponse<T>(int StatusCode, T Data, string Message = "", string ApiVersion = "1.0");
}
