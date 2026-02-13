using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Persistence;

internal static class SpecificationsEvaluator
{
    public static IQueryable<TEntity> GetQuery<TEntity, TKey>(IQueryable<TEntity> EntryPoint,
        ISpecifications<TEntity, TKey> specifications) where TEntity :BaseEntity<TKey>
    {
        var query = EntryPoint;

        if(specifications is not null) {
            if(specifications.Criteria is not null)
            {
                query = query.Where(specifications.Criteria);
            }
            if (specifications.Includes is not null && specifications.Includes.Any())
            {
                //foreach(var include in specifications.Includes)
                //{
                //    query = query.Include(include);
                //}
                query = specifications.Includes.Aggregate(query,
                    (CurrentQuery, Include) => CurrentQuery.Include(Include)); 

            }
            if(specifications.OrderBy is not null)
            {
                query = query.OrderBy(specifications.OrderBy);
            }
            else if(specifications.OrderByDescending is not null)
            {
                query = query.OrderByDescending(specifications.OrderByDescending);
            }

            if(specifications.IsPaginated)
            {
                query = query.Skip(specifications.Skip)
                             .Take(specifications.Take);
            }

        }
        return query;
    }
}
