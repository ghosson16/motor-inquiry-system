using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Infrastructure.AppDb.EntityConfigurations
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
        }
    }
}
