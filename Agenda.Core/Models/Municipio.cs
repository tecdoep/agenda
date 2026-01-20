namespace Agenda.Core.Models;

public class Municipio
{
    public int idMpio { get; set; }
    public string municipio { get; set; } = string.Empty;
    public int id_inegi { get; set; }
    public int id_m { get; set; }
    public int IdRegion { get; set; }    
    public int idEstado { get; set; }

    // ✅ Navigation Property (1:N con Estado)
    public Estado? Estado { get; set; }

    // ✅ Navigation Property (1:N con Eventos)
    // Un Municipio puede tener muchos eventos
    public List<Evento> Eventos { get; set; } = [];
}
