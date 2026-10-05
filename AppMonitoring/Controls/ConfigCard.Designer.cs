using Krypton.Toolkit;

namespace ApiDBMonitoring.Controls;

partial class ConfigCard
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
        wrapper = new Panel();
        cardInner = new Panel();
        header = new Panel();
        lblNome = new KryptonLabel();
        lblTipo = new KryptonLabel();
        lblInativo = new KryptonLabel();
        btnEditar = new KryptonButton();
        btnExcluir = new KryptonButton();
        lblConn = new KryptonLabel();
        lblApi = new KryptonLabel();
        lblPath = new KryptonLabel();
        lblStatusDb = new KryptonLabel();
        lblStatusApi = new KryptonLabel();
        btnTestDb = new KryptonButton();
        btnTestApi = new KryptonButton();
        btnBackup = new KryptonButton();
        wrapper.SuspendLayout();
        cardInner.SuspendLayout();
        header.SuspendLayout();
        SuspendLayout();
        // 
        // wrapper
        // 
        wrapper.BackColor = Color.FromArgb(180, 180, 185);
        wrapper.Controls.Add(cardInner);
        wrapper.Dock = DockStyle.Fill;
        wrapper.Location = new Point(0, 0);
        wrapper.Name = "wrapper";
        wrapper.Padding = new Padding(2);
        wrapper.Size = new Size(500, 195);
        wrapper.TabIndex = 0;
        // 
        // cardInner
        // 
        cardInner.BackColor = Color.White;
        cardInner.Controls.Add(header);
        cardInner.Controls.Add(lblConn);
        cardInner.Controls.Add(lblApi);
        cardInner.Controls.Add(lblPath);
        cardInner.Controls.Add(lblStatusDb);
        cardInner.Controls.Add(lblStatusApi);
        cardInner.Controls.Add(btnTestDb);
        cardInner.Controls.Add(btnTestApi);
        cardInner.Controls.Add(btnBackup);
        cardInner.Dock = DockStyle.Fill;
        cardInner.Location = new Point(2, 2);
        cardInner.Name = "cardInner";
        cardInner.Size = new Size(496, 191);
        cardInner.TabIndex = 0;
        // 
        // header
        // 
        header.BackColor = Color.FromArgb(0, 120, 212);
        header.Controls.Add(lblNome);
        header.Controls.Add(lblTipo);
        header.Controls.Add(lblInativo);
        header.Controls.Add(btnEditar);
        header.Controls.Add(btnExcluir);
        header.Dock = DockStyle.Top;
        header.Location = new Point(0, 0);
        header.Name = "header";
        header.Size = new Size(496, 36);
        header.TabIndex = 0;
        // 
        // lblNome
        lblNome.AutoSize = false;
        lblNome.LabelStyle = LabelStyle.BoldPanel;
        lblNome.Location = new Point(10, 5);
        lblNome.Name = "lblNome";
        lblNome.Size = new Size(360, 26);
        lblNome.StateCommon.ShortText.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblNome.StateCommon.ShortText.Color1 = Color.White;
        lblNome.TabIndex = 0;
        lblNome.Values.Text = "Nome";
        // 
        // lblTipo
        lblTipo.AutoSize = false;
        lblTipo.LabelStyle = LabelStyle.BoldPanel;
        lblTipo.Location = new Point(300, 7);
        lblTipo.Name = "lblTipo";
        lblTipo.Size = new Size(42, 20);
        lblTipo.StateCommon.ShortText.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
        lblTipo.StateCommon.ShortText.Color1 = Color.White;
        lblTipo.TabIndex = 1;
        lblTipo.Values.Text = "MySQL";
        // 
        // lblInativo
        // 
        lblInativo.AutoSize = false;
        lblInativo.LabelStyle = LabelStyle.BoldPanel;
        lblInativo.Location = new Point(245, 7);
        lblInativo.Name = "lblInativo";
        lblInativo.Size = new Size(58, 20);
        lblInativo.StateCommon.ShortText.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
        lblInativo.StateCommon.ShortText.Color1 = Color.FromArgb(255, 220, 100);
        lblInativo.TabIndex = 2;
        lblInativo.Values.Text = "INATIVO";
        lblInativo.Visible = false;
        // 
        // btnEditar
        // 
        btnEditar.Location = new Point(365, 4);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(55, 28);
        btnEditar.TabIndex = 0;
        btnEditar.Values.Text = "Editar";
        btnEditar.Click += btnEditar_Click;
        // 
        // btnExcluir
        // 
        btnExcluir.Location = new Point(425, 4);
        btnExcluir.Name = "btnExcluir";
        btnExcluir.Size = new Size(55, 28);
        btnExcluir.TabIndex = 1;
        btnExcluir.Values.Text = "Excluir";
        btnExcluir.Click += btnExcluir_Click;
        // 
        // lblConn
        // 
        lblConn.Location = new Point(10, 42);
        lblConn.Name = "lblConn";
        lblConn.Size = new Size(138, 24);
        lblConn.TabIndex = 1;
        lblConn.Values.Text = "Connection String:";
        // 
        // lblApi
        // 
        lblApi.Location = new Point(10, 66);
        lblApi.Name = "lblApi";
        lblApi.Size = new Size(38, 24);
        lblApi.TabIndex = 2;
        lblApi.Values.Text = "API: ";
        // 
        // lblPath
        // 
        lblPath.Location = new Point(10, 90);
        lblPath.Name = "lblPath";
        lblPath.Size = new Size(64, 24);
        lblPath.TabIndex = 3;
        lblPath.Values.Text = "Backup: ";
        // 
        // lblStatusDb
        // 
        lblStatusDb.Location = new Point(10, 116);
        lblStatusDb.Name = "lblStatusDb";
        lblStatusDb.Size = new Size(54, 24);
        lblStatusDb.StateCommon.ShortText.Color1 = Color.Gray;
        lblStatusDb.TabIndex = 4;
        lblStatusDb.Values.Text = "BD: —";
        // 
        // lblStatusApi
        // 
        lblStatusApi.Location = new Point(120, 116);
        lblStatusApi.Name = "lblStatusApi";
        lblStatusApi.Size = new Size(57, 24);
        lblStatusApi.StateCommon.ShortText.Color1 = Color.Gray;
        lblStatusApi.TabIndex = 5;
        lblStatusApi.Values.Text = "API: —";
        // 
        // btnTestDb
        // 
        btnTestDb.Location = new Point(10, 144);
        btnTestDb.Name = "btnTestDb";
        btnTestDb.Size = new Size(150, 28);
        btnTestDb.TabIndex = 6;
        btnTestDb.Values.Text = "Testar BD";
        btnTestDb.Click += btnTestDb_Click;
        // 
        // btnTestApi
        // 
        btnTestApi.Location = new Point(170, 144);
        btnTestApi.Name = "btnTestApi";
        btnTestApi.Size = new Size(150, 28);
        btnTestApi.TabIndex = 7;
        btnTestApi.Values.Text = "Testar API";
        btnTestApi.Click += btnTestApi_Click;
        // 
        // btnBackup
        // 
        btnBackup.Location = new Point(330, 144);
        btnBackup.Name = "btnBackup";
        btnBackup.Size = new Size(150, 28);
        btnBackup.TabIndex = 8;
        btnBackup.Values.Text = "Backup";
        btnBackup.Click += btnBackup_Click;
        // 
        // ConfigCard
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(wrapper);
        Name = "ConfigCard";
        Size = new Size(500, 195);
        wrapper.ResumeLayout(false);
        cardInner.ResumeLayout(false);
        cardInner.PerformLayout();
        header.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel wrapper;
    private Panel cardInner;
    private Panel header;
    private KryptonLabel lblNome;
    private KryptonLabel lblTipo;
    private KryptonLabel lblInativo;
    private KryptonButton btnEditar;
    private KryptonButton btnExcluir;
    private KryptonLabel lblConn;
    private KryptonLabel lblApi;
    private KryptonLabel lblPath;
    private KryptonLabel lblStatusDb;
    private KryptonLabel lblStatusApi;
    private KryptonButton btnTestDb;
    private KryptonButton btnTestApi;
    private KryptonButton btnBackup;
}
