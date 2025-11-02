using Domain.Dtos.Rental;
using Infrastructure.ApiResponse;
using Infrastructure.Interfaces.IRental;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.RentalController;

[ApiController]
[Route("api/[controller]")]
public class RentalWriteController(IRentalPostService rentalPostService)
{
    [HttpPost]
    public async Task<Result<GetRentalDto>> Create(CreateRentalDto request)
    {
        var result = await rentalPostService.CreateRental(request);
        return result;
    }

    [HttpPut("{id:int}")]
    public async Task<Result<GetRentalDto>> Update(int id, UpdateRentalDto request)
    {
        var result = await rentalPostService.UpdateRental(id, request);
        return result;
    }

    [HttpDelete("{id:int}")]
    public async Task<Result<string>> Delete(int id)
    {
        var result = await rentalPostService.DeleteRental(id);
        return result;
    }
}