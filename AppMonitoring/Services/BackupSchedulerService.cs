using ApiDBMonitoring.Data;
using Microsoft.Extensions.Hosting;
using MySql.Data.MySqlClient;
using Microsoft.Data.SqlClient;

namespace ApiDBMonitoring.Services;

public class BackupSchedulerService : BackgroundService
{
    private readonly ConfigRepository _repo;

    public event Action<string, string>? OnAlert;
    public event Action? OnStatusChanged;

    // Schedule da análise
    private bool _analiseHabilitado;
    private int _analiseIntervaloMinutos;
    private DateTime? _analiseUltimaExecucao;

    // Schedule do backup
    private bool _backupHabilitado;
    private int _backupIntervaloMinutos;
    private DateTime? _backupUltimaExecucao;

    public BackupSchedulerService(ConfigRepository repo)
    {
        _repo = repo;
        CarregarConfig();
    }

    private void CarregarConfig()
    {
        // Análise
        _analiseHabilitado = _repo.GetSetting("Schedule.Analise.Habilitado") == "True";
        _analiseIntervaloMinutos = int.TryParse(_repo.GetSetting("Schedule.Analise.IntervaloMinutos", "60"), out var am) ? am : 60;
        var analiseUlt = _repo.GetSetting("Schedule.Analise.UltimaExecucao", "");
        _analiseUltimaExecucao = !string.IsNullOrWhiteSpace(analiseUlt) && DateTime.TryParse(analiseUlt, out var au) ? au : null;

        // Backup
        _backupHabilitado = _repo.GetSetting("Schedule.Backup.Habilitado") == "True";
        _backupIntervaloMinutos = int.TryParse(_repo.GetSetting("Schedule.Backup.IntervaloMinutos", "120"), out var bm) ? bm : 120;
        var backupUlt = _repo.GetSetting("Schedule.Backup.UltimaExecucao", "");
        _backupUltimaExecucao = !string.IsNullOrWhiteSpace(backupUlt) && DateTime.TryParse(backupUlt, out var bu) ? bu : null;
    }

    public void RecarregarConfig()
    {
        CarregarConfig();
        OnStatusChanged?.Invoke();
    }

    public bool AnaliseHabilitado => _analiseHabilitado;
    public int AnaliseIntervaloMinutos => _analiseIntervaloMinutos;
    public DateTime? AnaliseUltimaExecucao => _analiseUltimaExecucao;

    public bool BackupHabilitado => _backupHabilitado;
    public int BackupIntervaloMinutos => _backupIntervaloMinutos;
    public DateTime? BackupUltimaExecucao => _backupUltimaExecucao;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                CarregarConfig();
                var agora = DateTime.Now;

                // ── Loop de Análise ──
                if (_analiseHabilitado)
                {
                    bool deveAnalisar = !_analiseUltimaExecucao.HasValue
                        || (agora - _analiseUltimaExecucao.Value).TotalMinutes >= _analiseIntervaloMinutos;

                    if (deveAnalisar)
                    {
                        await ExecutarAnaliseAgendada(stoppingToken);
                        _analiseUltimaExecucao = DateTime.Now;
                        _repo.SetSetting("Schedule.Analise.UltimaExecucao", DateTime.Now.ToString("O"));
                    }
                }

                // ── Loop de Backup ──
                if (_backupHabilitado)
                {
                    bool deveBackup = !_backupUltimaExecucao.HasValue
                        || (agora - _backupUltimaExecucao.Value).TotalMinutes >= _backupIntervaloMinutos;

                    if (deveBackup)
                    {
                        await ExecutarBackupAgendado(stoppingToken);
                        _backupUltimaExecucao = DateTime.Now;
                        _repo.SetSetting("Schedule.Backup.UltimaExecucao", DateTime.Now.ToString("O"));
                    }
                }

