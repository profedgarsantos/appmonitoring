namespace ApiDBMonitoring.Models;

public class ConfigEntry
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
    public string ApiUrl { get; set; } = string.Empty;
    public string BackupPath { get; set; } = string.Empty;
}
