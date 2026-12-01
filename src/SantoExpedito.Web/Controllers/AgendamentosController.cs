using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantoExpedito.Application.Interfaces;
using SantoExpedito.Domain.Entities;
using SantoExpedito.Domain.Enums;
using SantoExpedito.Infrastructure.Persistence;
using SantoExpedito.Web.ViewModels;

namespace SantoExpedito.Web.Controllers;

[Authorize]
public sealed class AgendamentosController : Controller
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    public AgendamentosController(AppDbContext db, IAuditService audit) { _db = db; _audit = audit; }

    public async Task<IActionResult> Index()
    {
        var items = await _db.Appointments.Include(x => x.Pet).ThenInclude(p => p!.Client)
            .OrderByDescending(x => x.Date).ThenBy(x => x.Time)
            .Select(x => new AppointmentRowViewModel
            {
                Id = x.Id, Pet = x.Pet != null ? x.Pet.Name : "-", Client = x.Pet != null && x.Pet.Client != null ? x.Pet.Client.Name : "-",
                Date = x.Date, Time = x.Time, Status = x.Status, IsOneOff = x.IsOneOff
            }).ToListAsync();

        var pets = await _db.Pets.Include(x => x.Client).OrderBy(x => x.Name)
            .Select(x => new ValueTuple<Guid,string>(x.Id, x.Name + " (" + (x.Client != null ? x.Client.Name : "-") + ")")).ToListAsync();

        ViewData["Title"] = "Agendamentos";
        ViewData["ActivePage"] = "agendamentos";
        return View(new AppointmentIndexViewModel { Items = items, Pets = pets, Form = new AppointmentViewModel() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppointmentViewModel form)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Dados inválidos para agendamento.";
            return RedirectToAction(nameof(Index));
        }
        var appt = new Appointment
        {
            PetId = form.PetId, SubscriptionId = form.SubscriptionId, Date = form.Date, Time = form.Time,
            Status = form.Status, IsOneOff = form.IsOneOff, Notes = form.Notes
        };
        _db.Appointments.Add(appt);
        await _db.SaveChangesAsync();
        await _audit.LogAsync(nameof(Appointment), appt.Id.ToString(), AuditAction.Create, "Agendamento criado", User.Identity?.Name, new { appt.PetId, appt.Date, appt.Time });
        TempData["Success"] = "Agendamento criado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Status(Guid id, AppointmentStatus status)
    {
        var appt = await _db.Appointments.FindAsync(id);
        if (appt is null) return NotFound();
        appt.Status = status;
        appt.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(nameof(Appointment), appt.Id.ToString(), AuditAction.Update, "Status de agendamento atualizado", User.Identity?.Name, new { status });
        return RedirectToAction(nameof(Index));
    }
}
