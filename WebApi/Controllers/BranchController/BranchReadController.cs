using Domain.Dtos.Branch;
using Domain.Filters;
using Infrastructure.ApiResponse;
using Infrastructure.Interfaces.IBranch;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.BranchController;

[ApiController]
[Route("api/[controller]")]
public class BranchReadController(IBranchGetService branchGetService)
{
    [HttpGet]
    public async Task<Result<List<GetBranchDto>>> GetAll([FromQuery] BranchFilter filter)
    {
        var result = await branchGetService.GetAllBranches(filter);
        return result;
    }

    [HttpGet("{id:int}")]
    public async Task<Result<GetBranchDto>> Get(int id)
    {
        var result = await branchGetService.GetBranchById(id);
        return result;
    }
}