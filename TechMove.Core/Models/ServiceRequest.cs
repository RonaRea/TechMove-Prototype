using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechMove.Web.Models;

public enum ServiceRequestStatus
{
    Open,
    InProgress,
    Completed,
    Cancelled
}

public class ServiceRequest
{
    public int Id { get; set; }

    [Required, Display(Name = "Contract")]
    public int ContractId { get; set; }

    public Contract? Contract { get; set; }

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000), Column(TypeName = "decimal(18,2)"), Display(Name = "USD Cost")]
    public decimal UsdCost { get; set; }

    [Range(0.01, 100000000), Column(TypeName = "decimal(18,2)"), Display(Name = "Cost (ZAR)")]
    public decimal Cost { get; set; }

    [Column(TypeName = "decimal(18,4)"), Display(Name = "USD/ZAR Rate")]
    public decimal ExchangeRate { get; set; }

    [Required]
    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Open;
}
