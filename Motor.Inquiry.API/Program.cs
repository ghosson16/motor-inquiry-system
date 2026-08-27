using Asp.Versioning.ApiExplorer;
using Motor.Inquiry.API.Extensions;
using Motor.Inquiry.API.Middlewares.Correlation;
using Motor.Inquiry.API.Middlewares.Logging;
using Motor.Inquiry.Application.ServiceContracts;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.AddServerHeader = false;
});

builder.AddCustomSerilog();
builder.Services.AddCustomHealthChecks(builder.Configuration);
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddCustomRateLimiter(builder.Configuration);
builder.Services.AddYaqeenHttpClient(builder.Configuration);
builder.Services.AddCustomApiVersioning();
builder.Services.AdddCustomDbContext(builder.Configuration);
builder.Services.AddCustomLocalization();

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "DENY");

    context.Response.Headers.Remove("x-powered-by");
    context.Response.Headers.Remove("x-aspnet-version");

    await next();
});

using (var scope = app.Services.CreateScope())
{
    var vehicleLookupCache = scope.ServiceProvider.GetRequiredService<IVehicleLookupCache>();
    await vehicleLookupCache.InitializeAsync();
}

app.UseCustomLocalization();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseCustomSerilog();
app.UseMiddleware<RequestResponseLoggingMiddleware>();
app.UseExceptionHandler();

if (builder.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
        }

        options.RoutePrefix = string.Empty;
    });
}
else
{
    app.UseHsts();
}

app.UseRateLimiter();
app.MapControllers();
app.UseCustomHealthChecks();

app.Run();

