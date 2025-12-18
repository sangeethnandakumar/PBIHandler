using System.Text.RegularExpressions;

namespace PBIHandler.Models;

public class Pipeline
{
    public string? id { get; set; }
    public string? displayName { get; set; }
    public string? description { get; set; }
    
    /// <summary>
    /// Environment extracted from displayName (DEV or QA)
    /// </summary>
    public string? Environment { get; set; }
    
    /// <summary>
    /// Client name extracted from displayName
    /// </summary>
    public string? ClientName { get; set; }
}

public class PipelinesResponse
{
    public string? @odata { get; set; }
    public List<Pipeline>? value { get; set; }
}

/// <summary>
/// Pipeline filtering and parsing utility
/// </summary>
public static class PipelineParser
{
    /// <summary>
    /// Regex pattern to match: ClientName_ENV_GUID
    /// Example: qaidap1_QA_e548ae0b-ca3f-42bf-8a07-dee2d3d3d275
    /// </summary>
    private static readonly Regex PipelinePattern = new(
   @"^([a-zA-Z0-9]+)_(DEV|QA)_([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12})$",
  RegexOptions.IgnoreCase | RegexOptions.Compiled
  );

    /// <summary>
    /// Validates and parses a pipeline displayName
    /// </summary>
    public static bool TryParsePipeline(Pipeline pipeline)
    {
        if (string.IsNullOrWhiteSpace(pipeline.displayName))
            return false;

        var match = PipelinePattern.Match(pipeline.displayName);
 if (!match.Success)
            return false;

        pipeline.ClientName = match.Groups[1].Value;
     pipeline.Environment = match.Groups[2].Value.ToUpperInvariant();
        
        return true;
    }

    /// <summary>
    /// Filters and groups pipelines by environment
    /// </summary>
    public static Dictionary<string, List<Pipeline>> FilterAndGroupPipelines(List<Pipeline> allPipelines)
    {
        var validPipelines = allPipelines
            .Where(p => TryParsePipeline(p))
          .ToList();

        return validPipelines
            .GroupBy(p => p.Environment!)
      .OrderBy(g => g.Key)
          .ToDictionary(g => g.Key, g => g.OrderBy(p => p.ClientName).ToList());
    }
}
