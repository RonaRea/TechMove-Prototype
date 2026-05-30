using Microsoft.EntityFrameworkCore;
using TechMove.Core.Dtos;
using TechMove.Web.Data;
using TechMove.Web.Models;

namespace TechMove.Core.Application;

public interface IClientApplicationService
{
    Task<IReadOnlyList<ClientDto>> GetClientsAsync(CancellationToken cancellationToken = default);

    Task<ClientDto> CreateClientAsync(CreateClientRequest request, CancellationToken cancellationToken = default);
}

public class ClientApplicationService(TechMoveDbContext context) : IClientApplicationService
{
    public async Task<IReadOnlyList<ClientDto>> GetClientsAsync(CancellationToken cancellationToken = default)
    {
        return await context.Clients
            .OrderBy(client => client.Name)
            .Select(client => new ClientDto(client.Id, client.Name, client.ContactDetails, client.Region))
            .ToListAsync(cancellationToken);
    }

    public async Task<ClientDto> CreateClientAsync(CreateClientRequest request, CancellationToken cancellationToken = default)
    {
        var client = new Client
        {
            Name = request.Name,
            ContactDetails = request.ContactDetails,
            Region = request.Region
        };

        context.Clients.Add(client);
        await context.SaveChangesAsync(cancellationToken);

        return new ClientDto(client.Id, client.Name, client.ContactDetails, client.Region);
    }
}