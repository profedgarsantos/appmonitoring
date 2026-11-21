using Krypton.Toolkit;

namespace ApiDBMonitoring
{
    partial class FrmNotify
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
            timerFade = new System.Windows.Forms.Timer(components);
            pnlFundo = new KryptonPanel();
            lblTitulo = new KryptonLabel();
            lblMensagem = new System.Windows.Forms.Label();
            btnFechar = new KryptonButton();
            btnCopiar = new KryptonButton();
            picIcone = new System.Windows.Forms.PictureBox();

            ((System.ComponentModel.ISupportInitialize)pnlFundo).BeginInit();
            pnlFundo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIcone).BeginInit();
            SuspendLayout();

            // pnlFundo
            pnlFundo.Controls.Add(picIcone);
            pnlFundo.Controls.Add(btnFechar);
            pnlFundo.Controls.Add(btnCopiar);
            pnlFundo.Controls.Add(lblMensagem);
            pnlFundo.Controls.Add(lblTitulo);
            pnlFundo.Dock = DockStyle.Fill;
            pnlFundo.Location = new Point(0, 0);
            pnlFundo.Name = "pnlFundo";
            pnlFundo.PanelBackStyle = PaletteBackStyle.PanelClient;
            pnlFundo.Size = new Size(420, 140);
            pnlFundo.TabIndex = 0;

            // picIcone
            picIcone.BackColor = Color.Transparent;
            picIcone.Location = new Point(12, 14);
            picIcone.Name = "picIcone";
            picIcone.Size = new Size(32, 32);
            picIcone.SizeMode = PictureBoxSizeMode.StretchImage;
            picIcone.TabIndex = 3;
            picIcone.TabStop = false;

            // lblTitulo
            lblTitulo.AutoSize = false;
            lblTitulo.LabelStyle = LabelStyle.TitleControl;
            lblTitulo.Location = new Point(56, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(320, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Values.Text = "Notificação";

            // lblMensagem
            lblMensagem.AutoSize = false;
            lblMensagem.BackColor = Color.Transparent;
            lblMensagem.Font = new Font("Segoe UI", 9.5F);
            lblMensagem.ForeColor = Color.White;
            lblMensagem.Location = new Point(56, 44);
            lblMensagem.Name = "lblMensagem";
            lblMensagem.Size = new Size(348, 48);
            lblMensagem.TabIndex = 1;
            lblMensagem.Text = "Mensagem da notificação";

            // btnFechar
            btnFechar.ButtonStyle = ButtonStyle.ListItem;
            btnFechar.Location = new Point(384, 8);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(28, 28);
            btnFechar.TabIndex = 2;
            btnFechar.Values.Text = "X";
            btnFechar.Click += btnFechar_Click;

            // btnCopiar
            btnCopiar.Location = new Point(324, 104);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(88, 28);
            btnCopiar.TabIndex = 4;
            btnCopiar.Values.Text = "Copiar";
            btnCopiar.Visible = false;
            btnCopiar.Click += btnCopiar_Click;

            // FrmNotify
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 140);
            ControlBox = false;
            Controls.Add(pnlFundo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmNotify";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "";
            TopMost = true;

            ((System.ComponentModel.ISupportInitialize)pnlFundo).EndInit();
            pnlFundo.ResumeLayout(false);
            pnlFundo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picIcone).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Timer timerFade;
        private KryptonPanel pnlFundo;
        private KryptonLabel lblTitulo;
        private System.Windows.Forms.Label lblMensagem;
        private KryptonButton btnFechar;
        private KryptonButton btnCopiar;
        private System.Windows.Forms.PictureBox picIcone;
    }
}
