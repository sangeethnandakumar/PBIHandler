namespace PBIHandler.Models;

public class Stage
{
    public string? id { get; set; }
    public int order { get; set; }
    public string? displayName { get; set; }
    public string? description { get; set; }
    public bool isPublic { get; set; }
    public string? workspaceId { get; set; }
    public string? workspaceName { get; set; }
}

public class PipelineDetails
{
    public string? id { get; set; }
    public string? displayName { get; set; }
    public string? description { get; set; }
    public List<Stage>? stages { get; set; }
}
