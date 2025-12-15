using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class ProjectIAService : IProjectIAService
    {
        private DataContext dataContext;
        public ProjectIAService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<ProjectIA>> Create(string userName, ProjectIA entity, CancellationToken token)
        {
            var count = dataContext.ProjectIA.Where(i => i.IdProject == entity.IdProject && i.IdSatker == entity.IdSatker).Count();
            if (count > 0) return new APISingleResponse<ProjectIA>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.ProjectIA.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<ProjectIA>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectIA>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectIA>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.ProjectIA.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectIA>(404, null, ResponseMessage.NotFound);
            dataContext.ProjectIA.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectIA>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectIA>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectIA>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.ProjectIA.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectIA>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<ProjectIA>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwProjectIA.AsQueryable();
        }

        

        public async Task<APISingleResponse<ProjectIA>> Update(string userName, ProjectIA entity, CancellationToken token)
        {
            var count = dataContext.ProjectIA.Where(i => i.IdProject == entity.IdProject && i.IdSatker == entity.IdSatker && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<ProjectIA>(400, entity, "Data already existed");

            var data = await dataContext.ProjectIA.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<ProjectIA>(404, null, ResponseMessage.NotFound);
           
            data.IdSatker = entity.IdSatker;
            data.Remark = entity.Remark;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectIA>(200, data, ResponseMessage.Success);
        }
    }
}

