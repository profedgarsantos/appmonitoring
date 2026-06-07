namespace ApiDBMonitoring.Models;

public class ScheduleConfig
{
    public bool Habilitado { get; set; }
    public int IntervaloMinutos { get; set; } = 60;

    /// <summary>Data da última execução (para saber quando executar novamente).</summary>
    public DateTime? UltimaExecucao { get; set; }

    public bool DeveExecutar(DateTime referencia)
    {
        if (!Habilitado) return false;
        if (!UltimaExecucao.HasValue) return true;
        return (referencia - UltimaExecucao.Value).TotalMinutes >= IntervaloMinutos;
    }
}
