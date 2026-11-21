using ApiDBMonitoring.Models;
using Krypton.Toolkit;

namespace ApiDBMonitoring.Controls;

public partial class ConfigCard : UserControl
{
    public ConfigEntry? Entry { get; private set; }

    public event EventHandler<ConfigEntry>? EditarClicked;
    public event EventHandler<ConfigEntry>? ExcluirClicked;
    public event EventHandler<ConfigEntry>? TestarDbClicked;
    public event EventHandler<ConfigEntry>? TestarApiClicked;
    public event EventHandler<ConfigEntry>? BackupClicked;

    public ConfigCard()
    {
        InitializeComponent();
    }

    public void Carregar(ConfigEntry entry, int cardWidth)
    {
        Entry = entry;
        Width = cardWidth;
        Height = 195;

        bool isSqlServer = entry.DatabaseType == DbType.SQLServer;
        bool inativo = !entry.Ativo;
        Color corHeader = isSqlServer ? Color.FromArgb(196, 30, 58) : Color.FromArgb(0, 120, 212);
        Color corBadge = isSqlServer ? Color.FromArgb(232, 90, 90) : Color.FromArgb(70, 180, 255);
        Color corBorda = isSqlServer ? Color.FromArgb(200, 160, 170) : Color.FromArgb(180, 180, 185);

        if (inativo)
        {
            corHeader = Color.FromArgb(120, 120, 128);
            corBadge = Color.FromArgb(160, 160, 168);
            corBorda = Color.FromArgb(190, 190, 195);
        }

        // Wrapper (borda)
        wrapper.BackColor = corBorda;
        wrapper.Padding = new Padding(2);
        wrapper.Size = new Size(cardWidth, 195);

        // Card interno
        cardInner.BackColor = Color.White;

        // Header
        header.BackColor = corHeader;
        header.Width = cardWidth - 4;

        // Nome
        lblNome.Values.Text = entry.Name;
        lblNome.Width = cardWidth - 140;

        // Badge tipo de banco
        lblTipo.Values.Text = isSqlServer ? "SQLS" : "MySQL";
        lblTipo.BackColor = corBadge;
        lblTipo.Location = new Point(cardWidth - 200, 7);

        // Badge inativo
        lblInativo.Location = new Point(cardWidth - 265, 7);
        lblInativo.Visible = inativo;

        // Botões Editar/Excluir
        btnEditar.Location = new Point(cardWidth - 135, 4);
        btnExcluir.Location = new Point(cardWidth - 75, 4);

        // Connection String
        lblConn.Width = cardWidth - 28;
        lblConn.Values.Text = Truncar(entry.ConnectionString, 50);
        lblConn.ToolTipValues.Heading = "Connection String";
        lblConn.ToolTipValues.Description = entry.ConnectionString;

        // API URL
        if (!string.IsNullOrWhiteSpace(entry.ApiUrl))
        {
            lblApi.Width = cardWidth - 28;
            lblApi.Values.Text = $"API: {Truncar(entry.ApiUrl, 45)}";
            lblApi.ToolTipValues.Heading = "URL API";
            lblApi.ToolTipValues.Description = entry.ApiUrl;
            lblApi.Visible = true;
            lblPath.Location = new Point(10, 90);
        }
        else
        {
            lblApi.Visible = false;
            lblPath.Location = new Point(10, 66);
        }

        // Backup path
        lblPath.Width = cardWidth - 28;
        lblPath.Values.Text = $"Backup: {Truncar(entry.BackupPath, 45)}";

        // Status labels (abaixo do caminho de backup, acima dos botões)
        lblStatusDb.Location = new Point(10, lblPath.Bottom + 2);
        lblStatusApi.Location = new Point(120, lblPath.Bottom + 2);

        // Status labels
        if (inativo)
        {
            lblStatusDb.Values.Text = "BD: desativado";
            lblStatusDb.StateCommon.ShortText.Color1 = Color.Gray;
            lblStatusApi.Values.Text = "API: desativado";
            lblStatusApi.StateCommon.ShortText.Color1 = Color.Gray;
        }
        else
        {
            lblStatusDb.Values.Text = "BD: —";
            lblStatusDb.StateCommon.ShortText.Color1 = Color.Gray;
            lblStatusApi.Values.Text = "API: —";
            lblStatusApi.StateCommon.ShortText.Color1 = Color.Gray;
        }

        // Botões de ação
        int btnW = (cardWidth - 38) / 3;
        int btnY = lblStatusDb.Bottom + 4;
        btnTestDb.Location = new Point(10, btnY);
        btnTestDb.Width = btnW - 4;
        btnTestApi.Location = new Point(10 + btnW, btnY);
        btnTestApi.Width = btnW - 4;
        btnBackup.Location = new Point(10 + btnW * 2, btnY);
        btnBackup.Width = btnW - 4;

        Height = btnTestDb.Bottom + 10;
        wrapper.Height = Height;
    }

    public void SetarStatusDb(string texto, Color cor)
    {
        lblStatusDb.Values.Text = texto;
        lblStatusDb.StateCommon.ShortText.Color1 = cor;
    }

    public void SetarStatusApi(string texto, Color cor)
    {
        lblStatusApi.Values.Text = texto;
        lblStatusApi.StateCommon.ShortText.Color1 = cor;
    }

    public void Destacar(bool selecionado)
    {
        if (Entry == null) return;
        bool isSql = Entry.DatabaseType == DbType.SQLServer;
        bool inativo = !Entry.Ativo;
        Color corSel = inativo ? Color.FromArgb(90, 90, 98) : (isSql ? Color.FromArgb(196, 30, 58) : Color.FromArgb(0, 120, 212));
        Color corNorm = inativo ? Color.FromArgb(190, 190, 195) : (isSql ? Color.FromArgb(200, 160, 170) : Color.FromArgb(180, 180, 185));
        wrapper.BackColor = selecionado ? corSel : corNorm;
    }

    private static string Truncar(string? text, int maxLen)
        => string.IsNullOrWhiteSpace(text) ? "—" : (text.Length <= maxLen ? text : text[..(maxLen - 3)] + "...");

    private void btnEditar_Click(object sender, EventArgs e)
        => EditarClicked?.Invoke(this, Entry!);

    private void btnExcluir_Click(object sender, EventArgs e)
        => ExcluirClicked?.Invoke(this, Entry!);

    private void btnTestDb_Click(object sender, EventArgs e)
        => TestarDbClicked?.Invoke(this, Entry!);

    private void btnTestApi_Click(object sender, EventArgs e)
        => TestarApiClicked?.Invoke(this, Entry!);

    private void btnBackup_Click(object sender, EventArgs e)
        => BackupClicked?.Invoke(this, Entry!);
}
