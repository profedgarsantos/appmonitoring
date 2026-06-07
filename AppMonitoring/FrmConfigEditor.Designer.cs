using Krypton.Toolkit;

namespace ApiDBMonitoring
{
    partial class FrmConfigEditor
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
            lblNome = new KryptonLabel();
            txtNome = new KryptonTextBox();
            lblConnectionString = new KryptonLabel();
            txtConnectionString = new KryptonTextBox();
            lblUrlApi = new KryptonLabel();
            txtUrlApi = new KryptonTextBox();
            lblBackupPath = new KryptonLabel();
            txtBackupPath = new KryptonTextBox();
            btnSelecionarBackup = new KryptonButton();
            btnOk = new KryptonButton();
            btnCancelar = new KryptonButton();
            SuspendLayout();

            // lblNome
            lblNome.Location = new Point(20, 20);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(55, 24);
            lblNome.Text = "Nome:";
            lblNome.Values.Text = "Nome:";

            // txtNome
            txtNome.Location = new Point(20, 50);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(500, 27);
            txtNome.TabIndex = 0;

            // lblConnectionString
            lblConnectionString.Location = new Point(20, 90);
            lblConnectionString.Name = "lblConnectionString";
            lblConnectionString.Values.Text = "Connection String:";

            // txtConnectionString
            txtConnectionString.Location = new Point(20, 120);
            txtConnectionString.Multiline = true;
            txtConnectionString.Name = "txtConnectionString";
            txtConnectionString.Size = new Size(500, 80);
            txtConnectionString.TabIndex = 1;

            // lblUrlApi
            lblUrlApi.Location = new Point(20, 215);
            lblUrlApi.Name = "lblUrlApi";
            lblUrlApi.Values.Text = "URL API:";

            // txtUrlApi
            txtUrlApi.Location = new Point(20, 245);
            txtUrlApi.Name = "txtUrlApi";
            txtUrlApi.Size = new Size(500, 27);
            txtUrlApi.TabIndex = 2;

            // lblBackupPath
            lblBackupPath.Location = new Point(20, 290);
            lblBackupPath.Name = "lblBackupPath";
            lblBackupPath.Values.Text = "Caminho Backup:";

            // txtBackupPath
            txtBackupPath.Location = new Point(20, 320);
            txtBackupPath.Name = "txtBackupPath";
            txtBackupPath.Size = new Size(420, 27);
            txtBackupPath.TabIndex = 3;

            // btnSelecionarBackup
            btnSelecionarBackup.Location = new Point(446, 319);
            btnSelecionarBackup.Name = "btnSelecionarBackup";
            btnSelecionarBackup.Size = new Size(74, 29);
            btnSelecionarBackup.TabIndex = 4;
            btnSelecionarBackup.Values.Text = "...";
            btnSelecionarBackup.Click += btnSelecionarBackup_Click;

            // btnOk
            btnOk.Location = new Point(320, 370);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 35);
            btnOk.TabIndex = 5;
            btnOk.Values.Text = "OK";
            btnOk.Click += btnOk_Click;

            // btnCancelar
            btnCancelar.Location = new Point(420, 370);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 35);
            btnCancelar.TabIndex = 6;
            btnCancelar.Values.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;

            // FrmConfigEditor
            AcceptButton = btnOk;
            CancelButton = btnCancelar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 425);
            Controls.Add(btnCancelar);
            Controls.Add(btnOk);
            Controls.Add(btnSelecionarBackup);
            Controls.Add(txtBackupPath);
            Controls.Add(lblBackupPath);
            Controls.Add(txtUrlApi);
            Controls.Add(lblUrlApi);
            Controls.Add(txtConnectionString);
            Controls.Add(lblConnectionString);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmConfigEditor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nova Configuração";
            ResumeLayout(false);
            PerformLayout();
        }

        private KryptonLabel lblNome;
        private KryptonTextBox txtNome;
        private KryptonLabel lblConnectionString;
        private KryptonTextBox txtConnectionString;
        private KryptonLabel lblUrlApi;
        private KryptonTextBox txtUrlApi;
        private KryptonLabel lblBackupPath;
        private KryptonTextBox txtBackupPath;
        private KryptonButton btnSelecionarBackup;
        private KryptonButton btnOk;
        private KryptonButton btnCancelar;
    }
}
