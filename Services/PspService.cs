using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class PspService : IPspService
    {
        private DataContext dataContext;
        public PspService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<Psp>> Create(string userName, Psp entity, CancellationToken token)
        {
            var count = dataContext.Psp.Where(i => i.NoDokumen.ToLower().Replace(".", "").Replace(" ", "") == entity.NoDokumen.ToLower().Replace(".", "").Replace(" ", "")).Count();
            if (count > 0) return new APISingleResponse<Psp>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.Psp.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<Psp>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Psp>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Psp>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.Psp.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Psp>(404, null, ResponseMessage.NotFound);
            dataContext.Psp.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Psp>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Psp>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Psp>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.Psp.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Psp>(404, null, ResponseMessage.NotFound);
            data.Media = await dataContext.Media.Where(i => i.TableId == 4 && i.Id == guidId).ToListAsync();


            return new APISingleResponse<Psp>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwPsp.AsQueryable();
        }

        

        public async Task<APISingleResponse<Psp>> Update(string userName, Psp entity, CancellationToken token)
        {
            var count = dataContext.Psp.Where(i => i.NoDokumen.ToLower().Replace(".", "").Replace(" ", "") == entity.NoDokumen.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<Psp>(400, entity, "Data already existed");

            var data = await dataContext.Psp.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<Psp>(404, null, ResponseMessage.NotFound);
           
            data.Tahun = entity.Tahun;
            data.NoDokumen = entity.NoDokumen;
            data.TglDokumen = entity.TglDokumen;
            data.MasaBerlaku = entity.MasaBerlaku;
            data.IdBlueBook = entity.IdBlueBook;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Psp>(200, data, ResponseMessage.Success);
        }
    }
}

