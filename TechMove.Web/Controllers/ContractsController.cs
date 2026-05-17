using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Models;
using TechMove.Web.Services;
using TechMove.Web.Services.Observers;
using TechMove.Web.ViewModels;

namespace TechMove.Web.Controllers;

public class ContractsController(
    TechMoveDbContext context,
    IAgreementStorageService agreementStorage,
    IContractEventPublisher contractEventPublisher) : Controller
{
    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ContractStatus? status)
    {
        var query = context.Contracts
            .Include(contract => contract.Client)
            .AsQueryable();

        if (startDate.HasValue)
        {
            query = query.Where(contract => contract.StartDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(contract => contract.EndDate <= endDate.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(contract => contract.Status == status.Value);
        }

        var model = new ContractFilterViewModel
        {
            StartDate = startDate,
            EndDate = endDate,
            Status = status,
            Contracts = await query.OrderByDescending(contract => contract.StartDate).ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateClientsAsync();
        return View(new ContractFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ContractFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateClientsAsync();
            return View(model);
        }

        var contract = new Contract
        {
            ClientId = model.ClientId,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Status = model.Status,
            ServiceLevel = model.ServiceLevel
        };

        if (model.SignedAgreement is not null)
        {
            var savedFile = await agreementStorage.SaveAsync(model.SignedAgreement);
            contract.SignedAgreementFileName = model.SignedAgreement.FileName;
            contract.SignedAgreementPath = savedFile.StoredPath;
        }

        context.Contracts.Add(contract);
        await context.SaveChangesAsync();
        await contractEventPublisher.PublishAsync(new ContractEvent("ContractCreated", contract, DateTime.UtcNow));

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> DownloadAgreement(int id)
    {
        var contract = await context.Contracts.FindAsync(id);
        if (contract?.SignedAgreementPath is null || !System.IO.File.Exists(contract.SignedAgreementPath))
        {
            return NotFound();
        }

        return PhysicalFile(contract.SignedAgreementPath, "application/pdf", contract.SignedAgreementFileName ?? "signed-agreement.pdf");
    }

    private async Task PopulateClientsAsync()
    {
        var clients = await context.Clients
            .OrderBy(client => client.Name)
            .Select(client => new SelectListItem(client.Name, client.Id.ToString()))
            .ToListAsync();

        ViewBag.Clients = clients;
    }
}
