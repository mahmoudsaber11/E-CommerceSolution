
using E_Commerce.Shared;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.ProductDTOs;

namespace E_Commerce.Services_Abstraction.Interfaces;

public interface IProductService
{
    
    Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams productQuery);
    Task<Result<ProductDTO>>? GetProductByIdAsync(int id);
    Task<IEnumerable<BrandDTO>> GetAllBrandsAsync();
    Task<IEnumerable<TypeDTO>> GetAllProductTypesAsync();

}
