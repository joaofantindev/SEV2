using System.ComponentModel.DataAnnotations;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Web.ViewModels;

public sealed class PetListItemViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public string? Size { get; set; }
}

public sealed class PetIndexViewModel
{
    public string? Q { get; set; }
    public IReadOnlyList<PetListItemViewModel> Items { get; set; } = [];
}

public sealed class AppointmentViewModel
{
    public Guid? Id { get; set; }
    [Required] public Guid PetId { get; set; }
    public Guid? SubscriptionId { get; set; }
    [Required] public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Required] public TimeOnly Time { get; set; } = new(9, 0);
    public AppointmentStatus Status { get; set; } = AppointmentStatus.EmEspera;
    public bool IsOneOff { get; set; }
    public string? Notes { get; set; }
}

public sealed class AppointmentIndexViewModel
{
    public IReadOnlyList<AppointmentRowViewModel> Items { get; set; } = [];
    public AppointmentViewModel Form { get; set; } = new();
    public IReadOnlyList<(Guid Id, string Label)> Pets { get; set; } = [];
}

public sealed class AppointmentRowViewModel
{
    public Guid Id { get; set; }
    public string Pet { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public AppointmentStatus Status { get; set; }
    public bool IsOneOff { get; set; }
}

public sealed class PaymentRowViewModel
{
    public Guid Id { get; set; }
    public string Client { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
    public PaymentStatus Status { get; set; }
}

public sealed class PaymentsIndexViewModel
{
    public IReadOnlyList<PaymentRowViewModel> Items { get; set; } = [];
}
