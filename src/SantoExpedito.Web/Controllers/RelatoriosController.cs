using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantoExpedito.Infrastructure.Persistence;

namespace SantoExpedito.Web.Controllers;

[Authorize]
public sealed class RelatoriosController : Controller
{
    private readonly AppDbContext _db;
    public RelatoriosController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Relatórios";
        ViewData["ActivePage"] = "relatorios";
        var totalRevenue = await _db.Payments.Where(x => x.Status == SantoExpedito.Domain.Enums.PaymentStatus.Pago).SumAsync(x => (decimal?)x.Amount) ?? 0m;
        var pending = await _db.Payments.CountAsync(x => x.Status == SantoExpedito.Domain.Enums.PaymentStatus.Pendente);
        var overdue = await _db.Payments.CountAsync(x => x.Status == SantoExpedito.Domain.Enums.PaymentStatus.Atrasado);
        var vm = new SantoExpedito.Web.ViewModels.ReportsViewModel { TotalRevenue = totalRevenue, PendingCount = pending, OverdueCount = overdue };
        return View(vm);
    }
}
