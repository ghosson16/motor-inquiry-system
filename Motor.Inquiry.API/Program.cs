using Motor.Inquiry.API.Extensions;
using Motor.Inquiry.API.Extensions.Infrastructure;
using Motor.Inquiry.API.Extensions.OpenApi;
using Motor.Inquiry.API.Extensions.Security;
using Motor.Inquiry.API.Hubs;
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
builder.Services.AddCustomCors(builder.Configuration);

builder.Services.AddSignalR();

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

app.UseCors();

app.UseRateLimiter();
app.MapControllers();

app.MapHub<InsuranceHub>("/hubs/insurance");

app.UseCustomHealthChecks();

app.Run();

