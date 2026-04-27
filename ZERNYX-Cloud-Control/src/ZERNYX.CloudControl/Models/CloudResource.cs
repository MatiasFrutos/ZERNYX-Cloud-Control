namespace ZERNYX.CloudControl.Models;

public class CloudResource
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ResourceType { get; set; } = "";
    public string Region { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal MonthlyCost { get; set; }
    public string Owner { get; set; } = "";
    public string Notes { get; set; } = "";
}