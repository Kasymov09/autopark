namespace Domain.Dtos.Auth;

public class LoginResponseDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
    public bool IsBlocked { get; set; }
    public string Token { get; set; } = null!;
}