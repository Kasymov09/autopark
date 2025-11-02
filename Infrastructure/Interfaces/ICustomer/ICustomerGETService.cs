using Domain.Dtos.Customer;
using Domain.Filters;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces.ICustomer;

public interface ICustomerGetService
{
    Task<Result<List<GetCustomerDto>>> GetAllCustomers(CustomerFilter filter);
    Task<Result<GetCustomerDto>> GetCustomerById(int id);
}