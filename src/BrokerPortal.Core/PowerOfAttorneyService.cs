namespace BrokerPortal.Core;

public class PowerOfAttorneyService
{
    private readonly Func<DateOnly> _today;

    public PowerOfAttorneyService(Func<DateOnly>? today = null)
    {
        _today = today ?? (() => DateOnly.FromDateTime(DateTime.UtcNow));
    }

    public bool HasActivePoa(
        IEnumerable<PowerOfAttorney> authorizations,
        Guid brokerId,
        Guid clientImporterId)
    {
        ArgumentNullException.ThrowIfNull(authorizations);
        var today = _today();
        return authorizations.Any(p =>
            p.BrokerId == brokerId &&
            p.ClientImporterId == clientImporterId &&
            p.IsInForce(today));
    }

    public void EnsureCanLodge(
        IEnumerable<PowerOfAttorney> authorizations,
        Guid brokerId,
        Guid clientImporterId)
    {
        if (!HasActivePoa(authorizations, brokerId, clientImporterId))
        {
            throw new MissingAuthorizationException(brokerId, clientImporterId);
        }
    }
}
