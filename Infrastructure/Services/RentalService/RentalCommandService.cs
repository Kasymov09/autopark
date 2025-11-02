using Domain.Dtos.Rental;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces.IRental;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.RentalService;

public class RentalCommandService(DataContext context) : IRentalPostService
{
    public async Task<Result<GetRentalDto>> CreateRental(CreateRentalDto request)
    {
        if (request.CarId <= 0)
            return Result<GetRentalDto>.Fail("CarId is required", ErrorType.Validation);

        if (request.CustomerId <= 0)
            return Result<GetRentalDto>.Fail("CustomerId is required", ErrorType.Validation);

        if (request.BranchId <= 0)
            return Result<GetRentalDto>.Fail("BranchId is required", ErrorType.Validation);

        if (request.StartDate >= request.EndDate)
            return Result<GetRentalDto>.Fail("StartDate must be before EndDate", ErrorType.Validation);

        var car = await context.Cars.FindAsync(request.CarId);
        if (car == null)
            return Result<GetRentalDto>.Fail("Car not found", ErrorType.NotFound);

        var days = (request.EndDate - request.StartDate).Days;
        if (days <= 0)
            return Result<GetRentalDto>.Fail("Rental duration must be at least one day", ErrorType.Validation);

        var totalCost = car.PricePerDay * days;

        bool isBusy = await context.Rentals.AnyAsync(r =>
            r.CarId == request.CarId &&
            r.EndDate > request.StartDate &&
            r.StartDate < request.EndDate);

        if (isBusy)
            return Result<GetRentalDto>.Fail("Car is already rented in this period", ErrorType.Conflict);

        var rental = new Rental
        {
            CarId = request.CarId,
            CustomerId = request.CustomerId,
            BranchId = request.BranchId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalCost = totalCost
        };

        await context.Rentals.AddAsync(rental);
        await context.SaveChangesAsync();

        return Result<GetRentalDto>.Ok(new GetRentalDto { Id = rental.Id });
    }


    public async Task<Result<GetRentalDto>> UpdateRental(int id, UpdateRentalDto request)
    {
        var rental = await context.Rentals.FindAsync(id);
        if (rental == null)
            return Result<GetRentalDto>.Fail("Rental not found", ErrorType.NotFound);

        if (request.CarId <= 0)
            return Result<GetRentalDto>.Fail("CarId is required", ErrorType.Validation);

        if (request.CustomerId <= 0)
            return Result<GetRentalDto>.Fail("CustomerId is required", ErrorType.Validation);

        if (request.BranchId <= 0)
            return Result<GetRentalDto>.Fail("BranchId is required", ErrorType.Validation);

        if (request.StartDate >= request.EndDate)
            return Result<GetRentalDto>.Fail("StartDate must be before EndDate", ErrorType.Validation);

        var car = await context.Cars.FindAsync(request.CarId);
        if (car == null)
            return Result<GetRentalDto>.Fail("Car not found", ErrorType.NotFound);

        var days = (request.EndDate - request.StartDate).Days;
        if (days <= 0)
            return Result<GetRentalDto>.Fail("Rental duration must be at least one day", ErrorType.Validation);

        var totalCost = car.PricePerDay * days;

        rental.CarId = request.CarId;
        rental.CustomerId = request.CustomerId;
        rental.BranchId = request.BranchId;
        rental.StartDate = request.StartDate;
        rental.EndDate = request.EndDate;
        rental.TotalCost = totalCost;

        await context.SaveChangesAsync();

        return Result<GetRentalDto>.Ok(new GetRentalDto { Id = rental.Id });
    }


    public async Task<Result<string>> DeleteRental(int id)
    {
        var rental = await context.Rentals.FindAsync(id);
        if (rental == null)
            return Result<string>.Fail("Rental not found", ErrorType.NotFound);

        context.Rentals.Remove(rental);
        await context.SaveChangesAsync();

        return Result<string>.Ok(null, "Rental deleted");
    }
}
