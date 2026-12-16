using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Inventory.API.Models;
using Microsoft.IdentityModel.Tokens;

namespace Inventory.API.Services;

public sealed class JwtService(IConfiguration configuration)
{
    public string CreateToken(User user)
    {
        var section = configuration.GetSection("Jwt");
        var key = section["Key"] ?? throw new InvalidOperationException("JWT key is not configured.");
        var claims = new[]
        {
            new Claim("UserId", user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("CompanyId", user.CompanyId.ToString())
        };
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(section["Issuer"], section["Audience"], claims,
            expires: DateTime.UtcNow.AddMinutes(section.GetValue("ExpiresInMinutes", 60)), signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}