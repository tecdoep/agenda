using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class EventosSharedRepository(IDatabaseService db) : IEventosSharedRepository
{
    private readonly IDatabaseService _db = db;

    public Task<IEnumerable<Evento>> GetAll()
    {
        throw new NotImplementedException();
    }

    public Task<Evento?> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<Evento>> GetByUser(string userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idUserAuth", userId },
        };

        return await _db.GetRowsObject<Evento>(@"
       DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);
       SELECT 
            e.id_evento,
            e.nombre_evento,
            e.fecha,
            e.fin,
            e.lugar,
            e.nombre_contacto,
            e.tel_contacto,
            e.no_asistentes,
            e.idEstado,
            e.idMpio,
            e.idLocalidad,
            e.idEstatus,
            e.funcionario as funcionario_id,
            e.tel_funcionario,
            e.tipo_vestimenta,
            e.observaciones,
            e.acuerdos,
            DATEDIFF(DAY, @Hoy, e.fecha) AS dia,
            'compartido' as tipoevento,
            f.id_funcionario as compartidoid,
            f.nombre_funcionario as compartidonombre,
            '#ff9f89' as color
        FROM TB_EVENTO e
        INNER JOIN R_EventoFuncionario ef ON e.id_evento = ef.idEvento
        INNER JOIN TB_FUNCIONARIOS f ON e.funcionario = f.id_funcionario 
        WHERE ef.idFuncionario in(select funcionario_id from R_FuncionarioUsuario where user_id=@idUserAuth)
        order by fecha desc", Params, false);
    }

    public async Task<IEnumerable<Evento>> GetByUserAndDate(string userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idUserAuth", userId },
        };

        return await _db.GetRowsObject<Evento>(@"
       DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);
       SELECT 
            e.id_evento,
            e.nombre_evento,
            e.fecha,
            e.fin,
            e.lugar,
            e.nombre_contacto,
            e.tel_contacto,
            e.no_asistentes,
            e.idEstado,
            e.idMpio,
            e.idLocalidad,
            e.idEstatus,
            e.funcionario as funcionario_id,
            e.tel_funcionario,
            e.tipo_vestimenta,
            e.observaciones,
            e.acuerdos,
            DATEDIFF(DAY, @Hoy, e.fecha) AS Dia,
            'compartido' as tipoevento,
            f.id_funcionario as compartidoid,
            f.nombre_funcionario as compartidonombre,
            '#ff9f89' as color
        FROM TB_EVENTO e
        INNER JOIN R_EventoFuncionario ef ON e.id_evento = ef.idEvento
        INNER JOIN TB_FUNCIONARIOS f ON e.funcionario = f.id_funcionario 
        WHERE 
        e.fecha >= @Hoy
        AND e.fecha < DATEADD(DAY, 4, @Hoy)       
        AND ef.idFuncionario in(select funcionario_id from R_FuncionarioUsuario where user_id=@idUserAuth)
        order by fecha desc", Params, false);
    }

    public async Task<TransactionEN> InsertSharedFuncionarios(int eventoId, List<int> funcionariosIds)
    {
        var query = new System.Text.StringBuilder();
        var parameters = new Dictionary<string, object> { { "@evento_id", eventoId } };

        for (int i = 0; i < funcionariosIds.Count; i++)
        {
            if (i > 0) query.AppendLine();
            query.Append($@"
            INSERT INTO R_EventoFuncionario(idEvento,idFuncionario) 
            VALUES(@evento_id,@funcionario_id{i});");
            parameters[$"@funcionario_id{i}"] = funcionariosIds[i];
        }

        return await _db.ExecuteIUD(query.ToString(), parameters, false, false);
    }

    public async Task<TransactionEN> DeleteSharedFuncionarios(int eventoId)
    {
        var parameters = new Dictionary<string, object> { { "@evento_id", eventoId } };
        var query = "DELETE FROM R_EventoFuncionario WHERE idEvento = @evento_id";
        return await _db.ExecuteIUD(query, parameters, false, false);
    }

    public async Task<List<EventoFuncionario>> GetFuncionariosByIdsAsync(IEnumerable<int> eventosIds)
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
        var sql = @$"select Id,idEvento,idFuncionario from R_EventoFuncionario where idEvento IN ({string.Join(",", placeholders)})";

        return await _db.GetRowsObject<EventoFuncionario>(sql, parameters, false);
    }
}