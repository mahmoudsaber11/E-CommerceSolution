using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.BasketModule;
using E_Commerce.Services.Exceptions;
using E_Commerce.Services_Abstraction.Interfaces;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.BasketDTOs;

namespace E_Commerce.Services.Classes;

public class BasketService : IBasketService
{
    private readonly IBasketRepository _basketRepository;
    private readonly IMapper _mapper;

    public BasketService(IBasketRepository basketRepository,IMapper mapper)
    {
        _basketRepository = basketRepository;
        _mapper = mapper;
    }
    public async Task<BasketDTO?> CreateOrUpdateBasketAsync(BasketDTO basketDto)
    {
        var CustomerBasket = _mapper.Map<CustomerBasket>(basketDto);
        var CreatedOrUpdatedBasket =await _basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
        return  _mapper.Map<BasketDTO>(CreatedOrUpdatedBasket);
    }

    public async Task<bool> DeleteBasketAsync(string basketId)=>await _basketRepository.DeleteBasketAsync(basketId);


    public async Task<Result<BasketDTO>>? GetBasketAsync(string basketId)
    {
        var basket=await _basketRepository.GetBasketAsync(basketId);
        if(basket is null) return Result<BasketDTO>.Fail(Error.NotFound("Basket Not Found", $"Basket With Id {basketId} Not Fount"));
        return Result<BasketDTO>.Ok(_mapper.Map<BasketDTO>(basket));
    }
}
