using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class ProjectDanaService : IProjectDanaService
    {
        private DataContext dataContext;
        public ProjectDanaService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<ProjectDana>> Create(string userName, ProjectDana entity, CancellationToken token)
        {
            var count = dataContext.ProjectDana.Where(i => i.IdTabel == entity.IdTabel).Count();
            if (count > 0) return new APISingleResponse<ProjectDana>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.ProjectDana.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<ProjectDana>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<List<ProjectDana>>> InsertDana(string userName, List<ProjectDana> listDana)
        {
            foreach (var item in listDana)
            {
                dataContext.ProjectDana.Add(item);
            }
            await dataContext.SaveChangesAsync();

            return new APISingleResponse<List<ProjectDana>>(201, listDana, ResponseMessage.Success);
        }
        public async Task<APISingleResponse<ProjectDana>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectDana>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.ProjectDana.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectDana>(404, null, ResponseMessage.NotFound);
            dataContext.ProjectDana.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectDana>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectDana>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectDana>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.ProjectDana.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectDana>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<ProjectDana>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwProjectDana.AsQueryable();
        }

        public IQueryable Querybbgbdk(string userName)
        {
            return dataContext.VwBBGBDK.AsQueryable();


        }



        public async Task<APISingleResponse<ProjectDana>> Update(string userName, ProjectDana entity, CancellationToken token)
        {
            var count = dataContext.ProjectDana.Where(i => i.IdTabel == entity.IdTabel && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<ProjectDana>(400, entity, "Data already existed");

            var data = await dataContext.ProjectDana.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<ProjectDana>(404, null, ResponseMessage.NotFound);
           
            data.IdPartisipan = entity.IdPartisipan;
            data.IdCurr = entity.IdCurr;
            data.NilaiOriginal = entity.NilaiOriginal;
            data.Pinjaman = entity.Pinjaman;
            data.Hibah  =   entity.Hibah;
            data.Pendamping = entity.Pendamping;
            data.Remark = entity.Remark;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectDana>(200, data, ResponseMessage.Success);
        }
    }
}

