using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class ProjectEAService : IProjectEAService
    {
        private DataContext dataContext;
        public ProjectEAService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<ProjectEA>> Create(string userName, ProjectEA entity, CancellationToken token)
        {
            var count = dataContext.ProjectEA.Where(i => i.IdProject == entity.IdProject &&  i.IdKl == entity.IdKl).Count();
            if (count > 0) return new APISingleResponse<ProjectEA>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.ProjectEA.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<ProjectEA>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectEA>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectEA>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.ProjectEA.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectEA>(404, null, ResponseMessage.NotFound);
            dataContext.ProjectEA.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectEA>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectEA>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectEA>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.ProjectEA.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectEA>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<ProjectEA>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwProjectEA.AsQueryable();
        }

        

        public async Task<APISingleResponse<ProjectEA>> Update(string userName, ProjectEA entity, CancellationToken token)
        {
            var count = dataContext.ProjectEA.Where(i => i.IdProject == entity.IdProject && i.IdKl == entity.IdKl && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<ProjectEA>(400, entity, "Data already existed");

            var data = await dataContext.ProjectEA.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<ProjectEA>(404, null, ResponseMessage.NotFound);
           
            data.IdKl = entity.IdKl;
            data.Remark = entity.Remark;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectEA>(200, data, ResponseMessage.Success);
        }
    }
}

