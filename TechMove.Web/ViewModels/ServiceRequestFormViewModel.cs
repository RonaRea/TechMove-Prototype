using System.ComponentModel.DataAnnotations;
using TechMove.Web.Models;

namespace TechMove.Web.ViewModels;

public class ServiceRequestFormViewModel
{
    [Required, Display(Name = "Contract")]
    public int ContractId { get; set; }

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000), Display(Name = "USD Cost")]
    public decimal UsdCost { get; set; }

    [Range(0.01, 100000000), Display(Name = "Cost (ZAR)")]
    public decimal Cost { get; set; }

    [Display(Name = "USD/ZAR Rate")]
    public decimal ExchangeRate { get; set; }

    [Required]
    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Open;
}
