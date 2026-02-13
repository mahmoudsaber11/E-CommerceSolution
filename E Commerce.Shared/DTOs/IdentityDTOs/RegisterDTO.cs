using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Shared.DTOs.IdentityDTOs;

public class RegisterDTO
{
    [EmailAddress]
    public string Email { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string DisplayName { get; set; } = default!;

    [Phone]
    public string Phone { get; set; } = default!;



}
