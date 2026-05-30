using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechMove.Core.Application;
using TechMove.Core.Dtos;

namespace TechMove.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/service-requests")]
public class ServiceRequestsController(IServiceRequestApplicationService serviceRequestService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceRequestDto>>> GetServiceRequests()
    {
        return Ok(await serviceRequestService.GetServiceRequestsAsync());
    }

    [HttpPost]
    public async Task<ActionResult<ServiceRequestDto>> CreateServiceRequest(CreateServiceRequestRequest request)
    {
        try
        {
            var serviceRequest = await serviceRequestService.CreateServiceRequestAsync(request);
            return CreatedAtAction(nameof(GetServiceRequests), new { id = serviceRequest.Id }, serviceRequest);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("exchange-rate")]
    public async Task<ActionResult<ExchangeRateDto>> GetExchangeRate()
    {
        var rate = await serviceRequestService.GetUsdToZarRateAsync();
        return Ok(new ExchangeRateDto(rate));
    }
}
