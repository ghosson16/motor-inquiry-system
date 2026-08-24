using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yaqeen.Domain.Entities;

namespace Yaqeen.Infrastructure.ApplicationDb.EntityConfigurations
{
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.ToTable("Addresses");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Street)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.BuildingNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasOne(a => a.Citizen)
                .WithMany(c => c.Addresses)
                .HasForeignKey(a => a.CitizenId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Address
                {
                    Id = Guid.Parse("40192174-2F3C-423F-953B-6F1F446A645C"),
                    Street = "King Fahd Road",
                    City = "Riyadh",
                    BuildingNumber = "1234",
                    CitizenId = Guid.Parse("8D8DE670-1C79-4D95-AF74-A37FF86134D0")
                },
                new Address
                {
                    Id = Guid.Parse("EA6C5C74-B9D0-4140-8FAD-E0B11708B39E"),
                    Street = "Prince Sultan Street",
                    City = "Jeddah",
                    BuildingNumber = "5678",
                    CitizenId = Guid.Parse("28BA514B-CE3E-4EF6-8397-4FF0E3491D5F")
                },
                new Address
                {
                    Id = Guid.Parse("55851BDB-EFC4-4347-8FFD-B0E8FC9D1206"),
                    Street = "Dhahran Street",
                    City = "Dammam",
                    BuildingNumber = "9012",
                    CitizenId = Guid.Parse("1884888D-AFF5-440C-9B87-02F29B93FF0A")
                },
                new Address
                {
                    Id = Guid.Parse("5BA3D82A-4787-473E-898D-30A954CBAEB8"),
                    Street = "King Khalid Road",
                    City = "Khobar",
                    BuildingNumber = "3456",
                    CitizenId = Guid.Parse("E79340D5-87CE-4454-817C-9A190A3C6F91")
                },
                new Address
                {
                    Id = Guid.Parse("FF845BA1-4D15-4192-B5A3-C5365666E0FD"),
                    Street = "Olaya Street",
                    City = "Riyadh",
                    BuildingNumber = "5678",
                    CitizenId = Guid.Parse("8D8DE670-1C79-4D95-AF74-A37FF86134D0")
                },
                new Address
                {
                    Id = Guid.Parse("0DB1EC17-7EF3-44D4-BB26-0FB604289ACC"),
                    Street = "King Fahd Road",
                    City = "Jeddah",
                    BuildingNumber = "1234",
                    CitizenId = Guid.Parse("1884888D-AFF5-440C-9B87-02F29B93FF0A")
                }
            );
        }
    }
}
