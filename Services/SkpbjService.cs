using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class SkpbjService : ISkpbjService
    {
        private DataContext dataContext;
        public SkpbjService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<Skpbj>> Create(string userName, Skpbj entity, CancellationToken token)
        {
            var count = dataContext.Skpbj.Where(i => i.NoSurat.ToLower().Replace(".", "").Replace(" ", "") == entity.NoSurat.ToLower().Replace(".", "").Replace(" ", "")).Count();
            if (count > 0) return new APISingleResponse<Skpbj>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.Skpbj.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<Skpbj>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Skpbj>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Skpbj>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.Skpbj.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Skpbj>(404, null, ResponseMessage.NotFound);
            dataContext.Skpbj.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Skpbj>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Skpbj>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Skpbj>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.Skpbj.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Skpbj>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<Skpbj>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwSkpbj.AsQueryable();
        }

        

        public async Task<APISingleResponse<Skpbj>> Update(string userName, Skpbj entity, CancellationToken token)
        {
            var count = dataContext.Skpbj.Where(i => i.NoSurat.ToLower().Replace(".", "").Replace(" ", "") == entity.NoSurat.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<Skpbj>(400, entity, "Data already existed");

            var data = await dataContext.Skpbj.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<Skpbj>(404, null, ResponseMessage.NotFound);
           
            data.NoSurat = entity.NoSurat;
            data.TglSurat = entity.TglSurat;
            data.Hal = entity.Hal;
            data.NamaBarang = entity.NamaBarang;
            data.NoKontrak = entity.NoKontrak;
            data.TglKontrak = entity.TglKontrak;
            data.NilaiPenawaran = entity.NilaiPenawaran;
            //data.EqNilaiPenawaran = entity.EqNilaiPenawaran;
            data.KebutuhanPinjaman = entity.KebutuhanPinjaman;
            data.Supplier = entity.Supplier;
            data.UraianBarang = entity.UraianBarang;
            data.IdCurr = entity.IdCurr;
            data.IdPembayaran = entity.IdPembayaran;
            data.AlamatSupplier = entity.AlamatSupplier;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Skpbj>(200, data, ResponseMessage.Success);
        }
    }
}

