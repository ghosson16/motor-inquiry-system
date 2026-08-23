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

            builder.HasOne(i => i.Citizen)
                .WithMany()
                .HasForeignKey(i => i.CitizenId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Vehicle)
                .WithMany()
                .HasForeignKey(i => i.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
