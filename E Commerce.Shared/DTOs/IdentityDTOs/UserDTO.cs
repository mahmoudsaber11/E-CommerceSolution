using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Shared.DTOs.IdentityDTOs;

public class UserDTO
{
    public string Email { get; set; } = default!;
    public string DisplayName { get; set; } = default!;
    public string Token { get; set; } = default!;

}
