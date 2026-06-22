using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Demo.Contracts;
using Demo.Contracts.Auth;

namespace Demo.Web.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly IJSRuntime _jsRuntime;
    private readonly ILogger<AuthService> _logger;
    private readonly CustomAuthStateProvider _authStateProvider;
    private const string TokenKey = "authToken";
    private const string RefreshTokenKey = "refreshToken";
    private const string UserNameKey = "userName";
    private const string RoleKey = "userRole";

    public AuthService(HttpClient httpClient, IJSRuntime jsRuntime, ILogger<AuthService> logger, CustomAuthStateProvider authStateProvider)
    {
        _httpClient = httpClient;
        _jsRuntime = jsRuntime;
        _logger = logger;
        _authStateProvider = authStateProvider;
    }

    public async Task<bool> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);

            if (response.IsSuccessStatusCode)
            {
                var wrapper = await response.Content.ReadFromJsonAsync<Result<AuthTokenResponse>>();
                if (wrapper?.IsSuccess == true && wrapper.Data != null && !string.IsNullOrEmpty(wrapper.Data.AccessToken))
                {
                    var data = wrapper.Data;
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, data.AccessToken);
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", RefreshTokenKey, data.RefreshToken);
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", UserNameKey, data.UserName);
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", RoleKey, data.RoleCode);
                    _authStateProvider.NotifyUserLoggedIn(data.UserName, data.RoleCode);
                    return true;
                }
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogWarning("Login failed. Status: {StatusCode}, Reason: {Error}", response.StatusCode, errorContent);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during authentication.");
            return false;
        }
    }

    public async Task<bool> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during registration.");
            return false;
        }
    }

    public async Task<bool> TryRestoreAuthStateAsync()
    {
        try
        {
            var userName = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", UserNameKey);
            var role = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", RoleKey);
            if (!string.IsNullOrEmpty(userName))
            {
                _authStateProvider.NotifyUserLoggedIn(userName, role ?? "User");
                return true;
            }
        }
        catch
        {
            // JS interop not available (e.g. during prerendering)
        }
        return false;
    }

    public async Task LogoutAsync()
    {
        try
        {
            var refreshToken = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", RefreshTokenKey);
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _httpClient.PostAsJsonAsync("api/auth/logout", new LogoutRequest { RefreshToken = refreshToken });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API logout failed, proceeding with local token removal.");
        }
        finally
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", RefreshTokenKey);
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", UserNameKey);
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", RoleKey);
            _authStateProvider.NotifyUserLoggedOut();
        }
    }
}