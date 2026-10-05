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
            lblTipoBanco = new KryptonLabel();
            rbMySQL = new KryptonRadioButton();
            rbSQLServer = new KryptonRadioButton();
            lblConnectionString = new KryptonLabel();
            txtConnectionString = new KryptonTextBox();
            lblUrlApi = new KryptonLabel();
            txtUrlApi = new KryptonTextBox();
            lblBackupPath = new KryptonLabel();
            txtBackupPath = new KryptonTextBox();
            btnSelecionarBackup = new KryptonButton();
            chkAtivo = new KryptonCheckBox();
            btnOk = new KryptonButton();
            btnCancelar = new KryptonButton();
            SuspendLayout();

            // lblNome
            lblNome.Location = new Point(20, 20);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(57, 24);
            lblNome.Values.Text = "Nome:";

            // txtNome
            txtNome.Location = new Point(20, 50);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(500, 27);
            txtNome.TabIndex = 0;

            // lblTipoBanco
            lblTipoBanco.Location = new Point(20, 90);
            lblTipoBanco.Name = "lblTipoBanco";
            lblTipoBanco.Size = new Size(112, 24);
            lblTipoBanco.Values.Text = "Tipo de Banco:";

            // rbMySQL
            rbMySQL.Location = new Point(20, 120);
            rbMySQL.Name = "rbMySQL";
            rbMySQL.Size = new Size(80, 24);
            rbMySQL.TabIndex = 1;
            rbMySQL.Values.Text = "MySQL";
            rbMySQL.Checked = true;
            rbMySQL.CheckedChanged += RbTipoBanco_CheckedChanged;

            // rbSQLServer
            rbSQLServer.Location = new Point(110, 120);
            rbSQLServer.Name = "rbSQLServer";
            rbSQLServer.Size = new Size(110, 24);
            rbSQLServer.TabIndex = 2;
            rbSQLServer.Values.Text = "SQL Server";
            rbSQLServer.CheckedChanged += RbTipoBanco_CheckedChanged;

            // lblConnectionString
            lblConnectionString.Location = new Point(20, 160);
            lblConnectionString.Name = "lblConnectionString";
            lblConnectionString.Size = new Size(138, 24);
            lblConnectionString.Values.Text = "Connection String:";

            // txtConnectionString
            txtConnectionString.Location = new Point(20, 190);
            txtConnectionString.Multiline = true;
            txtConnectionString.Name = "txtConnectionString";
            txtConnectionString.Size = new Size(500, 80);
            txtConnectionString.TabIndex = 3;

            // lblUrlApi
            lblUrlApi.Location = new Point(20, 285);
            lblUrlApi.Name = "lblUrlApi";
            lblUrlApi.Size = new Size(69, 24);
            lblUrlApi.Values.Text = "URL API:";

            // txtUrlApi
            txtUrlApi.Location = new Point(20, 315);
            txtUrlApi.Name = "txtUrlApi";
            txtUrlApi.Size = new Size(500, 27);
            txtUrlApi.TabIndex = 4;

            // lblBackupPath
            lblBackupPath.Location = new Point(20, 360);
            lblBackupPath.Name = "lblBackupPath";
            lblBackupPath.Size = new Size(129, 24);
            lblBackupPath.Values.Text = "Caminho Backup:";

            // txtBackupPath
            txtBackupPath.Location = new Point(20, 390);
            txtBackupPath.Name = "txtBackupPath";
            txtBackupPath.Size = new Size(420, 27);
            txtBackupPath.TabIndex = 5;

            // btnSelecionarBackup
            btnSelecionarBackup.Location = new Point(446, 389);
            btnSelecionarBackup.Name = "btnSelecionarBackup";
            btnSelecionarBackup.Size = new Size(74, 29);
            btnSelecionarBackup.TabIndex = 6;
            btnSelecionarBackup.Values.Text = "...";
            btnSelecionarBackup.Click += btnSelecionarBackup_Click;

            // chkAtivo
            chkAtivo.Location = new Point(20, 425);
            chkAtivo.Name = "chkAtivo";
            chkAtivo.Size = new Size(300, 24);
            chkAtivo.TabIndex = 7;
            chkAtivo.Values.Text = "Ativo (monitorar API e realizar backup)";
            chkAtivo.Checked = true;

            // btnOk
            btnOk.Location = new Point(320, 460);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 35);
            btnOk.TabIndex = 8;
            btnOk.Values.Text = "OK";
            btnOk.Click += btnOk_Click;

            // btnCancelar
            btnCancelar.Location = new Point(420, 460);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 35);
            btnCancelar.TabIndex = 9;
            btnCancelar.Values.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;

            // FrmConfigEditor
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(545, 520);
            Controls.Add(chkAtivo);
            Controls.Add(btnCancelar);
            Controls.Add(btnOk);
            Controls.Add(btnSelecionarBackup);
            Controls.Add(txtBackupPath);
            Controls.Add(lblBackupPath);
            Controls.Add(txtUrlApi);
            Controls.Add(lblUrlApi);
            Controls.Add(txtConnectionString);
            Controls.Add(lblConnectionString);
            Controls.Add(rbSQLServer);
            Controls.Add(rbMySQL);
            Controls.Add(lblTipoBanco);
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
        private KryptonLabel lblTipoBanco;
        private KryptonRadioButton rbMySQL;
        private KryptonRadioButton rbSQLServer;
        private KryptonLabel lblConnectionString;
        private KryptonTextBox txtConnectionString;
        private KryptonLabel lblUrlApi;
        private KryptonTextBox txtUrlApi;
        private KryptonLabel lblBackupPath;
        private KryptonTextBox txtBackupPath;
        private KryptonButton btnSelecionarBackup;
        private KryptonCheckBox chkAtivo;
        private KryptonButton btnOk;
        private KryptonButton btnCancelar;
    }
}
