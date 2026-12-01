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
public sealed class ClientesController : Controller
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;

    public ClientesController(AppDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Clients.Include(x => x.Pets).Include(x => x.Subscriptions).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(x => x.Name.Contains(term) || x.Cpf.Contains(term) || x.Phone.Contains(term));
        }

        var items = await query.OrderBy(x => x.Name)
            .Select(x => new ClientListItemViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Cpf = x.Cpf,
                Phone = x.Phone,
                Email = x.Email,
                PetsCount = x.Pets.Count,
                ActivePlansCount = x.Subscriptions.Count(s => s.IsActive)
            }).ToListAsync();

        ViewData["Title"] = "Clientes";
        ViewData["ActivePage"] = "clientes";
        return View(new ClientIndexViewModel { Q = q, Items = items });
    }

    public IActionResult Create()
    {
        ViewData["Title"] = "Novo Cliente";
        ViewData["ActivePage"] = "clientes";
        return View("Form", new ClientFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClientFormViewModel model)
    {
        NormalizeClient(model);
        if (!ModelState.IsValid) return FormView(model, "Novo Cliente");

        var client = new Client
        {
            Name = model.Name.Trim(),
            Cpf = Formatters.FormatCpf(model.Cpf),
            Phone = Formatters.FormatPhone(model.Phone),
            Email = string.IsNullOrWhiteSpace(model.Email) ? null : Formatters.NormalizeEmail(model.Email),
            Cep = Formatters.FormatCep(model.Cep),
            Address = model.Address?.Trim(),
            Notes = model.Notes?.Trim()
        };

        foreach (var p in model.Pets.Where(p => !string.IsNullOrWhiteSpace(p.Name)))
        {
            client.Pets.Add(MapPet(p));
        }

        foreach (var s in model.Subscriptions)
        {
            client.Subscriptions.Add(MapSubscription(s));
        }

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
        await SyncPaymentsAndAudit(client, "Cliente cadastrado", AuditAction.Create);
        TempData["Success"] = "Cliente cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var client = await _db.Clients.Include(x => x.Pets).Include(x => x.Subscriptions).FirstOrDefaultAsync(x => x.Id == id);
        if (client is null) return NotFound();

        var vm = new ClientFormViewModel
        {
            Id = client.Id,
            Name = client.Name,
            Cpf = client.Cpf,
            Phone = client.Phone,
            Email = client.Email,
            Cep = client.Cep,
            Address = client.Address,
            Notes = client.Notes,
            Pets = client.Pets.Select(x => new PetFormViewModel
            {
                Id = x.Id, Name = x.Name, Breed = x.Breed, Size = x.Size, Age = x.Age, Food = x.Food,
                VermifugeDate = x.VermifugeDate, AntiFleaDate = x.AntiFleaDate, VaccinationDate = x.VaccinationDate,
                HasMedication = x.HasMedication, MedicationName = x.MedicationName
            }).ToList(),
            Subscriptions = client.Subscriptions.Select(x => new SubscriptionFormViewModel
            {
                Id = x.Id, PlanType = x.PlanType, Amount = x.Amount, StartDate = x.StartDate, IsActive = x.IsActive,
                BathDays = PlanRules.ParseBathDays(x.BathDays).ToList()
            }).ToList()
        };
        if (vm.Pets.Count == 0) vm.Pets.Add(new PetFormViewModel());

        ViewData["Title"] = "Editar Cliente";
        ViewData["ActivePage"] = "clientes";
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, ClientFormViewModel model)
    {
        var client = await _db.Clients.Include(x => x.Pets).Include(x => x.Subscriptions).ThenInclude(s => s.Payments).FirstOrDefaultAsync(x => x.Id == id);
        if (client is null) return NotFound();
        NormalizeClient(model);
        if (!ModelState.IsValid) return FormView(model, "Editar Cliente");

        client.Name = model.Name.Trim();
        client.Cpf = Formatters.FormatCpf(model.Cpf);
        client.Phone = Formatters.FormatPhone(model.Phone);
        client.Email = string.IsNullOrWhiteSpace(model.Email) ? null : Formatters.NormalizeEmail(model.Email);
        client.Cep = Formatters.FormatCep(model.Cep);
        client.Address = model.Address?.Trim();
        client.Notes = model.Notes?.Trim();
        client.UpdatedAtUtc = DateTime.UtcNow;

        // Replace pets/subscriptions for simplicity in V2 bootstrap (keeps behavior predictable)
        _db.Payments.RemoveRange(client.Subscriptions.SelectMany(s => s.Payments));
        _db.Subscriptions.RemoveRange(client.Subscriptions);
        _db.Pets.RemoveRange(client.Pets);
        await _db.SaveChangesAsync();

        client.Pets = model.Pets.Where(p => !string.IsNullOrWhiteSpace(p.Name)).Select(MapPet).ToList();
        client.Subscriptions = model.Subscriptions.Select(MapSubscription).ToList();
        await _db.SaveChangesAsync();
        await SyncPaymentsAndAudit(client, "Cliente atualizado", AuditAction.Update);
        TempData["Success"] = "Cliente atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client is null) return NotFound();
        _db.Clients.Remove(client);
        await _db.SaveChangesAsync();
        await _audit.LogAsync(nameof(Client), id.ToString(), AuditAction.Delete, $"Cliente removido: {client.Name}", User.Identity?.Name);
        TempData["Success"] = "Cliente removido.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult FormView(ClientFormViewModel model, string title)
    {
        ViewData["Title"] = title;
        ViewData["ActivePage"] = "clientes";
        if (model.Pets.Count == 0) model.Pets.Add(new PetFormViewModel());
        return View("Form", model);
    }

    private static void NormalizeClient(ClientFormViewModel model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Cpf = Formatters.FormatCpf(model.Cpf);
        model.Phone = Formatters.FormatPhone(model.Phone);
        model.Cep = Formatters.FormatCep(model.Cep);
        model.Email = string.IsNullOrWhiteSpace(model.Email) ? null : Formatters.NormalizeEmail(model.Email);
    }

    private static Pet MapPet(PetFormViewModel p) => new()
    {
        Id = p.Id ?? Guid.NewGuid(),
        Name = p.Name.Trim(),
        Breed = p.Breed?.Trim(),
        Size = p.Size?.Trim(),
        Age = p.Age?.Trim(),
        Food = p.Food?.Trim(),
        VermifugeDate = p.VermifugeDate,
        AntiFleaDate = p.AntiFleaDate,
        VaccinationDate = p.VaccinationDate,
        HasMedication = p.HasMedication,
        MedicationName = p.MedicationName?.Trim()
    };

    private static Subscription MapSubscription(SubscriptionFormViewModel s) => new()
    {
        Id = s.Id ?? Guid.NewGuid(),
        PlanType = s.PlanType,
        Amount = s.Amount,
        BathsPerCycle = PlanRules.GetBathsPerCycle(s.PlanType),
        BathDays = PlanRules.NormalizeBathDays(s.BathDays),
        StartDate = s.StartDate,
        DueDate = PlanRules.CalculateDueDate(s.StartDate, s.PlanType),
        IsActive = s.IsActive
    };

    private async Task SyncPaymentsAndAudit(Client client, string summary, AuditAction action)
    {
        foreach (var sub in client.Subscriptions.Where(x => x.IsActive))
        {
            var exists = await _db.Payments.AnyAsync(p => p.SubscriptionId == sub.Id && p.DueDate == sub.DueDate);
            if (!exists)
            {
                _db.Payments.Add(new Payment
                {
                    SubscriptionId = sub.Id,
                    Amount = sub.Amount,
                    DueDate = sub.DueDate,
                    Status = sub.DueDate < DateOnly.FromDateTime(DateTime.Today) ? PaymentStatus.Atrasado : PaymentStatus.Pendente
                });
            }
        }
        await _db.SaveChangesAsync();
        await _audit.LogAsync(nameof(Client), client.Id.ToString(), action, summary, User.Identity?.Name, new { client.Name, client.Cpf });
    }
}
