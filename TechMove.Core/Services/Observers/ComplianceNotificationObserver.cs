using Microsoft.Extensions.Logging;
using TechMove.Web.Models;

namespace TechMove.Web.Services.Observers;

public class ComplianceNotificationObserver(ILogger<ComplianceNotificationObserver> logger) : IContractObserver
{
    public Task OnContractEventAsync(ContractEvent contractEvent, CancellationToken cancellationToken = default)
    {
        if (contractEvent.Contract.Status is ContractStatus.Expired or ContractStatus.OnHold)
        {
            logger.LogWarning(
                "Compliance notification: contract {ContractId} is {Status}.",
                contractEvent.Contract.Id,
                contractEvent.Contract.Status);
        }

        return Task.CompletedTask;
    }
}
