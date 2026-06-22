using System.Threading.Tasks;
using Demo.Contracts;
using Demo.Contracts.Auth;

namespace Demo.Domain.Features.AuthFeature;

public interface IAuthService
{
    Task<Result<AuthTokenResponse>> LoginAsync(LoginRequest request);
    Task<Result<bool>> RegisterAsync(RegisterRequest request);
    Task<Result<AuthTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request);
    Task<Result<bool>> LogoutAsync(LogoutRequest request);
}
