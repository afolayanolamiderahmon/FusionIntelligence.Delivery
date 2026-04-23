using FusionIntelligence.Delivery.Domain.Entities;
using FusionIntelligence.Delivery.Domain.Enums;
using FusionIntelligence.Delivery.Domain.Exceptions;
using FluentAssertions;
using Xunit;

namespace FusionIntelligence.Delivery.UnitTests;


public class OrderTransitionTests
{
    private static Order NewOrder() =>
        new("Alice", "Lagos Island", "Lekki Phase 1");

    private static Agent NewAgent(bool active = true) =>
        new("Test Agent", active);

    [Fact]
    public void New_order_starts_in_Created_status()
    {
        var order = NewOrder();
        order.Status.Should().Be(OrderStatus.Created);
        order.AssignedAgentId.Should().BeNull();
    }

    [Fact]
    public void AssignTo_moves_Created_order_to_Assigned()
    {
        var order = NewOrder();
        var agent = NewAgent();

        order.AssignTo(agent);

        order.Status.Should().Be(OrderStatus.Assigned);
        order.AssignedAgentId.Should().Be(agent.Id);
    }

    [Fact]
    public void AssignTo_inactive_agent_throws()
    {
        var order = NewOrder();
        var agent = NewAgent(active: false);

        var act = () => order.AssignTo(agent);

        act.Should().Throw<InvalidAssignmentException>()
           .WithMessage("*not active*");
    }

    [Fact]
    public void Cannot_assign_a_delivered_order()
    {
        var order = NewOrder();
        var agent = NewAgent();
        order.AssignTo(agent);
        order.TransitionTo(OrderStatus.InTransit);
        order.TransitionTo(OrderStatus.Delivered);

        var act = () => order.AssignTo(NewAgent());

        act.Should().Throw<InvalidAssignmentException>();
    }

    [Fact]
    public void Cannot_assign_a_cancelled_order()
    {
        var order = NewOrder();
        order.TransitionTo(OrderStatus.Cancelled);

        var act = () => order.AssignTo(NewAgent());

        act.Should().Throw<InvalidAssignmentException>();
    }

    [Fact]
    public void Reassigning_to_a_different_agent_while_in_transit_keeps_InTransit_status()
    {
       
        var order = NewOrder();
        var first = NewAgent();
        var second = NewAgent();

        order.AssignTo(first);
        order.TransitionTo(OrderStatus.InTransit);
        order.AssignTo(second);

        order.Status.Should().Be(OrderStatus.InTransit);
        order.AssignedAgentId.Should().Be(second.Id);
    }

    [Theory]
    [InlineData(OrderStatus.Created,   OrderStatus.Assigned,  true)]
    [InlineData(OrderStatus.Assigned,  OrderStatus.InTransit, true)]
    [InlineData(OrderStatus.InTransit, OrderStatus.Delivered, true)]
    [InlineData(OrderStatus.Created,   OrderStatus.Cancelled, true)]
    [InlineData(OrderStatus.Assigned,  OrderStatus.Cancelled, true)]
    // Forbidden:
    [InlineData(OrderStatus.Created,   OrderStatus.InTransit, false)]
    [InlineData(OrderStatus.Created,   OrderStatus.Delivered, false)]
    [InlineData(OrderStatus.InTransit, OrderStatus.Cancelled, false)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Cancelled, false)]
    [InlineData(OrderStatus.Delivered, OrderStatus.InTransit, false)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Created,   false)]
    public void Transition_matrix_matches_spec(OrderStatus from, OrderStatus to, bool allowed)
    {
       
        var order = NewOrder();
        var agent = NewAgent();

        switch (from)
        {
            case OrderStatus.Created:
            
                break;
            case OrderStatus.Assigned:
                order.AssignTo(agent);
                break;
            case OrderStatus.InTransit:
                order.AssignTo(agent);
                order.TransitionTo(OrderStatus.InTransit);
                break;
            case OrderStatus.Delivered:
                order.AssignTo(agent);
                order.TransitionTo(OrderStatus.InTransit);
                order.TransitionTo(OrderStatus.Delivered);
                break;
            case OrderStatus.Cancelled:
                order.TransitionTo(OrderStatus.Cancelled);
                break;
        }

        // Act
        var act = () => order.TransitionTo(to);

        // Assert
        if (allowed)
            act.Should().NotThrow();
        else
            act.Should().Throw<InvalidStatusTransitionException>();
    }

    [Fact]
    public void Cannot_move_to_InTransit_without_an_assigned_agent()
    {
      
        var order = NewOrder();

        var act = () => order.TransitionTo(OrderStatus.InTransit);

        act.Should().Throw<InvalidStatusTransitionException>();
    }
}
