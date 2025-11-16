using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Infrastructure.Persistence.Configurations
{
    public class UserActivationTokenConfiguration : IEntityTypeConfiguration<UserActivationToken>
    {
        public void Configure(EntityTypeBuilder<UserActivationToken> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.Token).IsUnique();
            builder.HasIndex(e => new { e.UserId, e.IsUsed });

            builder.HasOne(e => e.User)
                .WithMany(u => u.ActivationTokens)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
