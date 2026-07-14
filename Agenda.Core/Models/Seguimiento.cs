namespace Agenda.Core.Models;

public class Seguimiento
{
    public int Id { get; set; }
    public string Proyecto { get; set; } = string.Empty;
    public string Acuerdos { get; set; } = string.Empty;
    public string Resultados { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;
    public string Mejoras { get; set; } = string.Empty;
    public int Evento_id { get; set; }
    public Evento? Evento { get; set; }
    public int Estatus_id {  get; set; }
    public Estatus? Estatus { get; set; }  
    public List<SeguimientoTipoApoyo> SeguimientosTiposApoyo { get; set; } = [];
    public List<SeguimientoTipoPersona> SeguimientosTiposPersona { get; set; } = [];
    public List<TipoApoyo> TiposApoyo => [.. SeguimientosTiposApoyo.Select(sta => sta.TipoApoyo)];
    public List<TipoPersona> TiposPersona => [.. SeguimientosTiposPersona.Select(stp => stp.TipoPersona)];
    public List<string>? Imagenes { get; set; } = [];
}
