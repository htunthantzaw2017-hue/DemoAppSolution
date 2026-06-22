using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Shared.Auth
{
    public interface IJwtProvider
    {
        string GenerateAccessToken(string userId, string userName, string roleCode, int expireMinutes);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
