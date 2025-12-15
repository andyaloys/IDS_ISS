using System;
using Contracts;
using DMFASEntities;
using DMFASEntities.Models;
using DocumentFormat.OpenXml.Presentation;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
//using ServiceStack.Script;

namespace Services
{
	public class ProjectLoanService : IProjectLoanService
    {
        private DataContext dataContext;
        private DMFASContext dmfasContext;
        
        public ProjectLoanService(DataContext dataContext, DMFASContext dmfasContext)
		{
            this.dataContext = dataContext;
            this.dmfasContext = dmfasContext;
        }

        public async Task<APISingleResponse<ProjectLoan>> Create(string userName, ProjectLoan entity, CancellationToken token)
        {
            var count = dataContext.ProjectLoan.Where(i => i.IdProject == entity.IdProject && i.LoanId == entity.LoanId).Count();
            if (count > 0) return new APISingleResponse<ProjectLoan>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.ProjectLoan.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<ProjectLoan>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectLoan>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectLoan>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.ProjectLoan.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectLoan>(404, null, ResponseMessage.NotFound);
            dataContext.ProjectLoan.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectLoan>(200, data, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<ProjectLoan>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<ProjectLoan>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.ProjectLoan.FindAsync(guidId);
            if (data == null) return new APISingleResponse<ProjectLoan>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<ProjectLoan>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            //var guid = Guid.NewGuid();
            ////var country = dMFASContext.CNTRY_NMS.Where(i => i.LA_ID == 1).ToList();
            var data = from a in dataContext.ProjectLoan.ToList()
                       join b in dmfasContext.VW_PROJECTLOAN_ISS on new { Key = a.LoanId } equals new { Key = b.LOANID } into b0
                       from b1 in b0.DefaultIfEmpty()
                       select new { a.Id, a.IdProject, a.LoanId, b1.REGISTER, b1.NAME, b1.DATE_SIGNED, b1.DATE_EFFECTIVE, b1.DATE_DRAWING_LIMIT, b1.STATUS, b1.CU_BASE, b1.AMT, b1.AMTDSB, b1.CREDITOR_NAME };
            return data.AsQueryable();


            //return dataContext.ProjectLoan.AsQueryable();
        }



        public async Task<APISingleResponse<ProjectLoan>> Update(string userName, ProjectLoan entity, CancellationToken token)
        {
            var count = dataContext.ProjectLoan.Where(i => i.LoanId == entity.LoanId && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<ProjectLoan>(400, entity, "Data already existed");

            var data = await dataContext.ProjectLoan.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<ProjectLoan>(404, null, ResponseMessage.NotFound);
           
            data.LoanId = entity.LoanId;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<ProjectLoan>(200, data, ResponseMessage.Success);
        }
    }
}

