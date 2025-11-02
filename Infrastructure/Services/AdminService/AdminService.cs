using Domain.Dtos.User;
using Domain.Enums;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces.IAdmin;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.AdminService;

public class AdminService(DataContext context) : IAdminService
{
    public async Task<Result<List<GetUserDto>>> GetAllUsers()
    {
        var users = await context.Users
            .Select(u => new GetUserDto
            {
                Id = u.Id,
                FullName = u.FullName,
                PhoneNumber = u.PhoneNumber,
                Email = u.Email,
                Role = u.Role,
                IsBlocked = u.IsBlocked
            }).ToListAsync();

        return Result<List<GetUserDto>>.Ok(users);
    }

    public async Task<Result<GetUserDto>> GetUserById(int id)
    {
        var user = await context.Users.FindAsync(id);
        if (user == null)
            return Result<GetUserDto>.Fail("User not found", ErrorType.NotFound);

        var dto = new GetUserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Email = user.Email,
            Role = user.Role,
            IsBlocked = user.IsBlocked
        };

        return Result<GetUserDto>.Ok(dto);
    }

    public async Task<Result<GetUserDto>> UpdateUser(int id, UpdateUserDto dto)
    {
        var user = await context.Users.FindAsync(id);
        if (user == null)
            return Result<GetUserDto>.Fail("User not found", ErrorType.NotFound);

        user.FullName = dto.FullName;
        user.PhoneNumber = dto.PhoneNumber;
        user.Email = dto.Email;
        user.Role = dto.Role;
        user.IsBlocked = dto.IsBlocked;

        await context.SaveChangesAsync();

        var resultDto = new GetUserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Email = user.Email,
            Role = user.Role,
            IsBlocked = user.IsBlocked
        };

        return Result<GetUserDto>.Ok(resultDto);
    }

    public async Task<Result<string>> DeleteUser(int id)
    {
        var user = await context.Users.FindAsync(id);
        if (user == null)
            return Result<string>.Fail("User not found", ErrorType.NotFound);

        context.Users.Remove(user);
        await context.SaveChangesAsync();

        return Result<string>.Ok(null, "User deleted");
    }
}
