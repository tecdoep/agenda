using Agenda.Models;
using Agenda.Test.Models;

namespace Agenda.Interfaces.Repository
{
    public interface IEventoRepository
    {
        Task<IEnumerable<Evento>> GetAll();
        Task<Evento?> GetById(int id);
        Task<IEnumerable<Evento>> GetTodayTomorroAndTwoDays();
        Task<IEnumerable<FuncionarioGestion>> FuncionariosGestion();
        Task<TransactionEN> Insert(Evento evento);
        Task<TransactionEN> Update(Evento evento, Evento eventoExist);
    }
}