using SantoExpedito.Domain.Common;

namespace SantoExpedito.Domain.Entities;

public sealed class Client : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Cep { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public bool Taxidog { get; set; } = true;
    public bool Tosa { get; set; } = true;

    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
