using Yaqeen.API.Extensions;
using Yaqeen.API.Extensions.Infrastructure;
using Yaqeen.API.Extensions.OpenApi;
using Yaqeen.API.Extensions.Security;
using Yaqeen.API.Middlewares.Correlation;
using Yaqeen.API.Middlewares.logging;
using Yaqeen.Application.ServiceContracts;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.AddServerHeader = false;
});

builder.AddCustomSerilog();
builder.Services.AddCustomHealthChecks(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddCustomRateLimiter(builder.Configuration);
builder.Services.AddCustomApiVersioning();
builder.Services.AdddCustomDbContext(builder.Configuration);
builder.Services.AddCustomLocalization();

var app = builder.Build();

app.UseSecurityHeaders();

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
    app.UseCustomApiVersioning();
}
else
{
    app.UseHsts();
}

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers().RequireAuthorization();
app.UseCustomHealthChecks();

app.Run();
