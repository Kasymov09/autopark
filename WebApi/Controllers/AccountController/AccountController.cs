using Domain.Dtos.Auth;
using Domain.DTOs.Auth;
using Infrastructure.ApiResponse;
using Infrastructure.Interfaces.IAuth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.AccountController;

[ApiController]
[Route("api/[controller]")]
public class AccountController(IAuthService authService)
{
    [HttpPost("register")]
    public async Task<Result<string>> Registration(RegisterRequestDto request)
    {
        var result = await authService.RegistrationAsync(request);
        return result;
    }

    [HttpPost("login")]
    public async Task<Result<LoginResponseDto>> Login(LoginRequestDto request)
    {
        var result = await authService.LoginAsync(request);
        return result;
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<Result<string>> ChangePassword(ChangePasswordDto request)
    {
        var userId = 0; 
        var result = await authService.ChangePasswordAsync(userId, request);
        return result;
    }
}