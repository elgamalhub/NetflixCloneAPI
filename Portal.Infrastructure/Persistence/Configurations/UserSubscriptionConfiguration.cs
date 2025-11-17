using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class UserSubscriptionConfiguration : IEntityTypeConfiguration<UserSubscription>
{
    public void Configure(EntityTypeBuilder<UserSubscription> builder)
    {
        builder.HasKey(us => us.Id);

        builder.Property(us => us.UserId)
            .IsRequired();

    builder.Property(us => us.SubscriptionPlanId)
      .IsRequired();

     builder.Property(us => us.StartDate)
          .IsRequired();

        builder.Property(us => us.IsActive)
   .IsRequired()
  .HasDefaultValue(true);

        builder.Property(us => us.Status)
      .IsRequired()
  .HasMaxLength(50)
    .HasDefaultValue("Active");

        builder.Property(us => us.CreatedAt)
      .IsRequired();

        // Relationship: UserSubscription -> User (Many-to-One)
        builder
     .HasOne(us => us.User)
        .WithMany()
 .HasForeignKey(us => us.UserId)
         .OnDelete(DeleteBehavior.Restrict);

        // Relationship: UserSubscription -> SubscriptionPlan (Many-to-One)
        builder
.HasOne(us => us.SubscriptionPlan)
    .WithMany(sp => sp.UserSubscriptions)
            .HasForeignKey(us => us.SubscriptionPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes for performance
        builder.HasIndex(us => us.UserId);
        builder.HasIndex(us => us.SubscriptionPlanId);
      builder.HasIndex(us => new { us.UserId, us.IsActive });
    }
}
