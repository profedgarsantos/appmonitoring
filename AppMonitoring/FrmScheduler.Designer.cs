using Krypton.Toolkit;

namespace ApiDBMonitoring
{
    partial class FrmScheduler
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

            // ── Seção: Análise ──
            lblTituloAnalise = new KryptonLabel();
            chkAnaliseHabilitado = new KryptonCheckBox();
            lblAnaliseIntervalo = new KryptonLabel();
            nudAnaliseIntervalo = new KryptonNumericUpDown();
            lblAnaliseMinutos = new KryptonLabel();
            lblAnaliseFreqLabel = new KryptonLabel();
            lblAnaliseFreqValor = new KryptonLabel();

            // ── Seção: Backup ──
            lblTituloBackup = new KryptonLabel();
            chkBackupHabilitado = new KryptonCheckBox();
            lblBackupIntervalo = new KryptonLabel();
            nudBackupIntervalo = new KryptonNumericUpDown();
            lblBackupMinutos = new KryptonLabel();
            lblBackupFreqLabel = new KryptonLabel();
            lblBackupFreqValor = new KryptonLabel();

            btnOk = new KryptonButton();
            btnCancelar = new KryptonButton();
            SuspendLayout();

            // ════════════════ ANÁLISE (BD + API) ════════════════

            // lblTituloAnalise
            lblTituloAnalise.LabelStyle = LabelStyle.TitleControl;
            lblTituloAnalise.Location = new Point(20, 20);
            lblTituloAnalise.Name = "lblTituloAnalise";
            lblTituloAnalise.Size = new Size(180, 30);
            lblTituloAnalise.TabIndex = 0;
            lblTituloAnalise.Values.Text = "Análise (BD + API)";

            // chkAnaliseHabilitado
            chkAnaliseHabilitado.Location = new Point(20, 55);
            chkAnaliseHabilitado.Name = "chkAnaliseHabilitado";
            chkAnaliseHabilitado.Size = new Size(250, 24);
            chkAnaliseHabilitado.TabIndex = 1;
            chkAnaliseHabilitado.Values.Text = "Análise automática ativa";
            chkAnaliseHabilitado.CheckedChanged += AtualizarInfoAnalise;

            // lblAnaliseIntervalo
            lblAnaliseIntervalo.Location = new Point(20, 90);
            lblAnaliseIntervalo.Name = "lblAnaliseIntervalo";
            lblAnaliseIntervalo.Size = new Size(100, 24);
            lblAnaliseIntervalo.TabIndex = 2;
            lblAnaliseIntervalo.Values.Text = "Executar a cada:";

            // nudAnaliseIntervalo
            nudAnaliseIntervalo.Location = new Point(130, 88);
            nudAnaliseIntervalo.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            nudAnaliseIntervalo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAnaliseIntervalo.Name = "nudAnaliseIntervalo";
            nudAnaliseIntervalo.Size = new Size(80, 27);
            nudAnaliseIntervalo.TabIndex = 3;
            nudAnaliseIntervalo.Value = new decimal(new int[] { 60, 0, 0, 0 });
            nudAnaliseIntervalo.ValueChanged += AtualizarInfoAnalise;

            // lblAnaliseMinutos
            lblAnaliseMinutos.Location = new Point(216, 90);
            lblAnaliseMinutos.Name = "lblAnaliseMinutos";
            lblAnaliseMinutos.Size = new Size(100, 24);
            lblAnaliseMinutos.TabIndex = 4;
            lblAnaliseMinutos.Values.Text = "minuto(s)";

            // lblAnaliseFreqLabel
            lblAnaliseFreqLabel.Location = new Point(20, 125);
            lblAnaliseFreqLabel.Name = "lblAnaliseFreqLabel";
            lblAnaliseFreqLabel.Size = new Size(90, 24);
            lblAnaliseFreqLabel.TabIndex = 5;
            lblAnaliseFreqLabel.Values.Text = "Frequência:";

            // lblAnaliseFreqValor
            lblAnaliseFreqValor.Location = new Point(120, 125);
            lblAnaliseFreqValor.Name = "lblAnaliseFreqValor";
            lblAnaliseFreqValor.Size = new Size(200, 24);
            lblAnaliseFreqValor.TabIndex = 6;
            lblAnaliseFreqValor.Values.Text = "-";

            // ════════════════ BACKUP ════════════════

            // lblTituloBackup
            lblTituloBackup.LabelStyle = LabelStyle.TitleControl;
            lblTituloBackup.Location = new Point(20, 170);
            lblTituloBackup.Name = "lblTituloBackup";
            lblTituloBackup.Size = new Size(100, 30);
            lblTituloBackup.TabIndex = 7;
            lblTituloBackup.Values.Text = "Backup";

