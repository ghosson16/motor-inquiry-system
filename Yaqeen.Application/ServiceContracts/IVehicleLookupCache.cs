namespace Yaqeen.Application.ServiceContracts
{
    public interface IVehicleLookupCache
    {
        Task InitializeAsync();
        string GetMakeName(int makeId);
        string GetModelName(int modelId);

    }
}
