using Microsoft.Data.SqlClient;

namespace Agenda.Db.Interfaces.DB;
public interface ISqlExecutor: IDisposable
{
    SqlConnection Connection { get; }
    SqlTransaction CurrentTransaction { get; }
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
    Task<SqlDataReader> ExecuteReaderAsync(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true);
    Task<int> ExecuteNonQueryAsync(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true);
    Task<object> ExecuteScalarAsync(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true);
}
