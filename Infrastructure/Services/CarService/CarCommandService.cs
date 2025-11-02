using Domain.Dtos.Car;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces.ICar;

namespace Infrastructure.Services.CarService;

public class CarCommandService(DataContext context) : ICarPostService
{
    public async Task<Result<GetCarDto>> CreateCar(CreateCarDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Model))
            return Result<GetCarDto>.Fail("Model is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(request.Manufacturer))
            return Result<GetCarDto>.Fail("Manufacturer is required", ErrorType.Validation);

        if (request.Year <= 0)
            return Result<GetCarDto>.Fail("Year must be positive", ErrorType.Validation);

        if (request.PricePerDay <= 0)
            return Result<GetCarDto>.Fail("Price per day must be positive", ErrorType.Validation);

        var car = new Car
        {
            Model = request.Model,
            Manufacturer = request.Manufacturer,
            Year = request.Year,
            PricePerDay = request.PricePerDay
        };

        await context.Cars.AddAsync(car);
        await context.SaveChangesAsync();

        return Result<GetCarDto>.Ok(new GetCarDto { Id = car.Id });
    }

    public async Task<Result<GetCarDto>> UpdateCar(int id, UpdateCarDto request)
    {
        var car = await context.Cars.FindAsync(id);
        if (car == null)
            return Result<GetCarDto>.Fail("Car not found", ErrorType.NotFound);

        if (string.IsNullOrWhiteSpace(request.Model))
            return Result<GetCarDto>.Fail("Model is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(request.Manufacturer))
            return Result<GetCarDto>.Fail("Manufacturer is required", ErrorType.Validation);

        if (request.Year <= 0)
            return Result<GetCarDto>.Fail("Year must be positive", ErrorType.Validation);

        if (request.PricePerDay <= 0)
            return Result<GetCarDto>.Fail("Price per day must be positive", ErrorType.Validation);

        car.Model = request.Model;
        car.Manufacturer = request.Manufacturer;
        car.Year = request.Year;
        car.PricePerDay = request.PricePerDay;

        await context.SaveChangesAsync();

        return Result<GetCarDto>.Ok(new GetCarDto { Id = car.Id });
    }

    public async Task<Result<string>> DeleteCar(int id)
    {
        var car = await context.Cars.FindAsync(id);
        if (car == null)
            return Result<string>.Fail("Car not found", ErrorType.NotFound);

        context.Cars.Remove(car);
        await context.SaveChangesAsync();

        return Result<string>.Ok(null, "Car deleted");
    }
}
