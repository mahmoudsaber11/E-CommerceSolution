using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared;

namespace E_Commerce.Services.Specifications;

public class ProductCountSpecifications : BaseSpecifications<Product, int>
{
    public ProductCountSpecifications(ProductQueryParams productQuery) :
        base(ProductSpecificationsHelper.GetProductCriteria(productQuery))
    {
    }
}
