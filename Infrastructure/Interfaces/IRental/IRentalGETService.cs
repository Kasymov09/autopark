using Domain.Dtos.Rental;
using Domain.Filters;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces.IRental;

public interface IRentalGetService
{
    Task<Result<List<GetRentalDto>>> GetAllRentals(RentalFilter filter);
    Task<Result<GetRentalDto>> GetRentalById(int id);
}