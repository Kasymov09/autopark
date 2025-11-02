using Domain.Dtos.Rental;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces.IRental;

public interface IRentalPostService
{
    Task<Result<GetRentalDto>> CreateRental(CreateRentalDto request);
    Task<Result<GetRentalDto>> UpdateRental(int id, UpdateRentalDto request);
    Task<Result<string>> DeleteRental(int id);
}