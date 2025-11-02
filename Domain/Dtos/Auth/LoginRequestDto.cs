namespace Domain.Dtos.Auth;

public class LoginRequestDto
{
    public string FullName { get; set; } = string.Empty;
    public string Password { get; set; }  = string.Empty;
}