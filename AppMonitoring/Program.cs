using ApiDBMonitoring.Data;
using ApiDBMonitoring.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ApiDBMonitoring;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        // ── Modo: instalar/remover serviço ──
        if (args.Length > 0 && args[0] == "--install")
        {
            bool ok = WindowsServiceHost.InstallService();
            Console.WriteLine(ok
                ? "Serviço 'ApiDBMonitoringService' instalado e iniciado com sucesso."
                : "Falha ao instalar/iniciar o serviço. Execute com privilégios de administrador.");
            return;
        }

        if (args.Length > 0 && args[0] == "--uninstall")
        {
            bool ok = WindowsServiceHost.UninstallService();
            Console.WriteLine(ok
                ? "Serviço 'ApiDBMonitoringService' removido."
                : "Falha ao remover o serviço. Execute com privilégios de administrador.");
            return;
        }

        // ── Modo: Windows Service ──
        if (args.Length > 0 && args[0] == "--service")
        {
            var host = WindowsServiceHost.BuildHost(args);
            host.Run();
            return;
        }

        // ── Modo: UI (Windows Forms) ──
        ApplicationConfiguration.Initialize();

        // Inicializa o repo pra garantir migration SQLite
        var repo = new ConfigRepository();

        // Cria e inicia o scheduler em background
        var scheduler = new BackupSchedulerService(repo);

        // Hook alerts para o tray quando o form estiver pronto
        var mainForm = new FrmMain();

        scheduler.OnAlert += (tipo, msg) =>
        {
            try
            {
                var icon = tipo == "Erro" ? System.Windows.Forms.ToolTipIcon.Error
                         : tipo == "Sucesso" ? System.Windows.Forms.ToolTipIcon.Info
                         : System.Windows.Forms.ToolTipIcon.Warning;
                mainForm.MostrarAlertaTray(tipo, msg, icon);
            }
            catch { /* ignora se form não estiver pronto */ }
        };

        _ = scheduler.StartAsync(CancellationToken.None);

        Application.Run(mainForm);
    }
}
