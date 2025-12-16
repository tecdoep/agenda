using Agenda.Interfaces.BD;
using Agenda.Interfaces.Repository;
using Agenda.Models;
using Agenda.Test.Models;

namespace Agenda.Context;

public class EventoRepository(IDatabaseService db, IDatabaseGestionService dbGestion) : IEventoRepository
{
    private readonly IDatabaseService _db = db;
    private readonly IDatabaseGestionService _dbGestion = dbGestion;

    public async Task<IEnumerable<Evento>> GetAll(string userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idUserAuth", userId },
        };

        return await _db.GetRowsObject<Evento>(@"
        select id_evento,
        nombre_evento,
        fecha,
        fin,
        lugar,
        nombre_contacto,
        tel_contacto,
        no_asistentes,
        TB_EVENTO.idEstado,
        TB_EVENTO.idMpio,
        idLocalidad,
        funcionario,
        tel_funcionario,
        tipo_vestimenta,
        observaciones,
        acuerdos,
        Municipios.municipio AS Municipio,
        STUFF((
            SELECT ',' + CAST(eg.funcionario_id AS varchar(20))
            FROM Evento_Gestion eg
            WHERE eg.evento_id = TB_EVENTO.id_evento
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS fungestion            
        from TB_EVENTO        
        left join C_Estados on TB_EVENTO.idEstado = C_Estados.idEstado
        left join Municipios on TB_EVENTO.idMpio = Municipios.idMpio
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
        select id_evento,nombre_evento,fecha,fin,lugar,nombre_contacto,tel_contacto,no_asistentes,idEstado,idMpio,idLocalidad,
        funcionario,tel_funcionario,tipo_vestimenta,observaciones,acuerdos,
        STUFF((
            SELECT ',' + CAST(eg.funcionario_id AS varchar(20))
            FROM Evento_Gestion eg
            WHERE eg.evento_id = TB_EVENTO.id_evento
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS fungestion 
        from TB_EVENTO where id_evento=@id
        AND funcionario IN (SELECT funcionario_id FROM R_FuncionarioUsuario WHERE user_id = @idUserAuth)", Params, false);
    }

    public async Task<IEnumerable<Evento>> GetTodayTomorroAndTwoDays(string userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idUserAuth", userId },
        };

        return await _db.GetRowsObject<Evento>(@"
        select id_evento,nombre_evento,fecha,fin,lugar,nombre_contacto,tel_contacto,no_asistentes,
        TB_EVENTO.idEstado,
        TB_EVENTO.idMpio,
        idLocalidad,funcionario,tel_funcionario,tipo_vestimenta,
        observaciones,
        acuerdos,
        Municipios.municipio AS Municipio,
        DATEDIFF(day,GETDATE(),fecha) as dia,
        STUFF((
            SELECT ',' + CAST(eg.funcionario_id AS varchar(20))
            FROM Evento_Gestion eg
            WHERE eg.evento_id = TB_EVENTO.id_evento
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS fungestion 
        from TB_EVENTO 
        left join C_Estados on TB_EVENTO.idEstado = C_Estados.idEstado
        left join Municipios on TB_EVENTO.idMpio = Municipios.idMpio
        where DATEDIFF(day,GETDATE(),fecha) between 0 and 2 
        and funcionario in(select funcionario_id from R_FuncionarioUsuario where user_id=@idUserAuth)", Params, false);
    }

    public async Task<IEnumerable<FuncionarioGestion>> FuncionariosGestion()
    {

        return await _dbGestion.GetRowsObject<FuncionarioGestion>("select idFun,IDOrgano,Funcionario,Cargo from C_Funcionarios where IDPadre=22 and activo=1 ", null, false);
    }

    public async Task<TransactionEN> Insert(Evento evento)
    {
        var Params = new Dictionary<string, object>
        {
            { "@nombre", evento.nombre_evento },
            { "@inicio", evento.fecha },
            { "@fin", evento.fin },
            { "@lugar", evento.lugar   },
            { "@contacto", evento.nombre_contacto },
            { "@tel_contacto", evento.tel_contacto },
            { "@no_asistentes", evento.no_asistentes = 0 },
            { "@idEstado", evento.idEstado},
            { "@idMpio", evento.idMpio},
            { "@idLocalidad", evento.idLocalidad},
            { "@funcionario", evento.funcionario},
            { "@tel_funcionario", evento.tel_funcionario},
            { "@tipo_vestimenta", evento.tipo_vestimenta},
            { "@observaciones", evento.observaciones},
        };

        var newEvento = await _db.ExecuteIUD(@"
            insert into TB_EVENTO(nombre_evento,fecha,fin,lugar,nombre_contacto,tel_contacto,no_asistentes,idEstado,idMpio,idLocalidad,funcionario,tel_funcionario,tipo_vestimenta,observaciones)
            values(@nombre,@inicio,@fin,@lugar,@contacto,@tel_contacto,@no_asistentes,@idEstado,@idMpio,@idLocalidad,@funcionario,@tel_funcionario,@tipo_vestimenta,@observaciones);
            SELECT SCOPE_IDENTITY();", Params, true, false);

        var newAgendaIds = new List<int>();
        foreach (var func in evento.fungestion)
        {
            var funcParams = new Dictionary<string, object>
                {
                    { "@titulo", evento.nombre_evento },
                    { "@fInicio", evento.fecha },
                    { "@fFin", evento.fin },
                    { "@descripcion", evento.observaciones },
                    { "@color", evento.color },
                    { "@idFun", func }

                };

            var newAgenda = await _dbGestion.ExecuteIUD("" +
                "insert into P_Agenda(titulo,fInicio,fFin,descripcion,color,idUsuario,created_at,updated_at) " +
                "values(@titulo,@fInicio,@fFin,@descripcion,@color,(SELECT top(1) idUsuario FROM  C_Usuarios where idFun=@idFun and idRol=2),GETDATE(),GETDATE());" +
                "SELECT SCOPE_IDENTITY();", funcParams, true, false);
            newAgendaIds.Add(newAgenda.Id);
        }
        var gestionQuery = new System.Text.StringBuilder();
        var gestionParams = new Dictionary<string, object> { { "@evento_id", newEvento.Id } };

        for (int i = 0; i < evento.fungestion.Length; i++)
        {
            if (i > 0) gestionQuery.AppendLine();

            gestionQuery.Append($@"
            INSERT INTO Evento_Gestion(evento_id,funcionario_id,agenda_id) 
            VALUES(@evento_id,@funcionario_id{i},@agenda_id{i});");

            gestionParams[$"@funcionario_id{i}"] = evento.fungestion[i];
            gestionParams[$"@agenda_id{i}"] = newAgendaIds[i];
        }
        if (evento.fungestion.Length > 0)
            await _db.ExecuteIUD(gestionQuery.ToString(), gestionParams, false, false);

        return newEvento;
    }

    public async Task<TransactionEN> Update(Evento evento, Evento eventoExist)
    {
        var Params = new Dictionary<string, object>
        {
            { "@nombre", evento.nombre_evento },
            { "@inicio", evento.fecha },
            { "@fin", evento.fin },
            { "@lugar", evento.lugar   },
            { "@contacto", evento.nombre_contacto },
            { "@tel_contacto", evento.tel_contacto },
            { "@no_asistentes", evento.no_asistentes = 0 },
            { "@idEstado", evento.idEstado},
            { "@idMpio", evento.idMpio},
            { "@idLocalidad", evento.idLocalidad},
            { "@funcionario", evento.funcionario},
            { "@tel_funcionario", evento.tel_funcionario},
            { "@tipo_vestimenta", evento.tipo_vestimenta},
            { "@observaciones", evento.observaciones},
            { "@acuerdos",evento.acuerdos},
            { "@id", eventoExist.id_evento }
        };

        var updateEvento = await _db.ExecuteIUD(@"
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
            tel_funcionario=@tel_funcionario,
            tipo_vestimenta=@tipo_vestimenta,
            observaciones=@observaciones,
            acuerdos=@acuerdos 
            where id_evento=@id", Params, true, false);

        var eventoFuncsOrdenados = evento.fungestion.OrderBy(x => x).ToList();
        var existFuncsOrdenados = eventoExist.fungestion.OrderBy(x => x).ToList();
        bool sonIguales = eventoFuncsOrdenados.SequenceEqual(existFuncsOrdenados);

        if (!sonIguales)
        {
            var agendaGestionRows = await _db.GetRowsObject<AgendaGestion>(@"
            select  eg.agenda_id            
            FROM Evento_Gestion eg
            WHERE eg.evento_id = @id ", new Dictionary<string, object> { { "@id", eventoExist.id_evento } }, false);

            var agendaIds = agendaGestionRows.Select(x => x.agenda_id).ToList();
            // Eliminar relaciones antiguas y agendas en una transacción
            if (agendaIds.Any())
            {
                var deleteAgendaParams = new Dictionary<string, object>
                {
                    { "@idEventos", string.Join(",", agendaIds) }
                };

                await _dbGestion.ExecuteIUD(
                    $"DELETE FROM P_Agenda WHERE idEvento IN ({string.Join(",", agendaIds)})",
                    null,
                    false,
                    false);
            }

            await _db.ExecuteIUD(
               "DELETE FROM Evento_Gestion WHERE evento_id=@id_evento",
               new Dictionary<string, object> { { "@id_evento", eventoExist.id_evento } },
               false,
               false);

            var newAgendaIds = new List<int>();
            foreach (var func in evento.fungestion)
            {
                var funcParams = new Dictionary<string, object>
                {
                    { "@titulo", evento.nombre_evento },
                    { "@fInicio", evento.fecha },
                    { "@fFin", evento.fin },
                    { "@descripcion", evento.observaciones },
                    { "@color", evento.color },
                    { "@idFun", func }
                };
                var newAgenda = await _dbGestion.ExecuteIUD(@"insert into P_Agenda(titulo,fInicio,fFin,descripcion,color,idUsuario,created_at,updated_at) 
                    values(@titulo,@fInicio,@fFin,@descripcion,@color,(SELECT top(1) idUsuario FROM  C_Usuarios where idFun=@idFun and idRol=2),GETDATE(),GETDATE());
                    SELECT SCOPE_IDENTITY();", funcParams, true, false);
                newAgendaIds.Add(newAgenda.Id);

            }
            var gestionQuery = new System.Text.StringBuilder();
            var gestionParams = new Dictionary<string, object> { { "@evento_id", eventoExist.id_evento } };

            for (int i = 0; i < evento.fungestion.Length; i++)
            {
                if (i > 0) gestionQuery.AppendLine();

                gestionQuery.Append($@"
            INSERT INTO Evento_Gestion(evento_id,funcionario_id,agenda_id) 
            VALUES(@evento_id,@funcionario_id{i},@agenda_id{i});");

                gestionParams[$"@funcionario_id{i}"] = evento.fungestion[i];
                gestionParams[$"@agenda_id{i}"] = newAgendaIds[i];
            }
            if (evento.fungestion.Length > 0)
                await _db.ExecuteIUD(gestionQuery.ToString(), gestionParams, false, false);

        }
        else if (evento.fungestion.Any())
        {
            var agendaGestionRows = await _db.GetRowsObject<AgendaGestion>(@"
            SELECT agenda_id            
            FROM Evento_Gestion
            WHERE evento_id = @id",
           new Dictionary<string, object> { { "@id", eventoExist.id_evento } },
           false);

            var agendaIds = agendaGestionRows.Select(x => x.agenda_id).ToList();

            if (agendaIds.Any())
            {
                await _dbGestion.ExecuteIUD($@"
                UPDATE P_Agenda 
                SET titulo=@titulo,
                    fInicio=@fInicio,
                    fFin=@fFin,
                    descripcion=@descripcion,
                    color=@color, 
                    updated_at=GETDATE() 
                WHERE idEvento IN ({string.Join(",", agendaIds)})",
                    new Dictionary<string, object>
                    {
                    { "@titulo", evento.nombre_evento },
                    { "@fInicio", evento.fecha },
                    { "@fFin", evento.fin },
                    { "@descripcion", evento.observaciones },
                    { "@color", evento.color }
                    },
                    false,
                    false);
            }
        }


        return updateEvento;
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
        int? pageSize = null
    )
    {
        var sb = new System.Text.StringBuilder();
        sb.Append(@"
        select id_evento,
               nombre_evento,
               fecha,
               fin,
               lugar,
               nombre_contacto,
               tel_contacto,
               no_asistentes,
               TB_EVENTO.idEstado,
               TB_EVENTO.idMpio,
               idLocalidad,
               funcionario,
               tel_funcionario,
               tipo_vestimenta,
               observaciones,
               acuerdos,
               Municipios.municipio AS Municipio,
               STUFF((
                   SELECT ',' + CAST(eg.funcionario_id AS varchar(20))
                   FROM Evento_Gestion eg
                   WHERE eg.evento_id = TB_EVENTO.id_evento
                   FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS fungestion
        from TB_EVENTO
        left join C_Estados on TB_EVENTO.idEstado = C_Estados.idEstado
        left join Municipios on TB_EVENTO.idMpio = Municipios.idMpio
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
            var idsMpios = string.Join(",", idMpio);
            where.Add("idMpio in (@idsMpio)");
            parameters.Add("@idsMpio", idsMpios);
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
      
        where.Add("TB_EVENTO.funcionario IN (SELECT funcionario_id FROM R_FuncionarioUsuario WHERE user_id = @idUserAuth)");
        parameters.Add("@idUserAuth", userId);

        if (where.Any())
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
}