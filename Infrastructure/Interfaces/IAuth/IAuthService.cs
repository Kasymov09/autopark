using Domain.Dtos.Auth;
using Domain.DTOs.Auth;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces.IAuth;

public interface IAuthService
{
    Task<Result<string>> RegistrationAsync(RegisterRequestDto dto);
    Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto dto);
    Task<Result<string>> ChangePasswordAsync(int userId, ChangePasswordDto dto);

}