using System;
using Entities.ExtendedModels;
using Entities.Models;

namespace Contracts
{
	public interface IProjectDanaService : IServiceBase<ProjectDana>
	{
        IQueryable Querybbgbdk(string userName);
        Task<APISingleResponse<List<ProjectDana>>> InsertDana(string userName, List<ProjectDana> listDana);

    }
}

