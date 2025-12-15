using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class DaftarKegiatanProjectService : IDaftarKegiatanProjectService
    {
        private DataContext dataContext;
        public DaftarKegiatanProjectService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<DaftarKegiatanProject>> Create(string userName, DaftarKegiatanProject entity, CancellationToken token)
        {
            //var count = dataContext.BlueBookProject.Where(i => i.Id == entity.Name.ToLower().Replace(".", "").Replace(" ", "")).Count();
            //if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.DaftarKegiatanProject.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<DaftarKegiatanProject>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<List<DaftarKegiatanProject>>> InsertProject(string userName, List<DaftarKegiatanProject> listProject)
        {
            foreach (var item in listProject)
            {
                item.CreatedBy = userName;
                item.ModifiedBy = userName;
                dataContext.DaftarKegiatanProject.Add(item);
            }
            await dataContext.SaveChangesAsync();

            return new APISingleResponse<List<DaftarKegiatanProject>>(201, listProject, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<DaftarKegiatanProject>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<DaftarKegiatanProject>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.DaftarKegiatanProject.FindAsync(guidId);
            if (data == null) return new APISingleResponse<DaftarKegiatanProject>(404, null, ResponseMessage.NotFound);
            dataContext.DaftarKegiatanProject.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<DaftarKegiatanProject>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<DaftarKegiatanProject>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<DaftarKegiatanProject>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.DaftarKegiatanProject.FindAsync(guidId);
            if (data == null) return new APISingleResponse<DaftarKegiatanProject>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<DaftarKegiatanProject>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwDaftarKegiatanProject.AsQueryable();
        }

        

        public async Task<APISingleResponse<DaftarKegiatanProject>> Update(string userName, DaftarKegiatanProject entity, CancellationToken token)
        {
            //var count = dataContext.BlueBookProject.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            //if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            var data = await dataContext.DaftarKegiatanProject.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<DaftarKegiatanProject>(404, null, ResponseMessage.NotFound);
           
            data.IdProject = entity.IdProject;
         
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<DaftarKegiatanProject>(200, data, ResponseMessage.Success);
        }
    }
}

