using Agenda.Core.Dtos.Usuario;
using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IUsuarioRepository : IReadRepository<Usuario>
{
    Task<Usuario?> GetByUserName(string username);
    Task<TransactionEN> InsertUser(Usuario usuario);
    Task<TransactionEN> UpdateProfile(int idUser, UserProfile usuario);
    Task<TransactionEN> UpdateUser(Usuario _usuario, Usuario _usuarioExist);
    Task<bool> ExisteLogin(string login, int? excludeUserId = null);
    bool ValidLoginPassword(string currentPasswod, string savedPassword);
    Task<TransactionEN> DeleteUser(int userId);
}