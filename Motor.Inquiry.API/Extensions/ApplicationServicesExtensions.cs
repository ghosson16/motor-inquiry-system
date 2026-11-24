using FluentValidation;
using Motor.Inquiry.API.Middlewares.ExceptionHandlers;
using Motor.Inquiry.API.Middlewares.Logging;
using Motor.Inquiry.Application.DTOs.Inquiry.Validotors;
using Motor.Inquiry.Application.Options;
using Motor.Inquiry.Application.Profiles;
using Motor.Inquiry.Application.ServiceContracts;
using Motor.Inquiry.Application.Services;
using Motor.Inquiry.Domain.RepositoryContracts;
using Motor.Inquiry.Infrastructure.Lookups;
using Motor.Inquiry.Infrastructure.MockData;
using Motor.Inquiry.Infrastructure.Options;
using Motor.Inquiry.Infrastructure.Repositories;

namespace Motor.Inquiry.API.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddExceptionHandler<ValidationExceptionHandler>();
            services.AddExceptionHandler<AppExceptionHandler>();
            services.AddExceptionHandler<GlobalExceptionHandler>();

            services.AddProblemDetails();

            services.AddControllers();

            services.AddMemoryCache();

            services.Configure<CacheOptions>(configuration.GetSection(CacheOptions.SectionName));
            services.Configure<YaqeenEndpointOptions>(configuration.GetSection(YaqeenEndpointOptions.SectionName));
            services.Configure<InquiryOptions>(configuration.GetSection(InquiryOptions.SectionName));

            services.AddSingleton<IVehicleLookupCache, VehicleLookupCache>();

            services.AddTransient<HttpLoggingHandler>();

            services.AddScoped<IInquiryService, InquiryService>();
            services.AddScoped<IYaqeenCacheService, YaqeenCacheService>();
            services.AddScoped<IInquiryPersistenceService, InquiryPersistenceService>();

            services.AddScoped<IMockInsuranceDataService, MockInsuranceDataService>();
            services.AddScoped<IInsuranceQuoteService, InsuranceQuoteService>();

            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<ICitizenRepository, CitizenRepository>();
            services.AddScoped<IVehicleRepository, VehicleRepository>();
            services.AddScoped<IInquiryLogRepository, InquiryLogRepository>();

            services.AddValidatorsFromAssembly(typeof(InquiryRequestDtoValidator).Assembly);

            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(InquiryProfile)));

            return services;
        }
    }
}
