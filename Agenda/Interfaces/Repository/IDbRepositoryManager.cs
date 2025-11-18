using Agenda.Models;

namespace Agenda.Interfaces.Repository;

public interface IDbRepositoryManager
{
    IUsuarioRepository UsuarioRepository { get; }
    IRepository<Estado> EstadoRepository { get; }
    IRepository<Municipio> MunicipioRepository { get; }
    IRepository<Localidad> LocalidadRepository { get; }
    IEventoRepository EventoRepository { get; }
    IRepository<Funcionario> FuncionarioRepository { get; }
    IRepository<TipoVestimenta> TipoVestimentaRepository { get; }
    /*
    IRepository<Concepto> ConceptoRepository { get; }
    IRepository<Discapacidad> DiscapacidadRepository { get; }
    IRepository<Especialidad> EspecialidadRepository { get; }
    */
    void Dispose();
}