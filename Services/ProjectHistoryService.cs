using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class ProjectHistoryService : IProjectHistoryService
    {
        private DataContext dataContext;
        public ProjectHistoryService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<ProjectHistory>> Create(string userName, ProjectHistory entity, CancellationToken token)
        {
            var count = dataContext.ProjectHistory.Where(i => i.IdProject == entity.IdProject && i.IdParent == entity.IdParent).Count();
            if (count > 0) return new APISingleResponse<ProjectHistory>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.ProjectHistory.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<ProjectHistory>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectHistory>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectHistory>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.ProjectHistory.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectHistory>(404, null, ResponseMessage.NotFound);
            dataContext.ProjectHistory.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectHistory>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectHistory>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectHistory>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.ProjectHistory.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectHistory>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<ProjectHistory>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwProjectHistory.AsQueryable();
        }

        

        public async Task<APISingleResponse<ProjectHistory>> Update(string userName, ProjectHistory entity, CancellationToken token)
        {
            var count = dataContext.ProjectHistory.Where(i => i.IdProject == entity.IdProject && i.IdParent == entity.IdParent && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<ProjectHistory>(400, entity, "Data already existed");

            var data = await dataContext.ProjectHistory.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<ProjectHistory>(404, null, ResponseMessage.NotFound);
           
            data.IdParent = entity.IdParent;
            data.Remark = entity.Remark;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectHistory>(200, data, ResponseMessage.Success);
        }
    }
}

