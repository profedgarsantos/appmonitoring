using System.Net;
using ApiDBMonitoring.Data;
using ApiDBMonitoring.Models;
using ApiDBMonitoring.Services;
using Krypton.Toolkit;
using MySql.Data.MySqlClient;

namespace ApiDBMonitoring
{
    public partial class FrmMain : KryptonForm
    {
        private readonly ConfigRepository _repo = new();
        private ConfigEntry? _selectedEntry;
        internal BackupSchedulerService? SchedulerService { get; set; }

        public FrmMain()
        {
            InitializeComponent();
            GerarIconeApp();
        }

        private void GerarIconeApp()
        {
            try
            {
                using var bmp = new System.Drawing.Bitmap(32, 32);
                using var g = System.Drawing.Graphics.FromImage(bmp);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(System.Drawing.Color.Transparent);

                // Fundo: quadrado arredondado azul escuro
                using var bgBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new System.Drawing.Point(0, 0), new System.Drawing.Point(32, 32),
                    System.Drawing.Color.FromArgb(20, 60, 120),
                    System.Drawing.Color.FromArgb(10, 40, 90));
                using var bgPath = RoundedRect(0, 0, 32, 32, 6);
                g.FillPath(bgBrush, bgPath);

                // Banco de dados (3 cilindros empilhados) - lado esquerdo
                using var dbPen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(100, 200, 255), 2);
                // elipse top
                g.DrawEllipse(dbPen, 4, 5, 20, 6);
                g.FillEllipse(new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(50, 160, 230)), 4, 5, 20, 6);
                // lados
                g.DrawLine(dbPen, 4, 8, 4, 16);
                g.DrawLine(dbPen, 24, 8, 24, 16);
                // elipse bottom
                g.DrawEllipse(dbPen, 4, 13, 20, 6);
                g.FillEllipse(new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(30, 120, 200)), 4, 13, 20, 6);

                // Barra verde de "OK" no canto inferior direito
                using var okBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(100, 220, 80));
                g.FillRectangle(okBrush, 20, 20, 9, 9);
                using var okFont = new System.Drawing.Font("Segoe UI", 7, System.Drawing.FontStyle.Bold);
                using var okText = new System.Drawing.SolidBrush(System.Drawing.Color.White);
                g.DrawString("OK", okFont, okText, 21, 20);

                var icon = System.Drawing.Icon.FromHandle(bmp.GetHicon());
                Icon = icon;
                notifyIcon1.Icon = icon;
                notifyIcon1.Visible = true;
            }
            catch
            {
                notifyIcon1.Icon = System.Drawing.SystemIcons.Application;
                notifyIcon1.Visible = true;
            }
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(float x, float y, float w, float h, float r)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(x, y, r * 2, r * 2, 180, 90);
            path.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
            path.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90);
            path.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        private async void FrmMain_Load(object sender, EventArgs e)
        {
            CarregarCards();
            AtualizarMenuServico();

            bool telaCheia = _repo.GetSetting("AbrirTelaCheia") == "True";
            bool minimizarTray = _repo.GetSetting("MinimizarTray") != "False";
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

            await VerificarTodasConexoes();
            _ = ExecutarBackupTudoAsync();
        }

        // ── Cards ──────────────────────────────────────────────

        private void CarregarCards()
        {
            flpCards.Controls.Clear();
            _selectedEntry = null;

            var configs = _repo.GetAll();
            if (configs.Count == 0)
            {
                var lbl = new KryptonLabel
                {
                    Location = new Point(20, 20),
                    Size = new Size(400, 30),
                    LabelStyle = LabelStyle.BoldPanel,
                    Values = { Text = "Nenhuma configuração cadastrada. Clique em \"Novo\" para adicionar." }
                };
                flpCards.Controls.Add(lbl);
                return;
            }

            int cardWidth = (flpCards.ClientSize.Width - 30) / 2;

            foreach (var cfg in configs)
                CriarCard(cfg, cardWidth);
        }

        private void CriarCard(ConfigEntry cfg, int cardWidth)
        {
            // Wrapper Panel com borda visível (fundo cinza = cor da borda)
            var wrapper = new Panel
            {
                Tag = cfg,
                Size = new Size(cardWidth, 195),
                Margin = new Padding(6),
                BackColor = Color.FromArgb(180, 180, 185),
                Padding = new Padding(2)
            };

            // Card interno com fundo branco
            var cardInner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Header bar
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.FromArgb(0, 120, 212)
            };

            var lblNome = new Label
            {
                Text = cfg.Name,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Location = new Point(10, 5),
                Size = new Size(cardWidth - 130, 26),
                TextAlign = ContentAlignment.MiddleLeft
            };
            header.Controls.Add(lblNome);

            // Edit button in header
            var btnEditCard = new KryptonButton
            {
                Location = new Point(cardWidth - 125, 4),
                Size = new Size(55, 28),
                Tag = cfg,
                Values = { Text = "Editar" }
            };
            btnEditCard.Click += CardEditar_Click;
            header.Controls.Add(btnEditCard);

            // Delete button in header
            var btnDelCard = new KryptonButton
            {
                Location = new Point(cardWidth - 65, 4),
                Size = new Size(55, 28),
                Tag = cfg,
                Values = { Text = "Excluir" }
            };
            btnDelCard.Click += CardExcluir_Click;
            header.Controls.Add(btnDelCard);

            cardInner.Controls.Add(header);

            // Info section
            int y = 42;

            var lblConn = new KryptonLabel
            {
                Location = new Point(10, y),
                Size = new Size(cardWidth - 20, 20),
                Values = { Text = Truncar(cfg.ConnectionString, 50) },
                ToolTipValues = { Heading = "Connection String", Description = cfg.ConnectionString }
            };
            cardInner.Controls.Add(lblConn);
            y += 24;

            if (!string.IsNullOrWhiteSpace(cfg.ApiUrl))
            {
                var lblApi = new KryptonLabel
                {
                    Location = new Point(10, y),
                    Size = new Size(cardWidth - 20, 20),
                    Values = { Text = $"API: {Truncar(cfg.ApiUrl, 45)}" },
                    ToolTipValues = { Heading = "URL API", Description = cfg.ApiUrl }
                };
                cardInner.Controls.Add(lblApi);
                y += 24;
            }

            var lblPath = new KryptonLabel
            {
                Location = new Point(10, y),
                Size = new Size(cardWidth - 20, 20),
                Values = { Text = $"Backup: {Truncar(ResolverPath(cfg), 45)}" }
            };
            cardInner.Controls.Add(lblPath);
            y += 30;

            // Status BD
            var lblStatusDb = new KryptonLabel
            {
                Name = $"lblStatusDb_{cfg.Id}",
                Location = new Point(10, y),
                Size = new Size(100, 20),
                StateCommon = { ShortText = { Color1 = Color.Gray } },
                Values = { Text = "BD: —" }
            };
            cardInner.Controls.Add(lblStatusDb);

            // Status API
            var lblStatusApi = new KryptonLabel
            {
                Name = $"lblStatusApi_{cfg.Id}",
                Location = new Point(120, y),
                Size = new Size(100, 20),
                StateCommon = { ShortText = { Color1 = Color.Gray } },
                Values = { Text = "API: —" }
            };
            cardInner.Controls.Add(lblStatusApi);

            // Action buttons row
            int btnY = y + 24;
            int btnW = (cardWidth - 30) / 3;

            var btnTestDb = new KryptonButton
            {
                Location = new Point(10, btnY),
                Size = new Size(btnW - 4, 28),
                Tag = cfg,
                Values = { Text = "Testar BD" }
            };
            btnTestDb.Click += CardTestarDb_Click;
            cardInner.Controls.Add(btnTestDb);

            var btnTestApi = new KryptonButton
            {
                Location = new Point(10 + btnW, btnY),
                Size = new Size(btnW - 4, 28),
                Tag = cfg,
                Values = { Text = "Testar API" }
            };
            btnTestApi.Click += CardTestarApi_Click;
            cardInner.Controls.Add(btnTestApi);

            var btnBackup = new KryptonButton
            {
                Location = new Point(10 + btnW * 2, btnY),
                Size = new Size(btnW - 4, 28),
                Tag = cfg,
                Values = { Text = "Backup" }
            };
            btnBackup.Click += CardBackup_Click;
            cardInner.Controls.Add(btnBackup);

            wrapper.Controls.Add(cardInner);

            // Click to select
            wrapper.MouseClick += (_, _) =>
            {
                _selectedEntry = cfg;
                DestacarWrapper(wrapper);
            };
            cardInner.MouseClick += (_, _) =>
            {
                _selectedEntry = cfg;
                DestacarWrapper(wrapper);
            };

            flpCards.Controls.Add(wrapper);
        }

        private void DestacarWrapper(Panel selected)
        {
            foreach (Control c in flpCards.Controls)
            {
                if (c is Panel wrapper && wrapper.Tag is ConfigEntry)
                {
                    bool isSel = wrapper == selected;
                    wrapper.BackColor = isSel ? Color.FromArgb(0, 120, 212) : Color.FromArgb(180, 180, 185);
                }
            }
        }

        /// <summary>Itera sobre todos os wrappers e retorna ConfigEntry + Panel interno.</summary>
        private IEnumerable<(ConfigEntry Entry, Panel Wrapper, Panel Inner)> ObterTodosCards()
        {
            foreach (Control c in flpCards.Controls)
            {
                if (c is Panel wrapper && wrapper.Tag is ConfigEntry entry)
                {
                    var inner = wrapper.Controls.OfType<Panel>().FirstOrDefault(p => p.Dock == DockStyle.Fill);
                    if (inner != null)
                        yield return (entry, wrapper, inner);
                }
            }
        }

        private void CardEditar_Click(object? sender, EventArgs e)
        {
            if (sender is Control c && c.Tag is ConfigEntry entry)
                EditarEntry(entry);
        }

        private void CardExcluir_Click(object? sender, EventArgs e)
        {
            if (sender is Control c && c.Tag is ConfigEntry entry)
                ExcluirEntry(entry);
        }

        private void CardTestarDb_Click(object? sender, EventArgs e)
        {
            if (sender is Control c && c.Tag is ConfigEntry entry)
                TestarDbCard(entry);
        }

        private void CardTestarApi_Click(object? sender, EventArgs e)
        {
            if (sender is Control c && c.Tag is ConfigEntry entry)
                TestarApiCard(entry);
        }

        private void CardBackup_Click(object? sender, EventArgs e)
        {
            if (sender is Control c && c.Tag is ConfigEntry entry)
                BackupCard(entry);
        }

        // ── Card actions ───────────────────────────────────────

        private void TestarDbCard(ConfigEntry entry)
        {
            if (string.IsNullOrWhiteSpace(entry.ConnectionString)) return;
            var lbl = FindStatusLabel(entry.Id, "lblStatusDb");
            if (lbl == null) return;

            lbl.Values.Text = "BD: ...";
            lbl.StateCommon.ShortText.Color1 = Color.Orange;

            _ = Task.Run(async () =>
            {
                bool ok = await Task.Run(() => TestarMySql(entry.ConnectionString));
                Invoke(() =>
                {
                    lbl.Values.Text = ok ? "BD: OK" : "BD: Falha";
                    lbl.StateCommon.ShortText.Color1 = ok ? Color.Green : Color.Red;
                });
            });
        }

        private void TestarApiCard(ConfigEntry entry)
        {
            if (string.IsNullOrWhiteSpace(entry.ApiUrl)) return;
            var lbl = FindStatusLabel(entry.Id, "lblStatusApi");
            if (lbl == null) return;

            lbl.Values.Text = "API: ...";
            lbl.StateCommon.ShortText.Color1 = Color.Orange;

            _ = Task.Run(async () =>
            {
                bool ok = await TestarHttp(entry.ApiUrl);
                Invoke(() =>
                {
                    lbl.Values.Text = ok ? "API: OK" : "API: Falha";
                    lbl.StateCommon.ShortText.Color1 = ok ? Color.Green : Color.Red;
                });
            });
        }

        private void BackupCard(ConfigEntry entry)
        {
            string connStr = entry.ConnectionString;
            string path = ResolverPath(entry);
            if (string.IsNullOrWhiteSpace(connStr) || string.IsNullOrWhiteSpace(path))
            {
                MostrarAlerta("Aviso", "Connection string ou caminho de backup vazios.");
                return;
            }

            string file = Path.Combine(path, $"{entry.Name}_{DateTime.Now:dd_MM_yyyy_HHmmss}.sql");
            var lbl = FindStatusLabel(entry.Id, "lblStatusDb");
            if (lbl == null) return;

            lbl.Values.Text = "BD: Backup...";
            lbl.StateCommon.ShortText.Color1 = Color.Orange;

            _ = Task.Run(() =>
            {
                try
                {
                    GerarBackup(connStr, file);
                    Invoke(() =>
                    {
                        lbl.Values.Text = "BD: OK";
                        lbl.StateCommon.ShortText.Color1 = Color.Green;
                        MostrarAlertaTray("Backup", $"{entry.Name} concluído.", ToolTipIcon.Info);
                    });
                }
                catch (Exception ex)
                {
                    Invoke(() =>
                    {
                        lbl.Values.Text = "BD: Falha";
                        lbl.StateCommon.ShortText.Color1 = Color.Red;
                        MostrarAlertaTray("Erro Backup", $"{entry.Name}: {ex.Message}", ToolTipIcon.Error);
                    });
                }
            });
        }

        private KryptonLabel? FindStatusLabel(int id, string prefix)
        {
            foreach (var (_, _, inner) in ObterTodosCards())
            {
                foreach (Control c in inner.Controls)
                {
                    if (c is KryptonLabel lbl && lbl.Name == $"{prefix}_{id}")
                        return lbl;
                }
            }
            return null;
        }

        private static string Truncar(string text, int maxLen)
            => string.IsNullOrWhiteSpace(text) ? "—" : (text.Length <= maxLen ? text : text[..(maxLen - 3)] + "...");

        // ── Botões topo ────────────────────────────────────────

        private void btnNovo_Click(object sender, EventArgs e)
        {
            using var editor = new FrmConfigEditor(null, _repo.GlobalBackupPath);
            if (editor.ShowDialog() == DialogResult.OK)
            {
                _repo.Add(editor.Entry);
                CarregarCards();
            }
        }

        private void EditarEntry(ConfigEntry entry)
        {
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
                CarregarCards();
            }
        }

        private void ExcluirEntry(ConfigEntry entry)
        {
            if (System.Windows.Forms.MessageBox.Show(
                $"Deseja excluir \"{entry.Name}\"?",
                "Confirmar", System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _repo.Delete(entry.Id);
                _selectedEntry = null;
                CarregarCards();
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
                if (settings.LimparIndividuais) { _repo.ClearAllBackupPaths(); CarregarCards(); }
                AplicarIniciarComWindows(settings.IniciarComWindows);
            }
        }

        private static void AplicarIniciarComWindows(bool ativar)
        {
            const string chave = @"Software\Microsoft\Windows\CurrentVersion\Run";
            const string nomeApp = "ApiDBMonitoring";
            try
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(chave, true);
                if (key == null) return;
                if (ativar)
                {
                    string exe = System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName ?? "";
                    if (!string.IsNullOrWhiteSpace(exe)) key.SetValue(nomeApp, $"\"{exe}\"");
                }
                else { if (key.GetValue(nomeApp) != null) key.DeleteValue(nomeApp); }
            }
            catch { }
        }

        private void btnAgendar_Click(object sender, EventArgs e) => AbrirAgendamento();

        private bool AbrirAgendamento()
        {
            var cfgAnalise = CarregarSchedule("Analise");
            var cfgBackup = CarregarSchedule("Backup");
            using var form = new FrmScheduler(cfgAnalise, cfgBackup);
            if (form.ShowDialog() == DialogResult.OK)
            {
                SalvarSchedule("Analise", form.ScheduleAnalise);
                SalvarSchedule("Backup", form.ScheduleBackup);
                SchedulerService?.RecarregarConfig();
                string resumo = "";
                if (form.ScheduleAnalise.Habilitado)
                    resumo += $"Análise a cada {form.ScheduleAnalise.IntervaloMinutos} min. ";
                else resumo += "Análise desativada. ";
                if (form.ScheduleBackup.Habilitado)
                    resumo += $"Backup a cada {form.ScheduleBackup.IntervaloMinutos} min.";
                else resumo += "Backup desativado.";
                MostrarAlertaTray("Agendamento", resumo, ToolTipIcon.Info);
                return true;
            }
            return false;
        }

        private async void btnVerificarTudo_Click(object sender, EventArgs e) => await VerificarTodasConexoes();
        private async void btnBackupTudo_Click(object sender, EventArgs e) => await ExecutarBackupTudoAsync();

        // ── Serviço ────────────────────────────────────────────

        private void AtualizarMenuServico()
        {
            bool instalado = WindowsServiceHost.IsServiceInstalled();
            var ctxMenu = new KryptonContextMenu();
            var items = new KryptonContextMenuItems();
            if (instalado)
                items.Items.Add(new KryptonContextMenuItem("Desinstalar Serviço", null, (_, _) => RemoverServico()));
            else
                items.Items.Add(new KryptonContextMenuItem("Instalar Serviço", null, (_, _) => InstalarServico()));
            ctxMenu.Items.Add(items);
            btnServico.KryptonContextMenu = ctxMenu;
        }

        private void InstalarServico()
        {
            try
            {
                string exe = Path.Combine(AppContext.BaseDirectory, "ApiDBMonitoring.exe");
                if (!File.Exists(exe)) { MostrarAlerta("Erro", $"Executável não encontrado:\n{exe}"); return; }
                WindowsServiceHost.InstallService();
                AtualizarMenuServico();
                System.Windows.Forms.MessageBox.Show("Serviço 'ApiDBMonitorSvc' instalado e iniciado com sucesso.\n\nO serviço executará conforme o agendamento configurado.", "Sucesso", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                if (System.Windows.Forms.MessageBox.Show("Deseja configurar o agendamento agora?", "Agendamento", System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question) == DialogResult.Yes)
                    AbrirAgendamento();
            }
            catch (Exception ex) { MostrarAlerta("Erro", $"Erro ao instalar serviço:\n{ex.Message}"); }
        }

        private void RemoverServico()
        {
            try
            {
                if (System.Windows.Forms.MessageBox.Show($"Deseja remover o serviço '{WindowsServiceHost.ServiceName}'?", "Confirmar", System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Warning) != DialogResult.Yes) return;
                WindowsServiceHost.UninstallService();
                AtualizarMenuServico();
                System.Windows.Forms.MessageBox.Show("Serviço removido com sucesso.", "Sucesso", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarAlerta("Erro", $"Erro ao remover serviço:\n{ex.Message}"); }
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
                foreach (var (entry, _, _) in ObterTodosCards())
                {
                    string connStr = entry.ConnectionString;
                    string apiUrl = entry.ApiUrl;

                    if (!string.IsNullOrWhiteSpace(connStr))
                    {
                        var lblDb = FindStatusLabel(entry.Id, "lblStatusDb");
                        if (lblDb != null)
                        {
                            Invoke(() => { lblDb.Values.Text = "BD: ..."; lblDb.StateCommon.ShortText.Color1 = Color.Orange; });
                            bool dbOk = await Task.Run(() => TestarMySql(connStr));
                            Invoke(() =>
                            {
                                lblDb.Values.Text = dbOk ? "BD: OK" : "BD: Falha";
                                lblDb.StateCommon.ShortText.Color1 = dbOk ? Color.Green : Color.Red;
                            });
                            if (!dbOk) errosBd++;
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(apiUrl))
                    {
                        var lblApi = FindStatusLabel(entry.Id, "lblStatusApi");
                        if (lblApi != null)
                        {
                            Invoke(() => { lblApi.Values.Text = "API: ..."; lblApi.StateCommon.ShortText.Color1 = Color.Orange; });
                            bool apiOk = await TestarHttp(apiUrl);
                            Invoke(() =>
                            {
                                lblApi.Values.Text = apiOk ? "API: OK" : "API: Falha";
                                lblApi.StateCommon.ShortText.Color1 = apiOk ? Color.Green : Color.Red;
                            });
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
                MostrarAlertaTray("Falhas Detectadas", $"BD: {errosBd} erro(s) | API: {errosApi} erro(s)", ToolTipIcon.Warning);
            else if (notificarSucesso)
                MostrarAlertaTray("Verificação Completa", "Todas as conexões estão OK.", ToolTipIcon.Info);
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
            var pendentes = new List<(string connStr, string file, string nome, ConfigEntry entry)>();
            var naoConectaveis = new List<string>(); // sem connStr
            var semCaminho = new List<string>();     // sem pasta de backup

            foreach (var (entry, _, _) in ObterTodosCards())
            {
                string connStr = entry.ConnectionString;
                string path = ResolverPath(entry);

                if (string.IsNullOrWhiteSpace(connStr))
                {
                    naoConectaveis.Add(entry.Name);
                    continue;
                }
                if (string.IsNullOrWhiteSpace(path))
                {
                    semCaminho.Add(entry.Name);
                    continue;
                }

                string file = Path.Combine(path, $"{entry.Name}_{DateTime.Now:dd_MM_yyyy_HHmmss}.sql");
                pendentes.Add((connStr, file, entry.Name, entry));
            }

            if (pendentes.Count == 0)
            {
                string msg = "Nenhuma configuração com BD e caminho de backup definidos.";
                if (naoConectaveis.Count > 0)
                    msg += $"\n\nSem Connection String: {string.Join(", ", naoConectaveis)}";
                if (semCaminho.Count > 0)
                    msg += $"\n\nSem pasta de backup: {string.Join(", ", semCaminho)}";
                MostrarAlerta("Aviso", msg);
                return;
            }

            var failures = new List<string>();
            bool notificarSucesso = _repo.GetSetting("NotificarSucesso") == "True";

            foreach (var (connStr, file, nome, entry) in pendentes)
            {
                var lbl = FindStatusLabel(entry.Id, "lblStatusDb");
                if (lbl != null)
                    Invoke(() => { lbl.Values.Text = "BD: Backup..."; lbl.StateCommon.ShortText.Color1 = Color.Orange; });

                try
                {
                    await Task.Run(() => GerarBackup(connStr, file));
                    if (lbl != null)
                        Invoke(() => { lbl.Values.Text = "BD: OK"; lbl.StateCommon.ShortText.Color1 = Color.Green; });
                }
                catch (Exception ex)
                {
                    failures.Add($"{nome}: {ex.Message}");
                    if (lbl != null)
                        Invoke(() => { lbl.Values.Text = "BD: Falha"; lbl.StateCommon.ShortText.Color1 = Color.Red; });
                }
            }

            if (failures.Count > 0)
                MostrarAlertaTray("Backup — Falhas", $"{failures.Count} falha(s).\n{string.Join("\n", failures)}", ToolTipIcon.Warning);
            else if (notificarSucesso)
                MostrarAlertaTray("Backup Concluído", "Todos os backups foram gerados com sucesso.", ToolTipIcon.Info);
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

        // ── Schedule ───────────────────────────────────────────

        private ScheduleConfig CarregarSchedule(string prefixo)
        {
            return new ScheduleConfig
            {
                Habilitado = _repo.GetSetting($"Schedule.{prefixo}.Habilitado") == "True",
                IntervaloMinutos = int.TryParse(_repo.GetSetting($"Schedule.{prefixo}.IntervaloMinutos", "60"), out var m) ? m : 60,
            };
        }

        private void SalvarSchedule(string prefixo, ScheduleConfig cfg)
        {
            _repo.SetSetting($"Schedule.{prefixo}.Habilitado", cfg.Habilitado ? "True" : "False");
            _repo.SetSetting($"Schedule.{prefixo}.IntervaloMinutos", cfg.IntervaloMinutos.ToString());
        }

        // ── Alertas ────────────────────────────────────────────

        private void MostrarAlerta(string titulo, string mensagem)
            => System.Windows.Forms.MessageBox.Show(mensagem, titulo, System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);

        internal void MostrarAlertaTray(string titulo, string mensagem, ToolTipIcon icone)
        {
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
                MostrarAlertaTray("ApiDBMonitoring", "Clique duas vezes no ícone para abrir.", ToolTipIcon.Info);
            }
        }
    }
}
