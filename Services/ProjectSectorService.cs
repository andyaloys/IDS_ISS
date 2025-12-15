using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class ProjectSectorService : IProjectSectorService
    {
        private DataContext dataContext;
        public ProjectSectorService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<ProjectSector>> Create(string userName, ProjectSector entity, CancellationToken token)
        {
            var count = dataContext.ProjectSector.Where(i => i.IdProject == entity.IdProject && i.IdSector == entity.IdSector).Count();
            if (count > 0) return new APISingleResponse<ProjectSector>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.ProjectSector.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<ProjectSector>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectSector>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectSector>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.ProjectSector.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectSector>(404, null, ResponseMessage.NotFound);
            dataContext.ProjectSector.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectSector>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectSector>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectSector>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.ProjectSector.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectSector>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<ProjectSector>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwProjectSector.AsQueryable();
        }

        

        public async Task<APISingleResponse<ProjectSector>> Update(string userName, ProjectSector entity, CancellationToken token)
        {
            var count = dataContext.ProjectSector.Where(i => i.IdProject == entity.IdProject && i.IdSector == entity.IdSector && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<ProjectSector>(400, entity, "Data already existed");

            var data = await dataContext.ProjectSector.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<ProjectSector>(404, null, ResponseMessage.NotFound);
           
            data.IdSector = entity.IdSector;
            data.Remark = entity.Remark;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectSector>(200, data, ResponseMessage.Success);
        }
    }
}

