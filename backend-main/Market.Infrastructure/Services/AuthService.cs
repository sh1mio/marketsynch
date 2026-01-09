using Market.Domain.Abstractions.Services;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Market.Infrastructure.Services;

public class AuthService : IAuthService
{
    public string GenerateJwtToken(Dictionary<string, string> claimsDict)
    {
        var securityKey = GetSymmetricSecurityKey();

        var credentials = new SigningCredentials(
            securityKey, SecurityAlgorithms.HmacSha256);

        List<Claim> claims = [];

        foreach (var claim in claimsDict)
            if (claim.Key == "Role")
                claims.Add(new Claim(ClaimsIdentity.DefaultRoleClaimType, claim.Value));
            else
                claims.Add(new Claim(claim.Key, claim.Value));

        var token = new JwtSecurityToken(
            claims : claims,
            expires: DateTime.Now.AddHours(3),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
    
    public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = GetTokenValidationParameters();
        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
        if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            throw new SecurityTokenException("Некорректный токен");
        return principal;
    } 

    public static TokenValidationParameters GetTokenValidationParameters()
    {
        return new TokenValidationParameters
        {
            ValidateAudience = false, //you might want to validate the audience and issuer depending on your use case
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = GetSymmetricSecurityKey(),
            ValidateLifetime = false //here we are saying that we don't care about the token's expiration date
        };
    }

    public static SymmetricSecurityKey GetSymmetricSecurityKey()
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes("secret_secret_secret_secret_secret_secret_secret_secret_secret_secret_secret_secret"));
    }
}
