using Microsoft.Extensions.Configuration;
using PBIHandler.Models;
using System.Text.Json;

namespace PBIHandler.Services;

public interface IPowerBIService
{
    Task<List<Workspace>> GetWorkspacesAsync(string accessToken);
    Task<List<Pipeline>> GetPipelinesAsync(string accessToken);
    Task<PipelineDetails?> GetPipelineDetailsAsync(string pipelineId, string accessToken);
    Task DeletePipelineAsync(string pipelineId, string accessToken);
    Task DeleteWorkspaceAsync(string workspaceId, string accessToken);
}

public class PowerBIService : IPowerBIService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public PowerBIService(IConfiguration configuration)
    {
        _configuration = configuration;
        _httpClient = new HttpClient();
    }

    public async Task<List<Workspace>> GetWorkspacesAsync(string accessToken)
    {
        var apiBaseUrl = _configuration["PowerBI:ApiBaseUrl"];
        var groupsUrl = $"{apiBaseUrl}/groups";

        var request = new HttpRequestMessage(HttpMethod.Get, groupsUrl);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var workspacesResponse = JsonSerializer.Deserialize<WorkspacesResponse>(jsonContent);
            return workspacesResponse?.value ?? new List<Workspace>();
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to fetch workspaces: {ex.Message}", ex);
        }
    }

    public async Task<List<Pipeline>> GetPipelinesAsync(string accessToken)
    {
        var apiBaseUrl = _configuration["PowerBI:ApiBaseUrl"];
        var pipelinesUrl = $"{apiBaseUrl}/pipelines";

        var request = new HttpRequestMessage(HttpMethod.Get, pipelinesUrl);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var pipelinesResponse = JsonSerializer.Deserialize<PipelinesResponse>(jsonContent);
            return pipelinesResponse?.value ?? new List<Pipeline>();
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to fetch pipelines: {ex.Message}", ex);
        }
    }

    public async Task<PipelineDetails?> GetPipelineDetailsAsync(string pipelineId, string accessToken)
    {
        var fabricApiUrl = _configuration["Fabric:ApiBaseUrl"] ?? "https://api.fabric.microsoft.com/v1";
        var detailsUrl = $"{fabricApiUrl}/deploymentPipelines/{pipelineId}";

        var request = new HttpRequestMessage(HttpMethod.Get, detailsUrl);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        request.Headers.Add("Content-Type", "application/json");

        try
        {
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var pipelineDetails = JsonSerializer.Deserialize<PipelineDetails>(jsonContent);
            return pipelineDetails;
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to fetch pipeline details for {pipelineId}: {ex.Message}", ex);
        }
    }

    public async Task DeletePipelineAsync(string pipelineId, string accessToken)
    {
        var apiBaseUrl = _configuration["PowerBI:ApiBaseUrl"];
        var deleteUrl = $"{apiBaseUrl}/pipelines/{pipelineId}";

        var request = new HttpRequestMessage(HttpMethod.Delete, deleteUrl);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to delete pipeline {pipelineId}: {ex.Message}", ex);
        }
    }

    public async Task DeleteWorkspaceAsync(string workspaceId, string accessToken)
    {
        var apiBaseUrl = _configuration["PowerBI:ApiBaseUrl"];
        var deleteUrl = $"{apiBaseUrl}/groups/{workspaceId}";

        var request = new HttpRequestMessage(HttpMethod.Delete, deleteUrl);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to delete workspace {workspaceId}: {ex.Message}", ex);
        }
    }
}
