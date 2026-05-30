using System.Globalization;
using System.Net.Http.Json;
using TechMove.Core.Dtos;
using TechMove.Web.Models;
using TechMove.Web.ViewModels;

namespace TechMove.Web.Services.ApiClients;

public class TechMoveApiClient(HttpClient httpClient) : ITechMoveApiClient
{
    public async Task<IReadOnlyList<Client>> GetClientsAsync(CancellationToken cancellationToken = default)
    {
        var clients = await httpClient.GetFromJsonAsync<List<ClientDto>>("api/clients", cancellationToken) ?? [];
        return clients.Select(client => new Client
        {
            Id = client.Id,
            Name = client.Name,
            ContactDetails = client.ContactDetails,
            Region = client.Region
        }).ToList();
    }

    public async Task CreateClientAsync(Client client, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/clients", new CreateClientRequest
        {
            Name = client.Name,
            ContactDetails = client.ContactDetails,
            Region = client.Region
        }, cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<IReadOnlyList<Contract>> GetContractsAsync(DateTime? startDate, DateTime? endDate, ContractStatus? status, CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (startDate.HasValue)
        {
            query.Add($"startDate={Uri.EscapeDataString(startDate.Value.ToString("O", CultureInfo.InvariantCulture))}");
        }

        if (endDate.HasValue)
        {
            query.Add($"endDate={Uri.EscapeDataString(endDate.Value.ToString("O", CultureInfo.InvariantCulture))}");
        }

        if (status.HasValue)
        {
            query.Add($"status={status.Value}");
        }

        var url = query.Count == 0 ? "api/contracts" : $"api/contracts?{string.Join("&", query)}";
        var contracts = await httpClient.GetFromJsonAsync<List<ContractDto>>(url, cancellationToken) ?? [];
        return contracts.Select(ToContract).ToList();
    }

    public async Task CreateContractAsync(ContractFormViewModel model, CancellationToken cancellationToken = default)
    {
        using var content = new MultipartFormDataContent
        {
            { new StringContent(model.ClientId.ToString(CultureInfo.InvariantCulture)), nameof(CreateContractRequest.ClientId) },
            { new StringContent(model.StartDate.ToString("O", CultureInfo.InvariantCulture)), nameof(CreateContractRequest.StartDate) },
            { new StringContent(model.EndDate.ToString("O", CultureInfo.InvariantCulture)), nameof(CreateContractRequest.EndDate) },
            { new StringContent(model.Status.ToString()), nameof(CreateContractRequest.Status) },
            { new StringContent(model.ServiceLevel), nameof(CreateContractRequest.ServiceLevel) }
        };

        if (model.SignedAgreement is not null)
        {
            var streamContent = new StreamContent(model.SignedAgreement.OpenReadStream());
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(model.SignedAgreement.ContentType);
            content.Add(streamContent, "signedAgreement", model.SignedAgreement.FileName);
        }

        var response = await httpClient.PostAsync("api/contracts", content, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task UpdateContractStatusAsync(int contractId, ContractStatus status, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PatchAsJsonAsync($"api/contracts/{contractId}/status", new UpdateContractStatusRequest
        {
            Status = status
        }, cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public Task<HttpResponseMessage> DownloadAgreementAsync(int contractId, CancellationToken cancellationToken = default)
    {
        return httpClient.GetAsync($"api/contracts/{contractId}/agreement", cancellationToken);
    }

    public async Task<IReadOnlyList<ServiceRequest>> GetServiceRequestsAsync(CancellationToken cancellationToken = default)
    {
        var requests = await httpClient.GetFromJsonAsync<List<ServiceRequestDto>>("api/service-requests", cancellationToken) ?? [];
        return requests.Select(request => new ServiceRequest
        {
            Id = request.Id,
            ContractId = request.ContractId,
            Contract = new Contract
            {
                Id = request.ContractId,
                ServiceLevel = request.ContractServiceLevel ?? string.Empty,
                Client = new Client { Name = request.ClientName ?? string.Empty }
            },
            Description = request.Description,
            UsdCost = request.UsdCost,
            ExchangeRate = request.ExchangeRate,
            Cost = request.Cost,
            Status = request.Status
        }).ToList();
    }

    public async Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default)
    {
        var rate = await httpClient.GetFromJsonAsync<ExchangeRateDto>("api/service-requests/exchange-rate", cancellationToken);
        return rate?.UsdToZarRate ?? 0;
    }

    public async Task CreateServiceRequestAsync(ServiceRequestFormViewModel model, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/service-requests", new CreateServiceRequestRequest
        {
            ContractId = model.ContractId,
            Description = model.Description,
            UsdCost = model.UsdCost,
            Status = model.Status
        }, cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static Contract ToContract(ContractDto contract)
    {
        return new Contract
        {
            Id = contract.Id,
            ClientId = contract.ClientId,
            Client = new Client { Id = contract.ClientId, Name = contract.ClientName ?? string.Empty },
            StartDate = contract.StartDate,
            EndDate = contract.EndDate,
            Status = contract.Status,
            ServiceLevel = contract.ServiceLevel,
            SignedAgreementFileName = contract.SignedAgreementFileName,
            SignedAgreementPath = contract.HasSignedAgreement ? "api" : null
        };
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(message) ? response.ReasonPhrase : message);
    }
}
