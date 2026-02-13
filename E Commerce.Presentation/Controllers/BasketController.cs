using E_Commerce.Services_Abstraction.Interfaces;
using E_Commerce.Shared.DTOs.BasketDTOs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers;


public class BasketController : ApiBaseController
{
    private readonly IBasketService _basketService;

    public BasketController(IBasketService basketService)
    {
        _basketService = basketService;
    }

    [HttpGet]
    public async Task<ActionResult<BasketDTO>> GetBasket(string id)
    {
        var result = await _basketService.GetBasketAsync(id);
        return HandleResult<BasketDTO>(result);
    }
    [HttpPost]
    public async Task<ActionResult<BasketDTO>> CreateOrUpdateBasket(BasketDTO basket)
    {
      var Basket= await _basketService.CreateOrUpdateBasketAsync(basket);
        return Ok(Basket);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> DeleteBasketAsync(string id) { 
    var result =  await _basketService.DeleteBasketAsync(id);
        return Ok(result);
    }
}
