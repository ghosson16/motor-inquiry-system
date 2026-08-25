using Microsoft.EntityFrameworkCore;
using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Infrastructure.AppDb
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {

        public DbSet<Citizen> Citizens => Set<Citizen>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<InquiryLog> InquiryLogs => Set<InquiryLog>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        }
    }
}
