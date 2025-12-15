using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class BlueBookService : IBlueBookService
    {
        private DataContext dataContext;
        public BlueBookService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<BlueBook>> Create(string userName, BlueBook entity, CancellationToken token)
        {
            var count = dataContext.BlueBook.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "")).Count();
            if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.BlueBook.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<BlueBook>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<BlueBook>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<BlueBook>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.BlueBook.FindAsync(guidId);
            if (data == null) return new APISingleResponse<BlueBook>(404, null, ResponseMessage.NotFound);
            dataContext.BlueBook.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<BlueBook>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<BlueBook>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<BlueBook>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.BlueBook.FindAsync(guidId);
            if (data == null) return new APISingleResponse<BlueBook>(404, null, ResponseMessage.NotFound);
            data.Media = await dataContext.Media.Where(i => i.TableId == 1 && i.Id == guidId).ToListAsync();
           
            //data.Id = guidId;

            return new APISingleResponse<BlueBook>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwBlueBook.AsQueryable();
        }

        

        public async Task<APISingleResponse<BlueBook>> Update(string userName, BlueBook entity, CancellationToken token)
        {
            var count = dataContext.BlueBook.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<BlueBook>(400, entity, "Data already existed");

            var data = await dataContext.BlueBook.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<BlueBook>(404, null, ResponseMessage.NotFound);
           
            data.Name = entity.Name;
            data.Revisi = entity.Revisi;
            data.IdKlasifikasi = entity.IdKlasifikasi;
            data.Tahun = entity.Tahun;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            data.IdParent = entity.IdParent;
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<BlueBook>(200, data, ResponseMessage.Success);
        }
    }
}

