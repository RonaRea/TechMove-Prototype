using TechMove.Web.Models;

namespace TechMove.Web.Services.ContractStates;

public interface IContractState
{
    ContractStatus Status { get; }

    bool CanCreateServiceRequest { get; }

    string ServiceRequestBlockedReason { get; }
}
