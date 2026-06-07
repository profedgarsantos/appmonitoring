using AppMonitoring.Models;
using Krypton.Toolkit;

namespace AppMonitoring;

public partial class FrmScheduler : KryptonForm
{
    public ScheduleConfig Schedule { get; private set; } = new();

    public FrmScheduler(ScheduleConfig schedule)
    {
        InitializeComponent();

        Schedule = schedule;
        chkHabilitado.Checked = schedule.Habilitado;
        nudIntervalo.Value = schedule.IntervaloMinutos;

        AtualizarInfo();
    }

    private void AtualizarInfo(object? sender = null, EventArgs? e = null)
    {
        if (chkHabilitado.Checked)
        {
            int min = (int)nudIntervalo.Value;
            string freq = min < 60 ? $"A cada {min} minuto(s)" : $"A cada {min / 60}h{min % 60}m";
            lblInfoValor.Values.Text = freq;
        }
        else
        {
            lblInfoValor.Values.Text = "Desativado";
        }
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        Schedule.Habilitado = chkHabilitado.Checked;
        Schedule.IntervaloMinutos = (int)nudIntervalo.Value;

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
