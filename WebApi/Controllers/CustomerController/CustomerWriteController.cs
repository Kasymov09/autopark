using Domain.Dtos.Customer;
using Infrastructure.ApiResponse;
using Infrastructure.Interfaces.ICustomer;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.CustomerController;

[ApiController]
[Route("api/[controller]")]
public class CustomerWriteController(ICustomerPostService customerPostService)
{
    [HttpPost]
    public async Task<Result<GetCustomerDto>> Create(CreateCustomerDto request)
    {
        var result = await customerPostService.CreateCustomer(request);
        return result;
    }

    [HttpPut("{id:int}")]
    public async Task<Result<GetCustomerDto>> Update(int id, UpdateCustomerDto request)
    {
        var result = await customerPostService.UpdateCustomer(id, request);
        return result;
    }

    [HttpDelete("{id:int}")]
    public async Task<Result<string>> Delete(int id)
    {
        var result = await customerPostService.DeleteCustomer(id);
        return result;
    }
}