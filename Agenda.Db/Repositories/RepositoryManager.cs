using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;

namespace Agenda.Db.Repositories;

public class RepositoryManager(
    IUsuarioRepository usuarioRepository,
    IEstadoRepository estadoRepository,
    IRepository<Municipio> municipioRepository,
    IRepository<Localidad> localidadRepository,
    IEventoRepository eventoRepository,
    IFuncionariosRepository funcionarioRepository,
    IRepository<TipoVestimenta> tipoVestimentaRepository,
    IUsuarioFuncionarioRepository usuarioFuncionarioRepository,
    IEventoGestionRepository eventoGestionRepository,
    IRepository<Estatus> estatusRepository,
    ISeguimientoRepository seguimientoRepository,
    IRepository<TipoApoyo> tipoApoyoRepository,
    IRepository<TipoPersona> tipoPersonaRepository,
    IEventosSharedRepository eventoSharedRepository,
    IFuncionariosGestionRepository funcionariosGestionRepository,
    IRolRepository rolRepository
) : IDbRepositoryManager, IDisposable
{
    private bool _disposed = false;

    public IUsuarioRepository UsuarioRepository { get; } = usuarioRepository;
    public IEstadoRepository EstadoRepository { get; } = estadoRepository;
    public IRepository<Municipio> MunicipioRepository { get; } = municipioRepository;
    public IRepository<Localidad> LocalidadRepository { get; } = localidadRepository;
    public IEventoRepository EventoRepository { get; } = eventoRepository;
    public IFuncionariosRepository FuncionarioRepository { get; } = funcionarioRepository;
    public IRepository<TipoVestimenta> TipoVestimentaRepository { get; } = tipoVestimentaRepository;
    public IUsuarioFuncionarioRepository UsuarioFuncionarioRepository { get; } = usuarioFuncionarioRepository;
    public IEventoGestionRepository EventoGestionRepository { get; } = eventoGestionRepository;
    public IRepository<Estatus> EstatusRepository { get; } = estatusRepository;
    public ISeguimientoRepository SeguimientoRepository { get; } = seguimientoRepository;
    public IRepository<TipoApoyo> TipoApoyoRepository { get; } = tipoApoyoRepository;
    public IRepository<TipoPersona> TipoPersonaRepository { get; } = tipoPersonaRepository;
    public IEventosSharedRepository EventoSharedRepository { get; } = eventoSharedRepository;
    public IFuncionariosGestionRepository FuncionariosGestionRepository { get; } = funcionariosGestionRepository;
    public IRolRepository RolRepository { get; } = rolRepository;

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // Liberar recursos manejados                
            }
            _disposed = true;
        }
    }
}
