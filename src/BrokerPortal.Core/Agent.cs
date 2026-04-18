namespace BrokerPortal.Core;

public enum AgentRole
{
    Principal = 0,
    Operator = 1,
    Viewer = 2
}

public class Agent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid BrokerId { get; init; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public AgentRole Role { get; set; } = AgentRole.Operator;

    public bool CanLodge => Role is AgentRole.Principal or AgentRole.Operator;
}
