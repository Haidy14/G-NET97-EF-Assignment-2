
using Assignment_EntityFramework.Model;
using Asssignment_EntityFramework.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment_EntityFramework.Model
{
    public class BadgeConfiguration :
        IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.ToTable("Badges");

            builder.HasKey(B => B.Id);

            builder.Property(B => B.BadgeNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(B => B.BadgeNumber)
                .IsUnique();

            builder.Property(B => B.IssuedDate)
                .IsRequired();

            builder.Property(B => B.Tier)
                .IsRequired()
                .HasConversion<string>();

            // One Attendee Has One Badge
            builder.HasOne(B => B.Attendee)
                .WithOne(A => A.Badge)
                .HasForeignKey<Badge>(B => B.AttendeeId);
        }
    }
}
