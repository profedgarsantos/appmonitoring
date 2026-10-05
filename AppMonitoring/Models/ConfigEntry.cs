namespace ApiDBMonitoring.Models;

public enum DbType { MySQL, SQLServer }

public class ConfigEntry
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
    public string ApiUrl { get; set; } = string.Empty;
    public string BackupPath { get; set; } = string.Empty;
    public DbType DatabaseType { get; set; } = DbType.MySQL;
    public bool Ativo { get; set; } = true;
}
