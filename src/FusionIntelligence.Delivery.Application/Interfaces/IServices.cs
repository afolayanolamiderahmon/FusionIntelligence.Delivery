using FusionIntelligence.Delivery.Application.Common;
using FusionIntelligence.Delivery.Application.DTOs;
using FusionIntelligence.Delivery.Domain.Enums;

namespace FusionIntelligence.Delivery.Application.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken CancellationToken = default);
    Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken CancellationToken = default);
    Task<PagedResult<OrderResponse>> ListAsync(int page, int pageSize, OrderStatus? status, CancellationToken CancellationToken  = default);
    Task<OrderResponse> AssignAsync(Guid orderId, Guid agentId, CancellationToken CancellationToken = default);
    Task<OrderResponse> UpdateStatusAsync(Guid orderId, OrderStatus next, CancellationToken CancellationToken = default);
}

public interface IAgentService
{
    Task<AgentResponse> CreateAsync(CreateAgentRequest request, CancellationToken CancellationToken = default);
    Task<AgentResponse?> GetByIdAsync(Guid id, CancellationToken CancellationToken = default);
    Task<IReadOnlyList<AgentResponse>> ListAsync(CancellationToken CancellationToken = default);
    Task<AgentResponse> UpdateAsync(Guid id, UpdateAgentRequest request, CancellationToken CancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken CancellationToken = default);
}

public interface IAuthService
{
   
    TokenResponse? Authenticate(string username, string password);
}
