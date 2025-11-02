using Domain.Dtos.Customer;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces.ICustomer;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.CustomerService;

public class CustomerCommandService(DataContext context) : ICustomerPostService
{
    public async Task<Result<GetCustomerDto>> CreateCustomer(CreateCustomerDto request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
            return Result<GetCustomerDto>.Fail("Full name is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(request.Phone))
            return Result<GetCustomerDto>.Fail("Phone is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(request.Email))
            return Result<GetCustomerDto>.Fail("Email is required", ErrorType.Validation);

        var exists = await context.Customers.AnyAsync(c => c.Email == request.Email || c.Phone == request.Phone);
        if (exists)
            return Result<GetCustomerDto>.Fail("Customer with same phone or email already exists", ErrorType.Conflict);

        var customer = new Customer
        {
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email
        };

        await context.Customers.AddAsync(customer);
        await context.SaveChangesAsync();

        return Result<GetCustomerDto>.Ok(new GetCustomerDto { Id = customer.Id });
    }

    public async Task<Result<GetCustomerDto>> UpdateCustomer(int id, UpdateCustomerDto request)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer == null)
            return Result<GetCustomerDto>.Fail("Customer not found", ErrorType.NotFound);

        if (string.IsNullOrWhiteSpace(request.FullName))
            return Result<GetCustomerDto>.Fail("Full name is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(request.Phone))
            return Result<GetCustomerDto>.Fail("Phone is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(request.Email))
            return Result<GetCustomerDto>.Fail("Email is required", ErrorType.Validation);

        customer.FullName = request.FullName;
        customer.Phone = request.Phone;
        customer.Email = request.Email;

        await context.SaveChangesAsync();

        return Result<GetCustomerDto>.Ok(new GetCustomerDto { Id = customer.Id });
    }

    public async Task<Result<string>> DeleteCustomer(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer == null)
            return Result<string>.Fail("Customer not found", ErrorType.NotFound);

        context.Customers.Remove(customer);
        await context.SaveChangesAsync();

        return Result<string>.Ok(null, "Customer deleted");
    }
}
