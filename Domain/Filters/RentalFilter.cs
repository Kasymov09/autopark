namespace Domain.Filters;

public class RentalFilter
{
    public int? CarId { get; set; }
    public int? CustomerId { get; set; }
    public int? BranchId { get; set; }

    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public decimal? MinTotalCost { get; set; }
    public decimal? MaxTotalCost { get; set; }

    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}