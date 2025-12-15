using System;
using Entities.ExtendedModels;
using Entities.Models;

namespace Contracts
{
	public interface IGreenBookProjectService : IServiceBase<GreenBookProject>
	{
        Task<APISingleResponse<List<GreenBookProject>>> InsertProject(string userName, List<GreenBookProject> listProject);

    }
}

