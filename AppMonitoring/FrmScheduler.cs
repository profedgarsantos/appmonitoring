using ApiDBMonitoring.Models;
using Krypton.Toolkit;

namespace ApiDBMonitoring;

public partial class FrmScheduler : KryptonForm
{
    public ScheduleConfig ScheduleAnalise { get; private set; } = new();
    public ScheduleConfig ScheduleBackup { get; private set; } = new();

    public FrmScheduler(ScheduleConfig analise, ScheduleConfig backup)
    {
        InitializeComponent();

        ScheduleAnalise = analise;
        ScheduleBackup = backup;

        // Carregar análise
        chkAnaliseHabilitado.Checked = analise.Habilitado;
        nudAnaliseIntervalo.Value = analise.IntervaloMinutos;

        // Carregar backup
        chkBackupHabilitado.Checked = backup.Habilitado;
        nudBackupIntervalo.Value = backup.IntervaloMinutos;

        AtualizarInfoAnalise();
        AtualizarInfoBackup();
    }

    private void AtualizarInfoAnalise(object? sender = null, EventArgs? e = null)
    {
        lblAnaliseFreqValor.Values.Text = chkAnaliseHabilitado.Checked
            ? FormatarFrequencia((int)nudAnaliseIntervalo.Value)
            : "Desativado";
    }

    private void AtualizarInfoBackup(object? sender = null, EventArgs? e = null)
    {
        lblBackupFreqValor.Values.Text = chkBackupHabilitado.Checked
            ? FormatarFrequencia((int)nudBackupIntervalo.Value)
            : "Desativado";
    }

    private static string FormatarFrequencia(int minutos)
    {
        if (minutos < 60)
            return $"A cada {minutos} minuto(s)";
        return $"A cada {minutos / 60}h{minutos % 60}m";
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        ScheduleAnalise.Habilitado = chkAnaliseHabilitado.Checked;
        ScheduleAnalise.IntervaloMinutos = (int)nudAnaliseIntervalo.Value;

        ScheduleBackup.Habilitado = chkBackupHabilitado.Checked;
        ScheduleBackup.IntervaloMinutos = (int)nudBackupIntervalo.Value;

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
