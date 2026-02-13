
using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Shared.DTOs.IdentityDTOs;

public class LoginDTO
{
    [EmailAddress]
    public string Email { get; set; } = default!;

    public string Password { get; set; } = default!;
}
