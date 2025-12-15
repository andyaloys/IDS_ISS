using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class ProjectLokasiService : IProjectLokasiService
    {
        private DataContext dataContext;
        public ProjectLokasiService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<ProjectLokasi>> Create(string userName, ProjectLokasi entity, CancellationToken token)
        {
            var count = dataContext.ProjectLokasi.Where(i => i.IdProject == entity.IdProject && i.IdProvinsi == entity.IdProvinsi && i.idKota == entity.idKota).Count();
            if (count > 0) return new APISingleResponse<ProjectLokasi>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.ProjectLokasi.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<ProjectLokasi>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectLokasi>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectLokasi>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.ProjectLokasi.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectLokasi>(404, null, ResponseMessage.NotFound);
            dataContext.ProjectLokasi.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectLokasi>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectLokasi>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectLokasi>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.ProjectLokasi.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectLokasi>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<ProjectLokasi>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwProjectLokasi.AsQueryable();
        }

        

        public async Task<APISingleResponse<ProjectLokasi>> Update(string userName, ProjectLokasi entity, CancellationToken token)
        {
            var count = dataContext.ProjectLokasi.Where(i => i.IdProject == entity.IdProject && i.IdProvinsi == entity.IdProvinsi && i.idKota == entity.idKota && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<ProjectLokasi>(400, entity, "Data already existed");

            var data = await dataContext.ProjectLokasi.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<ProjectLokasi>(404, null, ResponseMessage.NotFound);
           
            data.IdProvinsi = entity.IdProvinsi;
            data.idKota = entity.idKota;
            data.Remark = entity.Remark;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectLokasi>(200, data, ResponseMessage.Success);
        }
    }
}

