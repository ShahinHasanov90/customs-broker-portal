namespace BrokerPortal.Core;

public class ClientImporter
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid BrokerId { get; init; }
    public required string CompanyName { get; set; }
    public required string TaxId { get; set; }
    public DateOnly OnboardedOn { get; set; }
    public bool Active { get; set; } = true;
}
