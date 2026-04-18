namespace BrokerPortal.Core;

public class DeclarationWorkflow
{
    // Legal transitions. Keeping the graph in one place makes it trivial to audit.
    private static readonly IReadOnlyDictionary<DeclarationStatus, DeclarationStatus[]> Allowed =
        new Dictionary<DeclarationStatus, DeclarationStatus[]>
        {
            [DeclarationStatus.Draft]       = new[] { DeclarationStatus.Submitted, DeclarationStatus.Withdrawn },
            [DeclarationStatus.Submitted]   = new[] { DeclarationStatus.Accepted, DeclarationStatus.Rejected, DeclarationStatus.Withdrawn },
            [DeclarationStatus.Accepted]    = new[] { DeclarationStatus.UnderReview, DeclarationStatus.Released, DeclarationStatus.Amended },
            [DeclarationStatus.UnderReview] = new[] { DeclarationStatus.Released, DeclarationStatus.Rejected, DeclarationStatus.Amended },
            [DeclarationStatus.Amended]     = new[] { DeclarationStatus.Submitted, DeclarationStatus.Withdrawn },
            [DeclarationStatus.Released]    = Array.Empty<DeclarationStatus>(),
            [DeclarationStatus.Rejected]    = new[] { DeclarationStatus.Amended },
            [DeclarationStatus.Withdrawn]   = Array.Empty<DeclarationStatus>()
        };

    public bool CanTransition(DeclarationStatus from, DeclarationStatus to) =>
        Allowed.TryGetValue(from, out var next) && next.Contains(to);

    public void Transition(Declaration declaration, DeclarationStatus to, string actor, string? reason = null)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        if (string.IsNullOrWhiteSpace(actor))
        {
            throw new DomainException("Actor is required for a status transition.");
        }

        var from = declaration.Status;
        if (!CanTransition(from, to))
        {
            throw new InvalidTransitionException(from, to);
        }

        declaration.Status = to;

        if (to == DeclarationStatus.Submitted && declaration.LodgedOn is null)
        {
            declaration.LodgedOn = DateTimeOffset.UtcNow;
        }

        var message = string.IsNullOrWhiteSpace(reason)
            ? $"{from} -> {to}"
            : $"{from} -> {to}: {reason}";

        declaration.AppendEvent(DeclarationEvent.Create(
            declaration.Id,
            DeclarationEventType.StatusChanged,
            actor,
            message));
    }
}
