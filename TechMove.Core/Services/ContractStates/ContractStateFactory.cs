using TechMove.Web.Models;

namespace TechMove.Web.Services.ContractStates;

public interface IContractStateFactory
{
    IContractState Create(ContractStatus status);
}

public class ContractStateFactory(IEnumerable<IContractState> states) : IContractStateFactory
{
    public IContractState Create(ContractStatus status)
    {
        return states.Single(state => state.Status == status);
    }
}
