using Assignment_Session03_Solution.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_Solution.DatabaseContexts
{
    internal class AirlineDbContext : DbContext
    {
        public AirlineDbContext() : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=ABDELRAHMAN;Database=Airline; Trusted_Connection = true; TrustServerCertificate =true ");
        }



        public DbSet<AirCraft> AirCrafts { get; set; }
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<AirlinePhone> AirlinePhones { get; set; }
        public DbSet<Crew> Crews { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Transaction> Transactions { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Airline>()
                .HasMany(a => a.AirlinePhones)
                .WithOne(p => p.Airline)
                .HasForeignKey(p => p.AirlineId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }


    }
}
