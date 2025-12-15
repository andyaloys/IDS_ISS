using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Entities.Models
{
    [Keyless]
    public class ProjectOverviewPP
    {
        public string? BBPinjamanH { get; set; }
        public string? BBHibahH { get; set; }
        public string? BBPendampingH { get; set; }
        public string? BBPinjaman { get; set; }
        public string? BBHibah { get; set; }
        public string? BBPendamping { get; set; }
        public string? GBPinjamanH { get; set; }
        public string? GBHibahH { get; set; }
        public string? GBPendampingH { get; set; }
        public string? GBTahunH { get; set; }
        public string? GBCalonLenderH { get; set; }
        public string? GBPinjaman { get; set; }
        public string? GBHibah { get; set; }
        public string? GBPendamping { get; set; }
        public string? GBTahun { get; set; }
        public string? GBCalonLender { get; set; }
        public string? DKPinjamanH { get; set; }
        public string? DKHibahH { get; set; }
        public string? DKPendampingH { get; set; }
        public string? DKCalonLenderH { get; set; }
        public string? DKKursH { get; set; }
        public string? DKNilaiOriginalH { get; set; }
        public string? DKPinjaman { get; set; }
        public string? DKHibah { get; set; }
        public string? DKPendamping { get; set; }
        public string? DKCalonLender { get; set; }
        public string? DKKurs { get; set; }
        public string? DKNilaiOriginal { get; set; }
        public string? Nama { get; set; }
        public string? NamaH { get; set; }        
        public string? NamaSeparator { get; set; }        
        public string? NomorTgl { get; set; }
        public string? NomorTglH { get; set; }
        public string? NomorTglSeparator { get; set; }
        public int? Tipe { get; set; }
        public int? Revisi { get; set; }
        public string? Tahun { get; set; }
        public DateTime? TglSurat { get; set; }

    }
}

