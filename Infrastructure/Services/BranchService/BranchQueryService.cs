using Domain.Dtos.Branch;
using Domain.Filters;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces.IBranch;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.BranchService;

public class BranchQueryService(DataContext context) : IBranchGetService
{
    public async Task<Result<List<GetBranchDto>>> GetAllBranches(BranchFilter filter)
    {
        var query = context.Branches.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
            query = query.Where(b => b.Name.ToLower().Contains(filter.Name.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.Location))
            query = query.Where(b => b.Location.ToLower().Contains(filter.Location.ToLower()));

        var branches = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(b => new GetBranchDto { Id = b.Id })
            .ToListAsync();

        return Result<List<GetBranchDto>>.Ok(branches);
    }

    public async Task<Result<GetBranchDto>> GetBranchById(int id)
    {
        var branch = await context.Branches.FindAsync(id);
        if (branch == null)
            return Result<GetBranchDto>.Fail("Branch not found", ErrorType.NotFound);

        var dto = new GetBranchDto { Id = branch.Id };
        return Result<GetBranchDto>.Ok(dto);
    }
}