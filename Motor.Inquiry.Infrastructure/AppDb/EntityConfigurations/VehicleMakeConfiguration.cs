using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Infrastructure.AppDb.EntityConfigurations
{
    public class VehicleMakeConfiguration : IEntityTypeConfiguration<VehicleMake>
    {
        public void Configure(EntityTypeBuilder<VehicleMake> builder)
        {
            builder.HasKey(vm => vm.Id);
            builder.Property(vm => vm.Id)
                .UseIdentityColumn(1, 1);

            builder.Property(vm => vm.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.HasIndex(vm => vm.Name)
                .IsUnique();
        }
    }
}
