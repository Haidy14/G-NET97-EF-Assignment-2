
using Assignment_EntityFramework.Model;
using Asssignment_EntityFramework.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment_EntityFramework.Configuration
{
    public class EventConfiguration :
        IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Events");

            builder.HasKey(E => E.Id);

            builder.Property(E => E.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(E => E.Description)
                .IsRequired();

            builder.Property(E => E.StartDate)
                .IsRequired();

            builder.Property(E => E.EndDate)
                .IsRequired(false);

            builder.Property(E => E.MaxAttendees)
                .IsRequired();

            // One Organizer Has Many Events
            builder.HasOne(E => E.Organizer)
                .WithMany(O => O.Events)
                .HasForeignKey(E => E.OrganizerId);
        }
    }
}
