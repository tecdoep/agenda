using Agenda.Interfaces.BD;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Agenda.Instance;

public class SqlExecutor(string connectionString) : ISqlExecutor
{
    private readonly string _connectionString = connectionString;
    private SqlConnection _connection;
    private SqlTransaction _transaction;

    public SqlConnection Connection => _connection;
    public SqlTransaction CurrentTransaction => _transaction;

    public async Task BeginTransactionAsync()
    {
        if (_connection == null)
        {
            _connection = new SqlConnection(_connectionString);
            await _connection.OpenAsync();
        }

        if (_transaction != null)
            throw new InvalidOperationException("Ya existe una transacción activa");

        _transaction = _connection.BeginTransaction();
    }

    public async Task CommitAsync()
    {
        if (_transaction == null)
            throw new InvalidOperationException("No hay transacción activa");

        await _transaction.CommitAsync();
        _transaction.Dispose();
        _transaction = null;
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            _transaction.Dispose();
            _transaction = null;
        }
    }
    public async Task<SqlDataReader> ExecuteReaderAsync(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true)
    {
        return await ExecuteReaderAsync(_transaction, storedProcedure, parameters, setStoreProcedure);

    }
    private async Task<SqlDataReader> ExecuteReaderAsync(SqlTransaction transaction, string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true)
    {
        bool isLocalConnection = false;
        var connection = transaction?.Connection ?? new SqlConnection(_connectionString);



        if (transaction == null && connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync();
            isLocalConnection = true;
        }

        var command = new SqlCommand(storedProcedure, connection, transaction)
        {
            CommandType = setStoreProcedure ? CommandType.StoredProcedure : CommandType.Text
        };

        if (parameters != null)
        {

            foreach (var item in parameters)
            {
                command.Parameters.AddWithValue(item.Key, item.Value ?? DBNull.Value);
            }
            //command.Parameters.AddRange(parameters);
        }
        // Pasamos CommandBehavior.CloseConnection para cerrar conexión al cerrar reader
        return await command.ExecuteReaderAsync(transaction == null ? CommandBehavior.CloseConnection : CommandBehavior.Default);

    }
    public void Dispose()
    {
        _transaction?.Dispose();
        _connection?.Dispose();
    }

    public async Task<int> ExecuteNonQueryAsync(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true)
    {
        try
        {
            return await ExecuteNonQueryAsync(_transaction, storedProcedure, parameters, setStoreProcedure);
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Error ejecutando '{storedProcedure}'", ex);
        }
    }
    private async Task<int> ExecuteNonQueryAsync(SqlTransaction transaction, string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true)
    {
        var connection = transaction?.Connection ?? new SqlConnection(_connectionString);
        bool isLocalConnection = false;
        try
        {
            if (transaction == null && connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
                isLocalConnection = true;
            }

            await using var command = new SqlCommand(storedProcedure, connection, transaction)
            {
                CommandType = setStoreProcedure ? CommandType.StoredProcedure : CommandType.Text,
                CommandTimeout = 30
            };

            if (parameters != null)
            {
                foreach (var item in parameters)
                {
                    command.Parameters.AddWithValue(item.Key, item.Value ?? DBNull.Value);
                }
            }

            return await command.ExecuteNonQueryAsync();
        }
        catch (Exception ex)
        {
            if (isLocalConnection && connection != null)
            {
                await connection.CloseAsync();
                connection.Dispose();
            }
            throw new ApplicationException($"{ex.Message}", ex);
        }
    }

    public async Task<object> ExecuteScalarAsync(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true)
    {
        try
        {
            return await ExecuteScalarAsync(_transaction, storedProcedure, parameters, setStoreProcedure);
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Error ejecutando '{storedProcedure}'", ex);
        }
    }

    private async Task<object?> ExecuteScalarAsync(SqlTransaction transaction, string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true)
    {
        var connection = transaction?.Connection ?? new SqlConnection(_connectionString);
        bool isLocalConnection = false;
        try
        {
            if (transaction == null && connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
                isLocalConnection = true;
            }
            await using var command = new SqlCommand(storedProcedure, connection, transaction)
            {
                CommandType = setStoreProcedure ? CommandType.StoredProcedure : CommandType.Text,
                CommandTimeout = 30
            };

            if (parameters != null)
            {
                foreach (var item in parameters)
                {
                    command.Parameters.AddWithValue(item.Key, item.Value ?? DBNull.Value);
                }
            }
            var result = await command.ExecuteScalarAsync();

            return result == DBNull.Value ? null : result;

        }
        catch (Exception ex)
        {
            if (isLocalConnection && connection != null)
            {
                await connection.CloseAsync();
                connection.Dispose();
            }
            throw new ApplicationException($"Error inesperado ejecutando '{ex.Message}'", ex);
        }
    }
}