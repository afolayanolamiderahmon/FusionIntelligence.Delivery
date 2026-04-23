using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FusionIntelligence.Delivery.Application.DTOs;
using FusionIntelligence.Delivery.Application.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FusionIntelligence.Delivery.Infrastructure.Auth;

public sealed class JwtTokenService : IAuthService
{
    private readonly JwtOptions _jwt;
    private readonly DemoCredentialsOptions _demo;

    public JwtTokenService(IOptions<JwtOptions> jwt, IOptions<DemoCredentialsOptions> demo)
    {
        _jwt = jwt.Value;
        _demo = demo.Value;
    }

    public TokenResponse? Authenticate(string username, string password)
    {
        
        var userMatch = string.Equals(username, _demo.Username, StringComparison.Ordinal);
        var passMatch = string.Equals(password, _demo.Password, StringComparison.Ordinal);
        if (!(userMatch && passMatch)) return null;

        var expiry = DateTime.UtcNow.AddHours(_jwt.AccessTokenHours);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: expiry,
            signingCredentials: creds);

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return new TokenResponse(jwt, expiry);
    }
}
