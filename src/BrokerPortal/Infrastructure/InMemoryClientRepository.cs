using System.Collections.Concurrent;
using BrokerPortal.Core;

namespace BrokerPortal.Infrastructure;

public class InMemoryClientRepository : IClientRepository
{
    private readonly ConcurrentDictionary<Guid, ClientImporter> _clients = new();
    private readonly ConcurrentDictionary<Guid, PowerOfAttorney> _poa = new();

    public Task<ClientImporter?> GetAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_clients.TryGetValue(id, out var c) ? c : null);

    public Task<IReadOnlyList<ClientImporter>> ListByBrokerAsync(Guid brokerId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<ClientImporter>>(
            _clients.Values.Where(c => c.BrokerId == brokerId).OrderBy(c => c.CompanyName).ToList());

    public Task AddAsync(ClientImporter client, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        if (!_clients.TryAdd(client.Id, client))
        {
            throw new InvalidOperationException($"Client {client.Id} already exists.");
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<PowerOfAttorney>> ListPoaByBrokerAsync(Guid brokerId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<PowerOfAttorney>>(
            _poa.Values.Where(p => p.BrokerId == brokerId).ToList());

    public Task AddPoaAsync(PowerOfAttorney poa, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(poa);
        if (!_poa.TryAdd(poa.Id, poa))
        {
            throw new InvalidOperationException($"PoA {poa.Id} already exists.");
        }

        return Task.CompletedTask;
    }
}
