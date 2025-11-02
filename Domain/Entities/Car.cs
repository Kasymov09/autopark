using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Car
{
    public int Id { get; set; }
    [Required]
    public string Model { get; set; } = null!;
    [Required]
    public string Manufacturer { get; set; } = null!;
    [Required]
    public int Year { get; set; }
    [Required]
    public decimal PricePerDay { get; set; }
    
    public List<Rental> Rentals { get; set; } = new();
}