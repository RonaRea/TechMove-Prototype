namespace TechMove.Web.Services.Observers;

public interface IContractEventPublisher
{
    Task PublishAsync(ContractEvent contractEvent, CancellationToken cancellationToken = default);
}

public class ContractEventPublisher(IEnumerable<IContractObserver> observers) : IContractEventPublisher
{
    public async Task PublishAsync(ContractEvent contractEvent, CancellationToken cancellationToken = default)
    {
        foreach (var observer in observers)
        {
            await observer.OnContractEventAsync(contractEvent, cancellationToken);
        }
    }
}
