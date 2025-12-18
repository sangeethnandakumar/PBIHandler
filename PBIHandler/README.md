# PBI Handler - Fabric Pipeline Manager

A .NET 10 console application for managing Microsoft Fabric Deployment Pipelines with Azure AD authentication and intuitive Spectre Console UI.

## Features

- ?? **Azure AD Authentication**: Secure OAuth2 client credentials flow
- ?? **Pipeline Discovery**: Automatically fetches all Fabric deployment pipelines
- ?? **Smart Filtering**: Filters pipelines using regex pattern matching
- ?? **Environment Grouping**: Automatically groups pipelines by DEV and QA environments
- ? **Multi-Select UI**: Interactive pipeline selection with Spectre Console
- ?? **Token Caching**: Implements token caching to optimize authentication calls

## Configuration

Update `appsettings.json` with your Azure AD and Power BI API credentials:

```json
{
  "AppSettings": {
    "ApplicationName": "PBI Handler",
 "Version": "1.0.0"
  },
  "AzureAd": {
    "TenantId": "your-tenant-id",
  "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret",
  "AuthorityUrl": "https://login.microsoftonline.com",
    "Scope": "https://analysis.windows.net/powerbi/api/.default"
  },
  "PowerBI": {
    "ApiBaseUrl": "https://api.powerbi.com/v1.0/myorg"
},
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### Required Settings

- **TenantId**: Your Azure AD tenant ID
- **ClientId**: Service principal / application ID
- **ClientSecret**: Service principal secret
- **AuthorityUrl**: Azure AD authentication endpoint (default: https://login.microsoftonline.com)
- **Scope**: Power BI API scope (default: https://analysis.windows.net/powerbi/api/.default)
- **ApiBaseUrl**: Power BI REST API base URL (default: https://api.powerbi.com/v1.0/myorg)

## Pipeline Naming Convention

The application filters pipelines using the following regex pattern:

```
^([a-zA-Z0-9]+)_(DEV|QA)_([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12})$
```

### Pattern: `ClientName_ENV_GUID`

**Example Valid Pipelines:**
- `qaidap1_QA_e548ae0b-ca3f-42bf-8a07-dee2d3d3d275`
- `VBA_DEV_daf1ec67-02ac-4b49-8fac-227fd1ff753c`
- `devidap1_DEV_060050d6-6010-449e-8c22-9e59ecef8a24`

**Components:**
- **ClientName**: Alphanumeric identifier (no spaces)
- **ENV**: Environment - must be `DEV` or `QA`
- **GUID**: Valid UUID v4 format

Pipelines not matching this pattern are automatically excluded.

## Application Flow

1. **Authentication**
   - Authenticates using Azure AD with client credentials flow
   - Caches token for the session duration
   - Token auto-refreshes 60 seconds before expiration

2. **Pipeline Fetching**
 - Retrieves all available Fabric deployment pipelines from Power BI API
- Displays total count of pipelines found

3. **Filtering & Grouping**
   - Filters pipelines using the naming convention regex
   - Groups valid pipelines by environment (DEV, QA)
   - Displays rejected pipelines count (if any)

4. **Display & Selection**
   - Shows separate Spectre Console tables for each environment
   - Tables display: Pipeline Name, Client Name, and Environment
   - Multi-select prompt allows selecting multiple pipelines

5. **Action Menu**
   - View Selected Pipelines
   - Trigger Pipeline Deployment (coming soon)
   - Check Pipeline Status (coming soon)
   - Exit

## Project Structure

```
PBIHandler/
??? Program.cs         # Main application entry point
??? appsettings.json      # Configuration file
??? Models/
?   ??? AuthResponse.cs# Azure AD token response model
?   ??? Workspace.cs      # Workspace model (legacy)
?   ??? Pipeline.cs       # Pipeline model + parsing logic
??? Services/
?   ??? AuthService.cs    # Azure AD authentication service
?   ??? PowerBIService.cs         # Power BI API service
??? PBIHandler.csproj       # Project file

```

## Dependencies

- **Spectre.Console** (v0.54.0): Rich console UI framework
- **Microsoft.Extensions.Configuration** (v10.0.1): Configuration management
- **Microsoft.Extensions.Configuration.Json** (v10.0.1): JSON configuration provider
- **.NET 10**: Target framework

## API Models

### AuthResponse
```csharp
{
  "token_type": "Bearer",
    "expires_in": 3599,
    "ext_expires_in": 3599,
    "access_token": "eyJ0eXAi..."
}
```

### Pipeline
```csharp
{
    "id": "5344e259-28e1-4896-bbf2-4062078e4417",
    "displayName": "qaidap1_QA_e548ae0b-ca3f-42bf-8a07-dee2d3d3d275",
    "description": "Fabric Deployment Pipeline",
    "environment": "QA",           // Extracted from displayName
    "clientName": "qaidap1"        // Extracted from displayName
}
```

## Usage

1. Clone or download the project
2. Update `appsettings.json` with your credentials
3. Run the application:
   ```bash
   dotnet run
   ```
4. Follow the interactive prompts:
   - Review the authenticated pipelines grouped by environment
   - Select pipelines using spacebar (highlight) and Enter (confirm)
   - Choose an action from the menu

## Error Handling

The application includes comprehensive error handling:

- Invalid credentials: "Failed to obtain access token"
- API failures: "Failed to fetch pipelines"
- No valid pipelines: "No valid pipelines found matching the pattern"
- Network issues: Detailed exception messages with inner exception details

## Security Notes

?? **Important**: 
- Never commit `appsettings.json` with real credentials to version control
- Use environment variables or Azure Key Vault for production
- Rotate client secrets regularly
- Use least-privilege service principal permissions

## Token Caching

The `AuthService` implements intelligent token caching:
- Tokens are cached in memory for the session
- Automatic refresh 60 seconds before expiration
- No redundant authentication calls
- Fresh token obtained if cache is invalid

## Future Enhancements

- [ ] Pipeline deployment trigger functionality
- [ ] Real-time pipeline status monitoring
- [ ] Deployment history tracking
- [ ] Configuration profiles for different environments
- [ ] Logging to file
- [ ] Pipeline creation/deletion
- [ ] Environment-specific settings
- [ ] Batch operations

## Support

For issues or questions:
1. Verify Azure AD credentials in `appsettings.json`
2. Ensure service principal has Power BI API permissions
3. Check pipeline naming format matches the regex pattern
4. Review application logs for detailed error information

---

**Version**: 1.0.0  
**Target Framework**: .NET 10  
**Last Updated**: 2024
