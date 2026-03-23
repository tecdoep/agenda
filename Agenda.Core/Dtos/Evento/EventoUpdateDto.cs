using System.ComponentModel.DataAnnotations;

namespace Agenda.Core.Dtos.Evento;

/// <summary>
/// DTO para actualizar un evento existente
/// </summary>
public class EventoUpdateDto : EventoCreateDto
{
    [Required]
    public int IdEvento { get; set; }

    [StringLength(2000)]
    public string? Acuerdos { get; set; }
}