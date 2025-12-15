using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class ProjectActivityService : IProjectActivityService
    {
        private DataContext dataContext;
        public ProjectActivityService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<ProjectActivity>> Create(string userName, ProjectActivity entity, CancellationToken token)
        {
            //var count = dataContext.ProjectActivity.Where(i => i.I == entity.IdProvinsi).Count();
            //if (count > 0) return new APISingleResponse<ProjectLokasi>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.ProjectActivity.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<ProjectActivity>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectActivity>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectActivity>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.ProjectActivity.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectActivity>(404, null, ResponseMessage.NotFound);
            dataContext.ProjectActivity.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectActivity>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectActivity>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectActivity>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.ProjectActivity.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectActivity>(404, null, ResponseMessage.NotFound);
            data.Media = await dataContext.Media.Where(i => i.TableId == 6 && i.Id == guidId).ToListAsync();


            return new APISingleResponse<ProjectActivity>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {

            return dataContext.VwProjectActivity.AsQueryable();
        }

        

        public async Task<APISingleResponse<ProjectActivity>> Update(string userName, ProjectActivity entity, CancellationToken token)
        {
            //var count = dataContext.ProjectActivity.Where(i => i.IdProvinsi == entity.IdProvinsi && i.Id != entity.Id).Count();
            //if (count > 0) return new APISingleResponse<ProjectLokasi>(400, entity, "Data already existed");

            var data = await dataContext.ProjectActivity.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<ProjectActivity>(404, null, ResponseMessage.NotFound);
           
            data.IdTahapan = entity.IdTahapan;
            data.IdAktivitas = entity.IdAktivitas;
            data.IdStatus = entity.IdStatus;
            data.D_Aktivitas = entity.D_Aktivitas;
            data.Remark = entity.Remark;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectActivity>(200, data, ResponseMessage.Success);
        }
    }
}

