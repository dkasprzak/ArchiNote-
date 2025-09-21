using System.Security.Claims;
using System.Text;
using ArchiNote.Application.Abstractions.Authentication;
using ArchiNote.Domain.OrganizationUsers;
using ArchiNote.Domain.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ArchiNote.Infrastructure.Authentication;

internal sealed class TokenProvider(IConfiguration configuration) : ITokenProvider
{
    public string Create(User user, Guid? activeOrganizationId = null)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email)
        };

        // format "orgId:role"
        foreach (var orgUser in user.OrganizationUsers)
        {
            claims.Add(new("org_role", $"{orgUser.OrganizationId}:{orgUser.Role}"));
        }
        
        if (activeOrganizationId.HasValue)
        {
            claims.Add(new("active_org", activeOrganizationId.Value.ToString()));
            claims.Add(new("context", "employee"));
        }    
        else if (user.OrganizationUsers.Any(ou => ou.Role == Role.Customer))
        {
            claims.Add(new("context", "customer"));
        }

        return CreateToken(claims, GetStandardTokenExpiry());
    }

    public string CreateTemporary(User user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("token_type", "temporary"),
            new("context", "organization_selection")
        };

        foreach (var orgUser in user.OrganizationUsers.Where(ou => ou.Role != Role.Customer))
        {
            claims.Add(new("avaliable_org", $"{orgUser.OrganizationId}:{orgUser.Role}"));
        }
        
        return CreateToken(claims, TimeSpan.FromMinutes(5));
    }

    private string CreateToken(IList<Claim> claims, TimeSpan expiry)
    {
        var secretKey = configuration["Jwt:Secret"];
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:ExpirationInMinutes")),
            SigningCredentials = credentials,
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"]
        };
        
        var handler = new JsonWebTokenHandler();
        var token = handler.CreateToken(tokenDescriptor);

        return token;
    }
    
    private TimeSpan GetStandardTokenExpiry()
    {
        var minutes = configuration.GetValue("Jwt:ExpirationInMinutes", 60);
        return TimeSpan.FromMinutes(minutes);
    }
}