using Contracts;
//using DMFASEntities;
using Entities;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class RoleService : IRoleService
    {
        private readonly DataContext dataContext;
        private readonly Guid AppId = new Guid("3B399369-E32A-4664-A22C-CCD316A0AD90");
        public RoleService(DataContext dataContext)
        {
            this.dataContext = dataContext;
        }
        public async Task<List<int>> GetListPaId(string userName)
        {
            var code = dataContext.VwUserRole.Where(i => i.UserName == userName && i.AppId == AppId).FirstOrDefault().SubRoleName;
            var listPaId = await dataContext.VwUserRole.Where(i => i.SubRoleName.StartsWith(code)).Select(i=> Convert.ToInt32(i.Ud1)).ToListAsync();
            return listPaId;
        }

        public async Task<string> GetSubRole(string userName)
        {
            var user = await dataContext.VwUserRole.Where(i => i.UserName == userName && i.AppId == AppId).FirstOrDefaultAsync();
            if (user == null) return null;
            return user.Code;
        }

        public async Task<VwUserRole> GetUserRole(string userName)
        {
            var user = await dataContext.VwUserRole.Where(i => i.UserName == userName && i.AppId == AppId).FirstOrDefaultAsync();
            if (user == null) return null;
            return user;
        }
    }
}
