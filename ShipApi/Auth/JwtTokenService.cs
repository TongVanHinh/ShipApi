using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ShipApi.Domain.Entities;

namespace ShipApi.Auth;

public class JwtTokenService(SymmetricSecurityKey key)
{
    public string Create(User user) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = "ShipApi",
        Audience = "shipapp",
        Claims = new Dictionary<string, object> { ["sub"] = user.Id.ToString() },
        Expires = DateTime.UtcNow.AddHours(12),
        SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
    });
}