using DMFASEntities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DMFASEntities
{
    public class DMFASContext : DbContext
    {
        public DMFASContext()
        {
        }
        public DMFASContext(DbContextOptions<DMFASContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbHost = Environment.GetEnvironmentVariable("DMFAS_HOST") ?? "geneve.djppr.kemenkeu.go.id";
            var dbPort = Environment.GetEnvironmentVariable("DMFAS_PORT") ?? "1521";
            var dbServiceName = Environment.GetEnvironmentVariable("DMFAS_SERVICE_NAME") ?? "DMS1";
            var dbUser = Environment.GetEnvironmentVariable("DMFAS_USER") ?? "DMFASLNK";
            var dbPassword = Environment.GetEnvironmentVariable("DMFAS_PASS") ?? "ADMINDMFASLNK";

            //var dbHost = Environment.GetEnvironmentVariable("DMFAS_HOST") ?? "10.100.83.29";
            //var dbPort = Environment.GetEnvironmentVariable("DMFAS_PORT") ?? "3306";
            //var dbServiceName = Environment.GetEnvironmentVariable("DMFAS_SERVICE_NAME") ?? "DMS1";
            //var dbUser = Environment.GetEnvironmentVariable("DMFAS_USER") ?? "DMFAS";
            //var dbPassword = Environment.GetEnvironmentVariable("DMFAS_PASS") ?? "dmfas";

            //var dbHost = Environment.GetEnvironmentVariable("DMFAS_HOST") ?? "10.242.185.47";
            //var dbPort = Environment.GetEnvironmentVariable("DMFAS_PORT") ?? "3306";
            //var dbServiceName = Environment.GetEnvironmentVariable("DMFAS_SERVICE_NAME") ?? "DMS1";
            //var dbUser = Environment.GetEnvironmentVariable("DMFAS_USER") ?? "DMFASVWS";
            //var dbPassword = Environment.GetEnvironmentVariable("DMFAS_PASS") ?? "dmfasvws";

            optionsBuilder.UseOracle(@"DATA SOURCE=(DESCRIPTION=(ADDRESS=(PROTOCOL=tcp)(HOST=" + dbHost + ")(PORT=" + dbPort + "))(CONNECT_DATA=(SERVICE_NAME=" + dbServiceName + "))); PASSWORD=" + dbPassword + ";USER ID=" + dbUser + "", options => options.UseOracleSQLCompatibility("11"));
        }

        public virtual DbSet<CDS> CDS { get; set; }
        public virtual DbSet<CD_NMS> CD_NMS { get; set; }
        public virtual DbSet<CNTRY_NMS> CNTRY_NMS { get; set; }
        public virtual DbSet<LOANS> LOANS { get; set; }
        public virtual DbSet<LOAN_PART> LOAN_PART { get; set; }
        public virtual DbSet<PARTS> PARTS { get; set; }
        public virtual DbSet<TRANCHES> TRANCHES { get; set; }
        public virtual DbSet<LOAN_TRANCHES> LOAN_TRANCHES { get; set; }
        public virtual DbSet<SCH_DEBT_SERV_PMTS> SCH_DEBT_SERV_PMTS { get; set; }
        public virtual DbSet<T_LAMPIRAN> T_LAMPIRAN { get; set; }
        public virtual DbSet<T_SPM> T_SPM { get; set; }
        public virtual DbSet<M_REKENING> M_REKENING { get; set; }
        public virtual DbSet<DSB_TRANS> DSB_TRANS { get; set; }
        public virtual DbSet<DEBT_SERV_OPERS> DEBT_SERV_OPERS { get; set; }
        public virtual DbSet<HIST_DEBT_SERVS> HIST_DEBT_SERVS { get; set; }
        public virtual DbSet<SCH_COM_PMTS> SCH_COM_PMTS { get; set; }
        public virtual DbSet<COM_OPERS> COM_OPERS { get; set; }
        public virtual DbSet<NORM_INT_APPS> NORM_INT_APPS { get; set; }
        public virtual DbSet<TRA_DEBT_SERV_PATS> TRA_DEBT_SERV_PATS { get; set; }
        public virtual DbSet<TRA_VAR_NORM_RATES> TRA_VAR_NORM_RATES { get; set; }
        public virtual DbSet<EXCH_RATES> EXCH_RATES { get; set; }
        public virtual DbSet<SOFR_RATE> SOFR_RATE { get; set; }
        public virtual DbSet<VW_PROJECTLOAN_ISS> VW_PROJECTLOAN_ISS { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HIST_DEBT_SERVS>().HasNoKey();
            modelBuilder.Entity<LOAN_TRANCHES>().HasKey(i => new
            {
                i.LOAN_ID,
                i.TRANCHE_NO
            });
            modelBuilder.Entity<TRANCHES>().HasKey(i => new
            {
                i.LO_NO,
                i.TRA_NO
            });
            modelBuilder.Entity<EXCH_RATES>().HasKey(i => new
            {
                i.D_EFF,
                i.CU_CODE
            });
            modelBuilder.Entity<CDS>().HasKey(i => new
            {
                i.CG_NO,
                i.CD_CODE
            });
            modelBuilder.Entity<CNTRY_NMS>().HasKey(i => new
            {
                i.LA_ID,
                i.CY_CODE
            });
            modelBuilder.Entity<CD_NMS>().HasKey(i => new
            {
                i.CG_NO,
                i.CD_CODE,
                i.LA_ID
            });
            modelBuilder.Entity<T_LAMPIRAN>().HasOne(p => p.T_SPM).WithMany(b => b.T_LAMPIRAN).HasForeignKey(p => p.SPM_ID);
        }
    }
}
