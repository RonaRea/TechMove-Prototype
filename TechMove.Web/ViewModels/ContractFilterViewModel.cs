using TechMove.Web.Models;

namespace TechMove.Web.ViewModels;

public class ContractFilterViewModel
{
    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public ContractStatus? Status { get; set; }

    public IReadOnlyList<Contract> Contracts { get; set; } = [];
}
