using Domain.Dtos.Branch;
using Domain.Filters;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces.IBranch;

public interface IBranchGetService
{
    Task<Result<List<GetBranchDto>>> GetAllBranches(BranchFilter filter);
    Task<Result<GetBranchDto>> GetBranchById(int id);
}