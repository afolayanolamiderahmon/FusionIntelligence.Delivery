using FusionIntelligence.Delivery.Application.Common;
using FusionIntelligence.Delivery.Application.DTOs;
using FusionIntelligence.Delivery.Application.Interfaces;
using FusionIntelligence.Delivery.Application.Services;
using FusionIntelligence.Delivery.Domain.Entities;
using FusionIntelligence.Delivery.Domain.Enums;
using FusionIntelligence.Delivery.Domain.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace FusionIntelligence.Delivery.UnitTests;


public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orders = new();
    private readonly Mock<IAgentRepository> _agents = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private OrderService CreateService() =>
        new(_orders.Object, _agents.Object, _uow.Object, NullLogger<OrderService>.Instance);

    [Fact]
    public async Task CreateAsync_persists_a_new_order_and_saves()
    {
        var svc = CreateService();
        var req = new CreateOrderRequest
        {
            CustomerName = "Bob",
            PickupLocation = "Ikeja",
            DropoffLocation = "Victoria Island"
        };

        var result = await svc.CreateAsync(req);

        result.CustomerName.Should().Be("Bob");
        result.Status.Should().Be(OrderStatus.Created);
        _orders.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AssignAsync_throws_EntityNotFound_when_order_missing()
    {
        _orders.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((Order?)null);

        var svc = CreateService();

        var act = () => svc.AssignAsync(Guid.NewGuid(), Guid.NewGuid());

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task AssignAsync_throws_EntityNotFound_when_agent_missing()
    {
        var order = new Order("x", "y", "z");
        _orders.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
               .ReturnsAsync(order);
        _agents.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((Agent?)null);

        var svc = CreateService();

        var act = () => svc.AssignAsync(order.Id, Guid.NewGuid());

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task AssignAsync_happy_path_moves_order_to_Assigned_and_saves()
    {
        var order = new Order("x", "y", "z");
        var agent = new Agent("Agent 1");

        _orders.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
               .ReturnsAsync(order);
        _agents.Setup(r => r.GetByIdAsync(agent.Id, It.IsAny<CancellationToken>()))
               .ReturnsAsync(agent);

        var svc = CreateService();
        var result = await svc.AssignAsync(order.Id, agent.Id);

        result.Status.Should().Be(OrderStatus.Assigned);
        result.AssignedAgentId.Should().Be(agent.Id);
        _orders.Verify(r => r.Update(order), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_rejects_invalid_transition()
    {
        var order = new Order("x", "y", "z"); // Created

        _orders.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
               .ReturnsAsync(order);

        var svc = CreateService();

        // Created → Delivered is not allowed.
        var act = () => svc.UpdateStatusAsync(order.Id, OrderStatus.Delivered);

        await act.Should().ThrowAsync<InvalidStatusTransitionException>();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ListAsync_clamps_pageSize_to_100()
    {
        _orders.Setup(r => r.ListAsync(1, 100, null, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new PagedResult<Order>(Array.Empty<Order>(), 1, 100, 0));

        var svc = CreateService();
        var result = await svc.ListAsync(page: 1, pageSize: 9999, status: null);

        result.PageSize.Should().Be(100);
        _orders.Verify(r => r.ListAsync(1, 100, null, It.IsAny<CancellationToken>()), Times.Once);
    }
}
