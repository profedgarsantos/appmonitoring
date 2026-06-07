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
            txtConnectionString.Text = entry.ConnectionString;
            txtUrlApi.Text = entry.ApiUrl;
            txtBackupPath.Text = entry.BackupPath;
            Text = "Editar Configuração";
        }
        else
        {
            Entry = new ConfigEntry();
            if (!string.IsNullOrWhiteSpace(defaultBackupPath))
                txtBackupPath.Text = defaultBackupPath;
            Text = "Nova Configuração";
        }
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
        Entry.ConnectionString = txtConnectionString.Text.Trim();
        Entry.ApiUrl = txtUrlApi.Text.Trim();
        Entry.BackupPath = txtBackupPath.Text.Trim();

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
