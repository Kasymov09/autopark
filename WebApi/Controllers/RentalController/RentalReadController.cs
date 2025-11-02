using Domain.Dtos.Rental;
using Domain.Filters;
using Infrastructure.ApiResponse;
using Infrastructure.Interfaces.IRental;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.RentalController;

[ApiController]
[Route("api/[controller]")]
public class RentalReadController(IRentalGetService rentalGetService)
{
    [HttpGet]
    public async Task<Result<List<GetRentalDto>>> GetAll([FromQuery] RentalFilter filter)
    {
        var result = await rentalGetService.GetAllRentals(filter);
        return result;
    }

    [HttpGet("{id:int}")]
    public async Task<Result<GetRentalDto>> Get(int id)
    {
        var result = await rentalGetService.GetRentalById(id);
        return result;
    }
}