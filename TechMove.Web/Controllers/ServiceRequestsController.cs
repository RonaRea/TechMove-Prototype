using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechMove.Web.Models;
using TechMove.Web.Services.ApiClients;
using TechMove.Web.ViewModels;

namespace TechMove.Web.Controllers;

public class ServiceRequestsController(ITechMoveApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await apiClient.GetServiceRequestsAsync());
    }

    public async Task<IActionResult> Create(int? contractId)
    {
        var rate = await apiClient.GetUsdToZarRateAsync();
        await PopulateContractsAsync();

        return View(new ServiceRequestFormViewModel
        {
            ContractId = contractId ?? 0,
            ExchangeRate = rate
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceRequestFormViewModel model)
    {
        ModelState.Remove(nameof(model.ExchangeRate));
        ModelState.Remove(nameof(model.Cost));

        if (ModelState.IsValid)
        {
            try
            {
                await apiClient.CreateServiceRequestAsync(model);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        model.ExchangeRate = await apiClient.GetUsdToZarRateAsync();
        await PopulateContractsAsync();
        return View(model);
    }

    private async Task PopulateContractsAsync()
    {
        var contracts = (await apiClient.GetContractsAsync(null, null, null))
            .OrderBy(contract => contract.Client!.Name)
            .Select(contract => new SelectListItem(
                $"{contract.Client!.Name} - {contract.ServiceLevel} ({contract.Status})",
                contract.Id.ToString()))
            .ToList();

        ViewBag.Contracts = contracts;
    }
}
