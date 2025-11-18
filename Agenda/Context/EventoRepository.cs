using Agenda.Instance;
using Agenda.Interfaces.BD;
using Agenda.Interfaces.Repository;
using Agenda.Models;
using Agenda.Test.Models;

namespace Agenda.Context;

public class EventoRepository(IDatabaseService db, DatabaseServiceGestion dbGestion) : IEventoRepository
{
    private readonly IDatabaseService _db = db;
    private readonly DatabaseServiceGestion _dbGestion = dbGestion;

    public async Task<IEnumerable<Evento>> GetAll()
    {
        return await _db.GetRowsObject<Evento>(@"
        select id_evento,
        nombre_evento,
        fecha,
        fecha as fin,
        lugar,
        nombre_contacto,
        tel_contacto,
        no_asistentes,
        idEstado,
        idMpio,
        idLocalidad,
        funcionario,
        tel_funcionario,
        tipo_vestimenta,
        observaciones,
        acuerdos,
        STUFF((
            SELECT ',' + CAST(eg.funcionario_id AS varchar(20))
            FROM Evento_Gestion eg
            WHERE eg.evento_id = TB_EVENTO.id_evento
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS fungestion            
        from TB_EVENTO order by fecha desc", null, false);
    }

    public async Task<Evento?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return await _db.GetRow<Evento>(@"
        select id_evento,nombre_evento,fecha,fecha as fin,lugar,nombre_contacto,tel_contacto,no_asistentes,idEstado,idMpio,idLocalidad,funcionario,tel_funcionario,tipo_vestimenta,observaciones,acuerdos,
        STUFF((
            SELECT ',' + CAST(eg.funcionario_id AS varchar(20))
            FROM Evento_Gestion eg
            WHERE eg.evento_id = TB_EVENTO.id_evento
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS fungestion 
        from TB_EVENTO where id_evento=@id", Params, false);
    }

    public async Task<IEnumerable<Evento>> GetTodayTomorroAndTwoDays()
    {

        return await _db.GetRowsObject<Evento>(@"
        select id_evento,nombre_evento,fecha,fecha as fin,lugar,nombre_contacto,tel_contacto,no_asistentes,idEstado,idMpio,idLocalidad,funcionario,tel_funcionario,tipo_vestimenta,observaciones,acuerdos,
        DATEDIFF(day,GETDATE(),fecha) as dia,
        STUFF((
            SELECT ',' + CAST(eg.funcionario_id AS varchar(20))
            FROM Evento_Gestion eg
            WHERE eg.evento_id = TB_EVENTO.id_evento
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS fungestion 
        from TB_EVENTO where DATEDIFF(day,GETDATE(),fecha) between 0 and 2 ", null, false);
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

        var newEvento = await _db.ExecuteIUD("" +
            "insert into TB_EVENTO(nombre_evento,fecha,lugar,nombre_contacto,tel_contacto,no_asistentes,idEstado,idMpio,idLocalidad,funcionario,tel_funcionario,tipo_vestimenta,observaciones) " +
            "values(@nombre,@inicio,@lugar,@contacto,@tel_contacto,@no_asistentes,@idEstado,@idMpio,@idLocalidad,@funcionario,@tel_funcionario,@tipo_vestimenta,@observaciones);" +
            "SELECT SCOPE_IDENTITY();", Params, true, false);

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

            var EventoGestionParam = new Dictionary<string, object>
                {
                    { "@evento_id", newEvento.Id },
                    { "@funcionario_id", func },
                    { "@agenda_id", newAgenda.Id },
                };

            await _db.ExecuteIUD("insert into Evento_Gestion(evento_id,funcionario_id,agenda_id) values(@evento_id,@funcionario_id,@agenda_id)", EventoGestionParam, false, false);
        }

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
            { "@observaciones", evento.tipo_vestimenta},
            { "@acuerdos",evento.acuerdos},
            { "@id", eventoExist.id_evento }
        };

        var updateEvento = await _db.ExecuteIUD(@"
            update TB_EVENTO 
            set nombre_evento=@nombre,
            fecha=@inicio,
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

        bool sonIguales = evento.fungestion.SequenceEqual(eventoExist.fungestion);

        var agendaGestionRows = await _db.GetRowsObject<AgendaGestion>(@"
            select  eg.agenda_id            
            FROM Evento_Gestion eg
            WHERE eg.evento_id = @id ", new Dictionary<string, object> { { "@id", eventoExist.id_evento } }, false);

        var agendaIds = agendaGestionRows.Select(x => x.agenda_id).ToList();
        
        if (!sonIguales)
        {
            var deleteParams = new Dictionary<string, object>
            {
                { "@id_evento", eventoExist.id_evento },
                { "@idEventoGestion", string.Join(",", agendaIds) }
            };

            await _dbGestion.ExecuteIUD(@"delete from P_Agenda where idEvento in (@idEventoGestion);", deleteParams, false, false);

            await _db.ExecuteIUD("delete from Evento_Gestion where evento_id=@id_evento", deleteParams, false, false);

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

                var EventoGestionParam = new Dictionary<string, object>
                {
                    { "@evento_id", eventoExist.id_evento },
                    { "@funcionario_id", func },
                    { "@agenda_id", newAgenda.Id },
                };

                await _db.ExecuteIUD("insert into Evento_Gestion(evento_id,funcionario_id,agenda_id) values(@evento_id,@funcionario_id,@agenda_id)", EventoGestionParam, false, false);
            }
        }
        else if(agendaIds.Count>0)
        {
            await _dbGestion.ExecuteIUD(@"
                update P_Agenda 
                set titulo=@titulo,
                fInicio=@fInicio,
                fFin=@fFin,
                descripcion=@descripcion,
                color=@color, 
                updated_at=GETDATE() 
                where idEvento in(@idEvento);", new Dictionary<string, object>
                {
                    { "@titulo", evento.nombre_evento },
                    { "@fInicio", evento.fecha },
                    { "@fFin", evento.fin },
                    { "@descripcion", evento.observaciones },
                    { "@color", evento.color },
                    { "@idEvento", string.Join(",", agendaIds) }
                }, false, false);
        }


        return updateEvento;
    }
}