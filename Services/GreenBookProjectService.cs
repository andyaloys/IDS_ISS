using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class GreenBookProjectService : IGreenBookProjectService
    {
        private DataContext dataContext;
        public GreenBookProjectService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<GreenBookProject>> Create(string userName, GreenBookProject entity, CancellationToken token)
        {
            //var count = dataContext.BlueBookProject.Where(i => i.Id == entity.Name.ToLower().Replace(".", "").Replace(" ", "")).Count();
            //if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.GreenBookProject.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<GreenBookProject>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<List<GreenBookProject>>> InsertProject(string userName, List<GreenBookProject> listProject)
        {
            foreach (var item in listProject)
            {
                dataContext.GreenBookProject.Add(item);
            }
            await dataContext.SaveChangesAsync();

            return new APISingleResponse<List<GreenBookProject>>(201, listProject, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<GreenBookProject>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<GreenBookProject>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.GreenBookProject.FindAsync(guidId);
            if (data == null) return new APISingleResponse<GreenBookProject>(404, null, ResponseMessage.NotFound);
            dataContext.GreenBookProject.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<GreenBookProject>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<GreenBookProject>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<GreenBookProject>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.GreenBookProject.FindAsync(guidId);
            if (data == null) return new APISingleResponse<GreenBookProject>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<GreenBookProject>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwGreenBookProject.AsQueryable();
        }

        

        public async Task<APISingleResponse<GreenBookProject>> Update(string userName, GreenBookProject entity, CancellationToken token)
        {
            //var count = dataContext.BlueBookProject.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            //if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            var data = await dataContext.GreenBookProject.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<GreenBookProject>(404, null, ResponseMessage.NotFound);
           
            data.IdProject = entity.IdProject;
         
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<GreenBookProject>(200, data, ResponseMessage.Success);
        }
    }
}

