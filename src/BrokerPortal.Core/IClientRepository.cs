namespace BrokerPortal.Core;

public interface IClientRepository
{
    Task<ClientImporter?> GetAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ClientImporter>> ListByBrokerAsync(Guid brokerId, CancellationToken ct = default);
    Task AddAsync(ClientImporter client, CancellationToken ct = default);

    Task<IReadOnlyList<PowerOfAttorney>> ListPoaByBrokerAsync(Guid brokerId, CancellationToken ct = default);
    Task AddPoaAsync(PowerOfAttorney poa, CancellationToken ct = default);
}
