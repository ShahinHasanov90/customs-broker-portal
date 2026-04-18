namespace BrokerPortal.Core;

public enum PowerOfAttorneyStatus
{
    Pending = 0,
    Active = 1,
    Expired = 2,
    Revoked = 3
}

public class PowerOfAttorney
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid BrokerId { get; init; }
    public required Guid ClientImporterId { get; init; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
    public required string DocumentReference { get; set; }
    public PowerOfAttorneyStatus Status { get; set; } = PowerOfAttorneyStatus.Pending;

    public bool IsInForce(DateOnly today) =>
        Status == PowerOfAttorneyStatus.Active &&
        today >= ValidFrom &&
        today <= ValidTo;
}
