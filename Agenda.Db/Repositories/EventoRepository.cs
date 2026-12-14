using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class EventoRepository(IDatabaseService db) : IEventoRepository
{
    private readonly IDatabaseService _db = db;

    public async Task<IEnumerable<Evento>> GetAll(string userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idUserAuth", userId },
        };

        return await _db.GetRowsObject<Evento>(@"
        select 
        id_evento,
        nombre_evento,
        fecha,
        fin,
        lugar,
        nombre_contacto,
        tel_contacto,
        no_asistentes,
        idEstado,
        idMpio,
        idLocalidad,    
        idEstatus,
        funcionario as funcionario_id,
        idFunSeguimiento,
        tel_funcionario,
        tipo_vestimenta,
        observaciones,
        acuerdos,
        'propietario' as tipoevento,
        instruccion
        from TB_EVENTO         
        where funcionario in(select funcionario_id from R_FuncionarioUsuario where user_id=@idUserAuth)
        order by fecha desc", Params, false);
    }

    public async Task<Evento?> GetById(int id, string userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
            { "@idUserAuth", userId }
        };

        return await _db.GetRow<Evento>(@"
        select id_evento,
        nombre_evento,
        fecha,
        fin,
        lugar,
        nombre_contacto,
        tel_contacto,
        no_asistentes,
        idEstado,
        idMpio,
        idLocalidad,    
        idEstatus,
        funcionario as funcionario_id,
        idFunSeguimiento,
        tel_funcionario,
        tipo_vestimenta,
        observaciones,
        acuerdos,      
        'propietario' as tipoevento,
        instruccion
        from TB_EVENTO where id_evento=@id
        AND funcionario IN (SELECT funcionario_id FROM R_FuncionarioUsuario WHERE user_id = @idUserAuth)", Params, false);
    }
    public async Task<Evento?> GetByIdAndIdFunSeguimiento(int id, string userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
            { "@idUserAuth", userId }
        };

        return await _db.GetRow<Evento>(@"
        select id_evento,
        nombre_evento,
        fecha,
        fin,
        lugar,
        nombre_contacto,
        tel_contacto,
        no_asistentes,
        idEstado,
        idMpio,
        idLocalidad,    
        idEstatus,
        funcionario as funcionario_id,
        idFunSeguimiento,
        tel_funcionario,
        tipo_vestimenta,
        observaciones,
        acuerdos,      
        'propietario' as tipoevento,
        instruccion
        from TB_EVENTO where id_evento=@id
        AND idFunSeguimiento IN (SELECT funcionario_id FROM R_FuncionarioUsuario WHERE user_id = @idUserAuth)", Params, false);
    }
    public async Task<Evento?> GetByIdFunSeguimiento(int id, string userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
            { "@idUserAuth", userId }
        };

        return await _db.GetRow<Evento>(@"
        select id_evento,
        nombre_evento,
        fecha,
        fin,
        lugar,
        nombre_contacto,
        tel_contacto,
        no_asistentes,
        idEstado,
        idMpio,
        idLocalidad,    
        idEstatus,
        funcionario as funcionario_id,
        idFunSeguimiento,
        tel_funcionario,
        tipo_vestimenta,
        observaciones,
        acuerdos,      
        'propietario' as tipoevento,
        instruccion
        from TB_EVENTO where id_evento=@id
        AND idFunSeguimiento IN (SELECT funcionario_id FROM R_FuncionarioUsuario WHERE user_id = @idUserAuth)", Params, false);
    }

    public async Task<IEnumerable<Evento>> GetTodayTomorroAndTwoDays(string userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idUserAuth", userId },
        };

        return await _db.GetRowsObject<Evento>(@"
        DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);
        select id_evento,
        nombre_evento,
        fecha,
        fin,
        lugar,
        nombre_contacto,
        tel_contacto,
        no_asistentes,
        idEstado,
        idMpio,
        idLocalidad,    
        idEstatus,
        funcionario as funcionario_id,
        idFunSeguimiento,
        tel_funcionario,
        tipo_vestimenta,
        observaciones,
        acuerdos,
        DATEDIFF(DAY, @Hoy, fecha) AS Dia,
        'propietario' as tipoevento,
        instruccion
        from TB_EVENTO        
        where 
        fecha >= @Hoy
        AND fecha < DATEADD(DAY, 4, @Hoy)        
        and funcionario in(select funcionario_id from R_FuncionarioUsuario where user_id=@idUserAuth)", Params, false);
    }

    public async Task<IEnumerable<Evento>> GetByFunSeguimiento(string userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idUserAuth", userId },
        };

        return await _db.GetRowsObject<Evento>(@"
        select 
        id_evento,
        nombre_evento,
        fecha,
        fin,
        lugar,
        nombre_contacto,
        tel_contacto,
        no_asistentes,
        idEstado,
        idMpio,
        idLocalidad,    
        idEstatus,
        funcionario as funcionario_id,
        idFunSeguimiento,
        tel_funcionario,
        tipo_vestimenta,
        observaciones,
        acuerdos,
        'propietario' as tipoevento,
        instruccion
        from TB_EVENTO     
        where idFunSeguimiento in(select funcionario_id from R_FuncionarioUsuario where user_id=@idUserAuth)
        order by fecha desc", Params, false);
    }

    public async Task<TransactionEN> Insert(Evento evento)
    {
        var Params = new Dictionary<string, object>
        {
            { "@nombre", evento.nombre_evento },
            { "@inicio", evento.fecha },
            { "@fin", evento.fin },
            { "@lugar", evento.lugar   },
            { "@contacto", evento.nombre_contacto ?? "" },
            { "@tel_contacto", evento.tel_contacto ?? "" },
            { "@no_asistentes", evento.no_asistentes  },
            { "@idEstado", evento.idEstado},
            { "@idMpio", evento.idMpio},
            { "@idLocalidad", evento.idLocalidad},
            { "@funcionario", evento.funcionario_id},
            { "@idFunSeguimiento", (evento.idFunSeguimiento != 0 ? evento.idFunSeguimiento : (object)DBNull.Value) ?? (object)DBNull.Value },
            { "@tel_funcionario", evento.tel_funcionario ?? ""},
            { "@tipo_vestimenta", evento.tipo_vestimenta ?? 1},
            { "@observaciones", evento.observaciones ?? ""},
            { "@instruccion", evento.Instruccion ?? ""  }
        };

        return await _db.ExecuteIUD(@"
            insert into TB_EVENTO(nombre_evento,fecha,fin,lugar,nombre_contacto,tel_contacto,no_asistentes,idEstado,idMpio,idLocalidad,funcionario,idFunSeguimiento,tel_funcionario,tipo_vestimenta,observaciones,instruccion)
            values(@nombre,@inicio,@fin,@lugar,@contacto,@tel_contacto,@no_asistentes,@idEstado,@idMpio,@idLocalidad,@funcionario,@idFunSeguimiento,@tel_funcionario,@tipo_vestimenta,@observaciones,@instruccion);
            SELECT SCOPE_IDENTITY();"
            , Params, true, false);

    }

    public async Task<TransactionEN> Update(Evento evento, Evento eventoExist)
    {
        var Params = new Dictionary<string, object>
        {
            { "@nombre", evento.nombre_evento },
            { "@inicio", evento.fecha },
            { "@fin", evento.fin },
            { "@lugar", evento.lugar   },
            { "@contacto", evento.nombre_contacto ?? "" },
            { "@tel_contacto", evento.tel_contacto ?? ""},
            { "@no_asistentes", evento.no_asistentes = 0 },
            { "@idEstado", evento.idEstado},
            { "@idMpio", evento.idMpio},
            { "@idLocalidad", evento.idLocalidad},
            { "@funcionario", evento.funcionario_id},
            { "@idFunSeguimiento", (evento.idFunSeguimiento != 0 ? evento.idFunSeguimiento : (object)DBNull.Value) ?? (object)DBNull.Value },
            { "@tel_funcionario", evento.tel_funcionario ?? ""},
            { "@tipo_vestimenta", evento.tipo_vestimenta ?? 1},
            { "@observaciones", evento.observaciones??""},
            { "@acuerdos",evento.acuerdos ?? ""},
            { "@instruccion",evento.Instruccion ?? ""   },
            { "@id", eventoExist.id_evento }
        };

        return await _db.ExecuteIUD(@"
            update TB_EVENTO 
            set nombre_evento=@nombre,
            fecha=@inicio,
            fin=@fin,
            lugar=@lugar,
            nombre_contacto=@contacto,
            tel_contacto=@tel_contacto,
            no_asistentes=@no_asistentes,
            idEstado=@idEstado,
            idMpio=@idMpio,
            idLocalidad=@idLocalidad,
            funcionario=@funcionario,
            idFunSeguimiento=@idFunSeguimiento,
            tel_funcionario=@tel_funcionario,
            tipo_vestimenta=@tipo_vestimenta,
            observaciones=@observaciones,
            acuerdos=@acuerdos,
            instruccion=@instruccion
            where id_evento=@id", Params, true, false);
    }

    public async Task<TransactionEN> Delete(int idEvento)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idEvento", idEvento }
        };
        return await _db.ExecuteIUD(@"
            delete from TB_EVENTO 
            where id_evento=@idEvento", Params, true, false);
    }

    public async Task<IEnumerable<Evento>> GetFiltered(
        string userId,
        int? idEstado = null,
        int[]? idMpio = null,
        int? idLocalidad = null,
        string? search = null,
        DateTime? from = null,
        DateTime? to = null,
        int? page = null,
        int? pageSize = null,
        bool? isFunSeguimiento = false,
        int[]? idsEstatusSeguimientos = null,
        int[]? idsFunSeguimiento = null
    )
    {
        var sb = new System.Text.StringBuilder();
        sb.Append(@"
        select 
        TB_EVENTO.id_evento,
        TB_EVENTO.nombre_evento,
        TB_EVENTO.fecha,
        TB_EVENTO.fin,
        TB_EVENTO.lugar,
        TB_EVENTO.nombre_contacto,
        TB_EVENTO.tel_contacto,
        TB_EVENTO.no_asistentes,
        TB_EVENTO.idEstado,
        TB_EVENTO.idMpio,
        TB_EVENTO.idLocalidad,    
        TB_EVENTO.idEstatus,
        TB_EVENTO.funcionario as funcionario_id,
        TB_EVENTO.idFunSeguimiento,
        TB_EVENTO.tel_funcionario,
        TB_EVENTO.tipo_vestimenta,
        TB_EVENTO.observaciones,
        TB_EVENTO.acuerdos,
        'propietario' as tipoevento,
        TB_EVENTO.instruccion
        from TB_EVENTO  
    ");

        var where = new List<string>();
        var parameters = new Dictionary<string, object>();

        if (idEstado.HasValue)
        {
            where.Add("TB_EVENTO.idEstado = @idEstado");
            parameters.Add("@idEstado", idEstado.Value);
        }
        if (idMpio != null && idMpio.Length > 0)
        {
            where.Add("TB_EVENTO.idMpio IN (SELECT T.c.value('.', 'int') FROM (VALUES (CAST(@idMpioXml AS XML))) v(x) CROSS APPLY v.x.nodes('/r/i') T(c))");
            parameters["@idMpioXml"] = Context.IdsXml.ToParameter(idMpio);
        }
        if (idLocalidad.HasValue)
        {
            where.Add("TB_EVENTO.idLocalidad = @idLocalidad");
            parameters.Add("@idLocalidad", idLocalidad.Value);
        }
        if (from.HasValue && to.HasValue)
        {
            where.Add("fecha BETWEEN @from AND @to");
            parameters.Add("@from", from.Value.Date);
            parameters.Add("@to", to.Value.Date.AddDays(1).AddTicks(-1));
        }
        else if (from.HasValue)
        {
            where.Add("fecha >= @from");
            parameters.Add("@from", from.Value.Date);
        }
        else if (to.HasValue)
        {
            where.Add("fecha <= @to");
            parameters.Add("@to", to.Value.Date.AddDays(1).AddTicks(-1));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            where.Add("(TB_EVENTO.nombre_evento LIKE @search OR TB_EVENTO.lugar LIKE @search OR TB_EVENTO.nombre_contacto LIKE @search)");
            parameters.Add("@search", $"%{search}%");
        }

        if (isFunSeguimiento == true)
        {
            //sb.Append("left join P_Seguimiento on TB_EVENTO.id_evento = P_Seguimiento.evento_id ");
            where.Add("TB_EVENTO.idFunSeguimiento<>0");
            if (idsEstatusSeguimientos != null && idsEstatusSeguimientos.Length > 0)
            {
                var condiciones = new List<string>();
                var contieneSinSeguimiento = idsEstatusSeguimientos.Contains(1);
                var estatusSeguimiento = idsEstatusSeguimientos.Where(x => x != 1).ToList();
                condiciones.Add("(");
                if (contieneSinSeguimiento)
                {
                    condiciones.Add(@"
                        NOT EXISTS (
                            SELECT 1
                            FROM P_Seguimiento ps
                            WHERE ps.evento_id = TB_EVENTO.id_evento
                        )");
                }
                if (estatusSeguimiento.Any())
                {
                    condiciones.Add($@" {(contieneSinSeguimiento ? "OR" : "")}
                    EXISTS (
                        SELECT 1
                        FROM P_Seguimiento ps
                        WHERE ps.evento_id = TB_EVENTO.id_evento
                          AND ps.estatus_id IN ({string.Join(",", estatusSeguimiento)})
                    )");
                }
                condiciones.Add(")");
                where.Add(string.Join(" ", condiciones));
            }


            /*if (idsEstatusSeguimientos != null && idsEstatusSeguimientos.Length > 0)
            {
                var placeholders = new List<string>();
                for (int i = 0; i < idsEstatusSeguimientos.Length; i++)
                {
                    var name = $"@idEstatusSeguimiento{i}";
                    parameters[name] = idsEstatusSeguimientos[i];
                    placeholders.Add(name);
                }
                sb.Append($" AND P_Seguimiento.estatus_id IN ({string.Join(",", placeholders)})");
            }   
            */

            if (idsFunSeguimiento != null && idsFunSeguimiento.Length > 0)
            {
                where.Add("TB_EVENTO.idFunSeguimiento IN (SELECT T.c.value('.', 'int') FROM (VALUES (CAST(@idsFunXml AS XML))) v(x) CROSS APPLY v.x.nodes('/r/i') T(c))");
                parameters["@idsFunXml"] = Context.IdsXml.ToParameter(idsFunSeguimiento);
            }

        }

        where.Add("TB_EVENTO.funcionario IN (SELECT funcionario_id FROM R_FuncionarioUsuario WHERE user_id = @idUserAuth)");
        parameters.Add("@idUserAuth", userId);

        if (where.Count != 0)
        {
            sb.Append(" WHERE ");
            sb.Append(string.Join(" AND ", where));
        }

        sb.Append(" ORDER BY fecha");

        /*if (page.HasValue && pageSize.HasValue)
        {
            var offset = (page.Value - 1) * pageSize.Value;
            sb.Append($" OFFSET {offset} ROWS FETCH NEXT {pageSize.Value} ROWS ONLY");
        }*/

        return await _db.GetRowsObject<Evento>(sb.ToString(), parameters, false);
    }



    public async Task<TransactionEN> UpdateEstatus(int idEvento, int idEstatus)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idEstatus", idEstatus },
            { "@idEvento", idEvento }
        };
        return await _db.ExecuteIUD(@"
            update TB_EVENTO 
            set idEstatus=@idEstatus
            where id_evento=@idEvento", Params, true, false);
    }

    public async Task<int> UpdateEstatusBulk(IEnumerable<int> idsEventos, int idEstatus, string userId)
    {
        var idList = idsEventos.Distinct().ToList();
        if (idList.Count == 0) return 0;

        var parameters = new Dictionary<string, object>
        {
            { "@idEstatus", idEstatus },
            { "@idUserAuth", userId },
            { "@idsXml", Context.IdsXml.ToParameter(idList) }
        };

        return await _db.ExecuteNonQueryAsync($@"
            update TB_EVENTO
            set idEstatus = @idEstatus
            where id_evento in (SELECT T.c.value('.', 'int') FROM (VALUES (CAST(@idsXml AS XML))) v(x) CROSS APPLY v.x.nodes('/r/i') T(c))
              and funcionario in (select funcionario_id from R_FuncionarioUsuario where user_id = @idUserAuth)",
            parameters, false);
    }

}