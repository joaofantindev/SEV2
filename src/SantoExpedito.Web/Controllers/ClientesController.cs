using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantoExpedito.Application.Common;
using SantoExpedito.Application.Interfaces;
using SantoExpedito.Domain.Entities;
using SantoExpedito.Domain.Enums;
using SantoExpedito.Infrastructure.Persistence;
using SantoExpedito.Web.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace SantoExpedito.Web.Controllers;

[Authorize]
public sealed class ClientesController : Controller
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    private readonly ILogger<ClientesController> _logger;

    public ClientesController(AppDbContext db, IAuditService audit, ILogger<ClientesController> logger)
    {
        _db = db;
        _audit = audit;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Clients.Include(x => x.Pets).Include(x => x.Subscriptions).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            var digits = Formatters.OnlyDigits(term);
            query = query.Where(x => x.Name.Contains(term) || x.Cpf.Contains(term) || x.Phone.Contains(term)
                || (!string.IsNullOrEmpty(digits) && (x.Cpf.Contains(digits) || x.Phone.Contains(digits))));
        }

        var items = await query.OrderBy(x => x.Name)
            .Select(x => new ClientListItemViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Cpf = Formatters.FormatCpf(x.Cpf),
                Phone = Formatters.FormatPhone(x.Phone),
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
        return View("Form", NewClientForm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClientFormViewModel model)
    {
        NormalizeClient(model);
        await ValidateClientFormAsync(model);
        if (!ModelState.IsValid) return FormView(model, "Novo Cliente");

        var client = new Client
        {
            Name = model.Name.Trim(),
            Cpf = Formatters.FormatCpf(model.Cpf),
            Phone = Formatters.FormatPhone(model.Phone),
            Email = model.Email,
            Cep = model.Cep,
            Address = model.Address,
            Notes = model.Notes,
            Taxidog = model.Taxidog,
            Tosa = model.Tosa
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
        await SyncPaymentsAsync(client);
        await SyncAppointmentsAsync(client);
        await _audit.LogAsync(nameof(Client), client.Id.ToString(), AuditAction.Create, "Cliente cadastrado", User.Identity?.Name, new { client.Name, client.Cpf, Pets = client.Pets.Count, Planos = client.Subscriptions.Count });
        foreach (var pet in client.Pets)
            await _audit.LogAsync(nameof(Pet), pet.Id.ToString(), AuditAction.Create, $"Pet cadastrado: {pet.Name}", User.Identity?.Name, new { client.Id });
        foreach (var sub in client.Subscriptions)
            await _audit.LogAsync(nameof(Subscription), sub.Id.ToString(), AuditAction.Create, $"Plano cadastrado: {sub.PlanType}", User.Identity?.Name, new { client.Id });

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
            Taxidog = client.Taxidog,
            Tosa = client.Tosa,
            Pets = client.Pets.Select(x => new PetFormViewModel
            {
                Id = x.Id, Name = x.Name, Breed = x.Breed, Size = x.Size, Age = x.Age, Food = x.Food,
                VermifugeDate = x.VermifugeDate, AntiFleaDate = x.AntiFleaDate, VaccinationDate = x.VaccinationDate,
                HasMedication = x.HasMedication, MedicationName = x.MedicationName
            }).ToList(),
            Subscriptions = client.Subscriptions.Select(x => new SubscriptionFormViewModel
            {
                Id = x.Id, PlanType = x.PlanType, Amount = x.Amount, StartDate = x.StartDate, IsActive = x.IsActive,
                BathDays = PlanRules.ParseBathDays(x.BathDays).ToList(),
                BathDaysRaw = x.BathDays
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
        await ValidateClientFormAsync(model, id);
        if (!ModelState.IsValid) return FormView(model, "Editar Cliente");

        client.Name = model.Name.Trim();
        client.Cpf = Formatters.FormatCpf(model.Cpf);
        client.Phone = Formatters.FormatPhone(model.Phone);
        client.Email = model.Email;
        client.Cep = model.Cep;
        client.Address = model.Address;
        client.Notes = model.Notes;
        client.Taxidog = model.Taxidog;
        client.Tosa = model.Tosa;
        client.UpdatedAtUtc = DateTime.UtcNow;

        UpdatePets(client, model.Pets);
        UpdateSubscriptions(client, model.Subscriptions);
        await _db.SaveChangesAsync();
        await SyncPaymentsAsync(client);
        await SyncAppointmentsAsync(client);

        await _audit.LogAsync(nameof(Client), client.Id.ToString(), AuditAction.Update, "Cliente atualizado", User.Identity?.Name, new { client.Name, client.Cpf, Pets = client.Pets.Count, Planos = client.Subscriptions.Count });
        foreach (var pet in client.Pets)
            await _audit.LogAsync(nameof(Pet), pet.Id.ToString(), AuditAction.Update, $"Pet atualizado: {pet.Name}", User.Identity?.Name, new { client.Id });
        foreach (var sub in client.Subscriptions)
            await _audit.LogAsync(nameof(Subscription), sub.Id.ToString(), AuditAction.Update, $"Plano atualizado: {sub.PlanType}", User.Identity?.Name, new { client.Id });

        TempData["Success"] = "Cliente atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var client = await _db.Clients
            .Include(x => x.Pets)
            .Include(x => x.Subscriptions)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (client is null) return NotFound();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var nextMonth = monthStart.AddMonths(1);
        var petIds = client.Pets.Select(x => x.Id).ToList();
        var completed = await _db.Appointments
            .Where(a => petIds.Contains(a.PetId) && a.Status == AppointmentStatus.Concluido
                && a.Date >= monthStart && a.Date < nextMonth)
            .GroupBy(a => a.PetId)
            .Select(g => new { PetId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PetId, x => x.Count);

        var activePlan = client.Subscriptions
            .Where(x => x.IsActive)
            .OrderByDescending(x => x.BathsPerCycle)
            .FirstOrDefault();
        IReadOnlyList<int> bathDays = activePlan is null ? [] : PlanRules.ParseBathDays(activePlan.BathDays);
        IReadOnlyList<BathDateViewModel> nextBaths = activePlan is null
            ? []
            : PlanRules.GenerateRecurringDates(today, activePlan.BathDays, months: 2)
                .Take(8)
                .Select(d => new BathDateViewModel
                {
                    Date = d,
                    AdjustedFromSunday = d.DayOfWeek == DayOfWeek.Monday && bathDays.Contains(d.Day - 1)
                })
                .ToList();

        var vm = new ClientDetailsViewModel
        {
            Id = client.Id,
            Name = client.Name,
            Cpf = Formatters.FormatCpf(client.Cpf),
            Phone = Formatters.FormatPhone(client.Phone),
            Email = client.Email,
            Cep = Formatters.FormatCep(client.Cep),
            Address = client.Address,
            Notes = client.Notes,
            Taxidog = client.Taxidog,
            Tosa = client.Tosa,
            CreatedAtUtc = client.CreatedAtUtc,
            Pets = client.Pets.OrderBy(x => x.Name).Select(p =>
            {
                var done = completed.GetValueOrDefault(p.Id);
                return new ClientPetDetailsViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Breed = p.Breed,
                    Size = p.Size,
                    Age = p.Age,
                    Food = p.Food,
                    HasMedication = p.HasMedication,
                    MedicationName = p.MedicationName,
                    VermifugeDate = p.VermifugeDate,
                    AntiFleaDate = p.AntiFleaDate,
                    VaccinationDate = p.VaccinationDate,
                    BathsCompletedThisMonth = done,
                    BathsRemaining = activePlan is null ? 0 : Math.Max(0, activePlan.BathsPerCycle - done),
                    NextBaths = nextBaths
                };
            }).ToList(),
            Plans = client.Subscriptions.OrderBy(x => x.StartDate).Select(s => new ClientPlanDetailsViewModel
            {
                Id = s.Id,
                PlanType = s.PlanType,
                Amount = s.Amount,
                StartDate = s.StartDate,
                DueDate = s.DueDate,
                IsActive = s.IsActive,
                BathsPerCycle = s.BathsPerCycle,
                BathDays = PlanRules.ParseBathDays(s.BathDays)
            }).ToList()
        };

        ViewData["Title"] = $"Cliente - {client.Name}";
        ViewData["ActivePage"] = "clientes";
        return View(vm);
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

    public async Task<IActionResult> Export(string? q)
    {
        var clients = await BuildClientQuery(q).OrderBy(x => x.Name).ToListAsync();
        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet("Clientes");
        var headers = new[] { "Nome","CPF","Telefone","Email","CEP","Endereco","Observacoes","PetNome","PetRaca","PetPorte","PetIdade","PlanoTipo","PlanoValor","PlanoInicio","PlanoDias","PlanoAtivo" };
        for (int i = 0; i < headers.Length; i++) ws.Cell(1, i + 1).Value = headers[i];
        ws.Row(1).Style.Font.Bold = true;

        var row = 2;
        foreach (var c in clients)
        {
            var pets = c.Pets.Count > 0 ? c.Pets.ToList() : [new Pet { Name = "" }];
            var subs = c.Subscriptions.Count > 0 ? c.Subscriptions.ToList() : [new Subscription()];
            var max = Math.Max(pets.Count, subs.Count);
            for (int i = 0; i < max; i++)
            {
                var p = i < pets.Count ? pets[i] : new Pet();
                var s = i < subs.Count ? subs[i] : null;
                ws.Cell(row, 1).Value = SafeExcelText(c.Name);
                ws.Cell(row, 2).Value = SafeExcelText(Formatters.FormatCpf(c.Cpf));
                ws.Cell(row, 3).Value = SafeExcelText(Formatters.FormatPhone(c.Phone));
                ws.Cell(row, 4).Value = SafeExcelText(c.Email ?? "");
                ws.Cell(row, 5).Value = SafeExcelText(Formatters.FormatCep(c.Cep));
                ws.Cell(row, 6).Value = SafeExcelText(c.Address ?? "");
                ws.Cell(row, 7).Value = SafeExcelText(c.Notes ?? "");
                ws.Cell(row, 8).Value = SafeExcelText(p.Name ?? "");
                ws.Cell(row, 9).Value = SafeExcelText(p.Breed ?? "");
                ws.Cell(row, 10).Value = SafeExcelText(p.Size ?? "");
                ws.Cell(row, 11).Value = SafeExcelText(p.Age ?? "");
                ws.Cell(row, 12).Value = SafeExcelText(s?.PlanType.ToString() ?? "");
                ws.Cell(row, 13).Value = s?.Amount ?? 0m;
                ws.Cell(row, 14).Value = SafeExcelText(s is null ? "" : s.StartDate.ToString("yyyy-MM-dd"));
                ws.Cell(row, 15).Value = SafeExcelText(s?.BathDays ?? "");
                ws.Cell(row, 16).Value = SafeExcelText(s?.IsActive == true ? "Sim" : s is null ? "" : "Não");
                row++;
            }
        }
        ws.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        await _audit.LogAsync("Export", "Clientes", AuditAction.Export, "Exportação de clientes para Excel", User.Identity?.Name, new { Count = clients.Count, Query = q });
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"clientes-{DateTime.Now:yyyyMMdd-HHmm}.xlsx");
    }

    public IActionResult Template()
    {
        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet("Clientes");
        var headers = new[] { "Nome","CPF","Telefone","Email","CEP","Endereco","Observacoes","PetNome","PetRaca","PetPorte","PetIdade","PlanoTipo","PlanoValor","PlanoInicio","PlanoDias","PlanoAtivo" };
        for (int i = 0; i < headers.Length; i++) ws.Cell(1, i + 1).Value = headers[i];
        ws.Row(1).Style.Font.Bold = true;
        ws.Cell(2, 1).Value = "Maria Silva";
        ws.Cell(2, 2).Value = "529.982.247-25";
        ws.Cell(2, 3).Value = "(11) 98765-4321";
        ws.Cell(2, 4).Value = "maria@email.com";
        ws.Cell(2, 5).Value = "01001-000";
        ws.Cell(2, 6).Value = "Rua Exemplo, 100";
        ws.Cell(2, 7).Value = "Observação";
        ws.Cell(2, 8).Value = "Rex";
        ws.Cell(2, 9).Value = "Labrador";
        ws.Cell(2, 10).Value = "Grande";
        ws.Cell(2, 11).Value = "3 anos";
        ws.Cell(2, 12).Value = "Mensal";
        ws.Cell(2, 13).Value = 180.00m;
        ws.Cell(2, 14).Value = DateTime.Today.ToString("yyyy-MM-dd");
        ws.Cell(2, 15).Value = "5,10,15,20";
        ws.Cell(2, 16).Value = "Sim";
        ws.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "template-clientes.xlsx");
    }

    public IActionResult Import()
    {
        ViewData["Title"] = "Importar Clientes";
        ViewData["ActivePage"] = "clientes";
        return View(new ClientImportViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(ClientImportViewModel model)
    {
        ViewData["Title"] = "Importar Clientes";
        ViewData["ActivePage"] = "clientes";
        if (model.File is null || model.File.Length == 0)
        {
            ModelState.AddModelError(nameof(model.File), "Selecione um arquivo .xlsx.");
        }
        else
        {
            var ext = Path.GetExtension(model.File.FileName);
            if (!string.Equals(ext, ".xlsx", StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError(nameof(model.File), "Apenas arquivos .xlsx são aceitos.");
            if (model.File.Length > 5 * 1024 * 1024)
                ModelState.AddModelError(nameof(model.File), "Arquivo muito grande (máx. 5 MB).");
        }
        if (!ModelState.IsValid) return View(model);

        try
        {
            using var stream = model.File!.OpenReadStream();
            using var wb = new XLWorkbook(stream);
            var ws = wb.Worksheets.FirstOrDefault();
            if (ws is null)
            {
                ModelState.AddModelError(nameof(model.File), "Planilha inválida.");
                return View(model);
            }

            var headerMap = ReadHeaderMap(ws);
            var required = new[] { "Nome", "CPF", "Telefone" };
            var missing = required.Where(r => !headerMap.ContainsKey(NormalizeHeader(r))).ToList();
            if (missing.Count > 0)
            {
                ModelState.AddModelError(nameof(model.File), $"Colunas obrigatórias ausentes: {string.Join(", ", missing)}. Use o template.");
                return View(model);
            }

            var rows = ws.RangeUsed()?.RowsUsed().Skip(1).ToList() ?? [];
            var errors = new List<string>();
            var clientsByCpf = new Dictionary<string, Client>(StringComparer.OrdinalIgnoreCase);
            var importedClients = new HashSet<Client>();
            var updatedClients = new HashSet<Client>();

            foreach (var row in rows)
            {
                var rowNum = row.RowNumber();
                var name = GetCell(ws, row, headerMap, "Nome");
                var cpfRaw = GetCell(ws, row, headerMap, "CPF");
                var phoneRaw = GetCell(ws, row, headerMap, "Telefone");
                if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(cpfRaw) && string.IsNullOrWhiteSpace(phoneRaw))
                    continue;

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(cpfRaw) || string.IsNullOrWhiteSpace(phoneRaw))
                {
                    errors.Add($"Linha {rowNum}: Nome, CPF e Telefone são obrigatórios.");
                    continue;
                }

                var cpf = Formatters.FormatCpf(cpfRaw);
                var phone = Formatters.FormatPhone(phoneRaw);
                if (!CpfValidator.IsValid(cpf)) { errors.Add($"Linha {rowNum}: CPF inválido."); continue; }
                if (Formatters.OnlyDigits(phone).Length is < 10 or > 11) { errors.Add($"Linha {rowNum}: Telefone inválido."); continue; }

                var emailRaw = GetCell(ws, row, headerMap, "Email");
                string? email = null;
                if (!MissingValue.IsMissing(emailRaw))
                {
                    email = Formatters.NormalizeEmail(emailRaw);
                    if (!new EmailAddressAttribute().IsValid(email))
                    {
                        errors.Add($"Linha {rowNum}: E-mail inválido.");
                        continue;
                    }
                }

                if (!clientsByCpf.TryGetValue(cpf, out var client))
                {
                    client = await _db.Clients.Include(x => x.Pets).Include(x => x.Subscriptions).FirstOrDefaultAsync(x => x.Cpf == cpf);
                    if (client is null)
                    {
                        client = new Client { Cpf = cpf };
                        _db.Clients.Add(client);
                        importedClients.Add(client);
                    }
                    else
                    {
                        updatedClients.Add(client);
                    }
                    clientsByCpf[cpf] = client;
                }

                client.Name = name.Trim();
                client.Phone = phone;
                if (_db.Entry(client).State != EntityState.Added)
                {
                    client.UpdatedAtUtc = DateTime.UtcNow;
                }

                if (MissingValue.IsExplicitMissing(emailRaw)) client.Email = null;
                else if (!string.IsNullOrWhiteSpace(emailRaw)) client.Email = email;
                var cep = GetCell(ws, row, headerMap, "CEP");
                if (MissingValue.IsExplicitMissing(cep)) client.Cep = null;
                else if (!string.IsNullOrWhiteSpace(cep)) client.Cep = Formatters.FormatCep(cep);
                var address = GetCell(ws, row, headerMap, "Endereco");
                if (MissingValue.IsExplicitMissing(address)) client.Address = null;
                else if (!string.IsNullOrWhiteSpace(address)) client.Address = address.Trim();
                var notes = GetCell(ws, row, headerMap, "Observacoes");
                if (MissingValue.IsExplicitMissing(notes)) client.Notes = null;
                else if (!string.IsNullOrWhiteSpace(notes)) client.Notes = notes.Trim();

                var petName = GetCell(ws, row, headerMap, "PetNome");
                if (!string.IsNullOrWhiteSpace(petName) && !client.Pets.Any(p => p.Name.Equals(petName.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    client.Pets.Add(new Pet
                    {
                        Name = petName.Trim(),
                        Breed = MissingValue.NormalizeOptional(GetCell(ws, row, headerMap, "PetRaca")),
                        Size = MissingValue.NormalizeOptional(GetCell(ws, row, headerMap, "PetPorte")),
                        Age = MissingValue.NormalizeOptional(GetCell(ws, row, headerMap, "PetIdade"))
                    });
                }

                var planTypeStr = GetCell(ws, row, headerMap, "PlanoTipo");
                if (!string.IsNullOrWhiteSpace(planTypeStr))
                {
                    if (!Enum.TryParse<PlanType>(planTypeStr, true, out var planType))
                    {
                        errors.Add($"Linha {rowNum}: PlanoTipo inválido. Use Semanal, Quinzenal ou Mensal.");
                        continue;
                    }
                    var amountRaw = GetCell(ws, row, headerMap, "PlanoValor");
                    if (!decimal.TryParse(amountRaw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), out var amount)
                        && !decimal.TryParse(amountRaw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out amount))
                    {
                        errors.Add($"Linha {rowNum}: PlanoValor inválido.");
                        continue;
                    }
                    var startRaw = GetCell(ws, row, headerMap, "PlanoInicio");
                    var start = DateOnly.TryParse(startRaw, out var sd) ? sd : DateOnly.FromDateTime(DateTime.Today);
                    var bathDays = GetCell(ws, row, headerMap, "PlanoDias");
                    var activeRaw = GetCell(ws, row, headerMap, "PlanoAtivo");
                    var isActive = string.IsNullOrWhiteSpace(activeRaw) || activeRaw.Trim().Equals("Sim", StringComparison.OrdinalIgnoreCase) || activeRaw.Trim().Equals("true", StringComparison.OrdinalIgnoreCase);
                    var existsSub = client.Subscriptions.Any(s => s.PlanType == planType && s.StartDate == start && s.Amount == amount);
                    if (!existsSub)
                    {
                        client.Subscriptions.Add(new Subscription
                        {
                            PlanType = planType,
                            Amount = amount,
                            StartDate = start,
                            DueDate = PlanRules.CalculateDueDate(start, planType),
                            BathsPerCycle = PlanRules.GetBathsPerCycle(planType),
                            BathDays = PlanRules.NormalizeBathDays(PlanRules.ParseBathDays(bathDays)),
                            IsActive = isActive
                        });
                    }
                }
            }

            if (errors.Count > 0)
            {
                ModelState.AddModelError(nameof(model.File), $"Importação bloqueada. Corrija os erros: {string.Join(" | ", errors.Take(20))}{(errors.Count > 20 ? " ..." : "")}");
                return View(model);
            }

            await _db.SaveChangesAsync();
            foreach (var client in clientsByCpf.Values)
            {
                await SyncPaymentsAsync(client);
                await SyncAppointmentsAsync(client);
            }

            foreach (var client in clientsByCpf.Values)
            {
                var isNew = importedClients.Contains(client);
                await _audit.LogAsync(
                    nameof(Client),
                    client.Id.ToString(),
                    isNew ? AuditAction.Create : AuditAction.Update,
                    isNew ? "Cliente importado via Excel" : "Cliente atualizado via Excel",
                    User.Identity?.Name,
                    new { client.Name, client.Cpf, Pets = client.Pets.Count, Planos = client.Subscriptions.Count });
            }

            await _audit.LogAsync("Import", "Clientes", AuditAction.Import, "Importação Excel de clientes", User.Identity?.Name, new { importedClients = importedClients.Count, updatedClients = updatedClients.Count, rows = rows.Count });
            TempData["Success"] = $"Importação concluída. Novos: {importedClients.Count}, atualizados: {updatedClients.Count}.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao importar clientes via Excel.");
            ModelState.AddModelError(nameof(model.File), "Não foi possível ler o arquivo Excel. Verifique se é um .xlsx válido.");
            return View(model);
        }
    }

    private IQueryable<Client> BuildClientQuery(string? q)
    {
        var query = _db.Clients.Include(x => x.Pets).Include(x => x.Subscriptions).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            var digits = Formatters.OnlyDigits(term);
            query = query.Where(x => x.Name.Contains(term) || x.Cpf.Contains(term) || x.Phone.Contains(term)
                || (!string.IsNullOrEmpty(digits) && (x.Cpf.Contains(digits) || x.Phone.Contains(digits))));
        }
        return query;
    }

    private static Dictionary<string, int> ReadHeaderMap(IXLWorksheet ws)
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var headerRow = ws.Row(1);
        foreach (var cell in headerRow.CellsUsed())
        {
            var key = NormalizeHeader(cell.GetString());
            if (!string.IsNullOrWhiteSpace(key) && !map.ContainsKey(key))
                map[key] = cell.Address.ColumnNumber;
        }
        return map;
    }

    private static string NormalizeHeader(string? h) => new string((h ?? string.Empty).Trim().ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());

    private static string GetCell(IXLWorksheet ws, IXLRangeRow row, Dictionary<string, int> map, string header)
    {
        var key = NormalizeHeader(header);
        if (!map.TryGetValue(key, out var col)) return string.Empty;
        return row.Cell(col).GetString().Trim();
    }

    private static string? NullIfEmpty(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private static string SafeExcelText(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
            return "'" + value;
        return value;
    }

    private IActionResult FormView(ClientFormViewModel model, string title)
    {
        ViewData["Title"] = title;
        ViewData["ActivePage"] = "clientes";
        if (model.Pets.Count == 0) model.Pets.Add(new PetFormViewModel());
        foreach (var s in model.Subscriptions)
            s.BathDaysRaw ??= string.Join(",", s.BathDays);
        return View("Form", model);
    }

    private static ClientFormViewModel NewClientForm() => new() { Pets = [new PetFormViewModel()], Subscriptions = [new SubscriptionFormViewModel()] };

    private void NormalizeClient(ClientFormViewModel model)
    {
        ClearMissingOptionalErrors(model);

        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Cpf = Formatters.FormatCpf(model.Cpf);
        model.Phone = Formatters.FormatPhone(model.Phone);
        model.Cep = MissingValue.IsMissing(model.Cep) ? null : Formatters.FormatCep(model.Cep);
        model.Email = MissingValue.IsMissing(model.Email) ? null : Formatters.NormalizeEmail(model.Email);
        model.Address = MissingValue.NormalizeOptional(model.Address);
        model.Notes = MissingValue.NormalizeOptional(model.Notes);

        model.Pets = model.Pets ?? [];
        model.Subscriptions = model.Subscriptions ?? [];

        foreach (var p in model.Pets)
        {
            p.Name = p.Name?.Trim() ?? string.Empty;
            p.Breed = MissingValue.NormalizeOptional(p.Breed);
            p.Size = MissingValue.NormalizeOptional(p.Size);
            p.Age = MissingValue.NormalizeOptional(p.Age);
            p.Food = MissingValue.NormalizeOptional(p.Food);
            p.MedicationName = MissingValue.NormalizeOptional(p.MedicationName);
            if (p.HasMedication && string.IsNullOrWhiteSpace(p.MedicationName))
                p.HasMedication = false;
        }

        foreach (var s in model.Subscriptions)
        {
            var raw = s.BathDaysRaw ?? string.Join(",", s.BathDays);
            s.BathDays = PlanRules.ParseBathDays(raw).ToList();
            s.BathDaysRaw = string.Join(",", s.BathDays);
        }
    }

    private void ClearMissingOptionalErrors(ClientFormViewModel model)
    {
        if (MissingValue.IsMissing(model.Email)) ModelState.Remove(nameof(model.Email));
        if (MissingValue.IsMissing(model.Cep)) ModelState.Remove(nameof(model.Cep));
        if (MissingValue.IsMissing(model.Address)) ModelState.Remove(nameof(model.Address));
        if (MissingValue.IsMissing(model.Notes)) ModelState.Remove(nameof(model.Notes));

        for (var i = 0; i < (model.Pets?.Count ?? 0); i++)
        {
            var p = model.Pets![i];
            if (MissingValue.IsMissing(p.Breed)) ModelState.Remove($"Pets[{i}].{nameof(p.Breed)}");
            if (MissingValue.IsMissing(p.Size)) ModelState.Remove($"Pets[{i}].{nameof(p.Size)}");
            if (MissingValue.IsMissing(p.Age)) ModelState.Remove($"Pets[{i}].{nameof(p.Age)}");
            if (MissingValue.IsMissing(p.Food)) ModelState.Remove($"Pets[{i}].{nameof(p.Food)}");
            if (MissingValue.IsMissing(p.MedicationName)) ModelState.Remove($"Pets[{i}].{nameof(p.MedicationName)}");
        }
    }

    private async Task ValidateClientFormAsync(ClientFormViewModel model, Guid? currentId = null)
    {
        if (!CpfValidator.IsValid(model.Cpf))
            ModelState.AddModelError(nameof(model.Cpf), "CPF inválido.");
        if (Formatters.OnlyDigits(model.Phone).Length is < 10 or > 11)
            ModelState.AddModelError(nameof(model.Phone), "Telefone inválido.");
        if (!string.IsNullOrWhiteSpace(model.Cep) && Formatters.OnlyDigits(model.Cep).Length != 8)
            ModelState.AddModelError(nameof(model.Cep), "CEP inválido. Use 8 dígitos ou deixe em branco / \"faltante\".");

        var cpfDigits = Formatters.OnlyDigits(model.Cpf);
        if (cpfDigits.Length == 11)
        {
            var exists = await _db.Clients.AnyAsync(x => x.Cpf == Formatters.FormatCpf(model.Cpf) && (!currentId.HasValue || x.Id != currentId.Value));
            if (exists) ModelState.AddModelError(nameof(model.Cpf), "Já existe um cliente com este CPF.");
        }

        var validPets = model.Pets.Where(p => !string.IsNullOrWhiteSpace(p.Name)).ToList();
        if (validPets.Count == 0)
            ModelState.AddModelError(string.Empty, "Informe ao menos um pet.");
        for (int i = 0; i < model.Pets.Count; i++)
        {
            if (model.Pets[i].HasMedication && string.IsNullOrWhiteSpace(model.Pets[i].MedicationName))
                ModelState.AddModelError($"Pets[{i}].MedicationName", "Informe o nome da medicação ou marque como faltante.");
        }

        for (int i = 0; i < model.Subscriptions.Count; i++)
        {
            var s = model.Subscriptions[i];
            if (s.Amount <= 0) ModelState.AddModelError($"Subscriptions[{i}].Amount", "Valor deve ser maior que zero.");
            if (s.BathDays.Count == 0) ModelState.AddModelError($"Subscriptions[{i}].BathDaysRaw", "Informe os dias de banho.");
            var maxBaths = PlanRules.GetBathsPerCycle(s.PlanType);
            if (s.BathDays.Count > maxBaths)
                ModelState.AddModelError($"Subscriptions[{i}].BathDaysRaw", $"O plano {s.PlanType} permite no máximo {maxBaths} dia(s) de banho.");
        }
    }

    private static Pet MapPet(PetFormViewModel p) => new()
    {
        Id = p.Id ?? Guid.NewGuid(),
        Name = p.Name.Trim(),
        Breed = MissingValue.NormalizeOptional(p.Breed),
        Size = MissingValue.NormalizeOptional(p.Size),
        Age = MissingValue.NormalizeOptional(p.Age),
        Food = MissingValue.NormalizeOptional(p.Food),
        VermifugeDate = p.VermifugeDate,
        AntiFleaDate = p.AntiFleaDate,
        VaccinationDate = p.VaccinationDate,
        HasMedication = p.HasMedication && !string.IsNullOrWhiteSpace(MissingValue.NormalizeOptional(p.MedicationName)),
        MedicationName = MissingValue.NormalizeOptional(p.MedicationName)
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

    private static void UpdatePets(Client client, IEnumerable<PetFormViewModel> modelPets)
    {
        foreach (var p in modelPets.Where(p => !string.IsNullOrWhiteSpace(p.Name)))
        {
            var pet = p.Id.HasValue ? client.Pets.FirstOrDefault(x => x.Id == p.Id.Value) : null;
            if (pet is null)
            {
                pet = new Pet();
                client.Pets.Add(pet);
            }

            pet.Name = p.Name.Trim();
            pet.Breed = MissingValue.NormalizeOptional(p.Breed);
            pet.Size = MissingValue.NormalizeOptional(p.Size);
            pet.Age = MissingValue.NormalizeOptional(p.Age);
            pet.Food = MissingValue.NormalizeOptional(p.Food);
            pet.VermifugeDate = p.VermifugeDate;
            pet.AntiFleaDate = p.AntiFleaDate;
            pet.VaccinationDate = p.VaccinationDate;
            pet.MedicationName = MissingValue.NormalizeOptional(p.MedicationName);
            pet.HasMedication = p.HasMedication && !string.IsNullOrWhiteSpace(pet.MedicationName);
        }
    }

    private static void UpdateSubscriptions(Client client, IEnumerable<SubscriptionFormViewModel> modelSubscriptions)
    {
        foreach (var s in modelSubscriptions)
        {
            var subscription = s.Id.HasValue ? client.Subscriptions.FirstOrDefault(x => x.Id == s.Id.Value) : null;
            if (subscription is null)
            {
                subscription = new Subscription();
                client.Subscriptions.Add(subscription);
            }

            subscription.PlanType = s.PlanType;
            subscription.Amount = s.Amount;
            subscription.BathsPerCycle = PlanRules.GetBathsPerCycle(s.PlanType);
            subscription.BathDays = PlanRules.NormalizeBathDays(s.BathDays);
            subscription.StartDate = s.StartDate;
            subscription.DueDate = PlanRules.CalculateDueDate(s.StartDate, s.PlanType);
            subscription.IsActive = s.IsActive;
        }
    }

    private async Task SyncAppointmentsAsync(Client client)
    {
        var activeSubscriptions = client.Subscriptions.Where(x => x.IsActive).ToList();
        if (activeSubscriptions.Count == 0 || client.Pets.Count == 0) return;

        var subscriptionIds = activeSubscriptions.Select(x => x.Id).ToList();
        var existing = await _db.Appointments
            .Where(a => a.SubscriptionId != null && subscriptionIds.Contains(a.SubscriptionId.Value))
            .Select(a => new { a.SubscriptionId, a.PetId, a.Date })
            .ToListAsync();
        var keys = existing.Select(x => (x.SubscriptionId!.Value, x.PetId, x.Date)).ToHashSet();

        var today = DateOnly.FromDateTime(DateTime.Today);
        foreach (var subscription in activeSubscriptions)
        {
            var dates = PlanRules.GenerateRecurringDates(today, subscription.BathDays);
            foreach (var pet in client.Pets)
            {
                foreach (var date in dates)
                {
                    if (!keys.Add((subscription.Id, pet.Id, date))) continue;
                    _db.Appointments.Add(new Appointment
                    {
                        PetId = pet.Id,
                        SubscriptionId = subscription.Id,
                        Date = date,
                        Time = new TimeOnly(8, 0),
                        Status = AppointmentStatus.EmEspera,
                        IsOneOff = false,
                        Notes = "Banho recorrente"
                    });
                }
            }
        }

        await _db.SaveChangesAsync();
    }

    private async Task SyncPaymentsAsync(Client client)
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
    }
}








