namespace Domain.Dtos.User;

public class UpdateUserDto
{
    public string FullName { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
    public bool IsBlocked { get; set; }
}