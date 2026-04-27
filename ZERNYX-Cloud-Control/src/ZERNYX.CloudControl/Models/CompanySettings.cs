namespace ZERNYX.CloudControl.Models;

public class CompanySettings
{
    public string CompanyName { get; set; } = "Cliente PyME";
    public string Currency { get; set; } = "USD";
    public decimal WarningThreshold { get; set; } = 150;
    public decimal CriticalThreshold { get; set; } = 300;
    public string ConsultantName { get; set; } = "ZERNYX";
}