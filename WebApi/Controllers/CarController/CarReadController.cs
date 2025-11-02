using Domain.Dtos.Car;
using Domain.Filters;
using Infrastructure.ApiResponse;
using Infrastructure.Interfaces.ICar;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.CarController;

[ApiController]
[Route("api/[controller]")]
public class CarReadController(ICarGetService carGetService)
{
    [HttpGet]
    public async Task<Result<List<GetCarDto>>> GetAll([FromQuery] CarFilter filter)
    {
        var result = await carGetService.GetAllCars(filter);
        return result;
    }

    [HttpGet("{id:int}")]
    public async Task<Result<GetCarDto>> Get(int id)
    {
        var result = await carGetService.GetCarById(id);
        return result;
    }
}