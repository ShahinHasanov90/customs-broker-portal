using BrokerPortal.Core;
using Xunit;

namespace BrokerPortal.Tests;

public class DeclarationWorkflowTests
{
    private readonly DeclarationWorkflow _workflow = new();

    private static Declaration NewDeclaration() => new()
    {
        BrokerId = Guid.NewGuid(),
        ClientImporterId = Guid.NewGuid(),
        ReferenceNumber = "REF-0001"
    };

    [Fact]
    public void DraftToSubmitted_IsLegalAndStampsLodgedOn()
    {
        var d = NewDeclaration();

        _workflow.Transition(d, DeclarationStatus.Submitted, "agent@test");

        Assert.Equal(DeclarationStatus.Submitted, d.Status);
        Assert.NotNull(d.LodgedOn);
        Assert.Single(d.Events);
        Assert.Equal(DeclarationEventType.StatusChanged, d.Events[0].Type);
    }

    [Fact]
    public void SubmittedToAccepted_IsLegal()
    {
        var d = NewDeclaration();
        _workflow.Transition(d, DeclarationStatus.Submitted, "agent@test");

        _workflow.Transition(d, DeclarationStatus.Accepted, "regulator@test");

        Assert.Equal(DeclarationStatus.Accepted, d.Status);
        Assert.Equal(2, d.Events.Count);
    }

    [Fact]
    public void AcceptedToReleased_IsLegal()
    {
        var d = NewDeclaration();
        _workflow.Transition(d, DeclarationStatus.Submitted, "agent@test");
        _workflow.Transition(d, DeclarationStatus.Accepted, "regulator@test");

        _workflow.Transition(d, DeclarationStatus.Released, "regulator@test");

        Assert.Equal(DeclarationStatus.Released, d.Status);
    }

    [Fact]
    public void ReleasedIsTerminal_CannotMoveAnywhere()
    {
        var d = NewDeclaration();
        _workflow.Transition(d, DeclarationStatus.Submitted, "a");
        _workflow.Transition(d, DeclarationStatus.Accepted, "a");
        _workflow.Transition(d, DeclarationStatus.Released, "a");

        Assert.Throws<InvalidTransitionException>(() =>
            _workflow.Transition(d, DeclarationStatus.Draft, "a"));
        Assert.Throws<InvalidTransitionException>(() =>
            _workflow.Transition(d, DeclarationStatus.Amended, "a"));
    }

    [Fact]
    public void WithdrawnIsTerminal()
    {
        var d = NewDeclaration();
        _workflow.Transition(d, DeclarationStatus.Withdrawn, "a", "no longer needed");

        Assert.Throws<InvalidTransitionException>(() =>
            _workflow.Transition(d, DeclarationStatus.Submitted, "a"));
    }

    [Fact]
    public void DraftCannotSkipToAccepted()
    {
        var d = NewDeclaration();
        Assert.Throws<InvalidTransitionException>(() =>
            _workflow.Transition(d, DeclarationStatus.Accepted, "a"));
    }

    [Fact]
    public void CanTransition_MatchesTransition()
    {
        Assert.True(_workflow.CanTransition(DeclarationStatus.Draft, DeclarationStatus.Submitted));
        Assert.True(_workflow.CanTransition(DeclarationStatus.Rejected, DeclarationStatus.Amended));
        Assert.False(_workflow.CanTransition(DeclarationStatus.Released, DeclarationStatus.Draft));
        Assert.False(_workflow.CanTransition(DeclarationStatus.Draft, DeclarationStatus.Released));
    }

    [Fact]
    public void Transition_RequiresActor()
    {
        var d = NewDeclaration();
        Assert.Throws<DomainException>(() =>
            _workflow.Transition(d, DeclarationStatus.Submitted, ""));
    }

    [Fact]
    public void RejectedCanBeAmendedAndResubmitted()
    {
        var d = NewDeclaration();
        _workflow.Transition(d, DeclarationStatus.Submitted, "a");
        _workflow.Transition(d, DeclarationStatus.Rejected, "regulator");
        _workflow.Transition(d, DeclarationStatus.Amended, "a");
        _workflow.Transition(d, DeclarationStatus.Submitted, "a");

        Assert.Equal(DeclarationStatus.Submitted, d.Status);
    }
}
