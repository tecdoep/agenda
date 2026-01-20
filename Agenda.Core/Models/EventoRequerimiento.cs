namespace Agenda.Core.Models;

public class EventoRequerimiento
{
    public int Id { get; set; }
    public int IdEvento { get; set; }
    public int IdRequerimiento { get; set; }
    public Evento Evento { get; set; } = null!;
    public Requerimiento Requerimiento { get; set; } = null!;
    public DateTime Created_At { get; private set; } = DateTime.UtcNow;
    public DateTime Updated_At { get; private set; } = DateTime.UtcNow;
}
