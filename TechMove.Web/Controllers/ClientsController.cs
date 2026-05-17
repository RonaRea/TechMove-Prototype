using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Models;

namespace TechMove.Web.Controllers;

public class ClientsController(TechMoveDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var clients = await context.Clients
            .OrderBy(client => client.Name)
            .ToListAsync();

        return View(clients);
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

        context.Add(client);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
