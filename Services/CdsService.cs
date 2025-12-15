using System;
using Contracts;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Services
{
    public class CdsService : ICdsService
    {
        private DataContext dataContext;
        public CdsService(DataContext dataContext)
        {
            this.dataContext = dataContext;
        }

        public async Task<APISingleResponse<Cds>> Create(string userName, Cds entity, CancellationToken token)
        {
            var count = dataContext.Cds.Where(i => i.CgNo == entity.CgNo && i.SysName.ToLower().Replace(".", "").Replace(" ", "") == entity.SysName.ToLower().Replace(".", "").Replace(" ", "") && i.IdParent == entity.IdParent).Count();
            if (count > 0) return new APISingleResponse<Cds>(400, entity, "Data already existed");
            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.Cds.Add(entity);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Cds>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Cds>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Cds>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.Cds.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Cds>(404, null, ResponseMessage.NotFound);
            dataContext.Cds.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Cds>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Cds>> GetById(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();            
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Cds>(404, null, ResponseMessage.NotFound);
            }

            //var data = dataContext.Cds.Where(i => i.Id == guidId);
            var data = await dataContext.Cds.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Cds>(404, null, ResponseMessage.NotFound);
            return new APISingleResponse<Cds>(200, data, ResponseMessage.Success);
        }

        public async Task<APIResponse> GetChildCds(string userName, int cgno, string id)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                //return new APIResponse<List<Cds>>(404, null, ResponseMessage.NotFound);
                return new APIResponse(404, ResponseMessage.NotFound, "1.0");
            }
            var data = await dataContext.Cds.Where(i => i.CgNo == cgno && i.IdParent == guidId).ToListAsync();
            if (data.Count() == 0) return new APIResponse(404, null, ResponseMessage.NotFound);

            return new APIResponse(200, ResponseMessage.Success, "1.0", data);


        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwCds.AsQueryable();
        }

        //public IQueryable QueryActive()
        //{
        //    var data = from a in dataContext.VwCds
        //               join b in dataContext.Kegiatan.Select(i => new { i.IdDept }).Distinct() on new { Key = a.Id } equals new { Key = b.IdDept }
        //               select a;
        //    return data.AsQueryable();
        //}

        public async Task<APISingleResponse<Cds>> Update(string userName, Cds entity, CancellationToken token)
        {
            var count = dataContext.Cds.Where(i => i.CgNo == entity.CgNo && i.SysName.ToLower().Replace(".", "").Replace(" ", "") == entity.SysName.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id && i.IdParent == entity.IdParent).Count();
            if (count > 0) return new APISingleResponse<Cds>(400, entity, "Data already existed");

            var data = await dataContext.Cds.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<Cds>(404, null, ResponseMessage.NotFound);
            data.SysName = entity.SysName;
            data.Ud1 = entity.Ud1;
            data.Ud2 = entity.Ud2;
            data.Ud3 = entity.Ud3;
            data.Udn1 = entity.Udn1;
            data.IdParent = entity.IdParent;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Cds>(200, data, ResponseMessage.Success);
        }
    }
}

