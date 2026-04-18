using BrokerPortal.Core;

namespace BrokerPortal.Infrastructure;

internal static class DemoDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var brokerRepo = services.GetRequiredService<IBrokerRepository>();
        var clientRepo = services.GetRequiredService<IClientRepository>();

        var existing = await brokerRepo.ListAsync();
        if (existing.Count > 0)
        {
            return;
        }

        var broker = new Broker
        {
            Name = "Caspian Broker House LLC",
            LicenseNumber = "CB-0001",
            LicenseExpiresOn = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(2))
        };

        broker.Agents.Add(new Agent
        {
            BrokerId = broker.Id,
            FullName = "Principal Agent",
            Email = "principal@caspian-broker.example",
            Role = AgentRole.Principal
        });

        await brokerRepo.AddAsync(broker);

        var client = new ClientImporter
        {
            BrokerId = broker.Id,
            CompanyName = "Anchor Imports LLC",
            TaxId = "1000000001",
            OnboardedOn = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-6)),
            Active = true
        };
        await clientRepo.AddAsync(client);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        await clientRepo.AddPoaAsync(new PowerOfAttorney
        {
            BrokerId = broker.Id,
            ClientImporterId = client.Id,
            ValidFrom = today.AddMonths(-6),
            ValidTo = today.AddYears(1),
            DocumentReference = "POA-2025-0001",
            Status = PowerOfAttorneyStatus.Active
        });
    }
}
