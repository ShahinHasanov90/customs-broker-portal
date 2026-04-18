namespace BrokerPortal.Core;

public class MissingAuthorizationException : DomainException
{
    public Guid BrokerId { get; }
    public Guid ClientImporterId { get; }

    public MissingAuthorizationException(Guid brokerId, Guid clientImporterId)
        : base($"Broker {brokerId} does not hold an active Power of Attorney for client {clientImporterId}.")
    {
        BrokerId = brokerId;
        ClientImporterId = clientImporterId;
    }
}
