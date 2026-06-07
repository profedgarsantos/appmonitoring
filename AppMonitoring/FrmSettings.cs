namespace ApiDBMonitoring;

public partial class FrmSettings : Krypton.Toolkit.KryptonForm
{
    public string GlobalBackupPath { get; private set; } = "";
    public bool LimparIndividuais { get; private set; }
    public bool NotificarSucesso { get; private set; } = true;
    public bool AbrirTelaCheia { get; private set; }
    public bool MinimizarTray { get; private set; } = true;
    public bool IniciarComWindows { get; private set; }

    public FrmSettings(string currentGlobalPath, bool currentNotificarSucesso,
                       bool currentAbrirTelaCheia, bool currentMinimizarTray,
                       bool currentIniciarComWindows)
    {
        InitializeComponent();
        txtPastaGlobal.Text = currentGlobalPath;
        chkNotificarSucesso.Checked = currentNotificarSucesso;
        chkTelaCheia.Checked = currentAbrirTelaCheia;
        chkMinimizarTray.Checked = currentMinimizarTray;
        chkIniciarWindows.Checked = currentIniciarComWindows;
    }

    private void btnSelecionarPasta_Click(object sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog();
        if (!string.IsNullOrWhiteSpace(txtPastaGlobal.Text))
            dlg.SelectedPath = txtPastaGlobal.Text;
        if (dlg.ShowDialog() == DialogResult.OK)
            txtPastaGlobal.Text = dlg.SelectedPath;
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        GlobalBackupPath = txtPastaGlobal.Text.Trim();
        LimparIndividuais = chkLimparIndividuais.Checked;
        NotificarSucesso = chkNotificarSucesso.Checked;
        AbrirTelaCheia = chkTelaCheia.Checked;
        MinimizarTray = chkMinimizarTray.Checked;
        IniciarComWindows = chkIniciarWindows.Checked;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
