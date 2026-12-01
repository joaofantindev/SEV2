using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantoExpedito.Application.Services;
using SantoExpedito.Infrastructure.Persistence;
using SantoExpedito.Web.ViewModels;

namespace SantoExpedito.Web.Controllers;

[Authorize]
public sealed class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var vm = new DashboardViewModel
        {
            TotalClients = await _db.Clients.CountAsync(),
            TotalPets = await _db.Pets.CountAsync(),
            WeeklyPlans = await _db.Subscriptions.CountAsync(x => x.IsActive && x.PlanType == SantoExpedito.Domain.Enums.PlanType.Semanal),
            BiweeklyPlans = await _db.Subscriptions.CountAsync(x => x.IsActive && x.PlanType == SantoExpedito.Domain.Enums.PlanType.Quinzenal),
            MonthlyPlans = await _db.Subscriptions.CountAsync(x => x.IsActive && x.PlanType == SantoExpedito.Domain.Enums.PlanType.Mensal),
            PaidPayments = await _db.Payments.CountAsync(x => x.Status == SantoExpedito.Domain.Enums.PaymentStatus.Pago),
            PendingPayments = await _db.Payments.CountAsync(x => x.Status == SantoExpedito.Domain.Enums.PaymentStatus.Pendente),
            OverduePayments = await _db.Payments.CountAsync(x => x.Status == SantoExpedito.Domain.Enums.PaymentStatus.Atrasado || (x.Status == SantoExpedito.Domain.Enums.PaymentStatus.Pendente && x.DueDate < today)),
            DueTodayPayments = await _db.Payments.CountAsync(x => x.Status != SantoExpedito.Domain.Enums.PaymentStatus.Pago && x.DueDate == today),
            AppointmentsToday = await _db.Appointments.CountAsync(x => x.Date == today)
        };

        ViewData["Title"] = "Dashboard";
        ViewData["ActivePage"] = "dashboard";
        return View(vm);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new SantoExpedito.Web.Models.ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
