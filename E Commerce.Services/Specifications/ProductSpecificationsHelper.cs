using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared;
using System.Linq.Expressions;

namespace E_Commerce.Services.Specifications
{
    internal static class ProductSpecificationsHelper
    {
        public static Expression<Func<Product,bool>> GetProductCriteria(ProductQueryParams productQuery)
        {
            return p => (!productQuery.BrandId.HasValue || p.BrandId == productQuery.BrandId) && (!productQuery.TypeId.HasValue || p.TypeId == productQuery.TypeId)
          && (string.IsNullOrEmpty(productQuery.Search) || p.Name.ToLower().Contains(productQuery.Search.ToLower()));
        }
    }
}
