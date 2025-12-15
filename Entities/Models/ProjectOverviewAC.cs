using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Entities.Models
{
    [Keyless]
	public class ProjectOverviewAC : BaseEntity
    {
        public string? ACNamaTahapan { get; set; }
        public string? ACNamaAktivitas { get; set; }
        public string? ACStatus { get; set; }
        public string? ACTanggal { get; set; }
        public string? ACNamaDK { get; set; }
        public string? ACNomorTglDK { get; set; }
        public string? ACRemark { get; set; }
    }
}

