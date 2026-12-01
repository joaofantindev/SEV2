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

public sealed class AppointmentRowViewModel
{
    public Guid Id { get; set; }
    public Guid? PetId { get; set; }
    public string Pet { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public bool IsOneOff { get; set; }
}

public sealed class AppointmentIndexViewModel
{
    public IReadOnlyList<AppointmentRowViewModel> Items { get; set; } = [];
    public AppointmentViewModel Form { get; set; } = new();
    public IReadOnlyList<SelectOption> Pets { get; set; } = [];
}

public sealed class OneOffBathViewModel
{
    [Required(ErrorMessage = "Tutor é obrigatório.")] public string Tutor { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    [Required(ErrorMessage = "Pet é obrigatório.")] public string PetName { get; set; } = string.Empty;
    [Required] public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Required] public TimeOnly Time { get; set; } = new(9, 0);
}

public sealed class RescheduleViewModel
{
    [Required] public Guid Id { get; set; }
    [Required] public DateOnly Date { get; set; }
    [Required] public TimeOnly Time { get; set; }
}

public sealed class SelectOption
{
    public Guid Id { get; set; }
    public string Label { get; set; } = string.Empty;
}

public sealed class PaymentRowViewModel
{
    public Guid Id { get; set; }
    public string Client { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateOnly? PaidAt { get; set; }
}

public class PaymentIndexViewModel
{
    public IReadOnlyList<PaymentRowViewModel> Items { get; set; } = [];
}

public sealed class PaymentsIndexViewModel : PaymentIndexViewModel
{
}
