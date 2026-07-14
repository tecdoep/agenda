using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Extensions;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;


namespace Agenda.Infrastructure.Services;

public class SeguimientoService(
    IDbRepositoryManager repositoryManager,
    ILogger<SeguimientoService> logger,
    IEventoService eventoService,
    IEventoNotificationService eventoNotificationService) : ISeguimientoService
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<SeguimientoService> _logger = logger;
    private readonly IEventoService _eventoService = eventoService;
    private readonly IEventoNotificationService _eventoNotificationService = eventoNotificationService;


    public async Task<EventoConSeguimientosDto?> GetByEventoId(int eventoId, string userId)
    {
        try
        {
            var evento = await _eventoService.GetByIdFunSeguimiento(eventoId, userId);

            if (evento == null)
            {
                _logger.LogWarning("Evento {EventoId} no encontrado", eventoId);
                return null;
            }

            var seguimiento = await _repositoryManager.SeguimientoRepository.GetByEventoId(eventoId);

            if (seguimiento != null)
            {
                await LoadSeguimientoRelationships(seguimiento);
                seguimiento.Imagenes = GetFiles(seguimiento.Id);
            }

            return evento.ToEventoConSeguimientosDto(seguimiento);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el seguimiento del evento {EventoId}", eventoId);
            return null;
        }
    }

    public async Task<Seguimiento?> GetByIdWithDetails(int id, string userId)
    {
        try
        {
            var seguimiento = await _repositoryManager.SeguimientoRepository.GetById(id);

            if (seguimiento == null)
            {
                _logger.LogWarning("Seguimiento {SeguimientoId} no encontrado", id);
                return null;
            }

            var evento = await _repositoryManager.EventoRepository.GetById(seguimiento.Evento_id, userId);

            if (evento == null)
            {
                _logger.LogWarning("El evento {EventoId} del seguimiento {SeguimientoId} no existe o el usuario no tiene acceso",
                    seguimiento.Evento_id, id);
                return null;
            }

            await LoadSeguimientoRelationships(seguimiento);

            return seguimiento;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener seguimiento {SeguimientoId}", id);
            return null;
        }
    }

    /// <summary>
    /// Carga todas las relaciones de un seguimiento (tipos de apoyo y personas)
    /// Similar al LoadRelationships de EventoService
    /// </summary>
    private async Task LoadSeguimientoRelationships(Seguimiento seguimiento)
    {
        var tiposApoyoTask = _repositoryManager.SeguimientoRepository.GetTiposApoyoBySeguimientoId(seguimiento.Id);
        var tiposPersonaTask = _repositoryManager.SeguimientoRepository.GetTiposPersonaBySeguimientoId(seguimiento.Id);
        var tipoEstatusTask = _repositoryManager.EstatusRepository.GetById(seguimiento.Estatus_id);

        await Task.WhenAll(tiposApoyoTask, tiposPersonaTask, tipoEstatusTask);

        seguimiento.SeguimientosTiposApoyo = await tiposApoyoTask;
        seguimiento.SeguimientosTiposPersona = await tiposPersonaTask;
        seguimiento.Estatus = await tipoEstatusTask;
    }

    public async Task<TransactionEN> Create(int eventoId, SeguimientoCreateDto dto, string userId)
    {
        try
        {
            var evento = await _repositoryManager.EventoRepository.GetByIdAndIdFunSeguimiento(eventoId, userId) ?? throw new Exception("Evento no encontrado o el usuario no tiene acceso");

            var seguimiento = dto.ToModel();            

            var seguimientoInserted = await _repositoryManager.SeguimientoRepository.Insert(seguimiento);

            if (!seguimientoInserted.Success)
            {
                throw new Exception("No se pudo crear el seguimiento");
            }
            var seguimientoApoyos = JsonConvert.DeserializeObject<List<SeguimientoApoyosCreateDto>>(dto.SeguimientoApoyo) ?? [];
            var seguimientoPersonas = JsonConvert.DeserializeObject<List<SeguimientoTipoPersonaCreateDto>>(dto.SeguimientoPersona) ?? [];

            foreach (var seguimientoTipoApoyo in seguimientoApoyos)
            {
                var seguimientoTipoApoyoModel = seguimientoTipoApoyo.ToModel();
                seguimientoTipoApoyoModel.SeguimientoId = seguimientoInserted.Id;

                await _repositoryManager.SeguimientoRepository.InsertSeguimientoApoyo(seguimientoTipoApoyoModel);
            }

            foreach (var tipoPersona in seguimientoPersonas)
            {
                var seguimientoTipoPersona = tipoPersona.ToModel();
                seguimientoTipoPersona.SeguimientoId = seguimientoInserted.Id;

                await _repositoryManager.SeguimientoRepository.InsertSeguimientoPersona(seguimientoTipoPersona);
            }

            await SaveFiles(dto.Imagenes ?? [], seguimientoInserted.Id);

            return new TransactionEN
            {
                Success = true,
                Message = "Funcionalidad de crear seguimiento no implementada"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear seguimiento para evento {EventoId}", eventoId);
            return new TransactionEN
            {
                Success = false,
                Message = $"Error al crear seguimiento: {ex.Message}"
            };
        }
    }


    public async Task<TransactionEN> Update(int idSeguimiento, SeguimientoUpdateDto dto, string userId)
    {
        try
        {
            var existingSeguimiento = await _repositoryManager.SeguimientoRepository.GetById(idSeguimiento) ?? throw new Exception("Seguimiento no encontrado");

            if (existingSeguimiento.Estatus_id == 3)
            {
                throw new Exception("No se puede actualizar un seguimiento con estatus Finalizado");
            }

            dto.Id = idSeguimiento;
            var seguimiento = dto.ToModel();

            var seguimientoUpdated = await _repositoryManager.SeguimientoRepository.Update(seguimiento);

            if (!seguimientoUpdated.Success)
            {
                throw new Exception("No se pudo actualizar el seguimiento");
            }

            var deleteApoyosTask = _repositoryManager.SeguimientoRepository.DeleteApoyosSeguimiento(idSeguimiento);
            var deletePersonasTask = _repositoryManager.SeguimientoRepository.DeleteTipoPersonasSeguimiento(idSeguimiento);

            var deleteResults = await Task.WhenAll(deleteApoyosTask, deletePersonasTask);

            if (!deleteResults[0].Success)
            {
                throw new Exception($"Error al eliminar apoyos: {deleteResults[0].Message}");
            }
            if (!deleteResults[1].Success)
            {
                throw new Exception($"Error al eliminar tipos de persona: {deleteResults[1].Message}");
            }

            var seguimientoApoyos = JsonConvert.DeserializeObject<List<SeguimientoApoyosCreateDto>>(dto.SeguimientoApoyo) ?? [];
            var seguimientoPersonas = JsonConvert.DeserializeObject<List<SeguimientoTipoPersonaCreateDto>>(dto.SeguimientoPersona) ?? [];
            var eliminarImagenes = JsonConvert.DeserializeObject<List<string>>(dto.ImagenesEliminar) ?? [];

            foreach (var imagen in eliminarImagenes)
            {
                var filePath = Path.GetFullPath(imagen);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }

            foreach (var seguimientoTipoApoyo in seguimientoApoyos)
            {
                var seguimientoTipoApoyoModel = seguimientoTipoApoyo.ToModel();
                seguimientoTipoApoyoModel.SeguimientoId = idSeguimiento;

                var insertResult = await _repositoryManager.SeguimientoRepository.InsertSeguimientoApoyo(seguimientoTipoApoyoModel);
                if (!insertResult.Success)
                {
                    throw new Exception($"Error al insertar apoyo: {insertResult.Message}");
                }
            }

            foreach (var tipoPersona in seguimientoPersonas)
            {
                var seguimientoTipoPersona = tipoPersona.ToModel();
                seguimientoTipoPersona.SeguimientoId = idSeguimiento;

                var insertResult = await _repositoryManager.SeguimientoRepository.InsertSeguimientoPersona(seguimientoTipoPersona);
                if (!insertResult.Success)
                {
                    throw new Exception($"Error al insertar tipo persona: {insertResult.Message}");
                }
            }

            await SaveFiles(dto.Imagenes ?? [], idSeguimiento);

            if (seguimiento.Estatus_id == 3)
            {
                var evento = await _eventoService.GetByIdFunSeguimiento(seguimiento.Evento_id, userId);
                var eventoConSeguimiento = evento?.ToEventoConSeguimientosDto(seguimiento);
                if (eventoConSeguimiento != null)
                    await _eventoNotificationService.NotificarSeguimientoFinalizado(seguimiento.Evento_id, eventoConSeguimiento, userId, CancellationToken.None);
            }

            return new TransactionEN
            {
                Success = true,
                Message = "Seguimiento actualizado correctamente"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar seguimiento {SeguimientoId}", idSeguimiento);
            return new TransactionEN
            {
                Success = false,
                Message = $"Error al actualizar seguimiento: {ex.Message}"
            };
        }
    }

    public async Task<TransactionEN> Delete(int id, string userId)
    {
        try
        {
            var seguimiento = await _repositoryManager.SeguimientoRepository.GetById(id);
            if (seguimiento == null)
            {
                return new TransactionEN
                {
                    Success = false,
                    Message = "Seguimiento no encontrado"
                };
            }

            // TODO: Implementar eliminación en base de datos
            return new TransactionEN
            {
                Success = false,
                Message = "Funcionalidad de eliminar seguimiento no implementada"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar seguimiento {SeguimientoId}", id);
            return new TransactionEN
            {
                Success = false,
                Message = $"Error al eliminar seguimiento: {ex.Message}"
            };
        }
    }

    private static async Task SaveFiles(List<IFormFile> files, int idSeguimiento)
    {
        foreach (var formFile in files)
        {
            if (formFile.Length > 0)
            {
                var directoryPath = Path.Combine("uploads", idSeguimiento.ToString());
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var filePath = Path.Combine(directoryPath, formFile.FileName);

                using var stream = File.Create(filePath);
                await formFile.CopyToAsync(stream);
            }
        }
    }

    private static List<string> GetFiles(int idSeguimiento)
    {
        var files = new List<string>();
        var directoryPath = Path.Combine("uploads", idSeguimiento.ToString());

        if (Directory.Exists(directoryPath))
        {
            var filePaths = Directory.GetFiles(directoryPath);
            files.AddRange(filePaths);
        }

        return files;
    }

    public async Task<ArchivoPrivadoDto?> GetImage(int idSeguimiento, string filename)
    {

        var directoryPath = Path.Combine("uploads", idSeguimiento.ToString());
        var filePath = Path.Combine(directoryPath, filename);

        if (!File.Exists(filePath))
        {
            return null;
        }

        var fileBytes = await File.ReadAllBytesAsync(filePath);

        var contentType = GetContentType(filePath);
        return new ArchivoPrivadoDto
        {
            Nombre = filename,
            Contenido = new MemoryStream(fileBytes),
            ContentType = contentType
        };

    }

    private static string GetContentType(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            ".webp" => "image/webp",
            ".svg" => "image/svg+xml",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream"
        };
    }

}
