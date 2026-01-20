namespace Agenda.Core.Models;

public class Estado
{
    public int idEstado { get; set; }
    public string estado { get; set; } = string.Empty;
    // ✅ Navigation Properties (1:N)
    // Un Estado puede tener muchos municipios
    public List<Municipio> Municipios { get; set; } = [];

    // Un Estado puede tener muchos eventos
    public List<Evento> Eventos { get; set; } = [];
}
