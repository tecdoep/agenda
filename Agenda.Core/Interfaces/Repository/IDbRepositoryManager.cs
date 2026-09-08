using Agenda.Core.Models;
namespace Agenda.Core.Interfaces.Repository;

public interface IDbRepositoryManager
{
    IUsuarioRepository UsuarioRepository { get; }
    IEstadoRepository EstadoRepository { get; }
    IRepository<Municipio> MunicipioRepository { get; }
    IRepository<Localidad> LocalidadRepository { get; }
    IEventoRepository EventoRepository { get; }
    IFuncionariosRepository FuncionarioRepository { get; }
    IRepository<TipoVestimenta> TipoVestimentaRepository { get; }
    IUsuarioFuncionarioRepository UsuarioFuncionarioRepository { get; }
    IEventoGestionRepository EventoGestionRepository { get; }
    IRepository<Estatus> EstatusRepository { get; }
    ISeguimientoRepository SeguimientoRepository { get; }
    IRepository<TipoApoyo> TipoApoyoRepository { get; }
    IRepository<TipoPersona> TipoPersonaRepository { get; }
    IEventosSharedRepository EventoSharedRepository { get; }
    IFuncionariosGestionRepository FuncionariosGestionRepository { get; }
    IRolRepository RolRepository { get; }
    /*
    IReadRepository<Concepto> ConceptoRepository { get; }
    IReadRepository<Discapacidad> DiscapacidadRepository { get; }
    IReadRepository<Especialidad> EspecialidadRepository { get; }
    */
    void Dispose();
}