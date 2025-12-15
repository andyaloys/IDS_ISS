using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class PartisipanService : IPartisipanService
    {
        private DataContext dataContext;
        public PartisipanService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<Partisipan>> Create(string userName, Partisipan entity, CancellationToken token)
        {
            var count = dataContext.Partisipan.Where(i => i.Nama.ToLower().Replace(".", "").Replace(" ", "") == entity.Nama.ToLower().Replace(".", "").Replace(" ", "")).Count();
            if (count > 0) return new APISingleResponse<Partisipan>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.Partisipan.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<Partisipan>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Partisipan>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Partisipan>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.Partisipan.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Partisipan>(404, null, ResponseMessage.NotFound);
            dataContext.Partisipan.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Partisipan>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Partisipan>> GetById(string userName, string id, CancellationToken token)
        {
            

            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Partisipan>(404, null, ResponseMessage.NotFound);
            }

           

            var data = await dataContext.Partisipan.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Partisipan>(404, null, ResponseMessage.NotFound);
                      

            return new APISingleResponse<Partisipan>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.Partisipan.AsQueryable();
        }

        

        public async Task<APISingleResponse<Partisipan>> Update(string userName, Partisipan entity, CancellationToken token)
        {
            var count = dataContext.Partisipan.Where(i => i.Nama.ToLower().Replace(".", "").Replace(" ", "") == entity.Nama.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<Partisipan>(400, entity, "Data already existed");

            var data = await dataContext.Partisipan.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<Partisipan>(404, null, ResponseMessage.NotFound);
            data.Nama = entity.Nama;
            data.Alamat = entity.Alamat;
            data.Tlp = entity.Tlp;
            data.Email = entity.Email;
            data.IdJenisPart = entity.IdJenisPart;
            data.IdStatusPartisipan = entity.IdStatusPartisipan;
            data.IdCountry = entity.IdCountry;
            data.Remark = entity.Remark;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Partisipan>(200, data, ResponseMessage.Success);
        }
    }
}

