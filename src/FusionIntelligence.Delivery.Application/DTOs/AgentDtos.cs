using System.ComponentModel.DataAnnotations;

namespace FusionIntelligence.Delivery.Application.DTOs;

public class CreateAgentRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; } = true;
}

public class UpdateAgentRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; }
}

public class AgentResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
