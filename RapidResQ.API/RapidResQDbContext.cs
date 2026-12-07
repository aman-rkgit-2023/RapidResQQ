using Microsoft.EntityFrameworkCore;
using RapidResQ.API.Models;

namespace RapidResQ.API.Data
{
    public class RapidResQDbContext : DbContext
    {
        public RapidResQDbContext(DbContextOptions<RapidResQDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Hospital> Hospitals { get; set; }

        public DbSet<AmbulanceCrew> AmbulanceCrews { get; set; }

        public DbSet<EmergencyRequest> EmergencyRequests { get; set; }

        public DbSet<EmergencyRequestTimeline> EmergencyRequestTimelines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AmbulanceCrew>()
    .Property(c => c.Latitude)
    .HasPrecision(9, 6);

            modelBuilder.Entity<AmbulanceCrew>()
                .Property(c => c.Longitude)
                .HasPrecision(9, 6);

            modelBuilder.Entity<EmergencyRequest>()
                .Property(e => e.Latitude)
                .HasPrecision(9, 6);

            modelBuilder.Entity<EmergencyRequest>()
                .Property(e => e.Longitude)
                .HasPrecision(9, 6);

            modelBuilder.Entity<AmbulanceCrew>()
                .ToTable("AmbulanceCrew");

            // EmergencyRequest → User
            modelBuilder.Entity<EmergencyRequest>()
                .HasOne(e => e.User)
                .WithMany(u => u.EmergencyRequests)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // EmergencyRequest → Hospital
            modelBuilder.Entity<EmergencyRequest>()
                .HasOne(e => e.Hospital)
                .WithMany(h => h.EmergencyRequests)
                .HasForeignKey(e => e.HospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            // EmergencyRequest → AmbulanceCrew
            modelBuilder.Entity<EmergencyRequest>()
                .HasOne(e => e.Crew)
                .WithMany(c => c.EmergencyRequests)
                .HasForeignKey(e => e.CrewId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<EmergencyRequestTimeline>()
            .HasOne(t => t.EmergencyRequest)
            .WithMany()
            .HasForeignKey(t => t.RequestId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}