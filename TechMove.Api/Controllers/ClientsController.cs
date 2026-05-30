using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechMove.Core.Application;
using TechMove.Core.Dtos;

namespace TechMove.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ClientsController(IClientApplicationService clientService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
    {
        return Ok(await clientService.GetClientsAsync());
    }

    [HttpPost]
    public async Task<ActionResult<ClientDto>> CreateClient(CreateClientRequest request)
    {
        var response = await clientService.CreateClientAsync(request);
        return CreatedAtAction(nameof(GetClients), new { id = response.Id }, response);
    }
}
