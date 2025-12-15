using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class PspProjectService : IPspProjectService
    {
        private DataContext dataContext;
        public PspProjectService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<PspProject>> Create(string userName, PspProject entity, CancellationToken token)
        {
            //var count = dataContext.BlueBookProject.Where(i => i.Id == entity.Name.ToLower().Replace(".", "").Replace(" ", "")).Count();
            //if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.PspProject.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<PspProject>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<List<PspProject>>> InsertProject(string userName, List<PspProject> listProject)
        {
            foreach (var item in listProject)
            {
                dataContext.PspProject.Add(item);
            }
            await dataContext.SaveChangesAsync();

            return new APISingleResponse<List<PspProject>>(201, listProject, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<PspProject>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<PspProject>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.PspProject.FindAsync(guidId);
            if (data == null) return new APISingleResponse<PspProject>(404, null, ResponseMessage.NotFound);
            dataContext.PspProject.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<PspProject>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<PspProject>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<PspProject>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.PspProject.FindAsync(guidId);
            if (data == null) return new APISingleResponse<PspProject>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<PspProject>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwPspProject.AsQueryable();
        }

        

        public async Task<APISingleResponse<PspProject>> Update(string userName, PspProject entity, CancellationToken token)
        {
            //var count = dataContext.BlueBookProject.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            //if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            var data = await dataContext.PspProject.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<PspProject>(404, null, ResponseMessage.NotFound);
           
            data.IdProject = entity.IdProject;
         
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<PspProject>(200, data, ResponseMessage.Success);
        }
    }
}

