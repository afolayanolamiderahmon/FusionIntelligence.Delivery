using FusionIntelligence.Delivery.Domain.Enums;
using FusionIntelligence.Delivery.Domain.Exceptions;

namespace FusionIntelligence.Delivery.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = default!;
    public string PickupLocation { get; private set; } = default!;
    public string DropoffLocation { get; private set; } = default!;
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Guid? AssignedAgentId { get; private set; }
    public Agent? AssignedAgent { get; private set; }

    private Order() { }

    public Order(string customerName, string pickupLocation, string dropoffLocation)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Customer name is required.", nameof(customerName));
        if (string.IsNullOrWhiteSpace(pickupLocation))
            throw new ArgumentException("Pickup location is required.", nameof(pickupLocation));
        if (string.IsNullOrWhiteSpace(dropoffLocation))
            throw new ArgumentException("Dropoff location is required.", nameof(dropoffLocation));

        Id = Guid.NewGuid();
        CustomerName = customerName.Trim();
        PickupLocation = pickupLocation.Trim();
        DropoffLocation = dropoffLocation.Trim();
        Status = OrderStatus.Created;
        CreatedAt = DateTime.UtcNow;
    }

    
    public void AssignTo(Agent agent)
    {
        ArgumentNullException.ThrowIfNull(agent);

        if (!agent.IsActive)
            throw new InvalidAssignmentException(
                $"Agent '{agent.Name}' is not active and cannot accept orders.");

        if (Status is OrderStatus.Delivered or OrderStatus.Cancelled)
            throw new InvalidAssignmentException(
                $"Cannot assign an order that is already {Status}.");

       
        if (AssignedAgentId == agent.Id && Status == OrderStatus.Assigned)
            return;

        AssignedAgentId = agent.Id;
        AssignedAgent = agent;

        if (Status == OrderStatus.Created)
            Status = OrderStatus.Assigned;

        UpdatedAt = DateTime.UtcNow;
    }

  
    public void TransitionTo(OrderStatus next)
    {
        if (next == Status)
            return; 

        if (!IsValidTransition(Status, next))
            throw new InvalidStatusTransitionException(
                $"Cannot transition order from {Status} to {next}.");

       
        if (next is OrderStatus.InTransit or OrderStatus.Delivered && AssignedAgentId is null)
            throw new InvalidStatusTransitionException(
                $"Cannot move order to {next} without an assigned delivery agent.");

        Status = next;
        UpdatedAt = DateTime.UtcNow;
    }

    internal static bool IsValidTransition(OrderStatus from, OrderStatus to) =>
        (from, to) switch
        {
            (OrderStatus.Created,   OrderStatus.Assigned)   => true,
            (OrderStatus.Assigned,  OrderStatus.InTransit)  => true,
            (OrderStatus.InTransit, OrderStatus.Delivered)  => true,
            (OrderStatus.Created,   OrderStatus.Cancelled)  => true,
            (OrderStatus.Assigned,  OrderStatus.Cancelled)  => true,
            _ => false
        };
}
