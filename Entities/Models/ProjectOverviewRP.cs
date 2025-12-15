using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Entities.Models
{
    [Keyless]
	public class ProjectOverviewRP : BaseEntity
    {
        public string? RPTahun { get; set; }
        public string? RPJumlah { get; set; }
    }
}

