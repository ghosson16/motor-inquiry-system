using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;
using System.Globalization;

namespace Motor.Inquiry.API.Extensions
{
    public static class LocalizationExtensions
    {
        public static IServiceCollection AddCustomLocalization(this IServiceCollection services)
        {
            services.AddLocalization();


            services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new[] {
                    new CultureInfo("en"),
                    new CultureInfo("ar" )
                };

                options.DefaultRequestCulture = new RequestCulture("ar");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });

            services.AddScoped(typeof(IStringLocalizer<>), typeof(StringLocalizer<>));


            return services;
        }

        public static IApplicationBuilder UseCustomLocalization(this IApplicationBuilder app)
        {
            app.UseRequestLocalization();
            return app;
        }
    }
}
