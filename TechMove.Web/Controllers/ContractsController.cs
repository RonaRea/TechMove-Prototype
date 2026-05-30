using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechMove.Web.Models;
using TechMove.Web.Services.ApiClients;
using TechMove.Web.ViewModels;

namespace TechMove.Web.Controllers;

public class ContractsController(ITechMoveApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ContractStatus? status)
    {
        var model = new ContractFilterViewModel
        {
            StartDate = startDate,
            EndDate = endDate,
            Status = status,
            Contracts = await apiClient.GetContractsAsync(startDate, endDate, status)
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

        try
        {
            await apiClient.CreateContractAsync(model);
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateClientsAsync();
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, ContractStatus status)
    {
        await apiClient.UpdateContractStatusAsync(id, status);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> DownloadAgreement(int id)
    {
        var response = await apiClient.DownloadAgreementAsync(id);
        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }

        var stream = await response.Content.ReadAsStreamAsync();
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
            ?? "signed-agreement.pdf";

        return File(stream, "application/pdf", fileName);
    }

    private async Task PopulateClientsAsync()
    {
        var clients = (await apiClient.GetClientsAsync())
            .Select(client => new SelectListItem(client.Name, client.Id.ToString()))
            .ToList();

        ViewBag.Clients = clients;
    }
}
