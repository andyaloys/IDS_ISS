using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IRoleService
    {
        Task<List<int>> GetListPaId(string userName);
        Task<string> GetSubRole(string userName);
        Task<VwUserRole> GetUserRole(string userName);
    }
}
