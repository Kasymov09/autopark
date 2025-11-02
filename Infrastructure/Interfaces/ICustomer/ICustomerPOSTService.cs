using Domain.Dtos.Customer;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces.ICustomer;

public interface ICustomerPostService
{
    Task<Result<GetCustomerDto>> CreateCustomer(CreateCustomerDto request);
    Task<Result<GetCustomerDto>> UpdateCustomer(int id, UpdateCustomerDto request);
    Task<Result<string>> DeleteCustomer(int id);
}