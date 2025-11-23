using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class ProfileParentControlConfiguration : IEntityTypeConfiguration<ProfileParentControl>
{
    public void Configure(EntityTypeBuilder<ProfileParentControl> builder)
    {
        builder.HasKey(ppc => ppc.Id);

        builder.Property(ppc => ppc.ProfileId)
            .IsRequired();

        builder.Property(ppc => ppc.ChosenProfileId)
            .IsRequired();

        builder.Property(ppc => ppc.AgeRate)
            .IsRequired();

        builder.Property(ppc => ppc.Restriction)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(ppc => ppc.CreatedAt)
            .IsRequired();

        builder.Property(ppc => ppc.UpdatedAt)
            .IsRequired();

        // Relationship: ProfileParentControl -> Profile (ProfileId)
        builder.HasOne(ppc => ppc.Profile)
            .WithMany()
            .HasForeignKey(ppc => ppc.ProfileId)
            .OnDelete(DeleteBehavior.NoAction); // Use NoAction for SQL Server to avoid cascade cycle

        // Relationship: ProfileParentControl -> Profile (ChosenProfileId)
        builder.HasOne(ppc => ppc.ChosenProfile)
            .WithMany()
            .HasForeignKey(ppc => ppc.ChosenProfileId)
            .OnDelete(DeleteBehavior.NoAction); // Use NoAction for SQL Server to avoid cascade cycle

        // Indexes for performance
        builder.HasIndex(ppc => ppc.ProfileId);
        builder.HasIndex(ppc => ppc.ChosenProfileId);
        builder.HasIndex(ppc => new { ppc.ProfileId, ppc.ChosenProfileId })
            .IsUnique();
    }
}
