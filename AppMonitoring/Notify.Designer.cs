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
            lblMensagem = new KryptonLabel();
            btnFechar = new KryptonButton();
            picIcone = new System.Windows.Forms.PictureBox();

            ((System.ComponentModel.ISupportInitialize)pnlFundo).BeginInit();
            pnlFundo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIcone).BeginInit();
            SuspendLayout();

            // pnlFundo
            pnlFundo.Controls.Add(picIcone);
            pnlFundo.Controls.Add(btnFechar);
            pnlFundo.Controls.Add(lblMensagem);
            pnlFundo.Controls.Add(lblTitulo);
            pnlFundo.Dock = DockStyle.Fill;
            pnlFundo.Location = new Point(0, 0);
            pnlFundo.Name = "pnlFundo";
            pnlFundo.PanelBackStyle = PaletteBackStyle.PanelClient;
            pnlFundo.Size = new Size(380, 110);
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
            lblTitulo.LabelStyle = LabelStyle.TitleControl;
            lblTitulo.Location = new Point(56, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(100, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Values.Text = "Notificação";

            // lblMensagem
            lblMensagem.Location = new Point(56, 48);
            lblMensagem.Name = "lblMensagem";
            lblMensagem.Size = new Size(300, 48);
            lblMensagem.TabIndex = 1;
            lblMensagem.Values.Text = "Mensagem da notificação";

            // btnFechar
            btnFechar.ButtonStyle = ButtonStyle.ListItem;
            btnFechar.Location = new Point(346, 6);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(28, 28);
            btnFechar.TabIndex = 2;
            btnFechar.Values.Text = "X";
            btnFechar.Click += btnFechar_Click;

            // FrmNotify
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 110);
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
        private KryptonLabel lblMensagem;
        private KryptonButton btnFechar;
        private System.Windows.Forms.PictureBox picIcone;
    }
}
