using System.ComponentModel.DataAnnotations;
using TechMove.Web.Models;

namespace TechMove.Core.Dtos;

public record ServiceRequestDto(
    int Id,
    int ContractId,
    string? ContractServiceLevel,
    string? ClientName,
    string Description,
    decimal UsdCost,
    decimal ExchangeRate,
    decimal Cost,
    ServiceRequestStatus Status);

public class CreateServiceRequestRequest
{
    [Required]
    public int ContractId { get; set; }

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal UsdCost { get; set; }

    [Required]
    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Open;
}

public record ExchangeRateDto(decimal UsdToZarRate);
