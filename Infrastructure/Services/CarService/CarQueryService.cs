using Domain.Dtos.Car;
using Domain.Filters;
using Domain.Enums;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces.ICar;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.CarService;

public class CarQueryService(DataContext context) : ICarGetService
{
    public async Task<Result<List<GetCarDto>>> GetAllCars(CarFilter filter)
    {
        var query = context.Cars.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Model))
            query = query.Where(c => c.Model.ToLower().Contains(filter.Model.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.Manufacturer))
            query = query.Where(c => c.Manufacturer.ToLower().Contains(filter.Manufacturer.ToLower()));

        if (filter.FromYear.HasValue)
            query = query.Where(c => c.Year >= filter.FromYear.Value);

        if (filter.ToYear.HasValue)
            query = query.Where(c => c.Year <= filter.ToYear.Value);

        if (filter.MinPricePerDay.HasValue)
            query = query.Where(c => c.PricePerDay >= filter.MinPricePerDay.Value);

        if (filter.MaxPricePerDay.HasValue)
            query = query.Where(c => c.PricePerDay <= filter.MaxPricePerDay.Value);

        var cars = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(c => new GetCarDto { Id = c.Id })
            .ToListAsync();

        return Result<List<GetCarDto>>.Ok(cars);
    }

    public async Task<Result<GetCarDto>> GetCarById(int id)
    {
        var car = await context.Cars.FindAsync(id);
        if (car == null)
            return Result<GetCarDto>.Fail("Car not found", ErrorType.NotFound);

        var dto = new GetCarDto { Id = car.Id };
        return Result<GetCarDto>.Ok(dto);
    }
}