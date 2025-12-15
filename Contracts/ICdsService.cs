using Entities.ExtendedModels;
using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface ICdsService : IServiceBase<Cds>
    {
        //IQueryable QueryActive();
        Task<APIResponse> GetChildCds(string userName, int cgno, string id);
    }
}
