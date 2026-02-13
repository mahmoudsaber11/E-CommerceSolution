using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Exceptions;
using E_Commerce.Services.Specifications;
using E_Commerce.Services_Abstraction.Interfaces;
using E_Commerce.Shared;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.ProductDTOs;

namespace E_Commerce.Services.Classes;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
       _mapper = mapper;
    }
    public async Task<IEnumerable<BrandDTO>> GetAllBrandsAsync()
    {
        var brands =await _unitOfWork.GetRepository<ProductBrand,int>().GetAllAsync();
        if(brands is null || !brands.Any())
            return [];

       return _mapper.Map<IEnumerable<BrandDTO>>(brands);
    }

    public async Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams productQuery)
    {
        var spec = new ProductWithTypeAndBrandSpecification(productQuery);
        var products =await _unitOfWork.GetRepository<Product,int>().GetAllAsync(spec);
        var DataToReturn = _mapper.Map<IEnumerable<ProductDTO>>(products);
        var countSpec = new ProductCountSpecifications(productQuery);
        var CountAllProducts = await _unitOfWork.GetRepository<Product,int>().CountAsync(countSpec);
        var CountOfReturnedData = DataToReturn.Count();
        return new PaginatedResult<ProductDTO>(
            productQuery.PageIndex,
            CountOfReturnedData,
            CountAllProducts ,
            DataToReturn
        );
    }

    public async Task<IEnumerable<TypeDTO>> GetAllProductTypesAsync()
    {
        var types =await _unitOfWork.GetRepository<ProductType,int>().GetAllAsync();
        if(types is null || !types.Any())
            return [];
        return _mapper.Map<IEnumerable<TypeDTO>>(types);
    }

    public async Task <Result<ProductDTO>>? GetProductByIdAsync(int id)
    {
        var spec = new ProductWithTypeAndBrandSpecification(id);
        var product = await _unitOfWork.GetRepository<Product,int>().GetByIdAsync(spec);
        if(product is null) return Result<ProductDTO>.Fail(Error.NotFound("Product Not Found", $"Product With Id {id} Not Found"));
         return Result<ProductDTO>.Ok(_mapper.Map<ProductDTO>(product));


    }
}
