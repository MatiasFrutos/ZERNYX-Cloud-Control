namespace ZERNYX.CloudControl.Models;

public class DashboardStats
{
    public int TotalResources { get; set; }
    public int ActiveResources { get; set; }
    public decimal MonthlyCost { get; set; }
    public int CriticalAlerts { get; set; }
    public decimal EstimatedSaving { get; set; }
}