using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motor.Inquiry.Domain.Entities;
using Motor.Inquiry.Domain.Enums;


namespace Motor.Inquiry.Infrastructure.AppDb.EntityConfigurations
{
    public class CitizenConfiguration : IEntityTypeConfiguration<Citizen>
    {
        public void Configure(EntityTypeBuilder<Citizen> builder)
        {
            builder.ToTable("Citizens");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.NationalId)
                .IsRequired()
                .HasMaxLength(10);
            builder.HasIndex(c => c.NationalId)
                .IsUnique();

            builder.Property(c => c.DateOfBirth)
                .IsRequired();

            builder.Property(c => c.FullName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(c => c.Gender);


            builder.Property(c => c.Nationality)
                .HasMaxLength(100);

            builder.Property(v => v.LastUpdateDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
