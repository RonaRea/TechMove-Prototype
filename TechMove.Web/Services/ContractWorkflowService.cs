using TechMove.Web.Models;

namespace TechMove.Web.Services;

public interface IContractWorkflowService
{
    void EnsureServiceRequestCanBeCreated(Contract contract);
}

public class ContractWorkflowService : IContractWorkflowService
{
    public void EnsureServiceRequestCanBeCreated(Contract contract)
    {
        if (contract.Status is ContractStatus.Expired or ContractStatus.OnHold)
        {
            throw new InvalidOperationException("A service request cannot be created for an expired or on-hold contract.");
        }
    }
}
