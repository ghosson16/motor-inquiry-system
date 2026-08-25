using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Infrastructure.AppDb.EntityConfigurations
{
    public class InquiryConfiguration : IEntityTypeConfiguration<InquiryLog>
    {
        public void Configure(EntityTypeBuilder<InquiryLog> builder)
        {
            builder.ToTable("InquiryLogs");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(i => i.NationalId)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(i => i.DateOfBirth)
                .IsRequired();

            builder.Property(i => i.SequenceNumber)
                .HasMaxLength(10)
                .IsRequired(false);

            builder.Property(v => v.PlateNumbers)
                .HasMaxLength(4)
                .IsRequired(false);

            builder.Property(v => v.PlateLetters)
                .HasMaxLength(3)
                .IsRequired(false);

            builder.HasIndex(i => i.CitizenId);
            builder.HasOne(i => i.Citizen)
                .WithMany()
                .HasForeignKey(i => i.CitizenId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(i => i.VehicleId);
            builder.HasOne(i => i.Vehicle)
                .WithMany()
                .HasForeignKey(i => i.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
