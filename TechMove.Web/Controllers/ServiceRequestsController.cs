using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Models;
using TechMove.Web.Services;
using TechMove.Web.ViewModels;

namespace TechMove.Web.Controllers;

public class ServiceRequestsController(
    TechMoveDbContext context,
    ICurrencyExchangeService exchangeService,
    ICurrencyCalculator currencyCalculator,
    IContractWorkflowService workflowService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var requests = await context.ServiceRequests
            .Include(request => request.Contract)
            .ThenInclude(contract => contract!.Client)
            .OrderByDescending(request => request.Id)
            .ToListAsync();

        return View(requests);
    }

    public async Task<IActionResult> Create(int? contractId)
    {
        var rate = await exchangeService.GetUsdToZarRateAsync();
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

        model.ExchangeRate = await exchangeService.GetUsdToZarRateAsync();
        model.Cost = model.UsdCost > 0
            ? currencyCalculator.ConvertUsdToZar(model.UsdCost, model.ExchangeRate)
            : 0;

        var contract = await context.Contracts.FindAsync(model.ContractId);
        if (contract is null)
        {
            ModelState.AddModelError(nameof(model.ContractId), "Select a valid contract.");
        }
        else
        {
            try
            {
                workflowService.EnsureServiceRequestCanBeCreated(contract);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.ContractId), ex.Message);
            }
        }

        if (ModelState.IsValid)
        {
            context.ServiceRequests.Add(new ServiceRequest
            {
                ContractId = model.ContractId,
                Description = model.Description,
                UsdCost = model.UsdCost,
                ExchangeRate = model.ExchangeRate,
                Cost = model.Cost,
                Status = model.Status
            });

            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await PopulateContractsAsync();
        return View(model);
    }

    private async Task PopulateContractsAsync()
    {
        var contracts = await context.Contracts
            .Include(contract => contract.Client)
            .OrderBy(contract => contract.Client!.Name)
            .Select(contract => new SelectListItem(
                $"{contract.Client!.Name} - {contract.ServiceLevel} ({contract.Status})",
                contract.Id.ToString()))
            .ToListAsync();

        ViewBag.Contracts = contracts;
    }
}
