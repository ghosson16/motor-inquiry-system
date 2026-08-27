namespace Motor.Inquiry.Application.ServiceContracts
{
    public interface IVehicleLookupCache
    {
        Task InitializeAsync();
        string GetMakeName(int makeId);
        string GetModelName(int modelId);
        int GetOrCreateMakeId(string makeName);
        int GetOrCreateModelId(string modelName, int makeId);
    }
}
