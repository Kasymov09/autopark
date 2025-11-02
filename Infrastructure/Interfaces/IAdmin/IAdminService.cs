using Domain.Dtos.User;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces.IAdmin;

public interface IAdminService
{
    Task<Result<List<GetUserDto>>> GetAllUsers();
    Task<Result<GetUserDto>> GetUserById(int id);
    Task<Result<GetUserDto>> UpdateUser(int id, UpdateUserDto dto);
    Task<Result<string>> DeleteUser(int id);
}