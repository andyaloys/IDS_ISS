using System;
using Entities.ExtendedModels;
using Entities.Models;

namespace Contracts
{
	public interface IPspProjectService : IServiceBase<PspProject>
	{
        Task<APISingleResponse<List<PspProject>>> InsertProject(string userName, List<PspProject> listProject);

    }
}

