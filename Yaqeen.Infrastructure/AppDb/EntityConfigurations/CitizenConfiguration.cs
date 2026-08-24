using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yaqeen.Domain.Entities;
using Yaqeen.Domain.Enums;

namespace Yaqeen.Infrastructure.ApplicationDb.EntityConfigurations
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


            builder.HasData(
                new Citizen
                {
                    Id = Guid.Parse("8D8DE670-1C79-4D95-AF74-A37FF86134D0"),
                    NationalId = "1234567892",
                    DateOfBirth = new DateOnly(2008, 11, 04),
                    FullName = "raghad",
                    Gender = GenderOptions.Female,
                    Nationality = "saudi"
                },
                new Citizen
                {
                    Id = Guid.Parse("28BA514B-CE3E-4EF6-8397-4FF0E3491D5F"),
                    NationalId = "1234567895",
                    DateOfBirth = new DateOnly(2006, 12, 29),
                    FullName = "hessa",
                    Gender = GenderOptions.Female,
                    Nationality = "saudi"
                },
                new Citizen
                {
                    Id = Guid.Parse("1884888D-AFF5-440C-9B87-02F29B93FF0A"),
                    NationalId = "1234567894",
                    DateOfBirth = new DateOnly(2005, 08, 05),
                    FullName = "saud",
                    Gender = GenderOptions.Male,
                    Nationality = "saudi"
                },
                new Citizen
                {
                    Id = Guid.Parse("E79340D5-87CE-4454-817C-9A190A3C6F91"),
                    NationalId = "1234567899",
                    DateOfBirth = new DateOnly(2005, 05, 24),
                    FullName = "faisal",
                    Gender = GenderOptions.Male,
                    Nationality = "saudi"
                });
        }
    }
}
