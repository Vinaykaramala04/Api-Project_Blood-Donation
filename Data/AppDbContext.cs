using BloodDonationSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace BloodDonationSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
             : base(options) { }
        

        public DbSet<User> Users { get; set; }
        public DbSet<Donor> Donors { get; set; }
        public DbSet<DonationRequest> DonationRequests { get; set; }
        public DbSet<DonationCenter> DonationCenters { get; set; }
        public DbSet<DonationAppointment> DonationAppointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // User ↔ Donor (One-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Donor)
                .WithOne(d => d.User)
                .HasForeignKey<Donor>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Donor ↔ DonationRequest (Many-to-Many)
            modelBuilder.Entity<Donor>()
                .HasMany(d => d.Requests)
                .WithMany(r => r.Donors)
                .UsingEntity(j => j.ToTable("DonorDonationRequests"));

            // Donor ↔ DonationAppointment (One-to-Many)
            modelBuilder.Entity<DonationAppointment>()
                .HasOne(a => a.Donor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DonorId)
                .OnDelete(DeleteBehavior.Cascade);

            // DonationCenter ↔ DonationAppointment (One-to-Many)
            modelBuilder.Entity<DonationAppointment>()
                .HasOne(a => a.Center)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.CenterId)
                .OnDelete(DeleteBehavior.Cascade);

           
        }
    }
}
