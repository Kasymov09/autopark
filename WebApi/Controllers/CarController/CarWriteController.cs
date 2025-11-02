using Domain.Dtos.Car;
using Infrastructure.ApiResponse;
using Infrastructure.Interfaces.ICar;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.CarController;

[ApiController]
[Route("api/[controller]")]
public class CarWriteController(ICarPostService carPostService)
{
    [HttpPost]
    public async Task<Result<GetCarDto>> Create(CreateCarDto request)
    {
        var result = await carPostService.CreateCar(request);
        return result;
    }

    [HttpPut("{id:int}")]
    public async Task<Result<GetCarDto>> Update(int id, UpdateCarDto request)
    {
        var result = await carPostService.UpdateCar(id, request);
        return result;
    }

    [HttpDelete("{id:int}")]
    public async Task<Result<string>> Delete(int id)
    {
        var result = await carPostService.DeleteCar(id);
        return result;
    }
}