using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;

namespace Agenda.Db.Repositories;

public class RepositoryManager(
    IUsuarioRepository usuarioRepository,
    IRepository<Estado> estadoRepository,
    IRepository<Municipio> municipioRepository,
    IRepository<Localidad> localidadRepository,
    IEventoRepository eventoRepository,
    IFuncionariosRepository funcionarioRepository,
    IRepository<TipoVestimenta> tipoVestimentaRepository,
    IUsuarioFuncionarioRepository usuarioFuncionarioRepository,
    IEventoGestionRepository eventoGestionRepository,
    IRepository<Estatus> estatusRepository,
    IEventosSharedRepository eventoSharedRepository
) : IDbRepositoryManager, IDisposable
{
    private bool _disposed = false;

    public IUsuarioRepository UsuarioRepository { get; } = usuarioRepository;
    public IRepository<Estado> EstadoRepository { get; } = estadoRepository;
    public IRepository<Municipio> MunicipioRepository { get; } = municipioRepository;
    public IRepository<Localidad> LocalidadRepository { get; } = localidadRepository;
    public IEventoRepository EventoRepository { get; } = eventoRepository;
    public IFuncionariosRepository FuncionarioRepository { get; } = funcionarioRepository;
    public IRepository<TipoVestimenta> TipoVestimentaRepository { get; } = tipoVestimentaRepository;
    public IUsuarioFuncionarioRepository UsuarioFuncionarioRepository { get; } = usuarioFuncionarioRepository;
    public IEventoGestionRepository EventoGestionRepository { get; } = eventoGestionRepository;

    public IRepository<Estatus> EstatusRepository { get; } = estatusRepository;
    public IEventosSharedRepository EventoSharedRepository { get; } = eventoSharedRepository;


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