                // Verifica a cada 30 segundos
                await Task.Delay(30_000, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                OnAlert?.Invoke("Erro", $"Erro no scheduler: {ex.Message}");
                await Task.Delay(60_000, stoppingToken);
            }
        }
    }

    // ── Análise: testa BD + API (sem backup) ──

    private async Task ExecutarAnaliseAgendada(CancellationToken ct)
    {
        var configs = _repo.GetAll();
        var errosBd = new List<string>();
        var errosApi = new List<string>();
        bool notificarSucesso = _repo.GetSetting("NotificarSucesso") == "True";

        foreach (var entry in configs)
        {
            if (ct.IsCancellationRequested) break;
            if (!entry.Ativo) continue;

            string connStr = entry.ConnectionString;
            string apiUrl = entry.ApiUrl;

            // Testar BD
            if (!string.IsNullOrWhiteSpace(connStr))
            {
                bool dbOk = false;
                try { dbOk = await Task.Run(() => TestarBanco(connStr, entry.DatabaseType), ct); }
                catch { }

                if (!dbOk)
                    errosBd.Add(entry.Name);
            }

            // Testar API
            if (!string.IsNullOrWhiteSpace(apiUrl))
            {
                bool apiOk = false;
                try { apiOk = await TestarApi(apiUrl, ct); }
                catch { }

                if (!apiOk)
                    errosApi.Add(entry.Name);
            }
        }

        // Alertas
        if (errosBd.Count > 0 || errosApi.Count > 0)
        {
            string msg = "Falhas na análise:";
            if (errosBd.Count > 0) msg += $"\nBD offline: {string.Join(", ", errosBd)}";
            if (errosApi.Count > 0) msg += $"\nAPI offline: {string.Join(", ", errosApi)}";
            OnAlert?.Invoke("Erro", msg);
        }
        else if (notificarSucesso)
        {
            OnAlert?.Invoke("Sucesso", "Análise concluída — todas as conexões estão OK.");
        }
    }

    // ── Backup: faz backup apenas dos BDs que estão online ──

    private async Task ExecutarBackupAgendado(CancellationToken ct)
    {
        var configs = _repo.GetAll();
        var failures = new List<string>();
        var sucessos = new List<string>();
        bool notificarSucesso = _repo.GetSetting("NotificarSucesso") == "True";

        foreach (var entry in configs)
        {
            if (ct.IsCancellationRequested) break;
            if (!entry.Ativo) continue;

            string connStr = entry.ConnectionString;
            string backupPath = ResolverBackupPath(entry);

            if (string.IsNullOrWhiteSpace(connStr) || string.IsNullOrWhiteSpace(backupPath))
                continue;

            // Verifica se BD está online
            bool dbOk = false;
            try { dbOk = await Task.Run(() => TestarBanco(connStr, entry.DatabaseType), ct); }
            catch { }

            if (!dbOk)
            {
                failures.Add($"{entry.Name}: BD offline");
                continue;
            }

            // Backup
            string arquivo = Path.Combine(backupPath, $"scheduled_{entry.Name}_{DateTime.Now:dd_MM_yyyy_HHmmss}.sql");
            try
            {
                await Task.Run(() => GerarBackup(connStr, arquivo, entry.DatabaseType), ct);
                sucessos.Add(entry.Name);
            }
            catch (Exception ex)
            {
                failures.Add($"{entry.Name}: {ex.Message}");
            }
        }

        // Alertas
        if (failures.Count > 0)
        {
            string msg = $"Falhas no backup: {failures.Count}\n{string.Join("\n", failures)}";
            OnAlert?.Invoke("Erro", msg);
        }
        else if (notificarSucesso && sucessos.Count > 0)
        {
            OnAlert?.Invoke("Sucesso", $"Backup concluído: {string.Join(", ", sucessos)}");
        }
    }

    private string ResolverBackupPath(Models.ConfigEntry entry)
        => !string.IsNullOrWhiteSpace(entry.BackupPath) ? entry.BackupPath : _repo.GlobalBackupPath;

    private static bool TestarMySql(string connStr)
    {
        using var c = new MySqlConnection(connStr);
        c.Open();
        return true;
    }

    private static bool TestarSqlServer(string connStr)
    {
        using var c = new SqlConnection(connStr);
        c.Open();
        return true;
    }

    private static bool TestarBanco(string connStr, Models.DbType dbType)
        => dbType == Models.DbType.SQLServer ? TestarSqlServer(connStr) : TestarMySql(connStr);

    private static async Task<bool> TestarApi(string url, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(url)) return true;
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        var response = await client.GetAsync(url, ct);
        return response.IsSuccessStatusCode;
    }

    private static void GerarBackup(string connectionString, string arquivo, Models.DbType dbType)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(arquivo)!);
        if (dbType == Models.DbType.SQLServer)
            GerarBackupSqlServer(connectionString, arquivo);
        else
            GerarBackupMySql(connectionString, arquivo);
    }

    private static void GerarBackupMySql(string connectionString, string arquivo)
    {
        using var conn = new MySqlConnection(connectionString);
        using var cmd = new MySqlCommand();
        using var mb = new MySqlBackup(cmd);
        cmd.Connection = conn;
        conn.Open();
        mb.ExportInfo.AddDropTable = true;
        mb.ExportInfo.ExportTableStructure = true;
        mb.ExportInfo.ExportViews = true;
        mb.ExportInfo.ExportRows = true;
        mb.ExportInfo.RowsExportMode = RowsDataExportMode.Insert;
        mb.ExportToFile(arquivo);
        conn.Close();
    }

    private static void GerarBackupSqlServer(string connectionString, string arquivo)
    {
        // Gera script .sql (schema + dados) localmente via SMO
        SqlServerBackupHelper.ScriptToFile(connectionString, arquivo);
    }
}
