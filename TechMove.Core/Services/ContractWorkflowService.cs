using TechMove.Web.Models;
using TechMove.Web.Services.ContractStates;

namespace TechMove.Web.Services;

public interface IContractWorkflowService
{
    void EnsureServiceRequestCanBeCreated(Contract contract);
}

public class ContractWorkflowService(IContractStateFactory stateFactory) : IContractWorkflowService
{
    public void EnsureServiceRequestCanBeCreated(Contract contract)
    {
        var state = stateFactory.Create(contract.Status);

        if (!state.CanCreateServiceRequest)
        {
            throw new InvalidOperationException(state.ServiceRequestBlockedReason);
        }
    }
}
