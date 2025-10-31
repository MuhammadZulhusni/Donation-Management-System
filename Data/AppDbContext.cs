using Microsoft.EntityFrameworkCore;      
using DonationAPI.Models;                

namespace DonationAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<DonationRecord> Donations { get; set; }  // Table for donations
        public DbSet<Donor> Donors { get; set; }              // Table for donors

        // Fixes the SQL Server decimal precision warning
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DonationRecord>()
                .Property(d => d.Amount)
                .HasColumnType("decimal(18, 2)"); 

            base.OnModelCreating(modelBuilder);
        }
    }
}