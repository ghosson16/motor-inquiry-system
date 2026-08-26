namespace Motor.Inquiry.Domain.RepositoryContracts
{
    public interface IBaseRepository<T> where T : class
    {
        Task AddAsync(T entity, CancellationToken cancellationToken = default);
        void Update(T entity);
        Task<T> UpsertAsync(Func<Task<T?>> getExistingFunc, T entityToMap, Action<T>? CustomUpdate = null, CancellationToken cancellationToken = default);
    }
}
