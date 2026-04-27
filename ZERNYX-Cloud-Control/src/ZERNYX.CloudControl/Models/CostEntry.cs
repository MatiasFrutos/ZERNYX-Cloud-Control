namespace ZERNYX.CloudControl.Models;

public class CostEntry
{
    public int Id { get; set; }
    public string Month { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string Notes { get; set; } = "";
}