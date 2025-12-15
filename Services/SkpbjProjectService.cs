using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class SkpbjProjectService : ISkpbjProjectService
    {
        private DataContext dataContext;
        public SkpbjProjectService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<SkpbjProject>> Create(string userName, SkpbjProject entity, CancellationToken token)
        {
            //var count = dataContext.BlueBookProject.Where(i => i.Id == entity.Name.ToLower().Replace(".", "").Replace(" ", "")).Count();
            //if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.SkpbjProject.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<SkpbjProject>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<List<SkpbjProject>>> InsertProject(string userName, List<SkpbjProject> listProject)
        {
            foreach (var item in listProject)
            {
                dataContext.SkpbjProject.Add(item);
            }
            await dataContext.SaveChangesAsync();

            return new APISingleResponse<List<SkpbjProject>>(201, listProject, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<SkpbjProject>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<SkpbjProject>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.SkpbjProject.FindAsync(guidId);
            if (data == null) return new APISingleResponse<SkpbjProject>(404, null, ResponseMessage.NotFound);
            dataContext.SkpbjProject.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<SkpbjProject>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<SkpbjProject>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<SkpbjProject>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.SkpbjProject.FindAsync(guidId);
            if (data == null) return new APISingleResponse<SkpbjProject>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<SkpbjProject>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwSkpbjProject.AsQueryable();
        }

        

        public async Task<APISingleResponse<SkpbjProject>> Update(string userName, SkpbjProject entity, CancellationToken token)
        {
            //var count = dataContext.BlueBookProject.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            //if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            var data = await dataContext.SkpbjProject.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<SkpbjProject>(404, null, ResponseMessage.NotFound);
           
            data.IdProject = entity.IdProject;
         
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<SkpbjProject>(200, data, ResponseMessage.Success);
        }
    }
}

