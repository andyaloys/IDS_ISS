//using Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IdentityEntities.Models;

namespace IdentityEntities
{
    public class IdentityContext : DbContext
    {
        public IdentityContext()
        {
        }

        public IdentityContext(DbContextOptions<IdentityContext> options)
            : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbHost = "10.216.78.561";
            var dbName = "PR_IDS";
            var dbUser =  "sa";
            var dbPassword = "P@ssw0rd";
            optionsBuilder.UseSqlServer(@"Server=" + dbHost + ";Database=" + dbName + ";user id=" + dbUser + ";password=" + dbPassword + ";MultipleActiveResultSets=true");
        }


        
        public virtual DbSet<VwUserRole> VwUserRole { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Cds>().HasKey(i => new
            //{
            //    i.CgNo,
            //    i.CdCode
            //});
            //modelBuilder.Entity<ExchRates>().HasKey(i => new
            //{
            //    i.D_EFF,
            //    i.CU_CODE
            //});
            //modelBuilder.Entity<MasterRisikoLast>().HasKey(i => i.Id);
            //modelBuilder.Entity<MasterRisikoBulan>().HasKey(i => i.Id);
            //modelBuilder.Entity<MasterRisikoTahun>().HasKey(i => i.Id);
        }
    }
}
