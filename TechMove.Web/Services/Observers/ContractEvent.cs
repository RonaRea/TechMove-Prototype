using TechMove.Web.Models;

namespace TechMove.Web.Services.Observers;

public record ContractEvent(string EventType, Contract Contract, DateTime OccurredAtUtc);
