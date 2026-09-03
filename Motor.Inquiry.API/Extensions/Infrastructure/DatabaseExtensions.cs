using Microsoft.EntityFrameworkCore;
using Motor.Inquiry.API.Options;
using Motor.Inquiry.Infrastructure.AppDb;

namespace Motor.Inquiry.API.Extensions.Infrastructure
{
    public static class DatabaseExtensions
    {
        public static IServiceCollection AdddCustomDbContext(this IServiceCollection services, IConfiguration configuration)
        {
            var dbOptions = configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>()
                ?? new DatabaseOptions();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlServerOptionsAction: sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: dbOptions.MaxRetryCount,
                        maxRetryDelay: TimeSpan.FromSeconds(dbOptions.MaxRetryDelayInSeconds),
                        errorNumbersToAdd: null);
                    });
            });
            return services;
        }
    }
}
