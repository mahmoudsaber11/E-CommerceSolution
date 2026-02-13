using E_Commerce.Presentation.Attributies;
using E_Commerce.Presentation.Controllers;
using E_Commerce.Services_Abstraction.Interfaces;
using E_Commerce.Shared;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Wep.Controllers;


public class ProductsController : ApiBaseController
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }
    [Authorize]
    [HttpGet]
    [RedisCache]
    public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetAllProduct([FromQuery]ProductQueryParams productQuery)
    {
        var products = await _productService.GetAllProductsAsync(productQuery);
        return Ok(products);
    }
    [HttpGet("{id}")]
    [RedisCache]
    public async Task<ActionResult<ProductDTO>> GetProduct(int id)
    {
        var result = await _productService.GetProductByIdAsync(id)!;

        return HandleResult<ProductDTO>(result);
    }
    //path/Product/Brands
    [HttpGet("brands")]
    [RedisCache]
    public async Task<ActionResult<IEnumerable<BrandDTO>>> GetAllBrands()
    {
        var Brands =await _productService.GetAllBrandsAsync();
        return Ok(Brands);
    }
    [HttpGet("types")]
    [RedisCache]
    public async Task<ActionResult<IEnumerable<TypeDTO>>> GetAllTypes()
    {
        var Types = await _productService.GetAllProductTypesAsync();
        return Ok(Types);
    }
}
