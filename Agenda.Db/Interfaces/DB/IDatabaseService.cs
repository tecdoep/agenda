using Agenda.Core.Models;

namespace Agenda.Db.Interfaces.DB;

public interface IDatabaseService: IDisposable
{
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
    Task<List<T>> GetRowsObject<T>(string storedProcedure, Dictionary<string, object>? parameters = null,bool setStoreProcedure=true) where T : new();
    Task<T?> GetRow<T>(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true) where T : new();
    Task<TransactionEN> ExecuteIUD(string storedProcedure, Dictionary<string, object>? parameters = null, bool expectIdReturn = false, bool setStoreProcedure = true);
    Task<int> ExecuteNonQueryAsync(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true);
}
