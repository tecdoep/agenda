namespace Agenda.Core.Dtos.Reporte;

public class ReportSeguimientoRequest
{
    public string? Search { get; set; }=string.Empty;
    public int[]? IdsEstatusSeguimientos { get; set; } = null;
    public int? IdEstado { get; set; }
    public int[]? IdsMunicipios { get; set; }
    public int[]? Funcionario { get; set; }
    public DateTime? Finicio { get; set; }
    public DateTime? Ffin { get; set; }    
    
}
