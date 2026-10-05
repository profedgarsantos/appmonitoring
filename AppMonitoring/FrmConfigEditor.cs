using ApiDBMonitoring.Models;
using Krypton.Toolkit;

namespace ApiDBMonitoring;

public partial class FrmConfigEditor : KryptonForm
{
    public ConfigEntry Entry { get; private set; }

    public FrmConfigEditor(ConfigEntry? entry, string? defaultBackupPath = null)
    {
        InitializeComponent();

        if (entry != null)
        {
            Entry = entry;
            txtNome.Text = entry.Name;
            MarcarTipoBanco(entry.DatabaseType);
            txtConnectionString.Text = entry.ConnectionString;
            txtUrlApi.Text = entry.ApiUrl;
            txtBackupPath.Text = entry.BackupPath;
            chkAtivo.Checked = entry.Ativo;
            Text = "Editar Configuração";
        }
        else
        {
            Entry = new ConfigEntry();
            // MySQL já marcado por padrão no designer
            if (!string.IsNullOrWhiteSpace(defaultBackupPath))
                txtBackupPath.Text = defaultBackupPath;
            Text = "Nova Configuração";
        }
    }

    private void MarcarTipoBanco(DbType dbType)
    {
        if (dbType == DbType.SQLServer)
            rbSQLServer.Checked = true;
        else
            rbMySQL.Checked = true;
    }

    private DbType TipoBancoSelecionado
        => rbSQLServer.Checked ? DbType.SQLServer : DbType.MySQL;

    private void RbTipoBanco_CheckedChanged(object? sender, EventArgs e)
    {
        // Exclusão mútua entre os radios
        if (sender == rbMySQL && rbMySQL.Checked)
            rbSQLServer.Checked = false;
        else if (sender == rbSQLServer && rbSQLServer.Checked)
            rbMySQL.Checked = false;
    }

    private void btnSelecionarBackup_Click(object sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog();
        if (!string.IsNullOrWhiteSpace(txtBackupPath.Text))
            dlg.SelectedPath = txtBackupPath.Text;
        if (dlg.ShowDialog() == DialogResult.OK)
            txtBackupPath.Text = dlg.SelectedPath;
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            System.Windows.Forms.MessageBox.Show("O nome é obrigatório.", "Validação", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            txtNome.Focus();
            return;
        }

        Entry.Name = txtNome.Text.Trim();
        Entry.DatabaseType = TipoBancoSelecionado;
        Entry.ConnectionString = txtConnectionString.Text.Trim();
        Entry.ApiUrl = txtUrlApi.Text.Trim();
        Entry.BackupPath = txtBackupPath.Text.Trim();
        Entry.Ativo = chkAtivo.Checked;

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
