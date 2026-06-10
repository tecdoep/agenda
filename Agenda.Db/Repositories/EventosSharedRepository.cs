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
            e.id_evento as id,
            e.nombre_evento as nombre_evento,
            e.fecha as fecha,
            e.fin as fin,
            e.lugar as lugar,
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
            DATEDIFF(DAY, @Hoy, e.fecha) AS Dias_restantes,
            'compartido' as tipoevento,
            f.id_funcionario as compartidoid,
            f.nombre_funcionario as compartidonombre,
            '#ff9f89' as color
        FROM TB_EVENTO e
        INNER JOIN R_EventoFuncionario ef ON e.id_evento = ef.idEvento
        INNER JOIN TB_FUNCIONARIOS f ON e.funcionario = f.id_funcionario 
        WHERE ef.idFuncionario = @idUserAuth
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
            e.id_evento as id,
            e.nombre_evento as nombre_evento,
            e.fecha as fecha,
            e.fin as fin,
            e.lugar as lugar,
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
            DATEDIFF(DAY, @Hoy, e.fecha) AS Dias_restantes,
            'compartido' as tipoevento,
            f.id_funcionario as compartidoid,
            f.nombre_funcionario as compartidonombre,
            '#ff9f89' as color
        FROM TB_EVENTO e
        INNER JOIN R_EventoFuncionario ef ON e.id_evento = ef.idEvento
        INNER JOIN TB_FUNCIONARIOS f ON e.funcionario = f.id_funcionario 
        WHERE 
        e.fecha >= @Hoy
        AND e.fecha <= DATEADD(DAY, 2, @Hoy)        
        AND ef.idFuncionario = @idUserAuth
        order by fecha desc", Params, false);
    }
}