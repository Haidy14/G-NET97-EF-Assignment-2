
using Assignment_EntityFramework.Configuration;
using Assignment_EntityFramework.Model;
using Asssignment_EntityFramework.Model;
using Microsoft.EntityFrameworkCore;

namespace Assignment_EntityFramework.DbContext
{
    internal class EventHubDbContext :
        Microsoft.EntityFrameworkCore.DbContext
    {
        public EventHubDbContext() : base()
        {

        }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=EventHubDB;Trusted_Connection=true;TrustServerCertificate=true");
        }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            #region OrganizerProfile Configuration

            modelBuilder.Entity<OrganizerProfile>()
                .ToTable("OrganizerProfiles");

            modelBuilder.Entity<OrganizerProfile>()
                .HasKey(P => P.Id);

            // One Organizer Has One Profile
            modelBuilder.Entity<OrganizerProfile>()
                .HasOne(P => P.Organizer)
                .WithOne(O => O.Profile)
                .HasForeignKey<OrganizerProfile>(
                    P => P.OrganizerId);

            #endregion

            #region Apply Configuration

            modelBuilder.ApplyConfiguration(
                new EventConfiguration());

            modelBuilder.ApplyConfiguration(
                new BadgeConfiguration());

            #endregion
        }

        public DbSet<Organizer> Organizers { get; set; }

        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }

        public DbSet<Event> Events { get; set; }

        public DbSet<Attendee> Attendees { get; set; }

        public DbSet<Badge> Badges { get; set; }
    }
}
