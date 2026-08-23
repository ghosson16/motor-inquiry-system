using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yaqeen.Domain.Entities;

namespace Yaqeen.Infrastructure.ApplicationDb.EntityConfigurations
{
    public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
            builder.ToTable("Vehicles");

            builder.HasKey(v => v.Id);

            builder.Property(v => v.SequenceNumber)
                .IsRequired()
                .HasMaxLength(10);
            builder.HasIndex(v => v.SequenceNumber)
                .IsUnique();

            builder.Property(v => v.PlateNumbers)
                .IsRequired()
                .HasMaxLength(4);

            builder.Property(v => v.PlateLetters)
                .IsRequired()
                .HasMaxLength(3);

            builder.HasOne(v => v.Make)
                .WithMany()
                .HasForeignKey(v => v.MakeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(v => v.Model)
                .WithMany()
                .HasForeignKey(v => v.ModelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(v => v.ModelYear)
                .IsRequired();

            builder.Property(v => v.Color)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(v => v.ChassisNumber)
                .IsRequired()
                .HasMaxLength(17);
            builder.HasIndex(v => v.ChassisNumber)
                .IsUnique();

            builder.Property(v => v.OwnerNationalId)
                .IsRequired()
                .HasMaxLength(10);
            builder.HasIndex(v => v.OwnerNationalId);


            builder.HasData(
                new Vehicle
                {
                    Id = Guid.Parse("C577B19A-09A4-4F05-9E78-651104597CA4"),
                    SequenceNumber = "1029384756",
                    PlateNumbers = "482",
                    PlateLetters = "WXY",
                    MakeId = 1,
                    ModelId = 2,
                    ModelYear = 2023,
                    Color = "Silver",
                    ChassisNumber = "1NXBR32E4FZ123456",
                    OwnerNationalId = "1234567892"
                },
                new Vehicle
                {
                    Id = Guid.Parse("3CDFF30D-5239-4653-815C-EB52BEFCEE1D"),
                    SequenceNumber = "5647382910",
                    PlateNumbers = "7",
                    PlateLetters = "ABC",
                    MakeId = 3,
                    ModelId = 5,
                    ModelYear = 2021,
                    Color = "Black",
                    ChassisNumber = "1FA6P8CF5H5123456",
                    OwnerNationalId = "1234567895"
                },
                new Vehicle
                {
                    Id = Guid.Parse("9EDB636D-A804-4EE8-BFEC-C960F7D445E8"),
                    SequenceNumber = "9876543210",
                    PlateNumbers = "8591",
                    PlateLetters = "KMR",
                    MakeId = 5,
                    ModelId = 10,
                    ModelYear = 2024,
                    Color = "White",
                    ChassisNumber = "5YJ3E1EA5LF123456",
                    OwnerNationalId = "1234567894"
                },
                new Vehicle
                {
                    Id = Guid.Parse("6E173CBE-6184-43B5-BD09-AB1B78BABFD1"),
                    SequenceNumber = "1122334455",
                    PlateNumbers = "93",
                    PlateLetters = "HJK",
                    MakeId = 4,
                    ModelId = 8,
                    ModelYear = 2022,
                    Color = "blue",
                    ChassisNumber = "WBA8E1C5XNF123456",
                    OwnerNationalId = "1234567899"
                });
        }
    }
}
