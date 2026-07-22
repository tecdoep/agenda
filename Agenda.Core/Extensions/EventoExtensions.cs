using Agenda.Core.Dtos.Evento;
using Agenda.Core.Models;

namespace Agenda.Core.Extensions;

public static class EventoExtensions
{
    /// <summary>
    /// Transforma EventoCreateDto → Evento (sin relaciones cargadas)
    /// </summary>
    public static Evento ToModel(this EventoCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new Evento
        {
            nombre_evento = dto.NombreEvento,
            fecha = dto.Fecha,
            fin = dto.Fin,
            lugar = dto.Lugar,
            nombre_contacto = dto.NombreContacto,
            tel_contacto = dto.TelContacto,
            no_asistentes = dto.NoAsistentes,
            idEstado = dto.IdEstado,
            idMpio = dto.IdMunicipio,
            idLocalidad = dto.IdLocalidad,
            funcionario_id = dto.IdFuncionario,
            idFunSeguimiento = dto.IdFunSeguimiento,
            tel_funcionario = dto.TelFuncionario,
            tipo_vestimenta = dto.IdTipoVestimenta,
            observaciones = dto.Observaciones,
            Instruccion = dto.Instruccion,
            color = dto.Color,
            EventosGestion = [.. dto.FuncionariosGestionIds.Select(id => new EventoGestion
            {
                FuncionarioId = id,
            })]

        };
    }

    /// <summary>
    /// Transforma EventoUpdateDto → Evento (con ID)
    /// </summary>
    public static Evento ToModel(this EventoUpdateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var evento = ((EventoCreateDto)dto).ToModel();
        evento.id_evento = dto.IdEvento;
        evento.acuerdos = dto.Acuerdos;
        return evento;
    }

    /// <summary>
    /// Transforma Evento → EventoResponseDto (con relaciones cargadas)
    /// </summary>
    public static EventoResponseDto ToResponseDto(this Evento evento)
    {
        ArgumentNullException.ThrowIfNull(evento);

        return new EventoResponseDto
        {
            IdEvento = evento.id_evento,
            NombreEvento = evento.nombre_evento,
            Fecha = evento.fecha,
            Fin = evento.fin,
            Lugar = evento.lugar,
            NombreContacto = evento.nombre_contacto,
            TelContacto = evento.tel_contacto,
            NoAsistentes = evento.no_asistentes,
            IdEstado = evento.idEstado,
            NombreEstado = evento.Estado?.estado ?? string.Empty,
            IdMunicipio = evento.idMpio,
            NombreMunicipio = evento.Municipio?.municipio ?? string.Empty,
            IdLocalidad = evento.idLocalidad,
            IdEstatus = evento.idEstatus,
            Estatus = evento.Estatus?.Nombre ?? string.Empty,
            NombreLocalidad = evento.idLocalidad.ToString() ?? string.Empty,
            IdFuncionario = evento.funcionario_id,
            IdFunSeguimiento = evento.idFunSeguimiento,
            NombreFuncionarioSeguimiento = evento.FuncionarioSeguimiento?.NombreFuncionario ?? string.Empty,
            NombreFuncionario = evento.Funcionario?.NombreFuncionario ?? string.Empty,
            TelFuncionario = evento.tel_funcionario,
            IdTipoVestimenta = evento.tipo_vestimenta,
            Observaciones = evento.observaciones,
            Acuerdos = evento.acuerdos,
            Color = evento.color,
            Dia = evento.Dia,
            TipoEvento = evento.TipoEvento,
            CompatidoId = evento.CompartidoId,
            CompartidoNombre = evento.CompartidoNombre,
            Instruccion = evento.Instruccion,
            FuncionariosGestion = [.. evento.EventosGestion.Select(eg => new FuncionarioGestionDto
            {
                IdFuncionario = eg.FuncionarioId,
                AgendaId = eg.AgendaId
            })],
            FuncionariosCompartidos = [.. evento.EventoFuncionarios.Select(fc => new EventoFuncionarioDto
            {
                Id = fc.Id,
                IdFuncionario = fc.IdFuncionario,
            })]
        };
    }

