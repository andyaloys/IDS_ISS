using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Entities.Models
{
    [Keyless]
	public class ProjectOverviewL : BaseEntity
    {
        public string? LoanId { get; set; }
        public string? LoanName { get; set; }
        public string? LoanStatus { get; set; }
        public string? LoanSD { get; set; }
        public string? LoanED { get; set; }
        public string? LoanCurr { get; set; }
        public string? LoanAmount { get; set; }
        public string? LoanDDL { get; set; }
        public string? LoanDisburse { get; set; }
        public string? LoanNoRegister { get; set; }
        public string? LoanNamaLender { get; set; }
    }
}

