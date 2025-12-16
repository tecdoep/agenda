using Agenda.Dtos;
using Agenda.Models;

namespace Agenda.Interfaces.Repository;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario> GetByUserName(string username);
    Task<TransactionEN> InsertUser(Usuario usuario);
    Task<TransactionEN> UpdateProfile(int idUser, UserProfile usuario);
    Task<TransactionEN> UpdateUser(Usuario _usuario, Usuario _usuarioExist);
}