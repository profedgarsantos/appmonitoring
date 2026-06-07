using Krypton.Toolkit;

namespace AppMonitoring
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dgvStyle = new DataGridViewCellStyle();

            // ── Action panel (top) ──
            kpnlActions = new KryptonPanel();
            btnNovo = new KryptonButton();
            btnEditar = new KryptonButton();
            btnExcluir = new KryptonButton();
            btnConfig = new KryptonButton();
            btnAgendar = new KryptonButton();
            btnVerificarTudo = new KryptonButton();
            btnBackupTudo = new KryptonButton();
            btnServico = new KryptonDropButton();

            // ── DataGridView ──
            dgvConfigs = new KryptonDataGridView();
            colNome = new DataGridViewTextBoxColumn();
            colConnectionString = new DataGridViewTextBoxColumn();
            colApiUrl = new DataGridViewTextBoxColumn();
            colBackupPath = new DataGridViewTextBoxColumn();
            colStatusDb = new DataGridViewTextBoxColumn();
            colStatusApi = new DataGridViewTextBoxColumn();
            colTestarDb = new DataGridViewButtonColumn();
            colTestarApi = new DataGridViewButtonColumn();
            colBackup = new DataGridViewButtonColumn();

            // ── NotifyIcon ──
            notifyIcon1 = new NotifyIcon(components);

            // ── ContextMenuStrip ──
            ctxTray = new ContextMenuStrip(components);
            ctxAbrir = new ToolStripMenuItem();
            ctxSeparator1 = new ToolStripSeparator();
            ctxSair = new ToolStripMenuItem();

            ((System.ComponentModel.ISupportInitialize)kpnlActions).BeginInit();
            kpnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConfigs).BeginInit();
            ctxTray.SuspendLayout();
            SuspendLayout();

            // ── KryptonPanel ──
            kpnlActions.Controls.Add(btnNovo);
            kpnlActions.Controls.Add(btnEditar);
            kpnlActions.Controls.Add(btnExcluir);
            kpnlActions.Controls.Add(btnConfig);
            kpnlActions.Controls.Add(btnAgendar);
            kpnlActions.Controls.Add(btnVerificarTudo);
            kpnlActions.Controls.Add(btnBackupTudo);
            kpnlActions.Controls.Add(btnServico);
            kpnlActions.Dock = DockStyle.Top;
            kpnlActions.Location = new Point(0, 0);
            kpnlActions.Name = "kpnlActions";
            kpnlActions.PanelBackStyle = PaletteBackStyle.PanelAlternate;
            kpnlActions.Size = new Size(1100, 56);
            kpnlActions.TabIndex = 0;

            int btnX = 12;

            // btnNovo
            btnNovo.Location = new Point(btnX, 14);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(85, 30);
            btnNovo.TabIndex = 0;
            btnNovo.Values.Text = "Novo";
            btnNovo.Click += btnNovo_Click;

            // btnEditar
            btnX += 95;
            btnEditar.Location = new Point(btnX, 14);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(85, 30);
            btnEditar.TabIndex = 1;
            btnEditar.Values.Text = "Editar";
            btnEditar.Click += btnEditar_Click;

            // btnExcluir
            btnX += 95;
            btnExcluir.Location = new Point(btnX, 14);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(85, 30);
            btnExcluir.TabIndex = 2;
            btnExcluir.Values.Text = "Excluir";
            btnExcluir.Click += btnExcluir_Click;

            // Separador visual
            btnX += 105;

            // btnConfig
            btnConfig.Location = new Point(btnX, 14);
            btnConfig.Name = "btnConfig";
            btnConfig.Size = new Size(100, 30);
            btnConfig.TabIndex = 3;
            btnConfig.Values.Text = "Config";
            btnConfig.Click += btnConfig_Click;

            // btnAgendar
            btnX += 110;
            btnAgendar.Location = new Point(btnX, 14);
            btnAgendar.Name = "btnAgendar";
            btnAgendar.Size = new Size(115, 30);
            btnAgendar.TabIndex = 4;
            btnAgendar.Values.Text = "Agendar";
            btnAgendar.Click += btnAgendar_Click;

            // Separador visual
            btnX += 130;

            // btnVerificarTudo
            btnVerificarTudo.Location = new Point(btnX, 14);
            btnVerificarTudo.Name = "btnVerificarTudo";
            btnVerificarTudo.Size = new Size(120, 30);
            btnVerificarTudo.TabIndex = 5;
            btnVerificarTudo.Values.Text = "Verificar Tudo";
            btnVerificarTudo.Click += btnVerificarTudo_Click;

            // btnBackupTudo
            btnX += 130;
            btnBackupTudo.Location = new Point(btnX, 14);
            btnBackupTudo.Name = "btnBackupTudo";
            btnBackupTudo.Size = new Size(120, 30);
            btnBackupTudo.TabIndex = 6;
            btnBackupTudo.Values.Text = "Backup Tudo";
            btnBackupTudo.Click += btnBackupTudo_Click;

            // btnServico
            btnX += 130;
            btnServico.Location = new Point(btnX, 14);
            btnServico.Name = "btnServico";
            btnServico.Size = new Size(120, 30);
            btnServico.TabIndex = 7;
            btnServico.Values.Text = "Serviço";
            btnServico.KryptonContextMenu = new KryptonContextMenu()
            {
                Items =
                {
                    new KryptonContextMenuItems()
                    {
                        Items =
                        {
                            new KryptonContextMenuItem("Instalar Serviço", null, (_, _) => InstalarServico()),
                            new KryptonContextMenuItem("Remover Serviço", null, (_, _) => RemoverServico())
                        }
                    }
                }
            };

            // ── KryptonDataGridView ──
            dgvConfigs.AllowUserToAddRows = false;
            dgvConfigs.AllowUserToDeleteRows = false;
            dgvConfigs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvConfigs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConfigs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConfigs.Columns.AddRange(new DataGridViewColumn[] {
                colNome, colConnectionString, colApiUrl, colBackupPath,
                colStatusDb, colStatusApi, colTestarDb, colTestarApi, colBackup
            });
            dgvConfigs.Location = new Point(12, 65);
            dgvConfigs.Name = "dgvConfigs";
            dgvConfigs.RowHeadersWidth = 51;
            dgvStyle.WrapMode = DataGridViewTriState.False;
            dgvConfigs.RowsDefaultCellStyle = dgvStyle;
            dgvConfigs.RowTemplate.Height = 30;
            dgvConfigs.Size = new Size(1076, 570);
            dgvConfigs.StateCommon.BackStyle = PaletteBackStyle.GridBackgroundList;
            dgvConfigs.TabIndex = 1;
            dgvConfigs.CellClick += dgvConfigs_CellClick;

            // ── Columns ──
            colNome.HeaderText = "Nome";
            colNome.ReadOnly = true;
            colNome.FillWeight = 10F;

            colConnectionString.HeaderText = "Connection String";
            colConnectionString.ReadOnly = true;
            colConnectionString.FillWeight = 25F;

            colApiUrl.HeaderText = "URL API";
            colApiUrl.ReadOnly = true;
            colApiUrl.FillWeight = 20F;

            colBackupPath.HeaderText = "Backup Path";
            colBackupPath.ReadOnly = true;
            colBackupPath.FillWeight = 15F;

            colStatusDb.HeaderText = "BD";
            colStatusDb.ReadOnly = true;
            colStatusDb.FillWeight = 6F;

            colStatusApi.HeaderText = "API";
            colStatusApi.ReadOnly = true;
            colStatusApi.FillWeight = 6F;

            colTestarDb.HeaderText = "";
            colTestarDb.Text = "Testar BD";
            colTestarDb.UseColumnTextForButtonValue = true;
            colTestarDb.FillWeight = 6F;

            colTestarApi.HeaderText = "";
            colTestarApi.Text = "Testar API";
            colTestarApi.UseColumnTextForButtonValue = true;
            colTestarApi.FillWeight = 6F;

            colBackup.HeaderText = "";
            colBackup.Text = "Backup";
            colBackup.UseColumnTextForButtonValue = true;
            colBackup.FillWeight = 5F;

            // ── ctxTray ──
            ctxTray.Items.AddRange(new ToolStripItem[] { ctxAbrir, ctxSeparator1, ctxSair });
            ctxAbrir.Text = "Abrir AppMonitoring";
            ctxAbrir.Click += (_, _) => AbrirJanela();
            ctxSair.Text = "Sair";
            ctxSair.Click += (_, _) => FecharCompleto();

            // ── notifyIcon1 ──
            notifyIcon1.ContextMenuStrip = ctxTray;
            notifyIcon1.Text = "AppMonitoring";
            notifyIcon1.Visible = false;  // será ativado após definir o ícone no construtor
            notifyIcon1.BalloonTipTitle = "AppMonitoring";
            notifyIcon1.MouseDoubleClick += (_, _) => AbrirJanela();

            // ── FrmMain ──
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 650);
            Controls.Add(dgvConfigs);
            Controls.Add(kpnlActions);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AppMonitoring — Monitoramento de Banco e API";
            Load += FrmMain_Load;
            Resize += FrmMain_Resize;
            FormClosing += FrmMain_FormClosing;

            ((System.ComponentModel.ISupportInitialize)kpnlActions).EndInit();
            kpnlActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvConfigs).EndInit();
            ctxTray.ResumeLayout(false);
            ResumeLayout(false);
        }

        // ── Controls ──
        private KryptonPanel kpnlActions;
        private KryptonButton btnNovo;
        private KryptonButton btnEditar;
        private KryptonButton btnExcluir;
        private KryptonButton btnConfig;
        private KryptonButton btnAgendar;
        private KryptonButton btnVerificarTudo;
        private KryptonButton btnBackupTudo;
        private KryptonDropButton btnServico;

        private KryptonDataGridView dgvConfigs;
        private DataGridViewTextBoxColumn colNome;
        private DataGridViewTextBoxColumn colConnectionString;
        private DataGridViewTextBoxColumn colApiUrl;
        private DataGridViewTextBoxColumn colBackupPath;
        private DataGridViewTextBoxColumn colStatusDb;
        private DataGridViewTextBoxColumn colStatusApi;
        private DataGridViewButtonColumn colTestarDb;
        private DataGridViewButtonColumn colTestarApi;
        private DataGridViewButtonColumn colBackup;

        private NotifyIcon notifyIcon1;
        private ContextMenuStrip ctxTray;
        private ToolStripMenuItem ctxAbrir;
        private ToolStripSeparator ctxSeparator1;
        private ToolStripMenuItem ctxSair;
    }
}
