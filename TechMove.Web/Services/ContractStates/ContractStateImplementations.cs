using TechMove.Web.Models;

namespace TechMove.Web.Services.ContractStates;

public class DraftContractState : IContractState
{
    public ContractStatus Status => ContractStatus.Draft;
    public bool CanCreateServiceRequest => true;
    public string ServiceRequestBlockedReason => string.Empty;
}

public class ActiveContractState : IContractState
{
    public ContractStatus Status => ContractStatus.Active;
    public bool CanCreateServiceRequest => true;
    public string ServiceRequestBlockedReason => string.Empty;
}

public class ExpiredContractState : IContractState
{
    public ContractStatus Status => ContractStatus.Expired;
    public bool CanCreateServiceRequest => false;
    public string ServiceRequestBlockedReason => "A service request cannot be created for an expired contract.";
}

public class OnHoldContractState : IContractState
{
    public ContractStatus Status => ContractStatus.OnHold;
    public bool CanCreateServiceRequest => false;
    public string ServiceRequestBlockedReason => "A service request cannot be created for an on-hold contract.";
}
