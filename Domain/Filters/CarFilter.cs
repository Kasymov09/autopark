namespace Domain.Filters;

public class CarFilter
{
    public string? Model { get; set; }
    public string? Manufacturer { get; set; }
    public int? FromYear { get; set; }
    public int? ToYear { get; set; }
    public decimal? MinPricePerDay { get; set; }
    public decimal? MaxPricePerDay { get; set; }

    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}