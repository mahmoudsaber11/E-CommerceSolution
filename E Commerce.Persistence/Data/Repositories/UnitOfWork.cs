
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Persistence.Data.DbContexts;

namespace E_Commerce.Persistence.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly StoreDbContext _dbContext;
    private readonly Dictionary<Type, object> _repositories = [];
    public UnitOfWork(StoreDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public IGenericRepository<TEntity, T> GetRepository<TEntity, T>() where TEntity : BaseEntity<T>
    {
        var EntityType = typeof(TEntity);
        if (_repositories.TryGetValue(EntityType, out var repository))
            return (IGenericRepository<TEntity, T>)repository;
        var newRepo = new GenericRepository<TEntity, T>(_dbContext);
        _repositories[EntityType] = newRepo;
        return newRepo;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }
}
