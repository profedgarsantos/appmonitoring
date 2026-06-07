using AppMonitoring.Data;
using AppMonitoring.Models;
using Microsoft.Extensions.Hosting;
using MySql.Data.MySqlClient;

namespace AppMonitoring.Services;

public class BackupSchedulerService : BackgroundService
{
    private readonly ConfigRepository _repo;

    public event Action<string, string>? OnAlert;
    /// <summary>Dispara quando o serviço inicia/para/atualiza schedule (para UI atualizar).</summary>
    public event Action? OnStatusChanged;

    private bool _habilitado;
    private int _intervaloMinutos;
    private DateTime? _ultimaExecucao;

    public BackupSchedulerService(ConfigRepository repo)
    {
        _repo = repo;
        CarregarConfig();
    }

    private void CarregarConfig()
    {
        _habilitado = _repo.GetSetting("Schedule.Habilitado") == "True";
        _intervaloMinutos = int.TryParse(_repo.GetSetting("Schedule.IntervaloMinutos", "60"), out var m) ? m : 60;

        var ultStr = _repo.GetSetting("Schedule.UltimaExecucao", "");
        if (!string.IsNullOrWhiteSpace(ultStr) && DateTime.TryParse(ultStr, out var ult))
            _ultimaExecucao = ult;
    }

    public void SalvarUltimaExecucao(DateTime data)
    {
        _ultimaExecucao = data;
        _repo.SetSetting("Schedule.UltimaExecucao", data.ToString("O"));
    }

    public void RecarregarConfig()
    {
        CarregarConfig();
        OnStatusChanged?.Invoke();
    }

    public bool EstaHabilitado => _habilitado;
    public int IntervaloMinutos => _intervaloMinutos;
    public DateTime? UltimaExecucao => _ultimaExecucao;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                CarregarConfig();

                if (_habilitado)
                {
                    bool deveExecutar = !_ultimaExecucao.HasValue
                        || (DateTime.Now - _ultimaExecucao.Value).TotalMinutes >= _intervaloMinutos;

                    if (deveExecutar)
                    {
                        await ExecutarBackupAgendado(stoppingToken);
                        SalvarUltimaExecucao(DateTime.Now);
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

    private async Task ExecutarBackupAgendado(CancellationToken ct)
    {
        var configs = _repo.GetAll();
        var failures = new List<string>();
        var sucessos = new List<string>();
        bool notificarSucesso = _repo.GetSetting("NotificarSucesso") == "True";

        foreach (var entry in configs)
        {
            if (ct.IsCancellationRequested) break;

            string connStr = entry.ConnectionString;
            string backupPath = ResolverBackupPath(entry);

            if (string.IsNullOrWhiteSpace(connStr) || string.IsNullOrWhiteSpace(backupPath))
                continue;

            // Testar BD
            bool dbOk = false;
            try
            {
                dbOk = await Task.Run(() => TestarMySql(connStr), ct);
            }
            catch { }

            if (!dbOk)
            {
                failures.Add($"{entry.Name}: BD offline");
                OnAlert?.Invoke("Erro", $"Falha no BD de '{entry.Name}' — conexão recusada.");
                continue;
            }

            // Testar API
            bool apiOk = false;
            try
            {
                apiOk = await TestarApi(entry.ApiUrl, ct);
            }
            catch { }

            if (!apiOk && !string.IsNullOrWhiteSpace(entry.ApiUrl))
            {
                failures.Add($"{entry.Name}: API offline");
                OnAlert?.Invoke("Erro", $"Falha na API de '{entry.Name}' — servidor não respondeu.");
                continue;
            }

            // Backup
            string arquivo = Path.Combine(backupPath, $"scheduled_{entry.Name}_{DateTime.Now:dd_MM_yyyy_HHmmss}.sql");
            try
            {
                await Task.Run(() => GerarBackup(connStr, arquivo), ct);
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
            string msg = $"Falhas: {failures.Count}\n{string.Join("\n", failures)}";
            OnAlert?.Invoke("Erro", msg);
        }
        else if (notificarSucesso && sucessos.Count > 0)
        {
            OnAlert?.Invoke("Sucesso", $"Análise e backup concluídos: {string.Join(", ", sucessos)}");
        }
    }

    private string ResolverBackupPath(ConfigEntry entry)
        => !string.IsNullOrWhiteSpace(entry.BackupPath) ? entry.BackupPath : _repo.GlobalBackupPath;

    private static bool TestarMySql(string connStr)
    {
        using var c = new MySqlConnection(connStr);
        c.Open();
        return true;
    }

    private static async Task<bool> TestarApi(string url, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(url)) return true;
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        var response = await client.GetAsync(url, ct);
        return response.IsSuccessStatusCode;
    }

    private static void GerarBackup(string connectionString, string arquivo)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(arquivo)!);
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
}
