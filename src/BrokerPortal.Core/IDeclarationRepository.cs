namespace BrokerPortal.Core;

public interface IDeclarationRepository
{
    Task<Declaration?> GetAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Declaration>> ListByBrokerAsync(Guid brokerId, CancellationToken ct = default);
    Task AddAsync(Declaration declaration, CancellationToken ct = default);
    Task UpdateAsync(Declaration declaration, CancellationToken ct = default);
}
