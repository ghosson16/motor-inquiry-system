using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Infrastructure.AppDb.EntityConfigurations
{
    public class VehicleModelConfiguration : IEntityTypeConfiguration<VehicleModel>
    {
        public void Configure(EntityTypeBuilder<VehicleModel> builder)
        {
            builder.ToTable("VehicleModels");

            builder.HasKey(vm => vm.Id);
            builder.Property(vm => vm.Id)
                .ValueGeneratedNever();

            builder.Property(vm => vm.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(vm => new { vm.Name, vm.MakeId })
                .IsUnique();

            builder.HasOne(vm => vm.VehicleMake)
                .WithMany()
                .HasForeignKey(m => m.MakeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new VehicleModel { Id = 1, Name = "Corolla", MakeId = 1 },
                new VehicleModel { Id = 2, Name = "Camry", MakeId = 1 },

                new VehicleModel { Id = 3, Name = "Civic", MakeId = 2 },
                new VehicleModel { Id = 4, Name = "Accord", MakeId = 2 },

                new VehicleModel { Id = 5, Name = "Taurus", MakeId = 3 },
                new VehicleModel { Id = 6, Name = "Explorer", MakeId = 3 },

                new VehicleModel { Id = 7, Name = "Tahoe", MakeId = 4 },
                new VehicleModel { Id = 8, Name = "Silverado", MakeId = 4 },

                new VehicleModel { Id = 9, Name = "Patrol", MakeId = 5 },
                new VehicleModel { Id = 10, Name = "Altima", MakeId = 5 }

            );
        }
    }
}
