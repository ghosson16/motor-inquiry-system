using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Infrastructure.AppDb.EntityConfigurations
{
    public class VehicleMakeConfiguration : IEntityTypeConfiguration<VehicleMake>
    {
        public void Configure(EntityTypeBuilder<VehicleMake> builder)
        {
            builder.ToTable("VehicleMakes");

            builder.HasKey(vm => vm.Id);
            builder.Property(vm => vm.Id)
                .ValueGeneratedNever();

            builder.Property(vm => vm.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.HasIndex(vm => vm.Name)
                .IsUnique();

            builder.HasData(
                new VehicleMake { Id = 1, Name = "Toyota" },
                new VehicleMake { Id = 2, Name = "Honda" },
                new VehicleMake { Id = 3, Name = "Ford" },
                new VehicleMake { Id = 4, Name = "Chevrolet" },
                new VehicleMake { Id = 5, Name = "Nissan" }
            );
        }
    }
}
