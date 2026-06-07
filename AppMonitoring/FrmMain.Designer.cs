using Krypton.Toolkit;

namespace ApiDBMonitoring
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

            // ── Action panel (top) ──
            kpnlActions = new KryptonPanel();
            btnNovo = new KryptonButton();
            btnConfig = new KryptonButton();
            btnAgendar = new KryptonButton();
            btnVerificarTudo = new KryptonButton();
            btnBackupTudo = new KryptonButton();
            btnServico = new KryptonDropButton();

            // ── Cards container ──
            pnlScroll = new Panel();
            flpCards = new FlowLayoutPanel();

            // ── NotifyIcon ──
            notifyIcon1 = new NotifyIcon(components);

            // ── ContextMenuStrip ──
            ctxTray = new ContextMenuStrip(components);
            ctxAbrir = new ToolStripMenuItem();
            ctxSeparator1 = new ToolStripSeparator();
            ctxSair = new ToolStripMenuItem();

            ((System.ComponentModel.ISupportInitialize)kpnlActions).BeginInit();
            kpnlActions.SuspendLayout();
            pnlScroll.SuspendLayout();
            ctxTray.SuspendLayout();
            SuspendLayout();

            // ── KryptonPanel (topo) ──
            kpnlActions.Controls.Add(btnNovo);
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

            btnNovo.Location = new Point(btnX, 14);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(85, 30);
            btnNovo.TabIndex = 0;
            btnNovo.Values.Text = "Novo";
            btnNovo.Click += btnNovo_Click;

            btnX += 105;
            btnConfig.Location = new Point(btnX, 14);
            btnConfig.Name = "btnConfig";
            btnConfig.Size = new Size(100, 30);
            btnConfig.TabIndex = 1;
            btnConfig.Values.Text = "Config";
            btnConfig.Click += btnConfig_Click;

            btnX += 110;
            btnAgendar.Location = new Point(btnX, 14);
            btnAgendar.Name = "btnAgendar";
            btnAgendar.Size = new Size(115, 30);
            btnAgendar.TabIndex = 2;
            btnAgendar.Values.Text = "Agendar";
            btnAgendar.Click += btnAgendar_Click;

            btnX += 130;
            btnVerificarTudo.Location = new Point(btnX, 14);
            btnVerificarTudo.Name = "btnVerificarTudo";
            btnVerificarTudo.Size = new Size(120, 30);
            btnVerificarTudo.TabIndex = 3;
            btnVerificarTudo.Values.Text = "Verificar Tudo";
            btnVerificarTudo.Click += btnVerificarTudo_Click;

            btnX += 130;
            btnBackupTudo.Location = new Point(btnX, 14);
            btnBackupTudo.Name = "btnBackupTudo";
            btnBackupTudo.Size = new Size(120, 30);
            btnBackupTudo.TabIndex = 4;
            btnBackupTudo.Values.Text = "Backup Tudo";
            btnBackupTudo.Click += btnBackupTudo_Click;

            btnX += 130;
            btnServico.Location = new Point(btnX, 14);
            btnServico.Name = "btnServico";
            btnServico.Size = new Size(120, 30);
            btnServico.TabIndex = 5;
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

            // ── pnlScroll (scroll container) ──
            pnlScroll.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlScroll.AutoScroll = true;
            pnlScroll.BackColor = System.Drawing.Color.FromArgb(240, 240, 245);
            pnlScroll.Controls.Add(flpCards);
            pnlScroll.Location = new Point(0, 60);
            pnlScroll.Name = "pnlScroll";
            pnlScroll.Size = new Size(1100, 590);
            pnlScroll.TabIndex = 1;

            // ── flpCards (FlowLayoutPanel) ──
            flpCards.AutoSize = true;
            flpCards.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpCards.BackColor = System.Drawing.Color.FromArgb(240, 240, 245);
            flpCards.Dock = DockStyle.Top;
            flpCards.FlowDirection = FlowDirection.LeftToRight;
            flpCards.Location = new Point(0, 0);
            flpCards.Name = "flpCards";
            flpCards.Padding = new Padding(8, 8, 8, 8);
            flpCards.Size = new Size(1100, 40);
            flpCards.TabIndex = 0;
            flpCards.WrapContents = true;

            // ── ctxTray ──
            ctxTray.Items.AddRange(new ToolStripItem[] { ctxAbrir, ctxSeparator1, ctxSair });
            ctxAbrir.Text = "Abrir ApiDBMonitoring";
            ctxAbrir.Click += (_, _) => AbrirJanela();
            ctxSair.Text = "Sair";
            ctxSair.Click += (_, _) => FecharCompleto();

            // ── notifyIcon1 ──
            notifyIcon1.ContextMenuStrip = ctxTray;
            notifyIcon1.Text = "ApiDBMonitoring";
            notifyIcon1.Visible = false;
            notifyIcon1.BalloonTipTitle = "ApiDBMonitoring";
            notifyIcon1.MouseDoubleClick += (_, _) => AbrirJanela();

            // ── FrmMain ──
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 650);
            Controls.Add(pnlScroll);
            Controls.Add(kpnlActions);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApiDBMonitoring — Monitoramento de Banco e API";
            Load += FrmMain_Load;
            Resize += FrmMain_Resize;
            FormClosing += FrmMain_FormClosing;

            ((System.ComponentModel.ISupportInitialize)kpnlActions).EndInit();
            kpnlActions.ResumeLayout(false);
            pnlScroll.ResumeLayout(false);
            pnlScroll.PerformLayout();
            ctxTray.ResumeLayout(false);
            ResumeLayout(false);
        }

        // ── Controls ──
        private KryptonPanel kpnlActions;
        private KryptonButton btnNovo;
        private KryptonButton btnConfig;
        private KryptonButton btnAgendar;
        private KryptonButton btnVerificarTudo;
        private KryptonButton btnBackupTudo;
        private KryptonDropButton btnServico;

        private Panel pnlScroll;
        private FlowLayoutPanel flpCards;

        private NotifyIcon notifyIcon1;
        private ContextMenuStrip ctxTray;
        private ToolStripMenuItem ctxAbrir;
        private ToolStripSeparator ctxSeparator1;
        private ToolStripMenuItem ctxSair;
    }
}
