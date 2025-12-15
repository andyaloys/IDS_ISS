using System;
using Entities.ExtendedModels;
using Entities.Models;

namespace Contracts
{
	public interface IBlueBookProjectService : IServiceBase<BlueBookProject>
	{
        Task<APISingleResponse<List<BlueBookProject>>> InsertProject(string userName, List<BlueBookProject> listProject);
    }
}

