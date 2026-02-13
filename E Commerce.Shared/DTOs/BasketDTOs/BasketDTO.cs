namespace E_Commerce.Shared.DTOs.BasketDTOs;

public class BasketDTO
{
    public string Id { get; set; } =default!;
    public ICollection<BasketItemDTO> Items { get; set; } = [ ];
  
}
