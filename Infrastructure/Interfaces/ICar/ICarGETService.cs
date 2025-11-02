using Domain.Dtos.Car;
using Domain.Filters;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces.ICar;

public interface ICarGetService
{
    Task<Result<List<GetCarDto>>> GetAllCars(CarFilter filter);
    Task<Result<GetCarDto>> GetCarById(int id);
}