using Microsoft.AspNetCore.Mvc;
using TechMove.Web.Models;
using TechMove.Web.Services.ApiClients;

namespace TechMove.Web.Controllers;

public class ClientsController(ITechMoveApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await apiClient.GetClientsAsync());
    }

    public IActionResult Create() => View(new Client());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Client client)
    {
        if (!ModelState.IsValid)
        {
            return View(client);
        }

        await apiClient.CreateClientAsync(client);
        return RedirectToAction(nameof(Index));
    }
}
