using Krypton.Toolkit;

namespace ApiDBMonitoring
{
    partial class FrmSettings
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
            lblPastaGlobal = new KryptonLabel();
            txtPastaGlobal = new KryptonTextBox();
            btnSelecionarPasta = new KryptonButton();
            chkLimparIndividuais = new KryptonCheckBox();
            chkNotificarSucesso = new KryptonCheckBox();
            chkTelaCheia = new KryptonCheckBox();
            chkMinimizarTray = new KryptonCheckBox();
            chkIniciarWindows = new KryptonCheckBox();
            btnOk = new KryptonButton();
            btnCancelar = new KryptonButton();
            SuspendLayout();

            // lblPastaGlobal
            lblPastaGlobal.Location = new Point(20, 20);
            lblPastaGlobal.Name = "lblPastaGlobal";
            lblPastaGlobal.Size = new Size(160, 24);
            lblPastaGlobal.TabIndex = 0;
            lblPastaGlobal.Values.Text = "Pasta Global de Backup:";

            // txtPastaGlobal
            txtPastaGlobal.Location = new Point(20, 50);
            txtPastaGlobal.Name = "txtPastaGlobal";
            txtPastaGlobal.Size = new Size(460, 27);
            txtPastaGlobal.TabIndex = 1;

            // btnSelecionarPasta
            btnSelecionarPasta.Location = new Point(486, 49);
            btnSelecionarPasta.Name = "btnSelecionarPasta";
            btnSelecionarPasta.Size = new Size(74, 29);
            btnSelecionarPasta.TabIndex = 2;
            btnSelecionarPasta.Values.Text = "...";
            btnSelecionarPasta.Click += btnSelecionarPasta_Click;

            // chkLimparIndividuais
            chkLimparIndividuais.Location = new Point(20, 100);
            chkLimparIndividuais.Name = "chkLimparIndividuais";
            chkLimparIndividuais.Size = new Size(400, 24);
            chkLimparIndividuais.TabIndex = 3;
            chkLimparIndividuais.Values.Text = "Limpar caminhos individuais (usar pasta global)";

            // chkNotificarSucesso
            chkNotificarSucesso.Checked = true;
            chkNotificarSucesso.CheckState = CheckState.Checked;
            chkNotificarSucesso.Location = new Point(20, 140);
            chkNotificarSucesso.Name = "chkNotificarSucesso";
            chkNotificarSucesso.Size = new Size(400, 24);
            chkNotificarSucesso.TabIndex = 4;
            chkNotificarSucesso.Values.Text = "Notificar no tray quando análise/backup for concluído";

            // chkTelaCheia
            chkTelaCheia.Location = new Point(20, 180);
            chkTelaCheia.Name = "chkTelaCheia";
            chkTelaCheia.Size = new Size(280, 24);
            chkTelaCheia.TabIndex = 5;
            chkTelaCheia.Values.Text = "Abrir o app em tela cheia";

            // chkMinimizarTray
            chkMinimizarTray.Checked = true;
            chkMinimizarTray.CheckState = CheckState.Checked;
            chkMinimizarTray.Location = new Point(20, 220);
            chkMinimizarTray.Name = "chkMinimizarTray";
            chkMinimizarTray.Size = new Size(350, 24);
            chkMinimizarTray.TabIndex = 6;
            chkMinimizarTray.Values.Text = "Minimizar para bandeja ao fechar/minimizar";

            // chkIniciarWindows
            chkIniciarWindows.Location = new Point(20, 260);
            chkIniciarWindows.Name = "chkIniciarWindows";
            chkIniciarWindows.Size = new Size(350, 24);
            chkIniciarWindows.TabIndex = 7;
            chkIniciarWindows.Values.Text = "Iniciar o app junto com o Windows";

            // btnOk
            btnOk.Location = new Point(360, 310);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 35);
            btnOk.TabIndex = 8;
            btnOk.Values.Text = "OK";
            btnOk.Click += btnOk_Click;

            // btnCancelar
            btnCancelar.Location = new Point(460, 310);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 35);
            btnCancelar.TabIndex = 9;
            btnCancelar.Values.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;

            // FrmSettings
            AcceptButton = btnOk;
            CancelButton = btnCancelar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 370);
            Controls.Add(btnCancelar);
            Controls.Add(btnOk);
            Controls.Add(chkMinimizarTray);
            Controls.Add(chkIniciarWindows);
            Controls.Add(chkTelaCheia);
            Controls.Add(chkNotificarSucesso);
            Controls.Add(chkLimparIndividuais);
            Controls.Add(btnSelecionarPasta);
            Controls.Add(txtPastaGlobal);
            Controls.Add(lblPastaGlobal);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSettings";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configurações";
            ResumeLayout(false);
            PerformLayout();
        }

        private KryptonLabel lblPastaGlobal;
        private KryptonTextBox txtPastaGlobal;
        private KryptonButton btnSelecionarPasta;
        private KryptonCheckBox chkLimparIndividuais;
        private KryptonCheckBox chkNotificarSucesso;
        private KryptonCheckBox chkTelaCheia;
        private KryptonCheckBox chkMinimizarTray;
        private KryptonCheckBox chkIniciarWindows;
        private KryptonButton btnOk;
        private KryptonButton btnCancelar;
    }
}
