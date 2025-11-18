using Agenda.Interfaces.Repository;
using Agenda.Models;

namespace Agenda.Context;

public class RepositoryManager(
    IUsuarioRepository usuarioRepository,
    IRepository<Estado> estadoRepository,
    IRepository<Municipio> municipioRepository,
    IRepository<Localidad> localidadRepository,
    IEventoRepository eventoRepository,
    IRepository<Funcionario> funcionarioRepository,
    IRepository<TipoVestimenta> tipoVestimentaRepository
) : IDbRepositoryManager, IDisposable
{
    private bool _disposed = false;

    public IUsuarioRepository UsuarioRepository { get; } = usuarioRepository;
    public IRepository<Estado> EstadoRepository { get; } = estadoRepository;
    public IRepository<Municipio> MunicipioRepository { get; } = municipioRepository;
    public IRepository<Localidad> LocalidadRepository { get; } = localidadRepository;
    public IEventoRepository EventoRepository { get; } = eventoRepository;
    public IRepository<Funcionario> FuncionarioRepository { get; } = funcionarioRepository;

    public IRepository<TipoVestimenta> TipoVestimentaRepository { get; } = tipoVestimentaRepository;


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
