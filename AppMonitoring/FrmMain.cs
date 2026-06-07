using System.Net;
using AppMonitoring.Data;
using AppMonitoring.Models;
using AppMonitoring.Services;
using Krypton.Toolkit;
using MySql.Data.MySqlClient;

namespace AppMonitoring
{
    public partial class FrmMain : KryptonForm
    {
        private readonly ConfigRepository _repo = new();
        internal BackupSchedulerService? SchedulerService { get; set; }

        public FrmMain()
        {
            InitializeComponent();
            GerarIconeApp();
        }

        /// <summary>Gera um ícone simples programaticamente para o app e tray.</summary>
        private void GerarIconeApp()
        {
            try
            {
                using var bmp = new System.Drawing.Bitmap(32, 32);
                using var g = System.Drawing.Graphics.FromImage(bmp);
                g.Clear(System.Drawing.Color.Transparent);

                // Fundo azul escuro arredondado
                using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new System.Drawing.Point(0, 0), new System.Drawing.Point(32, 32),
                    System.Drawing.Color.FromArgb(0, 120, 212),
                    System.Drawing.Color.FromArgb(0, 70, 150));
                g.FillEllipse(brush, 1, 1, 30, 30);

                // Letra "M" branca
                using var font = new System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold);
                using var textBrush = new System.Drawing.SolidBrush(System.Drawing.Color.White);
                g.DrawString("M", font, textBrush, 5, 3);

                // Sinal de check verde pequeno no canto
                using var pen = new System.Drawing.Pen(System.Drawing.Color.Lime, 2);
                g.DrawLine(pen, 22, 18, 25, 22);
                g.DrawLine(pen, 25, 22, 29, 12);

