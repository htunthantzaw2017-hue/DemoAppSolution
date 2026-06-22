using System.Net.Http.Json;
using Demo.Contracts;
using Demo.Contracts.Features.AdminUserFeature;
using Microsoft.Extensions.Logging;

namespace Demo.Web.Services;

public class AdminUserClientService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AdminUserClientService> _logger;

    public AdminUserClientService(HttpClient httpClient, ILogger<AdminUserClientService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<AdminUserDto>> GetAllAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/adminuser");
            if (response.IsSuccessStatusCode)
            {
                var wrapper = await response.Content.ReadFromJsonAsync<Result<List<AdminUserDto>>>();
                if (wrapper?.IsSuccess == true && wrapper.Data != null)
                {
                    return wrapper.Data;
                }
                _logger.LogWarning("API returned error: {Message}", wrapper?.Message);
            }
            else
            {
                _logger.LogWarning("API returned status code: {StatusCode}", response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling API");
        }
        return new();
    }
}
