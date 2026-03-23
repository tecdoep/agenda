namespace Agenda.Core.Models;

public class R_SeguimientiTipoApoyo
{
    public int Seguimiento_tipo_apoyo_id { get; set; }
    public int Seguimiento_id { get; set; } = 0;
    public int Tipoapoyo_id { get; set; } = 0;
    public int Hombres { get; set; } = 0;
    public int Mujeres { get; set; } = 0;
    public int Otros { get; set; } = 0;
    public int Total_apoyos { get; set; } = 0;
    public int Tipo_apoyo_id_tabla { get; set; } = 0;
    public string Tipo_apoyo_nombre { get; set; } = string.Empty;
}