                var icon = System.Drawing.Icon.FromHandle(bmp.GetHicon());
                Icon = icon;
                notifyIcon1.Icon = icon;
                notifyIcon1.Visible = true;
            }
            catch
            {
                // Fallback: ícone padrão do sistema
                notifyIcon1.Icon = System.Drawing.SystemIcons.Application;
                notifyIcon1.Visible = true;
            }
        }

        private async void FrmMain_Load(object sender, EventArgs e)
        {
            CarregarGrid();
            AtualizarMenuServico();

            // Carregar preferências de janela
            bool telaCheia = _repo.GetSetting("AbrirTelaCheia") == "True";
            bool minimizarTray = _repo.GetSetting("MinimizarTray") != "False"; // default true

            // Aplica startup com Windows (reforça a entrada no registro se estiver ativo)
            bool iniciarWindows = _repo.GetSetting("IniciarComWindows") == "True";
            AplicarIniciarComWindows(iniciarWindows);

            if (minimizarTray)
            {
                WindowState = FormWindowState.Minimized;
                Hide();
                ShowInTaskbar = false;
            }
            else if (telaCheia)
            {
                WindowState = FormWindowState.Maximized;
            }

            // Executa verificação + backup imediatamente
            await VerificarTodasConexoes();
            _ = ExecutarBackupTudoAsync();
        }

        private void CarregarGrid()
        {
            var configs = _repo.GetAll();
            dgvConfigs.Rows.Clear();

            foreach (var cfg in configs)
            {
                int rowIdx = dgvConfigs.Rows.Add(
                    cfg.Name,
                    cfg.ConnectionString,
                    cfg.ApiUrl,
                    cfg.BackupPath,
                    "", ""
                );
                dgvConfigs.Rows[rowIdx].Tag = cfg;
            }
        }

        // ── Botões ─────────────────────────────────────────────

        private void btnNovo_Click(object sender, EventArgs e)
        {
            using var editor = new FrmConfigEditor(null, _repo.GlobalBackupPath);
            if (editor.ShowDialog() == DialogResult.OK)
            {
                _repo.Add(editor.Entry);
                CarregarGrid();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvConfigs.CurrentRow?.Tag is not ConfigEntry entry)
            {
                MostrarAlerta("Aviso", "Selecione uma linha para editar.");
                return;
            }

            var clone = new ConfigEntry
            {
                Id = entry.Id, Name = entry.Name,
                ConnectionString = entry.ConnectionString,
                ApiUrl = entry.ApiUrl, BackupPath = entry.BackupPath
            };

            using var editor = new FrmConfigEditor(clone, _repo.GlobalBackupPath);
            if (editor.ShowDialog() == DialogResult.OK)
            {
                _repo.Update(editor.Entry);
                CarregarGrid();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvConfigs.CurrentRow?.Tag is ConfigEntry entry)
            {
                if (System.Windows.Forms.MessageBox.Show(
                    $"Deseja excluir \"{entry.Name}\"?",
                    "Confirmar", System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _repo.Delete(entry.Id);
                    dgvConfigs.Rows.Remove(dgvConfigs.CurrentRow);
                }
            }
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            bool notificarSucesso = _repo.GetSetting("NotificarSucesso") == "True";
            bool telaCheia = _repo.GetSetting("AbrirTelaCheia") == "True";
            bool minimizarTray = _repo.GetSetting("MinimizarTray") != "False";
            bool iniciarWindows = _repo.GetSetting("IniciarComWindows") == "True";

            using var settings = new FrmSettings(_repo.GlobalBackupPath, notificarSucesso, telaCheia, minimizarTray, iniciarWindows);
            if (settings.ShowDialog() == DialogResult.OK)
            {
                _repo.GlobalBackupPath = settings.GlobalBackupPath;
                _repo.SetSetting("NotificarSucesso", settings.NotificarSucesso ? "True" : "False");
                _repo.SetSetting("AbrirTelaCheia", settings.AbrirTelaCheia ? "True" : "False");
                _repo.SetSetting("MinimizarTray", settings.MinimizarTray ? "True" : "False");
                _repo.SetSetting("IniciarComWindows", settings.IniciarComWindows ? "True" : "False");

                if (settings.LimparIndividuais)
                {
                    _repo.ClearAllBackupPaths();
                    CarregarGrid();
                }

                AplicarIniciarComWindows(settings.IniciarComWindows);
            }
        }

        private static void AplicarIniciarComWindows(bool ativar)
        {
            const string chave = @"Software\Microsoft\Windows\CurrentVersion\Run";
            const string nomeApp = "AppMonitoring";

            try
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(chave, true);
                if (key == null) return;

                if (ativar)
                {
                    string exe = System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName ?? "";
                    if (!string.IsNullOrWhiteSpace(exe))
                        key.SetValue(nomeApp, $"\"{exe}\"");
                }
                else
                {
                    if (key.GetValue(nomeApp) != null)
                        key.DeleteValue(nomeApp);
                }
            }
            catch
            {
                // Sem permissão para escrever no registro — ignora
            }
        }

        private void btnAgendar_Click(object sender, EventArgs e)
        {
            AbrirAgendamento();
        }

        private bool AbrirAgendamento()
        {
            var cfg = CarregarSchedule();
            using var scheduler = new FrmScheduler(cfg);
            if (scheduler.ShowDialog() == DialogResult.OK)
            {
                SalvarSchedule(scheduler.Schedule);
                SchedulerService?.RecarregarConfig();

                if (scheduler.Schedule.Habilitado)
                    MostrarAlertaTray("Agendamento",
                        $"Backup automático a cada {scheduler.Schedule.IntervaloMinutos} minuto(s).",
                        ToolTipIcon.Info);
                else
                    MostrarAlertaTray("Agendamento", "Backup automático desativado.", ToolTipIcon.Info);

                return true;
            }
            return false;
        }

        private async void btnVerificarTudo_Click(object sender, EventArgs e)
            => await VerificarTodasConexoes();

        private async void btnBackupTudo_Click(object sender, EventArgs e)
            => await ExecutarBackupTudoAsync();

        // ── Serviço ────────────────────────────────────────────

        private void AtualizarMenuServico()
        {
            bool instalado = WindowsServiceHost.IsServiceInstalled();

            var ctxMenu = new KryptonContextMenu();
            var items = new KryptonContextMenuItems();

            if (instalado)
            {
                items.Items.Add(new KryptonContextMenuItem(
                    "Desinstalar Serviço", null, (_, _) => RemoverServico()));
            }
            else
            {
                items.Items.Add(new KryptonContextMenuItem(
                    "Instalar Serviço", null, (_, _) => InstalarServico()));
            }

            ctxMenu.Items.Add(items);
            btnServico.KryptonContextMenu = ctxMenu;
        }

        private void InstalarServico()
        {
            try
            {
                string exe = Path.Combine(AppContext.BaseDirectory, "AppMonitoring.exe");
                if (!File.Exists(exe))
                {
                    System.Windows.Forms.MessageBox.Show(
                        $"Executável não encontrado:\n{exe}",
                        "Erro", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                    return;
                }

                WindowsServiceHost.InstallService();
                AtualizarMenuServico();

                System.Windows.Forms.MessageBox.Show(
                    "Serviço 'AppMonitorSvc' instalado e iniciado com sucesso.\n\n" +
                    "O serviço executará backups automaticamente conforme o agendamento configurado.",
                    "Sucesso",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information);

                var result = System.Windows.Forms.MessageBox.Show(
                    "Deseja configurar o agendamento de backups para o serviço agora?",
                    "Agendamento",
                    System.Windows.Forms.MessageBoxButtons.YesNo,
                    System.Windows.Forms.MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                    AbrirAgendamento();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Erro ao instalar serviço:\n{ex.Message}",
                    "Erro", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void RemoverServico()
        {
            try
            {
                if (System.Windows.Forms.MessageBox.Show(
                    $"Deseja realmente remover o serviço '{WindowsServiceHost.ServiceName}'?",
                    "Confirmar",
                    System.Windows.Forms.MessageBoxButtons.YesNo,
                    System.Windows.Forms.MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                WindowsServiceHost.UninstallService();
                AtualizarMenuServico();
                System.Windows.Forms.MessageBox.Show("Serviço removido com sucesso.", "Sucesso",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Erro ao remover serviço:\n{ex.Message}",
                    "Erro", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        // ── Verificação ────────────────────────────────────────

        private async Task VerificarTodasConexoes()
        {
            btnVerificarTudo.Enabled = false;
            btnVerificarTudo.Values.Text = "Verificando...";

            int errosBd = 0, errosApi = 0;
            bool notificarSucesso = _repo.GetSetting("NotificarSucesso") == "True";

            try
            {
                foreach (DataGridViewRow row in dgvConfigs.Rows)
                {
                    if (row.Tag is ConfigEntry && !row.IsNewRow)
                    {
                        string connStr = row.Cells[colConnectionString.Index].Value?.ToString() ?? "";
                        string apiUrl = row.Cells[colApiUrl.Index].Value?.ToString() ?? "";

                        if (!string.IsNullOrWhiteSpace(connStr))
                        {
                            row.Cells[colStatusDb.Index].Value = "...";
                            row.Cells[colStatusDb.Index].Style.ForeColor = Color.Orange;
                            bool dbOk = await Task.Run(() => TestarMySql(connStr));
                            row.Cells[colStatusDb.Index].Value = dbOk ? "OK" : "Falha";
                            row.Cells[colStatusDb.Index].Style.ForeColor = dbOk ? Color.Green : Color.Red;
                            if (!dbOk) errosBd++;
                        }

                        if (!string.IsNullOrWhiteSpace(apiUrl))
                        {
                            row.Cells[colStatusApi.Index].Value = "...";
                            row.Cells[colStatusApi.Index].Style.ForeColor = Color.Orange;
                            bool apiOk = await TestarHttp(apiUrl);
                            row.Cells[colStatusApi.Index].Value = apiOk ? "OK" : "Falha";
                            row.Cells[colStatusApi.Index].Style.ForeColor = apiOk ? Color.Green : Color.Red;
                            if (!apiOk) errosApi++;
                        }
                    }
                }
            }
            finally
            {
                btnVerificarTudo.Enabled = true;
                btnVerificarTudo.Values.Text = "Verificar Tudo";
            }

            if (errosBd > 0 || errosApi > 0)
                MostrarAlertaTray("Falhas Detectadas",
                    $"BD: {errosBd} erro(s) | API: {errosApi} erro(s)", ToolTipIcon.Warning);
            else if (notificarSucesso)
                MostrarAlertaTray("Verificação Completa",
                    "Todas as conexões estão OK.", ToolTipIcon.Info);
        }

        private static bool TestarMySql(string connStr)
        {
            try { using var c = new MySqlConnection(connStr); c.Open(); return true; }
            catch { return false; }
        }

        private static async Task<bool> TestarHttp(string url)
        {
            try { using var c = new HttpClient { Timeout = TimeSpan.FromSeconds(10) }; return (await c.GetAsync(url)).IsSuccessStatusCode; }
            catch { return false; }
        }

        // ── Backup ─────────────────────────────────────────────

        internal async Task ExecutarBackupTudoAsync()
        {
            var pendentes = new List<(string connStr, string file, string nome, DataGridViewRow row)>();
            foreach (DataGridViewRow row in dgvConfigs.Rows)
            {
                if (row.Tag is ConfigEntry entry && !row.IsNewRow)
                {
                    string connStr = row.Cells[colConnectionString.Index].Value?.ToString() ?? "";
                    string path = ResolverPath(entry);
                    if (string.IsNullOrWhiteSpace(connStr) || string.IsNullOrWhiteSpace(path)) continue;
                    string file = Path.Combine(path, $"{entry.Name}_{DateTime.Now:dd_MM_yyyy_HHmmss}.sql");
                    pendentes.Add((connStr, file, entry.Name, row));
                }
            }

            if (pendentes.Count == 0)
            {
                MostrarAlerta("Aviso", "Nenhuma config com BD e caminho definidos.");
                return;
            }

            var failures = new List<string>();
            bool notificarSucesso = _repo.GetSetting("NotificarSucesso") == "True";

            foreach (var (connStr, file, nome, row) in pendentes)
            {
                row.Cells[colStatusDb.Index].Value = "Backup...";
                row.Cells[colStatusDb.Index].Style.ForeColor = Color.Orange;
                try
                {
                    await Task.Run(() => GerarBackup(connStr, file));
                    row.Cells[colStatusDb.Index].Value = "OK";
                    row.Cells[colStatusDb.Index].Style.ForeColor = Color.Green;
                }
                catch (Exception ex)
                {
                    failures.Add($"{nome}: {ex.Message}");
                    row.Cells[colStatusDb.Index].Value = "Falha";
                    row.Cells[colStatusDb.Index].Style.ForeColor = Color.Red;
                }
            }

            if (failures.Count > 0)
                MostrarAlertaTray("Backup — Falhas",
                    $"{failures.Count} falha(s).\n{string.Join("\n", failures)}", ToolTipIcon.Warning);
            else if (notificarSucesso)
                MostrarAlertaTray("Backup Concluído",
                    "Todos os backups foram gerados com sucesso.", ToolTipIcon.Info);
        }

        private static void GerarBackup(string connStr, string file)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            using var conn = new MySqlConnection(connStr);
            using var cmd = new MySqlCommand();
            using var mb = new MySqlBackup(cmd);
            cmd.Connection = conn; conn.Open();
            mb.ExportInfo.AddDropTable = true;
            mb.ExportInfo.ExportTableStructure = true;
            mb.ExportInfo.ExportViews = true;
            mb.ExportInfo.ExportRows = true;
            mb.ExportInfo.RowsExportMode = RowsDataExportMode.Insert;
            mb.ExportToFile(file);
            conn.Close();
        }

        private string ResolverPath(ConfigEntry entry)
            => !string.IsNullOrWhiteSpace(entry.BackupPath) ? entry.BackupPath : _repo.GlobalBackupPath;

        // ── Grid ───────────────────────────────────────────────

        private void dgvConfigs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvConfigs.Rows[e.RowIndex];
            if (row.Tag is not ConfigEntry entry) return;

            if (e.ColumnIndex == colTestarDb.Index)
            {
                string connStr = row.Cells[colConnectionString.Index].Value?.ToString() ?? "";
                if (string.IsNullOrWhiteSpace(connStr)) { MostrarAlerta("Aviso", "Connection string vazia."); return; }

                row.Cells[colStatusDb.Index].Value = "...";
                row.Cells[colStatusDb.Index].Style.ForeColor = Color.Orange;
                _ = Task.Run(async () =>
                {
                    bool ok = await Task.Run(() => TestarMySql(connStr));
                    Invoke(() =>
                    {
                        row.Cells[colStatusDb.Index].Value = ok ? "OK" : "Falha";
                        row.Cells[colStatusDb.Index].Style.ForeColor = ok ? Color.Green : Color.Red;
                    });
                });
            }

            if (e.ColumnIndex == colTestarApi.Index)
            {
                string url = row.Cells[colApiUrl.Index].Value?.ToString() ?? "";
                if (string.IsNullOrWhiteSpace(url)) { MostrarAlerta("Aviso", "URL vazia."); return; }

                row.Cells[colStatusApi.Index].Value = "...";
                row.Cells[colStatusApi.Index].Style.ForeColor = Color.Orange;
                _ = Task.Run(async () =>
                {
                    bool ok = await TestarHttp(url);
                    Invoke(() =>
                    {
                        row.Cells[colStatusApi.Index].Value = ok ? "OK" : "Falha";
                        row.Cells[colStatusApi.Index].Style.ForeColor = ok ? Color.Green : Color.Red;
                    });
                });
            }

            if (e.ColumnIndex == colBackup.Index)
            {
                string connStr = row.Cells[colConnectionString.Index].Value?.ToString() ?? "";
                string path = ResolverPath(entry);
                if (string.IsNullOrWhiteSpace(connStr)) { MostrarAlerta("Aviso", "Connection string vazia."); return; }
                if (string.IsNullOrWhiteSpace(path)) { MostrarAlerta("Aviso", "Defina o caminho de backup."); return; }

                string file = Path.Combine(path, $"{entry.Name}_{DateTime.Now:dd_MM_yyyy_HHmmss}.sql");
                row.Cells[colStatusDb.Index].Value = "Backup...";
                row.Cells[colStatusDb.Index].Style.ForeColor = Color.Orange;

                _ = Task.Run(() =>
                {
                    try
                    {
                        GerarBackup(connStr, file);
                        Invoke(() =>
                        {
                            row.Cells[colStatusDb.Index].Value = "OK";
                            row.Cells[colStatusDb.Index].Style.ForeColor = Color.Green;
                            MostrarAlertaTray("Backup", $"{entry.Name} concluído.", ToolTipIcon.Info);
                        });
                    }
                    catch (Exception ex)
                    {
                        Invoke(() =>
                        {
                            row.Cells[colStatusDb.Index].Value = "Falha";
                            row.Cells[colStatusDb.Index].Style.ForeColor = Color.Red;
                            MostrarAlertaTray("Erro Backup", $"{entry.Name}: {ex.Message}", ToolTipIcon.Error);
                        });
                    }
                });
            }
        }

        // ── Schedule ───────────────────────────────────────────

        private ScheduleConfig CarregarSchedule()
        {
            return new ScheduleConfig
            {
                Habilitado = _repo.GetSetting("Schedule.Habilitado") == "True",
                IntervaloMinutos = int.TryParse(_repo.GetSetting("Schedule.IntervaloMinutos", "60"), out var m) ? m : 60,
            };
        }

        private void SalvarSchedule(ScheduleConfig cfg)
        {
            _repo.SetSetting("Schedule.Habilitado", cfg.Habilitado ? "True" : "False");
            _repo.SetSetting("Schedule.IntervaloMinutos", cfg.IntervaloMinutos.ToString());
        }

        // ── Alertas ────────────────────────────────────────────

        private void MostrarAlerta(string titulo, string mensagem)
            => System.Windows.Forms.MessageBox.Show(mensagem, titulo,
                System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);

        internal void MostrarAlertaTray(string titulo, string mensagem, ToolTipIcon icone)
        {
            // Invoke na UI thread se necessário
            if (InvokeRequired)
            {
                Invoke(() => MostrarAlertaTray(titulo, mensagem, icone));
                return;
            }

            try
            {
                var notify = new FrmNotify(titulo, mensagem, icone);
                notify.OnAbrirApp += AbrirJanela;
                notify.Mostrar();
            }
            catch
            {
                // Fallback extremo: muda o texto do tooltip do ícone
                notifyIcon1.Text = $"{titulo}: {mensagem}".Length > 127
                    ? $"{titulo}: {mensagem}"[..127]
                    : $"{titulo}: {mensagem}";
            }
        }

        // ── Tray / Fechar ──────────────────────────────────────

        private void AbrirJanela()
        {
            bool telaCheia = _repo.GetSetting("AbrirTelaCheia") == "True";
            WindowState = telaCheia ? FormWindowState.Maximized : FormWindowState.Normal;
            Show();
            ShowInTaskbar = true;
            BringToFront();
        }

        private void FecharCompleto()
        {
            notifyIcon1.Visible = false;
            Application.Exit();
        }

        private void FrmMain_Resize(object sender, EventArgs e)
        {
            bool minimizarTray = _repo.GetSetting("MinimizarTray") != "False";

            if (WindowState == FormWindowState.Minimized && minimizarTray)
            {
                Hide();
                ShowInTaskbar = false;
            }
        }

        private void FrmMain_FormClosing(object? sender, FormClosingEventArgs e)
        {
            bool minimizarTray = _repo.GetSetting("MinimizarTray") != "False";

            if (minimizarTray && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                WindowState = FormWindowState.Minimized;
                Hide();
                ShowInTaskbar = false;
                MostrarAlertaTray("AppMonitoring",
                    "Clique duas vezes no ícone para abrir.", ToolTipIcon.Info);
            }
        }

    }
}
