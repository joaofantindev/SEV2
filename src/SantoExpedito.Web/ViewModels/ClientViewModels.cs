using System.ComponentModel.DataAnnotations;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Web.ViewModels;

public sealed class ClientIndexViewModel
{
    public string? Q { get; set; }
    public IReadOnlyList<ClientListItemViewModel> Items { get; set; } = [];
}

public sealed class ClientListItemViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int PetsCount { get; set; }
    public int ActivePlansCount { get; set; }
}

public sealed class ClientFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório.")]
    [Display(Name = "Nome")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "CPF é obrigatório.")]
    [RegularExpression(@"^(\d{3}\.?\d{3}\.?\d{3}-?\d{2}|\d{11})$", ErrorMessage = "CPF inválido.")]
    [Display(Name = "CPF")]
    public string Cpf { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefone é obrigatório.")]
    [RegularExpression(@"^(\(?\d{2}\)?\s?\d{4,5}-?\d{4}|\d{10,11})$", ErrorMessage = "Telefone inválido.")]
    [Display(Name = "Telefone")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [Display(Name = "E-mail")]
    public string? Email { get; set; }

    [RegularExpression(@"^(\d{5}-?\d{3}|\d{8})?$", ErrorMessage = "CEP inválido.")]
    [Display(Name = "CEP")]
    public string? Cep { get; set; }

    [Display(Name = "Endereço")]
    public string? Address { get; set; }

    [Display(Name = "Observações")]
    public string? Notes { get; set; }

    [Display(Name = "Taxidog")]
    public bool Taxidog { get; set; } = true;

    [Display(Name = "Tosa")]
    public bool Tosa { get; set; } = true;

    public List<PetFormViewModel> Pets { get; set; } = [new()];
    public List<SubscriptionFormViewModel> Subscriptions { get; set; } = [];
}

public sealed class ClientDetailsViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Cep { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public bool Taxidog { get; set; }
    public bool Tosa { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public IReadOnlyList<ClientPetDetailsViewModel> Pets { get; set; } = [];
    public IReadOnlyList<ClientPlanDetailsViewModel> Plans { get; set; } = [];
}

public sealed class ClientPetDetailsViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public string? Size { get; set; }
    public string? Age { get; set; }
    public string? Food { get; set; }
    public bool HasMedication { get; set; }
    public string? MedicationName { get; set; }
    public DateOnly? VermifugeDate { get; set; }
    public DateOnly? AntiFleaDate { get; set; }
    public DateOnly? VaccinationDate { get; set; }
    public int BathsCompletedThisMonth { get; set; }
    public int BathsRemaining { get; set; }
    public IReadOnlyList<BathDateViewModel> NextBaths { get; set; } = [];
}

public sealed class BathDateViewModel
{
    public DateOnly Date { get; set; }
    public bool AdjustedFromSunday { get; set; }
}

public sealed class ClientPlanDetailsViewModel
{
    public Guid Id { get; set; }
    public PlanType PlanType { get; set; }
    public decimal Amount { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsActive { get; set; }
    public int BathsPerCycle { get; set; }
    public IReadOnlyList<int> BathDays { get; set; } = [];
}

public sealed class PetFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Nome do pet é obrigatório.")]
    public string Name { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public string? Size { get; set; }
    public string? Age { get; set; }
    public string? Food { get; set; }
    public DateOnly? VermifugeDate { get; set; }
    public DateOnly? AntiFleaDate { get; set; }
    public DateOnly? VaccinationDate { get; set; }
    public bool HasMedication { get; set; }
    public string? MedicationName { get; set; }
}

public sealed class SubscriptionFormViewModel
{
    public Guid? Id { get; set; }
    public Guid? PetId { get; set; }

    [Required]
    public PlanType PlanType { get; set; } = PlanType.Mensal;

    [Range(0.01, 999999, ErrorMessage = "Valor inválido.")]
    public decimal Amount { get; set; }

    public string? BathDaysRaw { get; set; }
    public List<int> BathDays { get; set; } = [];
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public bool IsActive { get; set; } = true;
}
