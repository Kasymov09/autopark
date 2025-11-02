using Domain.Dtos.Car;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces.ICar;

public interface ICarPostService
{
    Task<Result<GetCarDto>> CreateCar(CreateCarDto request);
    Task<Result<GetCarDto>> UpdateCar(int id, UpdateCarDto request);
    Task<Result<string>> DeleteCar(int id);
}