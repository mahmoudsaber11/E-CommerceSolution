using AutoMapper;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.Extensions.Configuration;

namespace E_Commerce.Services.MappingProfiles;

public class ProductPictureUrlResolver : IValueResolver<Product, ProductDTO, string>
{
    private readonly IConfiguration _configuration;

    public ProductPictureUrlResolver(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public string Resolve(Product source, ProductDTO destination, string destMember, ResolutionContext context)
    {
        if (string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;

        if(source.PictureUrl.StartsWith("http"))
        {
            return source.PictureUrl;
        }
        var BaseUrl = _configuration.GetSection("URLs")["BaseURL"];
        if(string.IsNullOrEmpty(BaseUrl))
        {
            return string.Empty;
        }
        var fullUrl = $"{BaseUrl}{source.PictureUrl}";
        return fullUrl;
    }


}
