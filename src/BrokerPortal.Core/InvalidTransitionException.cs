namespace BrokerPortal.Core;

public class InvalidTransitionException : DomainException
{
    public DeclarationStatus From { get; }
    public DeclarationStatus To { get; }

    public InvalidTransitionException(DeclarationStatus from, DeclarationStatus to)
        : base($"Illegal declaration transition: {from} -> {to}.")
    {
        From = from;
        To = to;
    }
}
