using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Context;

public class DatabaseService(IAgendaSqlExecutor sqlExecutor, IDataMapper dataMapper) : IDatabaseService
{
    private readonly IAgendaSqlExecutor _sqlExecutor = sqlExecutor;
    private readonly IDataMapper _dataMapper = dataMapper;

    public async Task BeginTransactionAsync() => await _sqlExecutor.BeginTransactionAsync();
    public async Task CommitAsync() => await _sqlExecutor.CommitAsync();
    public async Task RollbackAsync() => await _sqlExecutor.RollbackAsync();

    public async Task<List<T>> GetRowsObject<T>(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true) where T : new()
    {
        using var reader = await _sqlExecutor.ExecuteReaderAsync(storedProcedure, parameters, setStoreProcedure);
        return _dataMapper.MapToObject<T>(reader);
    }
    public async Task<T?> GetRow<T>(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true) where T : new()
    {
        var rows = await GetRowsObject<T>(storedProcedure, parameters, setStoreProcedure);
        return rows.FirstOrDefault();
    }

    public async Task<TransactionEN> ExecuteIUD(string storedProcedure, Dictionary<string, object>? parameters = null, bool expectIdReturn = false, bool setStoreProcedure = true)
    {
        var result = new TransactionEN();
        try
        {
            if (expectIdReturn)
            {
                var id = await _sqlExecutor.ExecuteScalarAsync(storedProcedure, parameters, setStoreProcedure);
                result.Id = id != null ? Convert.ToInt32(id) : 0;
            }
            else
            {
                await _sqlExecutor.ExecuteNonQueryAsync(storedProcedure, parameters,setStoreProcedure);
            }
            result.Success = true;
            result.Message = "OK";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = ex.Message;
        }
        return result;
    }

    public async Task<int> ExecuteNonQueryAsync(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true)
    {
        return await _sqlExecutor.ExecuteNonQueryAsync(storedProcedure, parameters, setStoreProcedure);
    }

    public void Dispose()
    {
        _sqlExecutor.Dispose();
    }
}