    public static List<EventoResponseDto> ToResponseDtoList(this IEnumerable<Evento> eventos)
    {
        return [.. eventos.Select(e => e.ToResponseDto())];
    }

    /// <summary>
    /// Mapea un Evento (con relaciones cargadas) directamente a EventoConEstatusSeguimientosDto
    /// EVITA el paso intermedio de EventoResponseDto
    /// </summary>
    public static EventoConEstatusSeguimientosDto ToEventoConEstatusSeguimientosDto(
        this Evento evento,
        Estatus? estatusSeguimiento = null,
        Estatus? estatusDefault = null)
    {
        return new EventoConEstatusSeguimientosDto
        {
            IdEvento = evento.id_evento,
            NombreEvento = evento.nombre_evento,
            Fecha = evento.fecha,
            Fin = evento.fin,
            Lugar = evento.lugar,
            NombreContacto = evento.nombre_contacto,
            TelContacto = evento.tel_contacto,
            NoAsistentes = evento.no_asistentes,
            IdEstado = evento.idEstado,
            NombreEstado = evento.Estado?.estado ?? string.Empty,
            IdMunicipio = evento.idMpio,
            NombreMunicipio = evento.Municipio?.municipio ?? string.Empty,
            IdLocalidad = evento.idLocalidad,
            NombreLocalidad = string.Empty, 
            IdEstatus = evento.idEstatus,
            Estatus = evento.Estatus?.Nombre ?? string.Empty,
            IdFuncionario = evento.funcionario_id,
            IdFunSeguimiento = evento.idFunSeguimiento,
            NombreFuncionario = evento.Funcionario?.NombreFuncionario ?? string.Empty,
            TelFuncionario = evento.tel_funcionario,
            IdTipoVestimenta = evento.tipo_vestimenta,
            NombreVestimenta = string.Empty, 
            Observaciones = evento.observaciones,
            Acuerdos = evento.acuerdos,
            Color = evento.color,
            Dia = evento.Dia,
            TipoEvento = evento.TipoEvento,       
            CompatidoId = evento.CompartidoId,
            CompartidoNombre = evento.CompartidoNombre,
            FuncionariosGestion = [.. evento.EventosGestion.Select(eg => new FuncionarioGestionDto
            {
                IdFuncionario = eg.FuncionarioId,
                AgendaId = eg.AgendaId,
                NombreFuncionario = string.Empty, 
                Cargo = string.Empty 
            })],
            FuncionariosCompartidos = [.. evento.FuncionariosCompartidos.Select(fc => new EventoFuncionarioDto
            {
                Id = fc.Id,
                IdFuncionario = fc.IdFuncionario,
                NombreFuncionario = string.Empty
            })],
            Instruccion = evento.Instruccion,
            IdEstatusSeguimiento = estatusSeguimiento?.Id ?? estatusDefault?.Id ?? 1,
            NombreEstatusSeguimiento = estatusSeguimiento?.Nombre ?? estatusDefault?.Nombre ?? "Pendiente"
        };
    }

    public static EventoSeguiminentoDto ToEventoSeguiminentoDto(this Evento evento, Estatus? estatusSeguimiento = null, Estatus? estatusDefault = null)
    {
        return new EventoSeguiminentoDto
        {
            IdEvento = evento.id_evento,
            NombreEvento = evento.nombre_evento,
            Fecha = evento.fecha,
            Fin = evento.fin,
            Lugar = evento.lugar,
            IdEstatusSeguimiento = estatusSeguimiento?.Id ?? estatusDefault?.Id ?? 1,
            NombreEstatusSeguimiento = estatusSeguimiento?.Nombre ?? estatusDefault?.Nombre ?? "Pendiente",
            FuncionarioResponsable = evento.FuncionarioSeguimiento?.NombreFuncionario ?? string.Empty,
            Municipio = evento.Municipio?.municipio ?? string.Empty
        };
    }
}