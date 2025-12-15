using System;
using Entities.ExtendedModels;
using Entities.Models;

namespace Contracts
{
	public interface ISkpbjProjectService : IServiceBase<SkpbjProject>
	{
        Task<APISingleResponse<List<SkpbjProject>>> InsertProject(string userName, List<SkpbjProject> listProject);

    }
}

