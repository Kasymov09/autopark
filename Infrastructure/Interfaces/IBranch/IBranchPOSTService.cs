using Domain.Dtos.Branch;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces.IBranch;

public interface IBranchPostService
{
    Task<Result<GetBranchDto>> CreateBranch(CreateBranchDto request);
    Task<Result<GetBranchDto>> UpdateBranch(int id, UpdateBranchDto request);
    Task<Result<string>> DeleteBranch(int id);
}