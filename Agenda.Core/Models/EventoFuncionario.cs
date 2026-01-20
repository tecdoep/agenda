namespace Agenda.Core.Models;

public class EventoFuncionario
{
    public int Id { get; set; }
    public int IdFuncionario { get; set; }
    public int IdEvento { get; set; }
    public Funcionario Funcionario { get; set; } = null!;
    public Evento Evento { get; set; } = null!;
    public DateTime Created_At { get; private set; } = DateTime.UtcNow;
    public DateTime Updated_At { get; private set; } = DateTime.UtcNow;

}
