namespace PBIHandler.Models;

public class Workspace
{
    public string? id { get; set; }
  public bool isReadOnly { get; set; }
 public bool isOnDedicatedCapacity { get; set; }
    public string? capacityId { get; set; }
 public string? defaultDatasetStorageFormat { get; set; }
    public string? type { get; set; }
 public string? name { get; set; }
}

public class WorkspacesResponse
{
    public string? @odata { get; set; }
    public int @odata_count { get; set; }
    public List<Workspace>? value { get; set; }
}
