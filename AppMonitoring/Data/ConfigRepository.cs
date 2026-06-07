using Microsoft.Data.Sqlite;
using ApiDBMonitoring.Models;
using ApiDBMonitoring.Properties;

namespace ApiDBMonitoring.Data;

public class ConfigRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Caminho do config.db — sempre na pasta do executável.
    /// Em modo WinForms ou Serviço, AppContext.BaseDirectory aponta para o mesmo local.
    /// </summary>
    public static string DefaultDbPath =>
        Path.Combine(AppContext.BaseDirectory, "config.db");

    public ConfigRepository() : this(DefaultDbPath) { }

    public ConfigRepository(string dbPath)
    {
        _connectionString = $"Data Source={dbPath}";
        Initialize();
    }

    private void Initialize()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();

        // Tabela de configurações
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Configurations (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE,
                ConnectionString TEXT NOT NULL DEFAULT '',
                ApiUrl TEXT NOT NULL DEFAULT '',
                BackupPath TEXT NOT NULL DEFAULT ''
            )";
        cmd.ExecuteNonQuery();

        // Tabela de settings (chave/valor)
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Settings (
                Key TEXT PRIMARY KEY,
                Value TEXT NOT NULL DEFAULT ''
            )";
        cmd.ExecuteNonQuery();

        // Migrar dados existentes do Properties.Settings se a tabela estiver vazia
        cmd.CommandText = "SELECT COUNT(*) FROM Configurations";
        long count = (long)cmd.ExecuteScalar()!;

        if (count == 0)
        {
            MigrateFromSettings(connection);
        }
    }

    private void MigrateFromSettings(SqliteConnection connection)
    {
        var defaults = new (string name, string connectionString, string apiUrl, string backupPath)[]
        {
            ("pt",
             Settings.Default.connectionstringpt,
             Settings.Default.urlapipt,
             @"E:\Dvds\meus\bds\planaulasmicroedaws"),
            ("en",
             Settings.Default.connectionstringen,
             Settings.Default.urlapien,
             @"E:\Dvds\meus\bds\lessonplansmicroedaws"),
            ("sonora",
             Settings.Default.connectionstringsonora,
             Settings.Default.urlapisonora,
             @"E:\Dvds\meus\bds\sonoramicroedaws")
        };

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Configurations (Name, ConnectionString, ApiUrl, BackupPath)
            VALUES (@name, @conn, @url, @backup)";

        foreach (var (name, conn, url, backup) in defaults)
        {
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@conn", conn ?? "");
            cmd.Parameters.AddWithValue("@url", url ?? "");
            cmd.Parameters.AddWithValue("@backup", backup);
            cmd.ExecuteNonQuery();
        }
    }

    // ── Settings ──────────────────────────────────────────────

    public string GetSetting(string key, string defaultValue = "")
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Value FROM Settings WHERE Key = @key";
        cmd.Parameters.AddWithValue("@key", key);

        var result = cmd.ExecuteScalar();
        return result?.ToString() ?? defaultValue;
    }

    public void SetSetting(string key, string value)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Settings (Key, Value) VALUES (@key, @value)
            ON CONFLICT(Key) DO UPDATE SET Value = @value";
        cmd.Parameters.AddWithValue("@key", key);
        cmd.Parameters.AddWithValue("@value", value);
        cmd.ExecuteNonQuery();
    }

    public string GlobalBackupPath
    {
        get => GetSetting("GlobalBackupPath");
        set => SetSetting("GlobalBackupPath", value);
    }

    // ── CRUD ──────────────────────────────────────────────────

    public List<ConfigEntry> GetAll()
    {
        var list = new List<ConfigEntry>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, ConnectionString, ApiUrl, BackupPath FROM Configurations ORDER BY Id";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new ConfigEntry
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                ConnectionString = reader.GetString(2),
                ApiUrl = reader.GetString(3),
                BackupPath = reader.GetString(4)
            });
        }

        return list;
    }

    public ConfigEntry Add(ConfigEntry entry)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Configurations (Name, ConnectionString, ApiUrl, BackupPath)
            VALUES (@name, @conn, @url, @backup);
            SELECT last_insert_rowid();";

        cmd.Parameters.AddWithValue("@name", entry.Name);
        cmd.Parameters.AddWithValue("@conn", entry.ConnectionString);
        cmd.Parameters.AddWithValue("@url", entry.ApiUrl);
        cmd.Parameters.AddWithValue("@backup", entry.BackupPath);

        entry.Id = (int)(long)cmd.ExecuteScalar()!;
        return entry;
    }

    public void Update(ConfigEntry entry)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            UPDATE Configurations
            SET Name = @name,
                ConnectionString = @conn,
                ApiUrl = @url,
                BackupPath = @backup
            WHERE Id = @id";

        cmd.Parameters.AddWithValue("@name", entry.Name);
        cmd.Parameters.AddWithValue("@conn", entry.ConnectionString);
        cmd.Parameters.AddWithValue("@url", entry.ApiUrl);
        cmd.Parameters.AddWithValue("@backup", entry.BackupPath);
        cmd.Parameters.AddWithValue("@id", entry.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Configurations WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Zera o BackupPath de todas as configurações (passam a usar a global).</summary>
    public void ClearAllBackupPaths()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Configurations SET BackupPath = ''";
        cmd.ExecuteNonQuery();
    }
}
