using TechMove.Web.Models;
using TechMove.Web.ViewModels;

namespace TechMove.Web.Services.ApiClients;

public interface ITechMoveApiClient
{
    Task<IReadOnlyList<Client>> GetClientsAsync(CancellationToken cancellationToken = default);

    Task CreateClientAsync(Client client, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Contract>> GetContractsAsync(DateTime? startDate, DateTime? endDate, ContractStatus? status, CancellationToken cancellationToken = default);

    Task CreateContractAsync(ContractFormViewModel model, CancellationToken cancellationToken = default);

    Task UpdateContractStatusAsync(int contractId, ContractStatus status, CancellationToken cancellationToken = default);

    Task<HttpResponseMessage> DownloadAgreementAsync(int contractId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ServiceRequest>> GetServiceRequestsAsync(CancellationToken cancellationToken = default);

    Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default);

    Task CreateServiceRequestAsync(ServiceRequestFormViewModel model, CancellationToken cancellationToken = default);
}
