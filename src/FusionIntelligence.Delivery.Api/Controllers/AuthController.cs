using FusionIntelligence.Delivery.Application.DTOs;
using FusionIntelligence.Delivery.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FusionIntelligence.Delivery.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<TokenResponse> Login([FromBody] LoginRequest request)
    {
        var token = _auth.Authenticate(request.Username, request.Password);
        return token is null ? Unauthorized() : Ok(token);
    }
}
