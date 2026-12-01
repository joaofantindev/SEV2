using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantoExpedito.Application.Interfaces;
using SantoExpedito.Domain.Enums;
using SantoExpedito.Infrastructure.Persistence;
using SantoExpedito.Web.ViewModels;

namespace SantoExpedito.Web.Controllers;

[Authorize]
public sealed class PagamentosController : Controller
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    public PagamentosController(AppDbContext db, IAuditService audit) { _db = db; _audit = audit; }

    public async Task<IActionResult> Index()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var payments = await _db.Payments.Include(x => x.Subscription).ThenInclude(s => s!.Client)
            .OrderBy(x => x.DueDate).ToListAsync();

        foreach (var p in payments.Where(x => x.Status == PaymentStatus.Pendente && x.DueDate < today))
            p.Status = PaymentStatus.Atrasado;
        await _db.SaveChangesAsync();

        var items = payments.Select(p => new PaymentRowViewModel
        {
            Id = p.Id,
            Client = p.Subscription?.Client?.Name ?? "-",
            Plan = p.Subscription?.PlanType.ToString() ?? "-",
            Amount = p.Amount,
            DueDate = p.DueDate,
            Status = p.Status.ToString()
        }).ToList();

        ViewData["Title"] = "Pagamentos";
        ViewData["ActivePage"] = "pagamentos";
        return View(new PaymentsIndexViewModel { Items = items });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkPaid(Guid id)
    {
        var p = await _db.Payments.FindAsync(id);
        if (p is null) return NotFound();
        p.Status = PaymentStatus.Pago;
        p.PaidAtUtc = DateTime.UtcNow;
        p.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(nameof(Domain.Entities.Payment), id.ToString(), AuditAction.Update, "Pagamento marcado como pago", User.Identity?.Name);
        TempData["Success"] = "Pagamento atualizado.";
        return RedirectToAction(nameof(Index));
    }
}
