using System.Security.Claims;

namespace Market.Domain.Abstractions.Services;

public interface IAuthService
{
    string GenerateJwtToken(Dictionary<string, string> claimsDict);
    string GenerateRefreshToken();  
    ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
}