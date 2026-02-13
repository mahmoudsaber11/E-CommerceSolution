using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.BasketDTOs;

namespace E_Commerce.Services_Abstraction.Interfaces;

public interface IBasketService
{
    Task<Result<BasketDTO>>? GetBasketAsync(string basketId);
    Task<BasketDTO?> CreateOrUpdateBasketAsync(BasketDTO basketDto);
    Task<bool> DeleteBasketAsync(string basketId);

}
