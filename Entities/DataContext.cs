using Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class DataContext : DbContext
    {
        public DataContext()
        {
        }

        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbHost = Environment.GetEnvironmentVariable("DB_HOST") ?? "10.100.83.75";
            var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "PR_FRISMA";
            var dbUser = Environment.GetEnvironmentVariable("DB_USER") ?? "sa";
            var dbPassword = Environment.GetEnvironmentVariable("DB_PASS") ?? "2MinutesToMidnight#";
            optionsBuilder.UseSqlServer(@"Server=" + dbHost + ";Database=" + dbName + ";user id=" + dbUser + ";password=" + dbPassword + ";MultipleActiveResultSets=true;TrustServerCertificate=True;");
        }

       
        public virtual DbSet<Cds> Cds { get; set; }
        public virtual DbSet<VwCds> VwCds { get; set; }
        public virtual DbSet<Media>? Media { get; set; }
        public virtual DbSet<Project> Project { get; set; }
        public virtual DbSet<VwProject> VwProject { get; set; }
        public virtual DbSet<ProjectEA> ProjectEA { get; set; }
        public virtual DbSet<ProjectIA> ProjectIA { get; set; }
        public virtual DbSet<ProjectHistory> ProjectHistory { get; set; }
        public virtual DbSet<ProjectLokasi> ProjectLokasi { get; set; }
        public virtual DbSet<ProjectSector> ProjectSector { get; set; }
        public virtual DbSet<ProjectDana> ProjectDana { get; set; }
        public virtual DbSet<ProjectDsb> ProjectDsb { get; set; }
        public virtual DbSet<ProjectKomponen> ProjectKomponen { get; set; }
        public virtual DbSet<ProjectActivity> ProjectActivity { get; set; }
        public virtual DbSet<VwProjectEA> VwProjectEA { get; set; }
        public virtual DbSet<VwProjectIA> VwProjectIA { get; set; }
        public virtual DbSet<VwProjectHistory> VwProjectHistory { get; set; }
        public virtual DbSet<VwProjectLokasi> VwProjectLokasi { get; set; }
        public virtual DbSet<VwProjectSector> VwProjectSector { get; set; }
        public virtual DbSet<VwProjectDana> VwProjectDana { get; set; }
        public virtual DbSet<VwProjectActivity> VwProjectActivity { get; set; }
        public virtual DbSet<Program> Program { get; set; }
        public virtual DbSet<VwUserRole> VwUserRole { get; set; }
        public virtual DbSet<BlueBook> BlueBook { get; set; }
        public virtual DbSet<VwBlueBook> VwBlueBook { get; set; }
        public virtual DbSet<BlueBookProject> BlueBookProject { get; set; }
        public virtual DbSet<VwBlueBookProject> VwBlueBookProject { get; set; }
        public virtual DbSet<GreenBook> GreenBook { get; set; }
        public virtual DbSet<VwGreenBook> VwGreenBook { get; set; }
        public virtual DbSet<GreenBookProject> GreenBookProject { get; set; }
        public virtual DbSet<VwGreenBookProject> VwGreenBookProject { get; set; }
        public virtual DbSet<DaftarKegiatan> DaftarKegiatan { get; set; }
        public virtual DbSet<VwDaftarKegiatan> VwDaftarKegiatan { get; set; }
        public virtual DbSet<DaftarKegiatanProject> DaftarKegiatanProject { get; set; }
        public virtual DbSet<VwDaftarKegiatanProject> VwDaftarKegiatanProject { get; set; }
        public virtual DbSet<Psp> Psp { get; set; }
        public virtual DbSet<VwPsp> VwPsp { get; set; }

        public virtual DbSet<Skpbj> Skpbj { get; set; }
        public virtual DbSet<VwSkpbj> VwSkpbj { get; set; }
        public virtual DbSet<PspProject> PspProject { get; set; }
        public virtual DbSet<VwPspProject> VwPspProject { get; set; }
        public virtual DbSet<SkpbjProject> SkpbjProject { get; set; }
        public virtual DbSet<VwSkpbjProject> VwSkpbjProject { get; set; }
        public virtual DbSet<ProjectLoan> ProjectLoan { get; set; }

        public virtual DbSet<Partisipan> Partisipan { get; set; }
        public virtual DbSet<VwBBGBDK> VwBBGBDK { get; set; }
        public virtual DbSet<ProjectOverviewAC> ProjectOverviewAC { get; set; }
        public virtual DbSet<ProjectOverviewPP> ProjectOverviewPP { get; set; }
        public virtual DbSet<ProjectOverviewRP> ProjectOverviewRP { get; set; }

        public virtual DbSet<VwPerkembanganProject_1> VwPerkembanganProject_1 { get; set; }
        public virtual DbSet<VwPerkembanganProject_1_Ext> VwPerkembanganProject_1_Ext { get; set; }
        public virtual DbSet<KlausulPerjanjian> KlausulPerjanjian { get; set; }
        public virtual DbSet<KlausulPerjanjianTemp> KlausulPerjanjianTemp { get; set; }
        public virtual DbSet<KlausulPerjanjianFile> KlausulPerjanjianFile { get; set; }
        public virtual DbSet<EbookPanduanNegosiasiFile> EbookPanduanNegosiasiFile { get; set; }
        public virtual DbSet<PanduanProsedurFile> PanduanProsedurFile { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Cds>().HasKey(i => new
            //{
            //    i.CgNo,
            //    i.CdCode
            //});            
            
        }
    }
}
