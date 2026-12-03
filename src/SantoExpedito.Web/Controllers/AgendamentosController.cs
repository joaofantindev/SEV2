using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantoExpedito.Application.Common;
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
        var vm = await BuildIndexVmAsync();
        ViewData["Title"] = "Agendamentos";
        ViewData["ActivePage"] = "agendamentos";
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> GetAgendamentos()
    {
        var items = await _db.Appointments.Include(x => x.Pet).ThenInclude(p => p!.Client)
            .OrderBy(x => x.Date).ThenBy(x => x.Time)
            .Select(x => new
            {
                id = x.Id,
                data = x.Date.ToString("dd/MM/yyyy"),
                horario = x.Time.ToString("HH:mm"),
                pet = x.Pet != null ? x.Pet.Name : "-",
                tutor = x.Pet != null && x.Pet.Client != null ? x.Pet.Client.Name : "-",
                endereco = x.Pet != null && x.Pet.Client != null ? x.Pet.Client.Address : null,
                telefone = x.Pet != null && x.Pet.Client != null ? x.Pet.Client.Phone : null,
                plano = x.IsOneOff ? "Único" : "Plano",
                status = x.Status.ToString()
            }).ToListAsync();
        return Json(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppointmentViewModel form)
    {
        if (form.PetId == Guid.Empty) ModelState.AddModelError("Form.PetId", "Selecione um pet.");
        if (!ModelState.IsValid)
        {
            var vm = await BuildIndexVmAsync(form);
            ViewData["Title"] = "Agendamentos";
            ViewData["ActivePage"] = "agendamentos";
            return View("Index", vm);
        }

        var entity = new Appointment
        {
            PetId = form.PetId,
            SubscriptionId = form.SubscriptionId,
            Date = form.Date,
            Time = form.Time,
            Status = form.Status,
            IsOneOff = form.IsOneOff,
            Notes = form.Notes?.Trim()
        };
        _db.Appointments.Add(entity);
        await _db.SaveChangesAsync();
        await _audit.LogAsync(nameof(Appointment), entity.Id.ToString(), AuditAction.Create, "Agendamento criado", User.Identity?.Name);
        TempData["Success"] = "Agendamento criado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BanhoUnico(OneOffBathViewModel form)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }

        var tutorName = form.Tutor.Trim();
        var petName = form.PetName.Trim();
        var client = await _db.Clients.Include(x => x.Pets).FirstOrDefaultAsync(x => x.Name == tutorName);
        if (client is null)
        {
            client = new Client
            {
                Name = tutorName,
                Cpf = CpfValidator.GenerateValidPlaceholder(Guid.NewGuid()),
                Phone = Formatters.FormatPhone(form.Phone),
                Address = form.Address?.Trim()
            };
            _db.Clients.Add(client);
            await _db.SaveChangesAsync();
        }

        var pet = client.Pets.FirstOrDefault(x => x.Name.Equals(petName, StringComparison.OrdinalIgnoreCase));
        if (pet is null)
        {
            pet = new Pet { ClientId = client.Id, Name = petName };
            _db.Pets.Add(pet);
            await _db.SaveChangesAsync();
        }

        var appointment = new Appointment
        {
            PetId = pet.Id,
            Date = form.Date,
            Time = form.Time,
            Status = AppointmentStatus.EmEspera,
            IsOneOff = true,
            Notes = "Banho único"
        };
        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();
        await _audit.LogAsync(nameof(Appointment), appointment.Id.ToString(), AuditAction.Create, "Banho único criado", User.Identity?.Name, new { tutorName, petName });
        TempData["Success"] = "Banho único criado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Status(Guid id, AppointmentStatus status)
    {
        var item = await _db.Appointments.FindAsync(id);
        if (item is null) return NotFound();
        item.Status = status;
        item.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(nameof(Appointment), id.ToString(), AuditAction.Update, $"Status do agendamento: {status}", User.Identity?.Name);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remarcar(RescheduleViewModel model)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(Index));
        var item = await _db.Appointments.FindAsync(model.Id);
        if (item is null) return NotFound();
        item.Date = model.Date;
        item.Time = model.Time;
        item.Status = AppointmentStatus.EmEspera;
        item.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(nameof(Appointment), item.Id.ToString(), AuditAction.Update, "Agendamento remarcado", User.Identity?.Name, new { model.Date, model.Time });
        TempData["Success"] = "Agendamento remarcado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LimparOrfaos()
    {
        var petIds = await _db.Pets.Select(x => x.Id).ToListAsync();
        var orphans = await _db.Appointments.Where(x => !petIds.Contains(x.PetId)).ToListAsync();
        if (orphans.Count > 0)
        {
            _db.Appointments.RemoveRange(orphans);
            await _db.SaveChangesAsync();
            await _audit.LogAsync(nameof(Appointment), "batch", AuditAction.Delete, $"Agendamentos órfãos removidos: {orphans.Count}", User.Identity?.Name);
        }
        TempData["Success"] = orphans.Count > 0 ? $"{orphans.Count} agendamento(s) órfão(s) removido(s)." : "Nenhum agendamento órfão encontrado.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<AppointmentIndexViewModel> BuildIndexVmAsync(AppointmentViewModel? form = null)
    {
        var items = await _db.Appointments.Include(x => x.Pet).ThenInclude(p => p!.Client)
            .OrderByDescending(x => x.Date).ThenBy(x => x.Time)
            .Select(x => new AppointmentRowViewModel
            {
                Id = x.Id,
                PetId = x.PetId,
                Pet = x.Pet != null ? x.Pet.Name : "-",
                Client = x.Pet != null && x.Pet.Client != null ? x.Pet.Client.Name : "-",
                Address = x.Pet != null && x.Pet.Client != null ? x.Pet.Client.Address : null,
                Phone = x.Pet != null && x.Pet.Client != null ? x.Pet.Client.Phone : null,
                Date = x.Date,
                Time = x.Time,
                Status = x.Status.ToString(),
                Plan = x.IsOneOff ? "Único" : "Plano",
                IsOneOff = x.IsOneOff
            }).ToListAsync();
        var pets = await _db.Pets.Include(x => x.Client).OrderBy(x => x.Name)
            .Select(x => new SelectOption { Id = x.Id, Label = x.Name + " - " + (x.Client != null ? x.Client.Name : "") })
            .ToListAsync();
        return new AppointmentIndexViewModel { Items = items, Form = form ?? new AppointmentViewModel(), Pets = pets };
    }
}
