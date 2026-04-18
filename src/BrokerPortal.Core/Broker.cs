namespace BrokerPortal.Core;

public class Broker
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string LicenseNumber { get; set; }
    public DateOnly LicenseExpiresOn { get; set; }
    public List<Agent> Agents { get; } = new();

    public bool IsLicenseValid(DateOnly today) => today <= LicenseExpiresOn;
}
