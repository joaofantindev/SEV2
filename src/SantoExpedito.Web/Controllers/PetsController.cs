using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantoExpedito.Infrastructure.Persistence;
using SantoExpedito.Web.ViewModels;

namespace SantoExpedito.Web.Controllers;

[Authorize]
public sealed class PetsController : Controller
{
    private readonly AppDbContext _db;
    public PetsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Pets.Include(x => x.Client).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(x => x.Name.Contains(term) || (x.Client != null && x.Client.Name.Contains(term)));
        }
        var items = await query.OrderBy(x => x.Name).Select(x => new PetListItemViewModel
        {
            Id = x.Id, Name = x.Name, ClientName = x.Client != null ? x.Client.Name : "-", Breed = x.Breed, Size = x.Size
        }).ToListAsync();

        ViewData["Title"] = "Pets";
        ViewData["ActivePage"] = "pets";
        return View(new PetIndexViewModel { Q = q, Items = items });
    }
}
