using Agenda.Core.Dtos.Evento;
using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Models;

namespace Agenda.Core.Extensions;

/// <summary>
/// Métodos de extensión para transformar Seguimiento y Evento → DTOs
/// </summary>
public static class SeguimientoExtensions
{

    public static Seguimiento ToModel(this SeguimientoCreateDto dto)
    {
        return new Seguimiento
        {
            Proyecto = dto.ProyectoDonacion ?? string.Empty,
            Acuerdos = dto.Acuerdos ?? string.Empty,
            Resultados = dto.Resultados ?? string.Empty,
            Observaciones = dto.Observaciones ?? string.Empty,
            Mejoras = dto.Mejoras ?? string.Empty,
            Evento_id = dto.IdEvento,
            Estatus_id = dto.Estatus_Id
        };
    }

    public static Seguimiento ToModel(this SeguimientoUpdateDto dto)
    {
        return new Seguimiento
        {
            Id = dto.Id,
            Proyecto = dto.ProyectoDonacion ?? string.Empty,
            Acuerdos = dto.Acuerdos ?? string.Empty,
            Resultados = dto.Resultados ?? string.Empty,
            Observaciones = dto.Observaciones ?? string.Empty,
            Mejoras = dto.Mejoras ?? string.Empty,
            Evento_id = dto.IdEvento,
            Estatus_id = dto.Estatus_Id
        };
    }

    public static SeguimientoTipoApoyo ToModel(this SeguimientoApoyosCreateDto dto)
    {
        return new SeguimientoTipoApoyo
        {
            Hombres = dto.Hombres,
            Mujeres = dto.Mujeres,
            Otros = dto.Otros,
            Total_apoyos = dto.TotalApoyos,
            TipoApoyoId = dto.IdTipoApoyo
        };
    }
    public static SeguimientoTipoPersona ToModel(this SeguimientoTipoPersonaCreateDto dto)
    {
        return new SeguimientoTipoPersona
        {
            TipoPersonaId = dto.IdTipoPersona
        };
    }
    /// <summary>
    /// Mapea un EventoResponseDto con un Seguimiento a EventoConSeguimientosDto
    /// </summary>
    public static EventoConSeguimientosDto ToEventoConSeguimientosDto(
        this EventoResponseDto evento,
        Seguimiento? seguimiento)
    {
        return new EventoConSeguimientosDto
        {
            IdEvento = evento.IdEvento,
            NombreEvento = evento.NombreEvento,
            Fecha = evento.Fecha,
            Fin = evento.Fin,
            Lugar = evento.Lugar,
            NombreContacto = evento.NombreContacto,
            TelContacto = evento.TelContacto,
            NoAsistentes = evento.NoAsistentes,
            IdEstado = evento.IdEstado,
            NombreEstado = evento.NombreEstado,
            IdMunicipio = evento.IdMunicipio,
            NombreMunicipio = evento.NombreMunicipio,
            IdLocalidad = evento.IdLocalidad,
            NombreLocalidad = evento.NombreLocalidad,
            IdEstatus = evento.IdEstatus,
            Estatus = evento.Estatus,
            IdFuncionario = evento.IdFuncionario,
            IdFunSeguimiento = evento.IdFunSeguimiento,
            NombreFuncionarioSeguimiento= evento.NombreFuncionarioSeguimiento,
            NombreFuncionario = evento.NombreFuncionario,
            TelFuncionario = evento.TelFuncionario,
            IdTipoVestimenta = evento.IdTipoVestimenta,
            NombreVestimenta = evento.NombreVestimenta,
            Observaciones = evento.Observaciones,
            Acuerdos = evento.Acuerdos,
            Color = evento.Color,
            Dia = evento.Dia,
            TipoEvento = evento.TipoEvento,
            CompartidoId = evento.CompatidoId,
            CompartidoNombre = evento.CompartidoNombre,
            FuncionariosGestion = evento.FuncionariosGestion,
            Instruccion = evento.Instruccion,
            Seguimientos = seguimiento != null
                ? [seguimiento.ToSeguimientoResponseDto()]
                : []
        };
    }


    /// <summary>
    /// Mapea un Seguimiento a SeguimientoResponseDto
    /// </summary>
    public static SeguimientoResponseDto ToSeguimientoResponseDto(this Seguimiento seguimiento)
    {
        return new SeguimientoResponseDto
        {
            Id = seguimiento.Id,
            Proyecto = seguimiento.Proyecto,
            Acuerdos = seguimiento.Acuerdos,
            Resultados = seguimiento.Resultados,
            Observaciones = seguimiento.Observaciones,
            Mejoras = seguimiento.Mejoras,
            Estatus_Id = seguimiento.Estatus_id,
            Estatus = seguimiento.Estatus?.Nombre ?? "",
            EventoId = seguimiento.Evento_id,
            SeguimientoApoyo = [.. seguimiento.SeguimientosTiposApoyo.Select(a => new Apoyos
            {
                Id = a.Id,
                Nombre = a.TipoApoyo.Nombre,
                Hombres = a.Hombres,
                Mujeres = a.Mujeres,
                Otros = a.Otros,
                TotalApoyos = a.Total_apoyos
            })],
            SeguimientoPersona = [.. seguimiento.SeguimientosTiposPersona.Select(tp => new TipoPersonaDto
            {
                Id = tp.Id,
                Nombre = tp.TipoPersona.Nombre
            })],
            Imagenes = seguimiento.Imagenes ?? []
        };
    }

    /// <summary>
    /// Mapea una lista de Seguimientos a DTOs
    /// </summary>
    public static List<SeguimientoResponseDto> ToSeguimientoDtoList(this IEnumerable<Seguimiento> seguimientos)
    {
        return [.. seguimientos.Select(s => s.ToSeguimientoResponseDto())];
    }
}
