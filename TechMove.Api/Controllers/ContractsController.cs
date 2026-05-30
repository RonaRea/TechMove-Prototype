using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechMove.Core.Application;
using TechMove.Core.Dtos;

namespace TechMove.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ContractsController(IContractApplicationService contractService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContractDto>>> GetContracts([FromQuery] ContractFilterRequest filter)
    {
        return Ok(await contractService.GetContractsAsync(filter));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ContractDto>> GetContract(int id)
    {
        var contract = await contractService.GetContractAsync(id);

        return contract is null ? NotFound() : Ok(contract);
    }

    [HttpPost]
    [RequestSizeLimit(10_000_000)]
    public async Task<ActionResult<ContractDto>> CreateContract([FromForm] CreateContractRequest request, IFormFile? signedAgreement)
    {
        var contract = await contractService.CreateContractAsync(request, signedAgreement);
        return CreatedAtAction(nameof(GetContract), new { id = contract.Id }, ToDto(contract));
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<ContractDto>> UpdateStatus(int id, UpdateContractStatusRequest request)
    {
        var contract = await contractService.UpdateStatusAsync(id, request);

        return contract is null ? NotFound() : Ok(contract);
    }

    [HttpGet("{id:int}/agreement")]
    public async Task<IActionResult> DownloadAgreement(int id)
    {
        var agreement = await contractService.GetAgreementAsync(id);
        if (agreement is null)
        {
            return NotFound();
        }

        return PhysicalFile(agreement.FilePath, "application/pdf", agreement.DownloadFileName);
    }

    private static ContractDto ToDto(ContractDto contract)
    {
        return contract;
    }
}
