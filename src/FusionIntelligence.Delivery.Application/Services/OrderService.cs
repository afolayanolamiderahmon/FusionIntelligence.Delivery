using FusionIntelligence.Delivery.Application.Common;
using FusionIntelligence.Delivery.Application.DTOs;
using FusionIntelligence.Delivery.Application.Interfaces;
using FusionIntelligence.Delivery.Application.Mappings;
using FusionIntelligence.Delivery.Domain.Entities;
using FusionIntelligence.Delivery.Domain.Enums;
using FusionIntelligence.Delivery.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace FusionIntelligence.Delivery.Application.Services;

public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;
    private readonly IAgentRepository _agents;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orders,
        IAgentRepository agents,
        IUnitOfWork unitOfWork,
        ILogger<OrderService> logger)
    {
        _orders = orders;
        _agents = agents;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var order = new Order(request.CustomerName, request.PickupLocation, request.DropoffLocation);
        await _orders.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Order {OrderId} created for {Customer}", order.Id, order.CustomerName);
        return order.ToResponse();
    }

    public async Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _orders.GetByIdAsync(id, cancellationToken);
        return order?.ToResponse();
    }

    public async Task<PagedResult<OrderResponse>> ListAsync(int page, int pageSize, OrderStatus? status, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var paged = await _orders.ListAsync(page, pageSize, status, cancellationToken);

        var items = new List<OrderResponse>();
        foreach (var o in paged.Items)
        {
            items.Add(o.ToResponse());
        }

        return new PagedResult<OrderResponse>(
            items,
            paged.Page,
            paged.PageSize,
            paged.TotalCount);
    }

    public async Task<OrderResponse> AssignAsync(Guid orderId, Guid agentId, CancellationToken cancellationToken = default)
    {
        var order = await _orders.GetByIdAsync(orderId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Order), orderId);

        var agent = await _agents.GetByIdAsync(agentId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Agent), agentId);

        order.AssignTo(agent); 
        _orders.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Order {OrderId} assigned to agent {AgentId}", orderId, agentId);
        return order.ToResponse();
    }

    public async Task<OrderResponse> UpdateStatusAsync(Guid orderId, OrderStatus next, CancellationToken cancellationToken = default)
    {
        var order = await _orders.GetByIdAsync(orderId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Order), orderId);

        order.TransitionTo(next);
        _orders.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Order {OrderId} transitioned to {Status}", orderId, next);
        return order.ToResponse();
    }
}
