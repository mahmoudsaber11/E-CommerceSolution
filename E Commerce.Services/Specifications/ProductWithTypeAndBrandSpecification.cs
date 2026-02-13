using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared;

namespace E_Commerce.Services.Specifications;

public class ProductWithTypeAndBrandSpecification : BaseSpecifications<Product, int>
{
    public ProductWithTypeAndBrandSpecification(int id): base(p => p.Id == id)
    {
       AddInclude(p => p.ProductType);
       AddInclude(p => p.ProductBrand);
    }
    public ProductWithTypeAndBrandSpecification(ProductQueryParams productQuery) :
        base(ProductSpecificationsHelper.GetProductCriteria(productQuery))
    {
        AddInclude(p => p.ProductType);
        AddInclude(p => p.ProductBrand);

        switch(productQuery.Sort)
        {
            case ProductSortingOptions.NameAsc:
                AddOrderBy(p => p.Name);
                break;
            case ProductSortingOptions.NameDesc:
                AddOrderByDescending(p => p.Name);
                break;
                case ProductSortingOptions.priceAsc:
                AddOrderBy(p => p.Price);
                break;
                case ProductSortingOptions.priceDesc:
                AddOrderByDescending(p => p.Price);
                break;
                default:
                AddOrderBy(p => p.Id);
                break;
        }
        ApplyPagination(productQuery.PageSize, productQuery.PageIndex );
    }
}
