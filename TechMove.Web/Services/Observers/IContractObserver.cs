namespace TechMove.Web.Services.Observers;

public interface IContractObserver
{
    Task OnContractEventAsync(ContractEvent contractEvent, CancellationToken cancellationToken = default);
}
