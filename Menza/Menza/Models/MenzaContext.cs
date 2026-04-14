using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menza.Models
{
    public class MenzaContext : DbContext
    {
        public DbSet<Vendeg> Vendegek { get; set; }
        public DbSet<Leves> Levesek { get; set; }
        public DbSet<Foetel> Foetelek { get; set; }
        public DbSet<Desszert> Desszertek { get; set; }
        public DbSet<NapiEtkezes> NapiEtkezes { get; set; }
        public DbSet<VendegNapiEtkezes> VendegNapiEtkezesek { get; set; }

        string con = "server=localhost;user=root;password=;database=menza";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(con, ServerVersion.AutoDetect(con));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vendeg>()
                .Property(e => e.Id)          // CLR property
                .HasColumnName("ID");         // exact DB column name
            // repeat for NapiEtkezes.ID etc.
        }
    }
}
