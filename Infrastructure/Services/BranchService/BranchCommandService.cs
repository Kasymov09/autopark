using Domain.Dtos.Branch;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces.IBranch;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.BranchService;

public class BranchCommandService(DataContext context) : IBranchPostService
{
    public async Task<Result<GetBranchDto>> CreateBranch(CreateBranchDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<GetBranchDto>.Fail("Name is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(request.Location))
            return Result<GetBranchDto>.Fail("Location is required", ErrorType.Validation);

        var branch = new Branch
        {
            Name = request.Name,
            Location = request.Location
        };

        await context.Branches.AddAsync(branch);
        await context.SaveChangesAsync();

        return Result<GetBranchDto>.Ok(new GetBranchDto { Id = branch.Id });
    }

    public async Task<Result<GetBranchDto>> UpdateBranch(int id, UpdateBranchDto request)
    {
        var branch = await context.Branches.FindAsync(id);
        if (branch == null)
            return Result<GetBranchDto>.Fail("Branch not found", ErrorType.NotFound);

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<GetBranchDto>.Fail("Name is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(request.Location))
            return Result<GetBranchDto>.Fail("Location is required", ErrorType.Validation);

        branch.Name = request.Name;
        branch.Location = request.Location;

        await context.SaveChangesAsync();

        return Result<GetBranchDto>.Ok(new GetBranchDto { Id = branch.Id });
    }

    public async Task<Result<string>> DeleteBranch(int id)
    {
        var branch = await context.Branches.FindAsync(id);
        if (branch == null)
            return Result<string>.Fail("Branch not found", ErrorType.NotFound);

        context.Branches.Remove(branch);
        await context.SaveChangesAsync();

        return Result<string>.Ok(null, "Branch deleted");
    }
}
