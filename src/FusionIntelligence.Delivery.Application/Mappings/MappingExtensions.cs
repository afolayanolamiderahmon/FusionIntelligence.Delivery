using FusionIntelligence.Delivery.Application.DTOs;
using FusionIntelligence.Delivery.Domain.Entities;

namespace FusionIntelligence.Delivery.Application.Mappings;


public static class MappingExtensions
{
    public static OrderResponse ToResponse(this Order order) => new OrderResponse
    {
        Id = order.Id,
        CustomerName = order.CustomerName,
        PickupLocation = order.PickupLocation,
        DropoffLocation = order.DropoffLocation,
        Status = order.Status,
        CreatedAt = order.CreatedAt,
        UpdatedAt = order.UpdatedAt,
        AssignedAgentId = order.AssignedAgentId,
        AssignedAgentName = order.AssignedAgent?.Name
    };

    public static AgentResponse ToResponse(this Agent agent) => new AgentResponse
    {
        Id = agent.Id,
        Name = agent.Name,
        IsActive = agent.IsActive,
        CreatedAt = agent.CreatedAt
    };
}
