using SantoExpedito.Domain.Common;
using SantoExpedito.Domain.Enums;

namespace SantoExpedito.Domain.Entities;

public sealed class Pet : Entity
{
    public Guid ClientId { get; set; }
    public Client? Client { get; set; }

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

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
