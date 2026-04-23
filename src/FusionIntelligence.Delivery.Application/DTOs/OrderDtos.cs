using System.ComponentModel.DataAnnotations;
using FusionIntelligence.Delivery.Domain.Enums;

namespace FusionIntelligence.Delivery.Application.DTOs;


public class CreateOrderRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string CustomerName { get; set; } = default!;

    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string PickupLocation { get; set; } = default!;

    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string DropoffLocation { get; set; } = default!;
}

public class AssignOrderRequest
{
    [Required]
    public Guid AgentId { get; set; }
}

public class UpdateOrderStatusRequest
{
    [Required]
    public OrderStatus Status { get; set; }
}
public class OrderResponse
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = default!;
    public string PickupLocation { get; set; } = default!;
    public string DropoffLocation { get; set; } = default!;
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? AssignedAgentId { get; set; }
    public string? AssignedAgentName { get; set; }
}