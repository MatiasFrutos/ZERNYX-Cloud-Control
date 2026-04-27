namespace ZERNYX.CloudControl.Models;

public class AuditFinding
{
    public int Id { get; set; }
    public string Severity { get; set; } = "";
    public string Title { get; set; } = "";
    public string ResourceName { get; set; } = "";
    public string Recommendation { get; set; } = "";
    public decimal EstimatedSaving { get; set; }
}