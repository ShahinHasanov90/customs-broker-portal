using BrokerPortal.Core;
using Xunit;

namespace BrokerPortal.Tests;

public class PowerOfAttorneyServiceTests
{
    private static readonly DateOnly Today = new(2025, 6, 1);
    private readonly PowerOfAttorneyService _service = new(() => Today);

    private static PowerOfAttorney Make(
        Guid brokerId,
        Guid clientId,
        DateOnly from,
        DateOnly to,
        PowerOfAttorneyStatus status = PowerOfAttorneyStatus.Active) => new()
        {
            BrokerId = brokerId,
            ClientImporterId = clientId,
            ValidFrom = from,
            ValidTo = to,
            DocumentReference = "POA-X",
            Status = status
        };

    [Fact]
    public void ActivePoa_AllowsLodging()
    {
        var broker = Guid.NewGuid();
        var client = Guid.NewGuid();
        var poa = Make(broker, client, Today.AddMonths(-1), Today.AddMonths(6));

        Assert.True(_service.HasActivePoa(new[] { poa }, broker, client));
        _service.EnsureCanLodge(new[] { poa }, broker, client);
    }

    [Fact]
    public void ExpiredPoa_BlocksLodging()
    {
        var broker = Guid.NewGuid();
        var client = Guid.NewGuid();
        var poa = Make(broker, client, Today.AddYears(-2), Today.AddMonths(-1));

        Assert.False(_service.HasActivePoa(new[] { poa }, broker, client));
        Assert.Throws<MissingAuthorizationException>(() =>
            _service.EnsureCanLodge(new[] { poa }, broker, client));
    }

    [Fact]
    public void RevokedPoa_BlocksLodging()
    {
        var broker = Guid.NewGuid();
        var client = Guid.NewGuid();
        var poa = Make(broker, client, Today.AddMonths(-1), Today.AddMonths(6), PowerOfAttorneyStatus.Revoked);

        Assert.False(_service.HasActivePoa(new[] { poa }, broker, client));
    }

    [Fact]
    public void PoaForDifferentClient_BlocksLodging()
    {
        var broker = Guid.NewGuid();
        var otherClient = Guid.NewGuid();
        var requestedClient = Guid.NewGuid();
        var poa = Make(broker, otherClient, Today.AddMonths(-1), Today.AddMonths(6));

        Assert.Throws<MissingAuthorizationException>(() =>
            _service.EnsureCanLodge(new[] { poa }, broker, requestedClient));
    }

    [Fact]
    public void NotYetValidPoa_BlocksLodging()
    {
        var broker = Guid.NewGuid();
        var client = Guid.NewGuid();
        var poa = Make(broker, client, Today.AddMonths(1), Today.AddMonths(6));

        Assert.False(_service.HasActivePoa(new[] { poa }, broker, client));
    }
}
