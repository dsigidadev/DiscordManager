using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace HackerSpace.ServerManager.Web.Common;

public static class AuthDefinition
{
    private static string _key = Environment.GetEnvironmentVariable("JwtSettings_Key") ?? "fdfsfsdfdsfsdfdsfdsfdsfs";
    private static string _issuer = Environment.GetEnvironmentVariable("JwtSettings_Issuer") ?? "fd";
    private static string _audience = Environment.GetEnvironmentVariable("JwtSettings_Audience") ?? "fdfd";

    public static IServiceCollection AddAuthDefinition(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _issuer,
                    ValidAudience = _audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key))
                };
            });
        services.AddAuthorization(options =>
        {
            options.AddPolicy("ManagersRole",
                 policy => policy.RequireRole("Admin", "Bot", "Manager"));

            options.AddPolicy("BotsRole",
                 policy => policy.RequireRole("Admin", "Bot"));

        });
        return services;
    }
}
