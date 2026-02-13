using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Shared.DTOs.BasketDTOs;

public class BasketItemDTO
{
    public int Id { get; set; }
    public string ProductName { get; set; } = default!;
    public string PictureUrl { get; set; } = default!;
    [Range(1,5000)]
    public decimal Price { get; set; }
    [Range(1,100)]
    public int Quantity { get; set; }
}
