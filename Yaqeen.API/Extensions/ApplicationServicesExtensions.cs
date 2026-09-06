using FluentValidation;
using System.Text.Json.Serialization;
using Yaqeen.API.Authentication;
using Yaqeen.API.Middlewares.ExceptionHandlers;
using Yaqeen.API.Options;
using Yaqeen.Application.DTOs.Citizen.Validotors;
using Yaqeen.Application.Profiles;
using Yaqeen.Application.ServiceContracts;
using Yaqeen.Application.Services;
using Yaqeen.Domain.RepositoryContracts;
using Yaqeen.Infrastructure.Lookups;
using Yaqeen.Infrastructure.Repositories;

namespace Yaqeen.API.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            services.AddExceptionHandler<ValidationExceptionHandler>();
            services.AddExceptionHandler<AppExceptionHandler>();
            services.AddExceptionHandler<GlobalExceptionHandler>();

            services.AddAuthentication(ApiKeyAuthenticationOptions.DefaultScheme)
                .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(
                ApiKeyAuthenticationOptions.DefaultScheme, _ => { });
            services.AddAuthorization();

            services.AddProblemDetails();

            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });

            services.AddMemoryCache();

            services.AddSingleton<IVehicleLookupCache, VehicleLookupCache>();

            services.AddScoped<ICitizenService, CitizenService>();
            services.AddScoped<ICitizenRepository, CitizenRepository>();

            services.AddScoped<IVehicleService, VehicleService>();
            services.AddScoped<IVehicleRepository, VehicleRepository>();

            services.AddScoped<IApiKeyService, ApiKeyService>();
            services.AddScoped<IApiKeyRepository, ApiKeyRepository>();

            services.AddValidatorsFromAssembly(typeof(CitizenRequestDtoValidator).Assembly);
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(CitizenProfile)));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(VehicleProfile)));

            return services;
        }
    }
}
