using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Contracts;

public interface IUnitOfWork
{
    IGenericRepository<TEntity, T> GetRepository<TEntity, T>() where TEntity : BaseEntity<T>;
    Task<int> SaveChangesAsync();
}
