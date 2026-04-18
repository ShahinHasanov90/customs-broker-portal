namespace BrokerPortal.Core;

public class Declaration
{
    private readonly List<DeclarationLine> _lines = new();
    private readonly List<DeclarationEvent> _events = new();

    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid BrokerId { get; init; }
    public required Guid ClientImporterId { get; init; }
    public required string ReferenceNumber { get; set; }
    public DateTimeOffset CreatedOn { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LodgedOn { get; set; }
    public DeclarationStatus Status { get; set; } = DeclarationStatus.Draft;

    public IReadOnlyList<DeclarationLine> Lines => _lines;
    public IReadOnlyList<DeclarationEvent> Events => _events;

    public void AddLine(DeclarationLine line, string actor)
    {
        if (Status != DeclarationStatus.Draft && Status != DeclarationStatus.Amended)
        {
            throw new DomainException("Lines can only be added to Draft or Amended declarations.");
        }

        _lines.Add(line);
        _events.Add(DeclarationEvent.Create(
            Id,
            DeclarationEventType.LineAdded,
            actor,
            $"Added line {line.HsCode} ({line.Description})."));
    }

    public void AppendEvent(DeclarationEvent ev)
    {
        if (ev.DeclarationId != Id)
        {
            throw new DomainException("Event does not belong to this declaration.");
        }

        _events.Add(ev);
    }
}
