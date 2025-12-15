using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class BlueBookProjectService : IBlueBookProjectService
    {
        private DataContext dataContext;
        public BlueBookProjectService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<BlueBookProject>> Create(string userName, BlueBookProject entity, CancellationToken token)
        {
            //var count = dataContext.BlueBookProject.Where(i => i.Id == entity.Name.ToLower().Replace(".", "").Replace(" ", "")).Count();
            //if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.BlueBookProject.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<BlueBookProject>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<List<BlueBookProject>>> InsertProject(string userName, List<BlueBookProject> listProject)
        {
            foreach (var item in listProject)
            {
                dataContext.BlueBookProject.Add(item);
            }
            await dataContext.SaveChangesAsync();

            return new APISingleResponse<List<BlueBookProject>>(201, listProject, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<BlueBookProject>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<BlueBookProject>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.BlueBookProject.FindAsync(guidId);
            if (data == null) return new APISingleResponse<BlueBookProject>(404, null, ResponseMessage.NotFound);
            dataContext.BlueBookProject.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<BlueBookProject>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<BlueBookProject>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<BlueBookProject>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.BlueBookProject.FindAsync(guidId);
            if (data == null) return new APISingleResponse<BlueBookProject>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<BlueBookProject>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwBlueBookProject.AsQueryable();
        }

        

        public async Task<APISingleResponse<BlueBookProject>> Update(string userName, BlueBookProject entity, CancellationToken token)
        {
            //var count = dataContext.BlueBookProject.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            //if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            var data = await dataContext.BlueBookProject.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<BlueBookProject>(404, null, ResponseMessage.NotFound);
           
            data.IdProject = entity.IdProject;
         
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<BlueBookProject>(200, data, ResponseMessage.Success);
        }
    }
}

