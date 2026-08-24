using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Yaqeen.Application.ServiceContracts;
using Yaqeen.Infrastructure.AppDb;

namespace Yaqeen.Infrastructure.Lookups
{
    public class VehicleLookupCache(IServiceScopeFactory serviceScopeFactory) : IVehicleLookupCache
    {
        private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;
        private Dictionary<int, string> _makeLookup = [];
        private Dictionary<int, string> _modelLookup = [];

        public async Task InitializeAsync()
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            _makeLookup = await dbContext.VehicleMakes
                .AsNoTracking()
                .ToDictionaryAsync(m => m.Id, m => m.Name);

            _modelLookup = await dbContext.VehicleModels
                .AsNoTracking()
                .ToDictionaryAsync(m => m.Id, m => m.Name);
        }

        public string GetMakeName(int makeId) =>
            _makeLookup.TryGetValue(makeId, out var name) ? name : string.Empty;
        
        public string GetModelName(int modelId) =>
            _modelLookup.TryGetValue(modelId, out var name) ? name : string.Empty;
    }
}
