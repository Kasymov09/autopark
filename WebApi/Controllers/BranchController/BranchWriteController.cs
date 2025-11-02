using Domain.Dtos.Branch;
using Infrastructure.ApiResponse;
using Infrastructure.Interfaces.IBranch;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.BranchController;

[ApiController]
[Route("api/[controller]")]
public class BranchWriteController(IBranchPostService branchPostService)
{
    [HttpPost]
    public async Task<Result<GetBranchDto>> Create(CreateBranchDto request)
    {
        var result = await branchPostService.CreateBranch(request);
        return result;
    }

    [HttpPut("{id:int}")]
    public async Task<Result<GetBranchDto>> Update(int id, UpdateBranchDto request)
    {
        var result = await branchPostService.UpdateBranch(id, request);
        return result;
    }

    [HttpDelete("{id:int}")]
    public async Task<Result<string>> Delete(int id)
    {
        var result = await branchPostService.DeleteBranch(id);
        return result;
    }
}