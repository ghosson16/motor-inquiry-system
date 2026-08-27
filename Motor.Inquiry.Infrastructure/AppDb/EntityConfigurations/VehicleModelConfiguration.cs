using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Infrastructure.AppDb.EntityConfigurations
{
    public class VehicleModelConfiguration : IEntityTypeConfiguration<VehicleModel>
    {
        public void Configure(EntityTypeBuilder<VehicleModel> builder)
        {
            builder.HasKey(vm => vm.Id);
            builder.Property(vm => vm.Id)
                .UseIdentityColumn(1, 1);

            builder.Property(vm => vm.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(vm => new { vm.Name, vm.MakeId })
                .IsUnique();

            builder.HasOne(vm => vm.VehicleMake)
                .WithMany()
                .HasForeignKey(m => m.MakeId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
