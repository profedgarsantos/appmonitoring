using ApiDBMonitoring.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;

namespace ApiDBMonitoring.Services;

public static class WindowsServiceHost
{
    // Usando nome curto para evitar conflito com serviço "marcado para exclusão"
    public const string ServiceName = "ApiDBMonitorSvc";

    /// <summary>Caminho completo do ApiDBMonitoring.exe.</summary>
    private static string ExePath =>
        Path.Combine(AppContext.BaseDirectory, "ApiDBMonitoring.exe");

    public static IHost BuildHost(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .UseWindowsService(options =>
            {
                options.ServiceName = "ApiDBMonitorSvc";
            })
            .ConfigureServices(services =>
            {
                services.AddSingleton<ConfigRepository>();
                services.AddHostedService<BackupSchedulerService>();
            })
            .Build();
    }

    /// <summary>Verifica se o serviço está instalado (não precisa ser admin).</summary>
    public static bool IsServiceInstalled()
    {
        try
        {
            var psi = new ProcessStartInfo("sc", $"query {ServiceName}")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true
            };

            using var proc = Process.Start(psi);
            if (proc == null) return false;

            var output = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit(5000);
            // "STATE" em inglês, "ESTADO" em português
            return output.Contains("STATE") || output.Contains("ESTADO");
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Verifica se o serviço está rodando.</summary>
    public static bool IsServiceRunning()
    {
        try
        {
            var psi = new ProcessStartInfo("sc", $"query {ServiceName}")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true
            };

            using var proc = Process.Start(psi);
            if (proc == null) return false;

            var output = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit(5000);
            // "RUNNING" em inglês, "EXECUTANDO" em português
            return (output.Contains("STATE") || output.Contains("ESTADO"))
                && (output.Contains("RUNNING") || output.Contains("EXECUTANDO"));
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Instala o serviço (requer Admin) e retorna true se foi bem-sucedido.
    /// </summary>
    public static bool InstallService()
    {
        string exe = ExePath;

        if (!File.Exists(exe))
            return false;

        if (!RunSC($"create {ServiceName} binPath=\"{exe} --service\" start=auto"))
            return false;

        RunSC($"description {ServiceName} \"Serviço de monitoramento e backup de bancos MySQL\"");

        // Tenta iniciar (pode falhar se o serviço já estiver em START_PENDING)
        RunSC($"start {ServiceName}");

        // Aguarda até 30s para confirmar que está rodando
        for (int i = 0; i < 60; i++)
        {
            Thread.Sleep(500);
            if (IsServiceRunning())
                return true;
        }

        // Mesmo que não confirme RUNNING, o start=auto fará o serviço iniciar no boot
        return true;
    }

    /// <summary>
    /// Desinstala o serviço (requer Admin) e retorna true se foi bem-sucedido.
    /// </summary>
    public static bool UninstallService()
    {
        RunSC($"stop {ServiceName}");
        return RunSC($"delete {ServiceName}");
    }

    private static bool RunSC(string arguments)
    {
        try
        {
            var psi = new ProcessStartInfo("sc", arguments)
            {
                UseShellExecute = true,
                Verb = "runas",
                CreateNoWindow = true
            };

            using var proc = Process.Start(psi);
            if (proc == null) return false;

            // Aguarda até 30s para o comando SC completar
            proc.WaitForExit(30000);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
