using Agenda.Db.Interfaces.DB;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Agenda.Db.Context;

public class SqlExecutor(string connectionString) : ISqlExecutor
{
    private readonly string _connectionString = connectionString;
    private SqlConnection? _connection;
    private SqlTransaction? _transaction;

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
            throw new InvalidOperationException("Ya existe una transacci�n activa");

        _transaction = _connection.BeginTransaction();
    }

    public async Task CommitAsync()
    {
        if (_transaction == null)
            throw new InvalidOperationException("No hay transacci�n activa");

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
        //bool isLocalConnection = false;
        var connection = transaction?.Connection ?? new SqlConnection(_connectionString);

        if (transaction == null && connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync();
        }

        var command = new SqlCommand(storedProcedure, connection, transaction)
        {
            CommandType = setStoreProcedure ? CommandType.StoredProcedure : CommandType.Text
        };

        if (parameters != null)
        {
            foreach (var item in parameters)
            {
                AddParameter(command, item.Key, item.Value);
            }            
        }
        
        return await command.ExecuteReaderAsync(transaction == null ? CommandBehavior.CloseConnection : CommandBehavior.Default);

    }
    private static void AddParameter(SqlCommand command, string name, object? value)
    {
        if (value is SqlParameter sqlParameter)
        {
            sqlParameter.ParameterName = name;
            command.Parameters.Add(sqlParameter);
        }
        else
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _transaction = null;
        _connection?.Close();
        _connection?.Dispose();
        _connection = null;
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
        SqlConnection? localConnection = null;
        var connection = transaction?.Connection;
        try
        {
            if (connection == null)
            {
                localConnection = new SqlConnection(_connectionString);
                connection = localConnection;
                await connection.OpenAsync();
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
                    AddParameter(command, item.Key, item.Value);
                }
            }

            return await command.ExecuteNonQueryAsync();
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"{ex.Message}", ex);
        }
        finally
        {
            localConnection?.Dispose();
        }
    }

    public async Task<object> ExecuteScalarAsync(string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true)
    {
        try
        {
            return await ExecuteScalarAsync(_transaction, storedProcedure, parameters, setStoreProcedure) ?? false;
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Error ejecutando '{storedProcedure}'", ex);
        }
    }

    private async Task<object?> ExecuteScalarAsync(SqlTransaction transaction, string storedProcedure, Dictionary<string, object>? parameters = null, bool setStoreProcedure = true)
    {
        SqlConnection? localConnection = null;
        var connection = transaction?.Connection;
        try
        {
            if (connection == null)
            {
                localConnection = new SqlConnection(_connectionString);
                connection = localConnection;
                await connection.OpenAsync();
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
                    AddParameter(command, item.Key, item.Value);
                }
            }
            var result = await command.ExecuteScalarAsync();

            return result == DBNull.Value ? null : result;
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Error inesperado ejecutando '{ex.Message}'", ex);
        }
        finally
        {
            localConnection?.Dispose();
        }
    }
}