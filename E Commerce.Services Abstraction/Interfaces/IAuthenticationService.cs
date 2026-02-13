using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.IdentityDTOs;

namespace E_Commerce.Services_Abstraction.Interfaces;

public interface IAuthenticationService
{
    // User Login send Email and password and return token , Email , DisplayName if success
    // Register send Email , password , username , displayName and PhoneNumber return token , Email , DisplayName if success
    Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO);
    Task<Result<UserDTO>> RegisterAsync (RegisterDTO registerDTO);
    Task<bool> CheckEmailAsync(string email);
    Task<Result<UserDTO>> GetUserByEmailAsync(string email);

}
