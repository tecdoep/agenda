namespace Agenda.Core.Models;

public class R_SeguimientoTipoPersona
{
    public int Seguimiento_tipo_persona_id { get; set; }
    public int Seguimiento_id { get; set; } = 0;
    public int TipoPersona_id { get; set; } = 0;
    public int Tipo_persona_id_tabla { get; set; } = 0;
    public string Tipo_persona_nombre { get; set; } = string.Empty;
}
