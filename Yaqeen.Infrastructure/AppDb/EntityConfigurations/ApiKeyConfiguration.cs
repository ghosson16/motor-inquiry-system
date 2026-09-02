using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yaqeen.Domain.Entities;

namespace Yaqeen.Infrastructure.AppDb.EntityConfigurations
{
    public class ApiKeyConfiguration : IEntityTypeConfiguration<ApiKey>
    {
        public void Configure(EntityTypeBuilder<ApiKey> builder)
        {
            builder.HasKey(k => k.Id);
            builder.Property(k => k.KeyPrefix).IsRequired().HasMaxLength(20);
            builder.Property(k => k.KeyHash).IsRequired().HasMaxLength(64);
            builder.Property(k => k.ClientName).IsRequired().HasMaxLength(100);
            builder.Property(k => k.ClientId).IsRequired().HasMaxLength(100);

            builder.HasIndex(k => k.KeyHash).IsUnique();

            builder.HasIndex(k => k.KeyPrefix);

        }
    }
}
