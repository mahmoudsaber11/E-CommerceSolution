using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Query;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.Repositories;

public class GenericRepository<TEntity, T> : IGenericRepository<TEntity, T> where TEntity : BaseEntity<T>
{
    private readonly StoreDbContext _dbContext;

    public GenericRepository(StoreDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(TEntity entity)
    {
       await _dbContext.Set<TEntity>().AddAsync(entity);
    }

    public async Task<int> CountAsync(ISpecifications<TEntity, T> specifications)
    {
        return await SpecificationsEvaluator.GetQuery(_dbContext.Set<TEntity>(), specifications).CountAsync();
    }

    public void Delete(TEntity entity)
    {
       _dbContext.Set<TEntity>().Remove(entity);
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync()=>await _dbContext.Set<TEntity>().ToListAsync();

    public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, T> specifications)
    {
        var query = SpecificationsEvaluator.GetQuery(_dbContext.Set<TEntity>(), specifications);
        return await query.ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(T id) =>await _dbContext.Set<TEntity>().FindAsync(id);

    public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, T> specifications)
    {
       var query =await SpecificationsEvaluator.GetQuery(_dbContext.Set<TEntity>(), specifications).FirstOrDefaultAsync();
        return query;
    }

    public void Update(TEntity entity)
    {
        _dbContext.Set<TEntity>().Update(entity);
    }
}
