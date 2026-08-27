using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Motor.Inquiry.Application.ServiceContracts;
using Motor.Inquiry.Domain.Entities;
using Motor.Inquiry.Infrastructure.AppDb;

namespace Motor.Inquiry.Infrastructure.Lookups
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

        public int GetOrCreateMakeId(string makeName)
        {
            var makeId = _makeLookup.FirstOrDefault(x => x.Value.Equals(makeName, StringComparison.OrdinalIgnoreCase)).Key;
            if (makeId == 0)
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var newMake = new VehicleMake { Name = makeName };
                dbContext.VehicleMakes.Add(newMake);
                dbContext.SaveChanges();

                _makeLookup.Add(newMake.Id, newMake.Name);
                return newMake.Id;
            }
            return makeId;
        }

        public int GetOrCreateModelId(string modelName, int makeId)
        {
            var modelId = _modelLookup.FirstOrDefault(x => x.Value.Equals(modelName, StringComparison.OrdinalIgnoreCase)).Key;
            if (modelId == 0)
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var newModel = new VehicleModel { Name = modelName, MakeId = makeId };
                dbContext.VehicleModels.Add(newModel);
                dbContext.SaveChanges();

                _modelLookup.Add(newModel.Id, newModel.Name);
                return newModel.Id;
            }
            return modelId;

        }
    }
}
