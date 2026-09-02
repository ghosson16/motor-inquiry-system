using Microsoft.EntityFrameworkCore;
using Yaqeen.Domain.Entities;

namespace Yaqeen.Infrastructure.AppDb
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<ApiKey> ApiKeys => Set<ApiKey>();
        public DbSet<Citizen> Citizens => Set<Citizen>();
        public DbSet<Address> Addresses => Set<Address>();

        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<VehicleMake> VehicleMakes => Set<VehicleMake>();
        public DbSet<VehicleModel> VehicleModels => Set<VehicleModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        }
    }
}
