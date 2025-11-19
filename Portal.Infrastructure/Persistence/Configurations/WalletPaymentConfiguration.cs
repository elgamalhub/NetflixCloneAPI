using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class WalletPaymentConfiguration : IEntityTypeConfiguration<WalletPayment>
{
    public void Configure(EntityTypeBuilder<WalletPayment> builder)
    {
        builder.HasKey(wp => wp.Id);

        builder.Property(wp => wp.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(wp => wp.WalletProvider)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(wp => wp.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("Pending");

        builder.Property(wp => wp.TransactionReference)
            .HasMaxLength(100);

        builder.Property(wp => wp.MetaData)
            .HasMaxLength(1000);

        builder.Property(wp => wp.CreatedAt)
            .IsRequired();

        // Relationships
        builder.HasOne(wp => wp.User)
            .WithMany()
            .HasForeignKey(wp => wp.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(wp => wp.Payment)
            .WithOne()
            .HasForeignKey<WalletPayment>(wp => wp.PaymentId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(wp => wp.UserId);
        builder.HasIndex(wp => wp.PaymentId);
        builder.HasIndex(wp => wp.Status);
        builder.HasIndex(wp => wp.TransactionReference);
    }
}
