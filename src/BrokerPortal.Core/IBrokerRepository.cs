namespace BrokerPortal.Core;

public interface IBrokerRepository
{
    Task<Broker?> GetAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Broker>> ListAsync(CancellationToken ct = default);
    Task AddAsync(Broker broker, CancellationToken ct = default);
}
