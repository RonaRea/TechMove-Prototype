using Microsoft.Extensions.Logging;

namespace TechMove.Web.Services.Observers;

public class AuditLogContractObserver(ILogger<AuditLogContractObserver> logger) : IContractObserver
{
    public Task OnContractEventAsync(ContractEvent contractEvent, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Audit event {EventType} for contract {ContractId} with status {Status} at {OccurredAtUtc}.",
            contractEvent.EventType,
            contractEvent.Contract.Id,
            contractEvent.Contract.Status,
            contractEvent.OccurredAtUtc);

        return Task.CompletedTask;
    }
}
