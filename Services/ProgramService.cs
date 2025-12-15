using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class ProgramService : IProgramService
    {
        private DataContext dataContext;
        public ProgramService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<Program>> Create(string userName, Program entity, CancellationToken token)
        {
            var count = dataContext.Program.Where(i => i.Code.ToLower().Replace(".", "").Replace(" ", "") == entity.Code.ToLower().Replace(".", "").Replace(" ", "")).Count();
            if (count > 0) return new APISingleResponse<Program>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.Program.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<Program>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Program>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Program>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.Program.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Program>(404, null, ResponseMessage.NotFound);
            dataContext.Program.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Program>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Program>> GetById(string userName, string id, CancellationToken token)
        {
            

            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Program>(404, null, ResponseMessage.NotFound);
            }

           

            var data = await dataContext.Program.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Program>(404, null, ResponseMessage.NotFound);
                      

            return new APISingleResponse<Program>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.Program.AsQueryable();
        }

        

        public async Task<APISingleResponse<Program>> Update(string userName, Program entity, CancellationToken token)
        {
            var count = dataContext.Program.Where(i => i.Code.ToLower().Replace(".", "").Replace(" ", "") == entity.Code.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<Program>(400, entity, "Data already existed");

            var data = await dataContext.Program.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<Program>(404, null, ResponseMessage.NotFound);
            data.Code = entity.Code;
            data.Name = entity.Name;
            data.Target = entity.Target;
            data.IdSector = entity.IdSector;
            data.Remark = entity.Remark;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Program>(200, data, ResponseMessage.Success);
        }
    }
}

