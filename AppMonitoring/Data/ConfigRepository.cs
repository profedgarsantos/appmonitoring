using Microsoft.Data.Sqlite;
using ApiDBMonitoring.Models;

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
                BackupPath TEXT NOT NULL DEFAULT '',
                DbType TEXT NOT NULL DEFAULT 'MySQL',
                Ativo INTEGER NOT NULL DEFAULT 1
            )";
        cmd.ExecuteNonQuery();

        // Migração: adiciona coluna DbType se não existir (DB antigo)
        cmd.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Configurations') WHERE name='DbType'";
        var hasDbType = Convert.ToInt32(cmd.ExecuteScalar() ?? 0) > 0;
        if (!hasDbType)
        {
            try
            {
                cmd.CommandText = "ALTER TABLE Configurations ADD COLUMN DbType TEXT NOT NULL DEFAULT 'MySQL'";
                cmd.ExecuteNonQuery();
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                // coluna já existe ou outro problema de migração; ignorar ou logar se necessário
            }
        }

        // Migração: adiciona coluna Ativo se não existir (DB antigo)
        cmd.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Configurations') WHERE name='Ativo'";
        var hasAtivo = Convert.ToInt32(cmd.ExecuteScalar() ?? 0) > 0;
        if (!hasAtivo)
        {
            try
            {
                cmd.CommandText = "ALTER TABLE Configurations ADD COLUMN Ativo INTEGER NOT NULL DEFAULT 1";
                cmd.ExecuteNonQuery();
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                // coluna já existe ou outro problema de migração; ignorar ou logar se necessário
            }
        }

        // Tabela de settings (chave/valor)
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Settings (
                Key TEXT PRIMARY KEY,
                Value TEXT NOT NULL DEFAULT ''
            )";
        cmd.ExecuteNonQuery();

        // Iniciar vazio — sem migração automática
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
        cmd.CommandText = "SELECT Id, Name, ConnectionString, ApiUrl, BackupPath, DbType, Ativo FROM Configurations ORDER BY Id";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new ConfigEntry
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                ConnectionString = reader.GetString(2),
                ApiUrl = reader.GetString(3),
                BackupPath = reader.GetString(4),
                DatabaseType = reader.GetString(5) == "SQLServer" ? Models.DbType.SQLServer : Models.DbType.MySQL,
                Ativo = reader.GetInt32(6) != 0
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
            INSERT INTO Configurations (Name, ConnectionString, ApiUrl, BackupPath, DbType, Ativo)
            VALUES (@name, @conn, @url, @backup, @dbtype, @ativo);
            SELECT last_insert_rowid();";

        cmd.Parameters.AddWithValue("@name", entry.Name);
        cmd.Parameters.AddWithValue("@conn", entry.ConnectionString);
        cmd.Parameters.AddWithValue("@url", entry.ApiUrl);
        cmd.Parameters.AddWithValue("@backup", entry.BackupPath);
        cmd.Parameters.AddWithValue("@dbtype", entry.DatabaseType == Models.DbType.SQLServer ? "SQLServer" : "MySQL");
        cmd.Parameters.AddWithValue("@ativo", entry.Ativo ? 1 : 0);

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
                BackupPath = @backup,
                DbType = @dbtype,
                Ativo = @ativo
            WHERE Id = @id";

        cmd.Parameters.AddWithValue("@name", entry.Name);
        cmd.Parameters.AddWithValue("@conn", entry.ConnectionString);
        cmd.Parameters.AddWithValue("@url", entry.ApiUrl);
        cmd.Parameters.AddWithValue("@backup", entry.BackupPath);
        cmd.Parameters.AddWithValue("@dbtype", entry.DatabaseType == Models.DbType.SQLServer ? "SQLServer" : "MySQL");
        cmd.Parameters.AddWithValue("@ativo", entry.Ativo ? 1 : 0);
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
