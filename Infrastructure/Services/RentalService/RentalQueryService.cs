using Domain.Dtos.Rental;
using Domain.Filters;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces.IRental;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.RentalService;

public class RentalQueryService(DataContext context) : IRentalGetService
{
    public async Task<Result<List<GetRentalDto>>> GetAllRentals(RentalFilter filter)
    {
        var query = context.Rentals.AsQueryable();

        if (filter.CarId.HasValue)
            query = query.Where(r => r.CarId == filter.CarId.Value);

        if (filter.CustomerId.HasValue)
            query = query.Where(r => r.CustomerId == filter.CustomerId.Value);

        if (filter.BranchId.HasValue)
            query = query.Where(r => r.BranchId == filter.BranchId.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(r => r.StartDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(r => r.EndDate <= filter.ToDate.Value);

        if (filter.MinTotalCost.HasValue)
            query = query.Where(r => r.TotalCost >= filter.MinTotalCost.Value);

        if (filter.MaxTotalCost.HasValue)
            query = query.Where(r => r.TotalCost <= filter.MaxTotalCost.Value);

        var rentals = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(r => new GetRentalDto { Id = r.Id })
            .ToListAsync();

        return Result<List<GetRentalDto>>.Ok(rentals);
    }

    public async Task<Result<GetRentalDto>> GetRentalById(int id)
    {
        var rental = await context.Rentals.FindAsync(id);
        if (rental == null)
            return Result<GetRentalDto>.Fail("Rental not found", ErrorType.NotFound);

        var dto = new GetRentalDto { Id = rental.Id };
        return Result<GetRentalDto>.Ok(dto);
    }
}