using FluentValidation;
using Motor.Inquiry.API.Middlewares.ExceptionHandlers;
using Motor.Inquiry.API.Middlewares.Logging;
using Motor.Inquiry.Application.DTOs.Validotors;
using Motor.Inquiry.Application.Options;
using Motor.Inquiry.Application.Profiles;
using Motor.Inquiry.Application.ServiceContracts;
using Motor.Inquiry.Application.Services;
using Motor.Inquiry.Infrastructure.Options;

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


            services.AddTransient<HttpLoggingHandler>();
            services.AddScoped<IInquiryService, InquiryService>();

            services.AddValidatorsFromAssembly(typeof(InquiryRequestDtoValidator).Assembly);

            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(InquiryProfile)));

            return services;
        }
    }
}
