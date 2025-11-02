using Domain.Dtos.Customer;
using Domain.Filters;
using Domain.Enums;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces.ICustomer;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.CustomerService;

public class CustomerQueryService(DataContext context) : ICustomerGetService
{
    public async Task<Result<List<GetCustomerDto>>> GetAllCustomers(CustomerFilter filter)
    {
        var query = context.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.FullName))
            query = query.Where(c => c.FullName.ToLower().Contains(filter.FullName.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.Phone))
            query = query.Where(c => c.Phone.ToLower().Contains(filter.Phone.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.Email))
            query = query.Where(c => c.Email.ToLower().Contains(filter.Email.ToLower()));

        var customers = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(c => new GetCustomerDto { Id = c.Id })
            .ToListAsync();

        return Result<List<GetCustomerDto>>.Ok(customers);
    }

    public async Task<Result<GetCustomerDto>> GetCustomerById(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer == null)
            return Result<GetCustomerDto>.Fail("Customer not found", ErrorType.NotFound);

        var dto = new GetCustomerDto { Id = customer.Id };
        return Result<GetCustomerDto>.Ok(dto);
    }
}