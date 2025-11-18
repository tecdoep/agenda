using Agenda.Dtos;
using Agenda.Models;

namespace Agenda.Interfaces.Repository
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Task<Usuario> GetByUserName(string username);
        Task<TransactionEN> InsertUser(UsuarioRegistro usuario);
    }
}