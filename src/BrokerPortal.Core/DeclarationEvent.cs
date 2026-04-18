namespace BrokerPortal.Core;

public enum DeclarationEventType
{
    Created = 0,
    StatusChanged = 1,
    LineAdded = 2,
    Note = 3
}

public record DeclarationEvent(
    Guid Id,
    Guid DeclarationId,
    DeclarationEventType Type,
    string Actor,
    string Message,
    DateTimeOffset OccurredAt)
{
    public static DeclarationEvent Create(
        Guid declarationId,
        DeclarationEventType type,
        string actor,
        string message,
        DateTimeOffset? at = null) =>
        new(Guid.NewGuid(), declarationId, type, actor, message, at ?? DateTimeOffset.UtcNow);
}
