namespace Domain.Dtos.Car;

public class CreateCarDto
{
    public string Model { get; set; } = null!;
    public string Manufacturer { get; set; } = null!;
    public int Year { get; set; }
    public decimal PricePerDay { get; set; }
}