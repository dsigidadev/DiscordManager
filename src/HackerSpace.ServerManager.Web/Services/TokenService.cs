using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Web.Common.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HackerSpace.ServerManager.Web.Services;

public class TokenService : ITokenService
{
    private static string _key = Environment.GetEnvironmentVariable("JwtSettings_Key");
    private static string _issuer = Environment.GetEnvironmentVariable("JwtSettings_Issuer");
    private static string _audience = Environment.GetEnvironmentVariable("JwtSettings_Audience");

    public string GetToken(Account account)
    {
        var symmetrickey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
        var credentials = new SigningCredentials(symmetrickey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.SerialNumber, account.Id.ToString()),
            new Claim(ClaimTypes.GivenName, account.Name),
            new Claim(ClaimTypes.Role, account.Roles.ToString()),
        };
        var token = new JwtSecurityToken(
            _issuer,
            _audience,
            claims,
            expires: DateTime.Now.AddMinutes(60),
            signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
