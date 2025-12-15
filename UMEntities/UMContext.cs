using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UMEntities.Models;

namespace UMEntities
{
    public class UMContext : DbContext
    {
        public UMContext()
        {
        }

        public UMContext(DbContextOptions<UMContext> options)
            : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbHost = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
            var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "DB_UM";
            var dbUser = Environment.GetEnvironmentVariable("DB_USER") ?? "sa";
            var dbPassword = Environment.GetEnvironmentVariable("DB_PASS") ?? "P@ssw0rd";
            optionsBuilder.UseSqlServer(@"Server=" + dbHost + ";Database=" + dbName + ";user id=" + dbUser + ";password=" + dbPassword + ";MultipleActiveResultSets=true");
        }

        public virtual DbSet<VwUserRole> VwUserRole { get; set; }
    }
}
