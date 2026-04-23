using FusionIntelligence.Delivery.Application.DTOs;
using FusionIntelligence.Delivery.Application.Interfaces;
using FusionIntelligence.Delivery.Application.Mappings;
using FusionIntelligence.Delivery.Domain.Entities;
using FusionIntelligence.Delivery.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using System.Threading;

namespace FusionIntelligence.Delivery.Application.Services;

public sealed class AgentService : IAgentService
{
    private readonly IAgentRepository _agents;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AgentService> _logger;

    public AgentService(IAgentRepository agents, IUnitOfWork unitOfWork, ILogger<AgentService> logger)
    {
        _agents = agents;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<AgentResponse> CreateAsync(CreateAgentRequest request, CancellationToken cancellationToken = default)
    {
        var agent = new Agent(request.Name, request.IsActive);
        await _agents.AddAsync(agent, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Agent {AgentId} created: {Name}", agent.Id, agent.Name);
        return agent.ToResponse();
    }

    public async Task<AgentResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var agent = await _agents.GetByIdAsync(id, cancellationToken);
        return agent?.ToResponse();
    }

    public async Task<IReadOnlyList<AgentResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var agents = await _agents.ListAsync(cancellationToken);
        return agents.Select(a => a.ToResponse()).ToList();
    }

    public async Task<AgentResponse> UpdateAsync(Guid id, UpdateAgentRequest request, CancellationToken cancellationToken = default)
    {
        var agent = await _agents.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Agent), id);

        agent.Rename(request.Name);
        if (request.IsActive) agent.Activate(); else agent.Deactivate();

        _agents.Update(agent);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return agent.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var agent = await _agents.GetByIdAsync(id, cancellationToken);
        if (agent is null) return false;

        _agents.Remove(agent);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Agent {AgentId} deleted", id);
        return true;
    }
}
