using System;
using Entities.ExtendedModels;
using Entities.Models;

namespace Contracts
{
	public interface IDaftarKegiatanProjectService : IServiceBase<DaftarKegiatanProject>
	{
        Task<APISingleResponse<List<DaftarKegiatanProject>>> InsertProject(string userName, List<DaftarKegiatanProject> listProject);

    }
}

