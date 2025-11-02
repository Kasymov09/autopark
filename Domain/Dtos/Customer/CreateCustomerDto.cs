namespace Domain.Dtos.Customer;

public class CreateCustomerDto
{
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string Email { get; set; } = null!;
}