using Motor.Inquiry.API.Options;

namespace Motor.Inquiry.API.Extensions.Security
{
    public static class CorsExtension
    {
        public static IServiceCollection AddCustomCors(this IServiceCollection services, IConfiguration configuration)
        {
            var corsOptions = configuration.GetSection(CorsOption.SectionName).Get<CorsOption>() ?? new CorsOption();
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policyBuilder =>
                {

                    policyBuilder.WithOrigins(corsOptions.AllowedOrigins)
                    .AllowAnyHeader()
                    .WithMethods("POST");
                });
            });

            return services;
        }
    }
}
