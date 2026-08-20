using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yaqeen.Domain.Entities;

namespace Yaqeen.Infrastructure.AppDb.EntityConfigurations
{
    public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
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

            builder.Property(v => v.Make)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(v => v.Model)
                .IsRequired()
                .HasMaxLength(100);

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
                    Make = "Toyota",
                    Model = "Camry",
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
                    Make = "Ford",
                    Model = "Mustang",
                    ModelYear = 2021,
                    Color = "Red",
                    ChassisNumber = "1FA6P8CF5H5123456",
                    OwnerNationalId = "1234567895"
                },
                new Vehicle
                {
                    Id = Guid.Parse("9EDB636D-A804-4EE8-BFEC-C960F7D445E8"),
                    SequenceNumber = "9876543210",
                    PlateNumbers = "8591",
                    PlateLetters = "KMR",
                    Make = "Tesla",
                    Model = "Model 3",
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
                    Make = "BMW",
                    Model = "3 Series",
                    ModelYear = 2022,
                    Color = "Black",
                    ChassisNumber = "WBA8E1C5XNF123456",
                    OwnerNationalId = "1234567899"
                });
        }
    }
}
