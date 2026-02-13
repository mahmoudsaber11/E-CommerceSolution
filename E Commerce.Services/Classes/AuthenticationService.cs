using E_Commerce.Domain.Entities.IdentityModule;
using E_Commerce.Services_Abstraction.Interfaces;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace E_Commerce.Services.Classes;

public class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public AuthenticationService(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    public async Task<bool> CheckEmailAsync(string email)
    {
       var user =await _userManager.FindByEmailAsync(email);
        if(user == null) 
            return false;
        return true;
    }

    public async Task<Result<UserDTO>> GetUserByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
            return Result<UserDTO>.Fail(Error.NotFound("User.Not Found", $"No User With Email {email}"));
        return Result<UserDTO>.Ok(new UserDTO
        {
            Email = user.Email!,
            DisplayName = user.DisplayName,
            Token = await CreateTokenAsync(user)
        });
    }

    public async Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO)
    {
        var user = await _userManager.FindByEmailAsync(loginDTO.Email);
        if (user is null)
            return Result<UserDTO>.Fail(Error.InvalidCredential("User.InvalidCredential", "The Provided Credential Are Invalid"));
        var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDTO.Password);
        if (!isPasswordValid)
            return Result<UserDTO>.Fail(Error.InvalidCredential("User.InvalidCredential", "The Provided Credential Are Invalid"));
        return Result<UserDTO>.Ok(new UserDTO
        {
            Email = user.Email!,
            DisplayName = user.DisplayName,
            Token = await CreateTokenAsync(user)
        }
            );
     
    }
        

    public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO)
    {
        var user = new ApplicationUser
        {
            Email = registerDTO.Email,
            UserName = registerDTO.UserName,
            DisplayName = registerDTO.DisplayName,
            PhoneNumber = registerDTO.Phone
        };
        var result =await _userManager.CreateAsync(user, registerDTO.Password);

        if(result.Succeeded)
            return Result<UserDTO>.Ok(new UserDTO
            {
                Email = user.Email!,
                DisplayName = user.DisplayName,
                Token =await CreateTokenAsync(user)
            });

            return Result<UserDTO>.Fail(result.Errors.Select(e => Error.Validation(e.Code, e.Description)).ToList());

    }

    private async Task<string> CreateTokenAsync(ApplicationUser user)
    {
        var claims =new List<Claim>()
        {
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.Name, user.UserName!)
        };
        var roles = await _userManager.GetRolesAsync(user);
        foreach(var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));
        var secretKet = _configuration["JWTOptions:SecretKey"];
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKet!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer :_configuration ["JWTOptions:Issuer"],
            audience: _configuration["JWTOptions:Audience"] ,
            claims : claims,
            expires : DateTime.Now.AddHours(7),
            signingCredentials : creds
            );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
