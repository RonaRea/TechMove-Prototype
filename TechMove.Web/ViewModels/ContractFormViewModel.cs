using System.ComponentModel.DataAnnotations;
using TechMove.Web.Models;

namespace TechMove.Web.ViewModels;

public class ContractFormViewModel
{
    public int Id { get; set; }

    [Required, Display(Name = "Client")]
    public int ClientId { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required, DataType(DataType.Date)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);

    [Required]
    public ContractStatus Status { get; set; } = ContractStatus.Draft;

    [Required, Display(Name = "Service Level")]
    public string ServiceLevel { get; set; } = string.Empty;

    [Display(Name = "Signed Agreement PDF")]
    public IFormFile? SignedAgreement { get; set; }
}
