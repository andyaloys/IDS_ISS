using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class DaftarKegiatanService : IDaftarKegiatanService
    {
        private DataContext dataContext;
        public DaftarKegiatanService(DataContext dataContext)
		{
            this.dataContext = dataContext;
		}

        public async Task<APISingleResponse<DaftarKegiatan>> Create(string userName, DaftarKegiatan entity, CancellationToken token)
        {
            var count = dataContext.DaftarKegiatan.Where(i => i.NamaSurat.ToLower().Replace(".", "").Replace(" ", "") == entity.NamaSurat.ToLower().Replace(".", "").Replace(" ", "")).Count();
            if (count > 0) return new APISingleResponse<DaftarKegiatan>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.DaftarKegiatan.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<DaftarKegiatan>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<DaftarKegiatan>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<DaftarKegiatan>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.DaftarKegiatan.FindAsync(guidId);
            if (data == null) return new APISingleResponse<DaftarKegiatan>(404, null, ResponseMessage.NotFound);
            dataContext.DaftarKegiatan.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<DaftarKegiatan>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<DaftarKegiatan>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<DaftarKegiatan>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.DaftarKegiatan.FindAsync(guidId);
            if (data == null) return new APISingleResponse<DaftarKegiatan>(404, null, ResponseMessage.NotFound);
            data.Media = await dataContext.Media.Where(i => i.TableId == 3 && i.Id == guidId).ToListAsync();


            return new APISingleResponse<DaftarKegiatan>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwDaftarKegiatan.AsQueryable();
        }

        

        public async Task<APISingleResponse<DaftarKegiatan>> Update(string userName, DaftarKegiatan entity, CancellationToken token)
        {
            var count = dataContext.DaftarKegiatan.Where(i => i.NamaSurat.ToLower().Replace(".", "").Replace(" ", "") == entity.NamaSurat.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<DaftarKegiatan>(400, entity, "Data already existed");

            var data = await dataContext.DaftarKegiatan.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<DaftarKegiatan>(404, null, ResponseMessage.NotFound);
           
            data.NamaSurat = entity.NamaSurat;
            data.NoSurat = entity.NoSurat;
            data.TglSurat = entity.TglSurat;
            data.IdBlueBook = entity.IdBlueBook;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<DaftarKegiatan>(200, data, ResponseMessage.Success);
        }
    }
}

