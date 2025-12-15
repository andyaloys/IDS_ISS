using System;
using Entities.ExtendedModels;
using Entities.Models;

namespace Contracts
{
	public interface IRawDataService
	{
        APIResponse GetRawData(string userName, string filter, Guid id);
        APIResponse GetListBluebook(string userName);

    }
}

