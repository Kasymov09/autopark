using Domain.Dtos.Customer;
using Domain.Filters;
using Infrastructure.ApiResponse;
using Infrastructure.Interfaces.ICustomer;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.CustomerController;

[ApiController]
[Route("api/[controller]")]
public class CustomerReadController(ICustomerGetService customerGetService)
{
    [HttpGet]
    public async Task<Result<List<GetCustomerDto>>> GetAll([FromQuery] CustomerFilter filter)
    {
        var result = await customerGetService.GetAllCustomers(filter);
        return result;
    }

    [HttpGet("{id:int}")]
    public async Task<Result<GetCustomerDto>> Get(int id)
    {
        var result = await customerGetService.GetCustomerById(id);
        return result;
    }
}