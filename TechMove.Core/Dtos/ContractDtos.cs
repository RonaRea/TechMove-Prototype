using System.ComponentModel.DataAnnotations;
using TechMove.Web.Models;

namespace TechMove.Core.Dtos;

public record ContractDto(
    int Id,
    int ClientId,
    string? ClientName,
    DateTime StartDate,
    DateTime EndDate,
    ContractStatus Status,
    string ServiceLevel,
    string? SignedAgreementFileName,
    bool HasSignedAgreement);

public class ContractFilterRequest
{
    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public ContractStatus? Status { get; set; }
}

public class CreateContractRequest
{
    [Required]
    public int ClientId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public ContractStatus Status { get; set; } = ContractStatus.Draft;

    [Required, StringLength(80)]
    public string ServiceLevel { get; set; } = string.Empty;
}

public class UpdateContractStatusRequest
{
    [Required]
    public ContractStatus Status { get; set; }
}
