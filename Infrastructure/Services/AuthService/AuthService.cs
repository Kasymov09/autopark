using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Domain.Dtos.Auth;
using Domain.DTOs.Auth;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces.IAuth;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services.AuthService;

public class AuthService(
    DataContext context,
    IHttpContextAccessor httpContextAccessor,
    IConfiguration configuration) : IAuthService
{
    public async Task<Result<string>> RegistrationAsync(RegisterRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            return Result<string>.Fail("Full name is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(dto.Phone))
            return Result<string>.Fail("Phone is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(dto.Email))
            return Result<string>.Fail("Email is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(dto.Password))
            return Result<string>.Fail("Password is required", ErrorType.Validation);

        if (dto.Password.Length < 6)
            return Result<string>.Fail("Password too short", ErrorType.Validation);

        if (dto.Password != dto.ConfirmPassword)
            return Result<string>.Fail("Passwords do not match", ErrorType.Validation);

        if (await context.Users.AnyAsync(u => u.PhoneNumber == dto.Phone))
            return Result<string>.Fail("Phone already exists", ErrorType.Conflict);

        if (await context.Users.AnyAsync(u => u.Email == dto.Email))
            return Result<string>.Fail("Email already exists", ErrorType.Conflict);

        var user = new User
        {
            FullName = dto.FullName,
            PhoneNumber = dto.Phone,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = await context.Users.AnyAsync() ? "User" : "Admin",
            IsBlocked = false
        };

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        return Result<string>.Ok(null, "User registered successfully");
    }

    public async Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto dto)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.FullName == dto.FullName);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Result<LoginResponseDto>.Fail("Full name or password incorrect", ErrorType.UnAuthorized);

        if (user.IsBlocked)
            return Result<LoginResponseDto>.Fail("Your account is blocked", ErrorType.UnAuthorized);

        var token = GenerateJwtToken(user);

        httpContextAccessor.HttpContext?.Response.Cookies.Append("access_token", token, new CookieOptions
        {
            HttpOnly = true
        });

        return Result<LoginResponseDto>.Ok(new LoginResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Phone = user.PhoneNumber,
            Email = user.Email,
            Role = user.Role,
            IsBlocked = user.IsBlocked,
            Token = token
        });
    }

    public async Task<Result<string>> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var userIdClaim = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int currentUserId) || currentUserId != userId)
            return Result<string>.Fail("Unauthorized", ErrorType.UnAuthorized);

        var user = await context.Users.FindAsync(userId);
        if (user == null)
            return Result<string>.Fail("User not found", ErrorType.NotFound);

        if (user.IsBlocked)
            return Result<string>.Fail("Your account is blocked", ErrorType.UnAuthorized);

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            return Result<string>.Fail("Current password is incorrect", ErrorType.UnAuthorized);

        if (string.IsNullOrWhiteSpace(dto.NewPassword))
            return Result<string>.Fail("New password is required", ErrorType.Validation);

        if (dto.NewPassword.Length < 6)
            return Result<string>.Fail("New password too short", ErrorType.Validation);

        if (dto.NewPassword != dto.ConfirmNewPassword)
            return Result<string>.Fail("New password does not match confirmation", ErrorType.Validation);

        if (dto.NewPassword == dto.CurrentPassword)
            return Result<string>.Fail("New password must be different from current", ErrorType.NoChange);

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await context.SaveChangesAsync();

        return Result<string>.Ok(null, "Password changed successfully");
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.MobilePhone, user.PhoneNumber ?? ""),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
