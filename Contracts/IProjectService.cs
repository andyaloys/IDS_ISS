using System;
using DevExpress.XtraReports.UI;
using Entities.Models;

namespace Contracts
{
	public interface IProjectService : IServiceBase<Project>
	{
        XtraReport GenerateReport(string userName, string id, CancellationToken token);
    }
}

