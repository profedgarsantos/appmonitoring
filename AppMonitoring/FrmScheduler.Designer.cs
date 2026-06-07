using Krypton.Toolkit;

namespace AppMonitoring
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

            chkHabilitado = new KryptonCheckBox();
            lblIntervalo = new KryptonLabel();
            nudIntervalo = new KryptonNumericUpDown();
            lblMinutos = new KryptonLabel();
            lblInfo = new KryptonLabel();
            lblInfoValor = new KryptonLabel();
            btnOk = new KryptonButton();
            btnCancelar = new KryptonButton();
            SuspendLayout();

            // chkHabilitado
            chkHabilitado.Location = new Point(20, 20);
            chkHabilitado.Name = "chkHabilitado";
            chkHabilitado.Size = new Size(200, 24);
            chkHabilitado.TabIndex = 0;
            chkHabilitado.Values.Text = "Agendamento Automático Ativo";
            chkHabilitado.CheckedChanged += AtualizarInfo;

            // lblIntervalo
            lblIntervalo.Location = new Point(20, 65);
            lblIntervalo.Name = "lblIntervalo";
            lblIntervalo.Size = new Size(130, 24);
            lblIntervalo.TabIndex = 1;
            lblIntervalo.Values.Text = "Executar a cada:";

            // nudIntervalo
            nudIntervalo.Location = new Point(160, 63);
            nudIntervalo.Maximum = new decimal(new int[] { 1440, 0, 0, 0 }); // 24h
            nudIntervalo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudIntervalo.Name = "nudIntervalo";
            nudIntervalo.Size = new Size(80, 27);
            nudIntervalo.TabIndex = 2;
            nudIntervalo.Value = new decimal(new int[] { 60, 0, 0, 0 });
            nudIntervalo.ValueChanged += AtualizarInfo;

            // lblMinutos
            lblMinutos.Location = new Point(246, 65);
            lblMinutos.Name = "lblMinutos";
            lblMinutos.Size = new Size(100, 24);
            lblMinutos.TabIndex = 3;
            lblMinutos.Values.Text = "minuto(s)";

            // lblInfo
            lblInfo.Location = new Point(20, 110);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(90, 24);
            lblInfo.TabIndex = 4;
            lblInfo.Values.Text = "Frequência:";

            // lblInfoValor
            lblInfoValor.Location = new Point(120, 110);
            lblInfoValor.Name = "lblInfoValor";
            lblInfoValor.Size = new Size(200, 24);
            lblInfoValor.TabIndex = 5;
            lblInfoValor.Values.Text = "-";

            // btnOk
            btnOk.Location = new Point(120, 160);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 35);
            btnOk.TabIndex = 6;
            btnOk.Values.Text = "OK";
            btnOk.Click += btnOk_Click;

            // btnCancelar
            btnCancelar.Location = new Point(230, 160);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 35);
            btnCancelar.TabIndex = 7;
            btnCancelar.Values.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;

            // FrmScheduler
            AcceptButton = btnOk;
            CancelButton = btnCancelar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 220);
            Controls.Add(btnCancelar);
            Controls.Add(btnOk);
            Controls.Add(lblInfoValor);
            Controls.Add(lblInfo);
            Controls.Add(lblMinutos);
            Controls.Add(nudIntervalo);
            Controls.Add(lblIntervalo);
            Controls.Add(chkHabilitado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmScheduler";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agendamento Automático";
            ResumeLayout(false);
            PerformLayout();
        }

        private KryptonCheckBox chkHabilitado;
        private KryptonLabel lblIntervalo;
        private KryptonNumericUpDown nudIntervalo;
        private KryptonLabel lblMinutos;
        private KryptonLabel lblInfo;
        private KryptonLabel lblInfoValor;
        private KryptonButton btnOk;
        private KryptonButton btnCancelar;
    }
}