            // chkBackupHabilitado
            chkBackupHabilitado.Location = new Point(20, 205);
            chkBackupHabilitado.Name = "chkBackupHabilitado";
            chkBackupHabilitado.Size = new Size(250, 24);
            chkBackupHabilitado.TabIndex = 8;
            chkBackupHabilitado.Values.Text = "Backup automático ativo";
            chkBackupHabilitado.CheckedChanged += AtualizarInfoBackup;

            // lblBackupIntervalo
            lblBackupIntervalo.Location = new Point(20, 240);
            lblBackupIntervalo.Name = "lblBackupIntervalo";
            lblBackupIntervalo.Size = new Size(100, 24);
            lblBackupIntervalo.TabIndex = 9;
            lblBackupIntervalo.Values.Text = "Executar a cada:";

            // nudBackupIntervalo
            nudBackupIntervalo.Location = new Point(130, 238);
            nudBackupIntervalo.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            nudBackupIntervalo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudBackupIntervalo.Name = "nudBackupIntervalo";
            nudBackupIntervalo.Size = new Size(80, 27);
            nudBackupIntervalo.TabIndex = 10;
            nudBackupIntervalo.Value = new decimal(new int[] { 60, 0, 0, 0 });
            nudBackupIntervalo.ValueChanged += AtualizarInfoBackup;

            // lblBackupMinutos
            lblBackupMinutos.Location = new Point(216, 240);
            lblBackupMinutos.Name = "lblBackupMinutos";
            lblBackupMinutos.Size = new Size(100, 24);
            lblBackupMinutos.TabIndex = 11;
            lblBackupMinutos.Values.Text = "minuto(s)";

            // lblBackupFreqLabel
            lblBackupFreqLabel.Location = new Point(20, 275);
            lblBackupFreqLabel.Name = "lblBackupFreqLabel";
            lblBackupFreqLabel.Size = new Size(90, 24);
            lblBackupFreqLabel.TabIndex = 12;
            lblBackupFreqLabel.Values.Text = "Frequência:";

            // lblBackupFreqValor
            lblBackupFreqValor.Location = new Point(120, 275);
            lblBackupFreqValor.Name = "lblBackupFreqValor";
            lblBackupFreqValor.Size = new Size(200, 24);
            lblBackupFreqValor.TabIndex = 13;
            lblBackupFreqValor.Values.Text = "-";

            // ════════════════ Botões ════════════════

            // btnOk
            btnOk.Location = new Point(120, 320);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 35);
            btnOk.TabIndex = 14;
            btnOk.Values.Text = "OK";
            btnOk.Click += btnOk_Click;

            // btnCancelar
            btnCancelar.Location = new Point(230, 320);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 35);
            btnCancelar.TabIndex = 15;
            btnCancelar.Values.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;

            // FrmScheduler
            AcceptButton = btnOk;
            CancelButton = btnCancelar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 380);
            Controls.Add(btnCancelar);
            Controls.Add(btnOk);
            Controls.Add(lblBackupFreqValor);
            Controls.Add(lblBackupFreqLabel);
            Controls.Add(lblBackupMinutos);
            Controls.Add(nudBackupIntervalo);
            Controls.Add(lblBackupIntervalo);
            Controls.Add(chkBackupHabilitado);
            Controls.Add(lblTituloBackup);
            Controls.Add(lblAnaliseFreqValor);
            Controls.Add(lblAnaliseFreqLabel);
            Controls.Add(lblAnaliseMinutos);
            Controls.Add(nudAnaliseIntervalo);
            Controls.Add(lblAnaliseIntervalo);
            Controls.Add(chkAnaliseHabilitado);
            Controls.Add(lblTituloAnalise);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmScheduler";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agendamento Automático";
            ResumeLayout(false);
            PerformLayout();
        }

        // ── Análise ──
        private KryptonLabel lblTituloAnalise;
        private KryptonCheckBox chkAnaliseHabilitado;
        private KryptonLabel lblAnaliseIntervalo;
        private KryptonNumericUpDown nudAnaliseIntervalo;
        private KryptonLabel lblAnaliseMinutos;
        private KryptonLabel lblAnaliseFreqLabel;
        private KryptonLabel lblAnaliseFreqValor;

        // ── Backup ──
        private KryptonLabel lblTituloBackup;
        private KryptonCheckBox chkBackupHabilitado;
        private KryptonLabel lblBackupIntervalo;
        private KryptonNumericUpDown nudBackupIntervalo;
        private KryptonLabel lblBackupMinutos;
        private KryptonLabel lblBackupFreqLabel;
        private KryptonLabel lblBackupFreqValor;

        private KryptonButton btnOk;
        private KryptonButton btnCancelar;
    }
}
