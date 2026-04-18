using System.Collections.Concurrent;
using BrokerPortal.Core;

namespace BrokerPortal.Infrastructure;

public class InMemoryDeclarationRepository : IDeclarationRepository
{
    private readonly ConcurrentDictionary<Guid, Declaration> _declarations = new();

    public Task<Declaration?> GetAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_declarations.TryGetValue(id, out var d) ? d : null);

    public Task<IReadOnlyList<Declaration>> ListByBrokerAsync(Guid brokerId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Declaration>>(
            _declarations.Values
                .Where(d => d.BrokerId == brokerId)
                .OrderByDescending(d => d.CreatedOn)
                .ToList());

    public Task AddAsync(Declaration declaration, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        if (!_declarations.TryAdd(declaration.Id, declaration))
        {
            throw new InvalidOperationException($"Declaration {declaration.Id} already exists.");
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Declaration declaration, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        _declarations[declaration.Id] = declaration;
        return Task.CompletedTask;
    }
}
