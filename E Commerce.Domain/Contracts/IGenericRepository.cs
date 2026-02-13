using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Contracts;

public interface IGenericRepository<TEntity,T> where TEntity : BaseEntity<T>
{
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity,T> specifications);
    Task<TEntity?> GetByIdAsync(T id);
    Task<TEntity?> GetByIdAsync(ISpecifications<TEntity,T> specifications);
    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    Task<int> CountAsync(ISpecifications<TEntity,T> specifications);

}
