using FusionIntelligence.Delivery.Application.DTOs;
using FusionIntelligence.Delivery.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FusionIntelligence.Delivery.Api.Controllers;

[ApiController]
[Route("api/agents")]
[Produces("application/json")]
public sealed class AgentsController : ControllerBase
{
    private readonly IAgentService _agents;

    public AgentsController(IAgentService agents) => _agents = agents;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AgentResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AgentResponse>>> List(CancellationToken cancellationToken) =>
        Ok(await _agents.ListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AgentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AgentResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        var agent = await _agents.GetByIdAsync(id, cancellationToken);
        return agent is null ? NotFound() : Ok(agent);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(AgentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AgentResponse>> Create(
        [FromBody] CreateAgentRequest request, CancellationToken cancellationToken)
    {
        var created = await _agents.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(AgentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AgentResponse>> Update(
        Guid id, [FromBody] UpdateAgentRequest request, CancellationToken cancellationToken)
    {
        var updated = await _agents.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var removed = await _agents.DeleteAsync(id, cancellationToken);
        return removed ? NoContent() : NotFound();
    }
}
