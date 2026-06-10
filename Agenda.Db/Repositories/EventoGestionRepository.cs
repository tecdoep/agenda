using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class EventoGestionRepository(IDatabaseService db, IDatabaseGestionService dbGestion) : IEventoGestionRepository
{
    private readonly IDatabaseService _db = db;
    private readonly IDatabaseGestionService _dbGestion = dbGestion;

    public async Task<List<EventoGestion>> GetFuncionariosByEvent(int eventId)
    {
        var parameters = new Dictionary<string, object> { { "@eventId", eventId } };

        var eventosGestion = await _db.GetRowsObject<EventoGestion>(@"
            SELECT eg.evento_id as EventoId, eg.funcionario_id as FuncionarioId, eg.agenda_id as AgendaId FROM Evento_Gestion eg            
            WHERE eg.evento_id  = @eventId",
            parameters, false);

        return eventosGestion;
    }

    public async Task<List<int>> SetAgendaGestion(Evento evento)
    {
        var newAgendaIds = new List<int>();

        foreach (var func in evento.FuncionariosGestionIds)
        {
            var funcParams = new Dictionary<string, object>
                {
                    { "@titulo", evento.nombre_evento },
                    { "@fInicio", evento.fecha },
                    { "@fFin", evento.fin},
                    { "@descripcion",evento.Instruccion ?? "" },
                    { "@color", evento.color},
                    { "@idFun", func }

                };

            var newAgenda = await _dbGestion.ExecuteIUD($@"
                insert into P_Agenda(titulo,fInicio,fFin,descripcion,color,idUsuario,created_at,updated_at)
                values(@titulo,@fInicio,@fFin,@descripcion,@color,(SELECT top(1) idUsuario FROM  C_Usuarios where idFun=@idFun and idRol=2),GETDATE(),GETDATE());
                SELECT SCOPE_IDENTITY();"
                , funcParams, true, false);

            newAgendaIds.Add(newAgenda.Id);
        }

        return newAgendaIds;
    }

    /// <summary>
    /// Asigna múltiples usuarios a un funcionario (SIN SQL Injection)
    /// </summary>
    public async Task<TransactionEN> SetFuncionariosGestion(int eventoId, List<int> funcionariosIds, List<int> agendaGestionIds)
    {
        var gestionQuery = new System.Text.StringBuilder();
        var gestionParams = new Dictionary<string, object> { { "@evento_id", eventoId } };

        for (int i = 0; i < funcionariosIds.Count; i++)
        {
            if (i > 0) gestionQuery.AppendLine();

            gestionQuery.Append($@"
            INSERT INTO Evento_Gestion(evento_id,funcionario_id,agenda_id) 
            VALUES(@evento_id,@funcionario_id{i},@agenda_id{i});");

            gestionParams[$"@funcionario_id{i}"] = funcionariosIds[i];
            gestionParams[$"@agenda_id{i}"] = agendaGestionIds[i];
        }
        return await _db.ExecuteIUD(gestionQuery.ToString(), gestionParams, false, false);
    }

    /// <summary>
    /// Elimina todas las asignaciones de funcionarios de un usuario
    /// </summary>
    public async Task DeleteAgendaGestion(List<int?> agendaIds)
    {
        var gestionQuery = new System.Text.StringBuilder();
        var gestionParams = new Dictionary<string, object> { };

        for (int i = 0; i < agendaIds.Count; i++)
        {
            if (i > 0) gestionQuery.AppendLine();

            gestionQuery.Append($@"
            DELETE FROM P_Agenda WHERE idEvento=@agenda_id{i});");
            gestionParams[$"@agenda_id{i}"] = agendaIds[i]!;
        }
        await _dbGestion.ExecuteIUD(gestionQuery.ToString(), gestionParams, false, false);
    }
    /// <summary>
    /// Elimina todas las asignaciones de funcionarios de un usuario
    /// </summary>
    public async Task<TransactionEN> DeleteFuncionariosByEvent(int eventoId)
    {
        var parameters = new Dictionary<string, object> { { "@eventoId", eventoId } };

        var result = await _db.ExecuteIUD(
            "DELETE FROM Evento_Gestion WHERE evento_id = @eventoId",
            parameters, false, false);
        return result;
    }

    public async Task<List<EventoGestion>> GetGestionByEvent(int id_evento)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id_evento", id_evento },
        };
        return await _db.GetRowsObject<EventoGestion>(@"
        select eg.evento_id as EventoId, eg.funcionario_id as FuncionarioId, eg.agenda_id as AgendaId
        from Evento_Gestion eg
        where evento_id=@id_evento", Params, false);
    }

    public async Task<List<EventoGestion>> GetGestionByEventsAsync(IEnumerable<int> eventosIds)
    {
        var idList = eventosIds.ToList();
        var parameters = new Dictionary<string, object>();
        var placeholders = new List<string>();

        for (int i = 0; i < idList.Count; i++)
        {
            var name = $"@id{i}";
            parameters[name] = idList[i];
            placeholders.Add(name);
        }
        var sql = @$"select eg.evento_id as EventoId, eg.funcionario_id as FuncionarioId, eg.agenda_id as AgendaId
        from Evento_Gestion eg where evento_id IN ({string.Join(",", placeholders)})";

        return await _db.GetRowsObject<EventoGestion>(sql, parameters, false);
    }
}
