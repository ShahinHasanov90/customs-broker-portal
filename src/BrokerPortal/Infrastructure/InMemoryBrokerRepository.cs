using System.Collections.Concurrent;
using BrokerPortal.Core;

namespace BrokerPortal.Infrastructure;

public class InMemoryBrokerRepository : IBrokerRepository
{
    private readonly ConcurrentDictionary<Guid, Broker> _brokers = new();

    public Task<Broker?> GetAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_brokers.TryGetValue(id, out var b) ? b : null);

    public Task<IReadOnlyList<Broker>> ListAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Broker>>(_brokers.Values.ToList());

    public Task AddAsync(Broker broker, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(broker);
        if (!_brokers.TryAdd(broker.Id, broker))
        {
            throw new InvalidOperationException($"Broker {broker.Id} already exists.");
        }

        return Task.CompletedTask;
    }
}
