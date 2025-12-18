using Microsoft.Extensions.Configuration;
using PBIHandler.Services;
using PBIHandler.Models;
using Spectre.Console;

// Build configuration from appsettings.json
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Initialize services
var authService = new AuthService(configuration);
var powerBIService = new PowerBIService(configuration);

try
{
    // Display welcome banner
    AnsiConsole.WriteLine("Welcome to PBI Handler");
    AnsiConsole.WriteLine($"Version: {configuration["AppSettings:Version"]}\n");

    // Step 1: Get access token
    AnsiConsole.WriteLine("Authenticating with Azure AD...");
    var accessToken = await authService.GetAccessTokenAsync();
    AnsiConsole.WriteLine("Successfully authenticated!\n");

    // Step 2: Fetch pipelines
    AnsiConsole.WriteLine("Fetching Fabric pipelines...");
    var allPipelines = await powerBIService.GetPipelinesAsync(accessToken);
    AnsiConsole.WriteLine($"Found {allPipelines.Count} pipelines!\n");

    // Step 3: Filter and group pipelines by environment
    var groupedPipelines = PipelineParser.FilterAndGroupPipelines(allPipelines);
    
    if (groupedPipelines.Count == 0)
    {
        AnsiConsole.WriteLine("No valid pipelines found matching the pattern: ClientName_ENV_GUID");
        AnsiConsole.WriteLine("Example: qaidap1_QA_e548ae0b-ca3f-42bf-8a07-dee2d3d3d275");
        Console.ReadKey();
        return;
    }

    // Step 4: Build pipeline choices list
    var allPipelineChoices = new List<string>();
    foreach (var env in groupedPipelines.OrderBy(x => x.Key))
    {
        foreach (var pipeline in env.Value)
        {
            allPipelineChoices.Add($"{env.Key} - {pipeline.displayName}");
        }
    }

    // Step 5: Multi-select pipelines with red header
    AnsiConsole.MarkupLine("\n[red]Choose client pipelines and workspaces to delete:[/]\n");
    
    var selectedPipelines = AnsiConsole.Prompt(
        new MultiSelectionPrompt<string>()
            .Title("Select pipelines:")
            .PageSize(10)
            .MoreChoicesText("(Move up and down to reveal more pipelines)")
            .InstructionsText("(Press spacebar to toggle, enter to accept)")
            .AddChoices(allPipelineChoices));

    AnsiConsole.WriteLine($"\nYou selected {selectedPipelines.Count} pipeline(s):");
    foreach (var pipeline in selectedPipelines)
    {
        AnsiConsole.WriteLine($"  - {pipeline}");
    }

    // Step 6: Confirmation
    AnsiConsole.MarkupLine("\n[red]Are you sure you want to delete these pipelines?[/]");
    var confirmation = AnsiConsole.Ask<string>("Type 'DELETE' to confirm (or press Enter to cancel):");

    if (confirmation?.Equals("DELETE", StringComparison.OrdinalIgnoreCase) ?? false)
    {
        AnsiConsole.WriteLine("\nStarting deletion process...\n");
   
        // Step 7: Process deletions
        int successCount = 0;
        int failureCount = 0;

        foreach (var selectedPipelineName in selectedPipelines)
        {
            try
            {
                // Extract the display name from format "ENV - displayname"
                var displayName = selectedPipelineName.Contains(" - ") 
                    ? selectedPipelineName.Split(" - ")[1] 
                    : selectedPipelineName;

                // Find the pipeline ID from allPipelines
                var pipeline = allPipelines.FirstOrDefault(p => p.displayName == displayName);
                if (pipeline?.id == null)
                {
                    AnsiConsole.WriteLine($"  ! Skipped: {displayName} (pipeline ID not found)");
                    failureCount++;
                    continue;
                }

                AnsiConsole.WriteLine($"Processing: {displayName}");

                // Get pipeline details
                AnsiConsole.WriteLine($"  - Getting pipeline details...");
                var pipelineDetails = await powerBIService.GetPipelineDetailsAsync(pipeline.id, accessToken);

                if (pipelineDetails?.stages == null || pipelineDetails.stages.Count < 3)
                {
                    AnsiConsole.WriteLine($"  ! Error: Invalid stage structure");
                    failureCount++;
                    continue;
                }

                // Extract workspace IDs
                var csbStage = pipelineDetails.stages.FirstOrDefault(s => s.order == 1);
                var nonCsbStage = pipelineDetails.stages.FirstOrDefault(s => s.order == 2);

                if (csbStage?.workspaceId == null || nonCsbStage?.workspaceId == null)
                {
                    AnsiConsole.WriteLine($"  ! Error: Missing workspace IDs");
                    failureCount++;
                    continue;
                }

                // Delete in order: Pipeline -> NonCSB Workspace -> CSB Workspace
                AnsiConsole.WriteLine($"  - Deleting pipeline...");
                await powerBIService.DeletePipelineAsync(pipeline.id, accessToken);

                AnsiConsole.WriteLine($"  - Deleting NON-CSB workspace ({nonCsbStage.workspaceName})...");
                await powerBIService.DeleteWorkspaceAsync(nonCsbStage.workspaceId, accessToken);

                AnsiConsole.WriteLine($"  - Deleting CSB workspace ({csbStage.workspaceName})...");
                await powerBIService.DeleteWorkspaceAsync(csbStage.workspaceId, accessToken);

                AnsiConsole.MarkupLine($"[green]? Successfully deleted: {displayName}[/]\n");
                successCount++;
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]? Failed to delete {selectedPipelineName}: {ex.Message}[/]\n");
                failureCount++;
            }
        }

        // Final summary
        AnsiConsole.WriteLine("\n=====================================");
        AnsiConsole.MarkupLine($"[green]Deletion Summary[/]");
        AnsiConsole.WriteLine("=====================================");
        AnsiConsole.MarkupLine($"[green]Successfully deleted: {successCount}[/]");
        if (failureCount > 0)
        {
            AnsiConsole.MarkupLine($"[red]Failed: {failureCount}[/]");
        }
        AnsiConsole.WriteLine("=====================================\n");
    }
    else
    {
        AnsiConsole.WriteLine("\nOperation cancelled.");
    }

    AnsiConsole.WriteLine("Press any key to exit...");
    Console.ReadKey();
}
catch (Exception ex)
{
    AnsiConsole.WriteLine($"Error: {ex.Message}");
    AnsiConsole.WriteException(ex);
    Console.ReadKey();
}
