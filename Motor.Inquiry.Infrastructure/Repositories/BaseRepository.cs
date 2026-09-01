using Microsoft.EntityFrameworkCore;
using Motor.Inquiry.Domain.RepositoryContracts;
using Motor.Inquiry.Infrastructure.AppDb;

namespace Motor.Inquiry.Infrastructure.Repositories
{
    public class BaseRepository<T>(AppDbContext dbContext) : IBaseRepository<T> where T : class
    {
        protected readonly DbSet<T> _dbSet = dbContext.Set<T>();
        public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public async Task<T> UpsertAsync(Func<Task<T?>> getExistingFunc, T entityToMap, Action<T>? CustomUpdate = null, CancellationToken cancellationToken = default)
        {
            var existingEntity = await getExistingFunc();

            if (existingEntity is null)
            {
                await _dbSet.AddAsync(entityToMap, cancellationToken);
                return entityToMap;
            }

            dbContext.Entry(existingEntity).CurrentValues.SetValues(dbContext.Entry(entityToMap));
            CustomUpdate?.Invoke(existingEntity);

            _dbSet.Update(existingEntity);
            return existingEntity;
        }
    }
}
