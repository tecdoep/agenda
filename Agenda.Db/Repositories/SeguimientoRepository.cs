using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class SeguimientoRepository(IDatabaseService db) : BaseRepository<Seguimiento>, ISeguimientoRepository
{
    private readonly IDatabaseService _db = db;

    public override async Task<Seguimiento?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id }
        };

        return await _db.GetRow<Seguimiento>(@"
            SELECT 
                id,
                proyecto,
                acuerdos,
                resultados,
                observaciones,
                mejoras,
                evento_id 
            FROM P_Seguimiento 
            WHERE id = @id", Params, false);
    }

    /// <summary>
    /// Obtiene el seguimiento de un evento específico (sin relaciones)
    /// </summary>
    public async Task<Seguimiento?> GetByEventoId(int eventoId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@eventoId", eventoId }
        };

        return await _db.GetRow<Seguimiento>(@"
            SELECT TOP 1
                id,
                proyecto,
                acuerdos,
                resultados,
                observaciones,
                mejoras,
                evento_id,
                estatus_id
            FROM P_Seguimiento 
            WHERE evento_id = @eventoId
            ORDER BY id DESC", Params, false);
    }

    public Task<Seguimiento?> GetByIdWithDetails(int id)
    {
        // Este método se mantiene por compatibilidad con la interfaz
        // pero la lógica real de cargar detalles estará en el servicio
        return GetById(id);
    }

    /// <summary>
    /// Obtiene los tipos de apoyo de un seguimiento (tabla pivote)
    /// </summary>
    public async Task<List<SeguimientoTipoApoyo>> GetTiposApoyoBySeguimientoId(int seguimientoId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@seguimientoId", seguimientoId }
        };

        var pivotData = await _db.GetRowsObject<R_SeguimientiTipoApoyo>(@"
            SELECT 
                sta.id as seguimiento_tipo_apoyo_id,
                sta.seguimiento_id,
                sta.tipoapoyo_id,
                sta.hombres,
                sta.mujeres,
                sta.otros,
                sta.total_apoyos,
                ta.id as tipo_apoyo_id_tabla,
                ta.nombre as tipo_apoyo_nombre
            FROM R_SeguimientoTipoApoyo sta
            INNER JOIN C_TipoApoyo ta ON ta.id = sta.tipoapoyo_id
            WHERE sta.seguimiento_id = @seguimientoId", Params, false);

        var result = new List<SeguimientoTipoApoyo>();

        foreach (var item in pivotData)
        {
            result.Add(new SeguimientoTipoApoyo
            {
                Id = item.Tipo_apoyo_id_tabla,
                SeguimientoId = item.Seguimiento_id,
                TipoApoyoId = item.Tipoapoyo_id,
                Hombres = item.Hombres,
                Mujeres = item.Mujeres,
                Otros = item.Otros,
                Total_apoyos = item.Total_apoyos,
                TipoApoyo = new TipoApoyo
                {
                    Id = item.Tipo_apoyo_id_tabla,
                    Nombre = item.Tipo_apoyo_nombre
                }
            });
        }

        return result;
    }

    /// <summary>
    /// Obtiene los tipos de persona de un seguimiento (tabla pivote)
    /// </summary>
    public async Task<List<SeguimientoTipoPersona>> GetTiposPersonaBySeguimientoId(int seguimientoId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@seguimientoId", seguimientoId }
        };

        var pivotData = await _db.GetRowsObject<R_SeguimientoTipoPersona>(@"
            SELECT 
                stp.id as seguimiento_tipo_persona_id,
                stp.seguimiento_id,
                stp.tipopersona_id,
                tp.id as tipo_persona_id_tabla,
                tp.nombre as tipo_persona_nombre
            FROM R_SeguimientoTipoPersona stp
            INNER JOIN C_TipoPersona tp ON tp.id = stp.tipopersona_id
            WHERE stp.seguimiento_id = @seguimientoId", Params, false);

        var result = new List<SeguimientoTipoPersona>();

        foreach (var item in pivotData)
        {
            result.Add(new SeguimientoTipoPersona
            {
                Id = item.Tipo_persona_id_tabla,
                SeguimientoId = item.Seguimiento_id,
                TipoPersonaId = item.TipoPersona_id,
                TipoPersona = new TipoPersona
                {
                    Id = item.Tipo_persona_id_tabla,
                    Nombre = item.Tipo_persona_nombre
                }
            });
        }

        return result;
    }

    public async Task<Estatus?> GetEstatusSegumientoByIdEvento(int eventoId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@eventoId", eventoId }
        };

        return await _db.GetRow<Estatus>(@"
             SELECT top(1)
                C_Estatus.id,
	            C_Estatus.nombre
                FROM P_Seguimiento 
                inner join C_Estatus on P_Seguimiento.estatus_id=C_Estatus.id
                WHERE evento_id=@eventoId
                ORDER BY P_Seguimiento.id DESC", Params, false);
    }

    public async Task<Dictionary<int, Estatus>> GetEstatusByEventIdsAsync(IEnumerable<int> eventoIds)
    {
        var idList = eventoIds.Distinct().ToList();
        if (idList.Count == 0) return [];

        var parameters = new Dictionary<string, object>
        {
            { "@idsXml", Context.IdsXml.ToParameter(idList) }
        };

        var rows = await _db.GetRowsObject<EventoEstatusItem>($@"
            SELECT
                ps.evento_id AS EventoId,
                es.id AS EstatusId,
                es.nombre AS EstatusNombre
            FROM P_Seguimiento ps
            LEFT JOIN C_Estatus es ON es.id = ps.estatus_id
            WHERE ps.id IN (
                SELECT MAX(ps2.id)
                FROM P_Seguimiento ps2
                WHERE ps2.evento_id IN (SELECT T.c.value('.', 'int') FROM (VALUES (CAST(@idsXml AS XML))) v(x) CROSS APPLY v.x.nodes('/r/i') T(c))
                GROUP BY ps2.evento_id
            )", parameters, false);

        var result = new Dictionary<int, Estatus>();

        foreach (var row in rows)
        {
            if (row.EstatusId.HasValue)
            {
                result[row.EventoId] = new Estatus
                {
                    Id = row.EstatusId.Value,
                    Nombre = row.EstatusNombre ?? string.Empty
                };
            }
        }

        return result;
    }

    public override async Task<TransactionEN> Insert(Seguimiento seguimiento)
    {
        var Params = new Dictionary<string, object>
        {
            { "@acuerdos", seguimiento.Acuerdos },
            { "@resultados", seguimiento.Resultados },
            { "@proyecto", seguimiento.Proyecto },
            { "@observaciones", seguimiento.Observaciones },
            { "@mejoras", seguimiento.Mejoras },
            { "@evento_id", seguimiento.Evento_id },
            { "@estatus_id", seguimiento.Estatus_id }
        };
        return await _db.ExecuteIUD(@"
            INSERT INTO P_Seguimiento (proyecto, acuerdos, resultados, observaciones, mejoras, evento_id, estatus_id)
            VALUES (@proyecto, @acuerdos, @resultados, @observaciones, @mejoras, @evento_id, @estatus_id);
            SELECT SCOPE_IDENTITY();", Params, true, false);

    }

    public override async Task<TransactionEN> Update(Seguimiento seguimiento)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", seguimiento.Id },
            { "@proyecto", seguimiento.Proyecto },
            { "@acuerdos", seguimiento.Acuerdos },
            { "@resultados", seguimiento.Resultados },
            { "@observaciones", seguimiento.Observaciones },
            { "@mejoras", seguimiento.Mejoras },
            { "@estatus_id", seguimiento.Estatus_id }
        };
        return await _db.ExecuteIUD(@"
            UPDATE P_Seguimiento
            SET proyecto = @proyecto,
                acuerdos = @acuerdos,
                resultados = @resultados,
                observaciones = @observaciones,
                mejoras = @mejoras,
                estatus_id = @estatus_id
            WHERE id = @id;", Params, true, false);
    }

    public async Task<TransactionEN> DeleteApoyosSeguimiento(int seguimientoId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idSeguimiento", seguimientoId },
        };

        return await _db.ExecuteIUD(@"DELETE FROM R_SeguimientoTipoApoyo WHERE seguimiento_id = @idSeguimiento", Params, false, false);
    }

    public async Task<TransactionEN> DeleteTipoPersonasSeguimiento(int seguimientoId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idSeguimiento", seguimientoId },
        };

        return await _db.ExecuteIUD(@"DELETE FROM R_SeguimientoTipoPersona WHERE seguimiento_id = @idSeguimiento", Params, false, false);
    }

    public async Task<TransactionEN> InsertSeguimientoApoyo(SeguimientoTipoApoyo seguimientoTipoApoyo)
    {
        var Params = new Dictionary<string, object>
        {
            { "@seguimiento_id", seguimientoTipoApoyo.SeguimientoId },
            { "@tipoapoyo_id", seguimientoTipoApoyo.TipoApoyoId },
            { "@hombres", seguimientoTipoApoyo.Hombres },
            { "@mujeres", seguimientoTipoApoyo.Mujeres },
            { "@otros", seguimientoTipoApoyo.Otros },
            { "@total_apoyos", seguimientoTipoApoyo.Total_apoyos }
        };

        return await _db.ExecuteIUD(@"
            INSERT INTO R_SeguimientoTipoApoyo (seguimiento_id, tipoapoyo_id, hombres, mujeres, otros, total_apoyos)
            VALUES (@seguimiento_id, @tipoapoyo_id, @hombres, @mujeres, @otros, @total_apoyos);
            SELECT SCOPE_IDENTITY();", Params, true, false);
    }


    public async Task<TransactionEN> InsertSeguimientoPersona(SeguimientoTipoPersona seguimientoTipoPersona)
    {
        var Params = new Dictionary<string, object>
        {
            { "@seguimiento_id", seguimientoTipoPersona.SeguimientoId },
            { "@tipopersona_id", seguimientoTipoPersona.TipoPersonaId }
        };

        return await _db.ExecuteIUD(@"
            INSERT INTO R_SeguimientoTipoPersona (seguimiento_id, tipopersona_id)
            VALUES (@seguimiento_id, @tipopersona_id);
            SELECT SCOPE_IDENTITY();", Params, true, false);
    }
   
}
