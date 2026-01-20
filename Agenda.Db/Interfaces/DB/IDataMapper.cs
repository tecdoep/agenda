using Microsoft.Data.SqlClient;

namespace Agenda.Db.Interfaces.DB;

public interface IDataMapper
{
    List<T> MapToObject<T>(SqlDataReader reader) where T : new();
    List<Dictionary<string, object?>> MapToDictionary(SqlDataReader reader);
}