using Microsoft.Extensions.Configuration;
using PBIHandler.Models;
using System.Text.Json;

namespace PBIHandler.Services;

public interface IAuthService
{
    Task<string> GetAccessTokenAsync();
}

public class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private string? _cachedToken;
  private DateTime _tokenExpiry = DateTime.MinValue;

    public AuthService(IConfiguration configuration)
    {
   _configuration = configuration;
     _httpClient = new HttpClient();
    }

    public async Task<string> GetAccessTokenAsync()
    {
        // Return cached token if still valid
     if (!string.IsNullOrEmpty(_cachedToken) && DateTime.UtcNow < _tokenExpiry)
        {
            return _cachedToken;
        }

  var tenantId = _configuration["AzureAd:TenantId"];
    var clientId = _configuration["AzureAd:ClientId"];
 var clientSecret = _configuration["AzureAd:ClientSecret"];
        var authorityUrl = _configuration["AzureAd:AuthorityUrl"];
        var scope = _configuration["AzureAd:Scope"];

        var tokenUrl = $"{authorityUrl}/{tenantId}/oauth2/v2.0/token";

        var content = new FormUrlEncodedContent(new[]
        {
        new KeyValuePair<string, string>("grant_type", "client_credentials"),
            new KeyValuePair<string, string>("client_id", clientId!),
            new KeyValuePair<string, string>("client_secret", clientSecret!),
       new KeyValuePair<string, string>("scope", scope!)
        });

        try
        {
   var response = await _httpClient.PostAsync(tokenUrl, content);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var authResponse = JsonSerializer.Deserialize<AuthResponse>(jsonContent);
            _cachedToken = authResponse!.access_token;
 _tokenExpiry = DateTime.UtcNow.AddSeconds(authResponse.expires_in - 60);

   return _cachedToken;
   }
        catch (HttpRequestException ex)
      {
 throw new Exception($"Failed to obtain access token: {ex.Message}", ex);
     }
    }
}
