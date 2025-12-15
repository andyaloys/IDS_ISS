using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class GreenBookService : IGreenBookService
    {
        private DataContext dataContext;
        public GreenBookService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<GreenBook>> Create(string userName, GreenBook entity, CancellationToken token)
        {
            var count = dataContext.GreenBook.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "")).Count();
            if (count > 0) return new APISingleResponse<GreenBook>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.GreenBook.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<GreenBook>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<GreenBook>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<GreenBook>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.GreenBook.FindAsync(guidId);
            if (data == null) return new APISingleResponse<GreenBook>(404, null, ResponseMessage.NotFound);
            dataContext.GreenBook.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<GreenBook>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<GreenBook>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<GreenBook>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.GreenBook.FindAsync(guidId);
            if (data == null) return new APISingleResponse<GreenBook>(404, null, ResponseMessage.NotFound);
            data.Media = await dataContext.Media.Where(i => i.TableId == 2 && i.Id == guidId).ToListAsync();


            return new APISingleResponse<GreenBook>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwGreenBook.AsQueryable();
        }

        

        public async Task<APISingleResponse<GreenBook>> Update(string userName, GreenBook entity, CancellationToken token)
        {
            var count = dataContext.GreenBook.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<GreenBook>(400, entity, "Data already existed");

            var data = await dataContext.GreenBook.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<GreenBook>(404, null, ResponseMessage.NotFound);
           
            data.Name = entity.Name;
            data.IdKlasifikasi = entity.IdKlasifikasi;
            data.Tahun = entity.Tahun;
            data.Revisi = entity.Revisi;
            data.IdBlueBook = entity.IdBlueBook;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<GreenBook>(200, data, ResponseMessage.Success);
        }
    }
}

