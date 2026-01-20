using Agenda.Db.Interfaces.DB;
using Microsoft.Data.SqlClient;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;

namespace Agenda.Db.Context;

public class DataMapper : IDataMapper
{
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _propertyCache = new();

    public List<Dictionary<string, object?>> MapToDictionary(SqlDataReader reader)
    {
        var results = new List<Dictionary<string, object?>>();

        while (reader.Read())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            results.Add(row);
        }

        return results;
    }

    public List<T> MapToObject<T>(SqlDataReader reader) where T : new()
    {
        var list = new List<T>();
        if (!reader.HasRows) return list;
        var properties = _propertyCache.GetOrAdd(typeof(T), type =>
            type.GetProperties(BindingFlags.Public | BindingFlags.Instance));

        var columnMap = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < reader.FieldCount; i++)
        {
            var columnName = reader.GetName(i);
            var prop = properties.FirstOrDefault(p =>
                p.Name.Equals(columnName, StringComparison.OrdinalIgnoreCase));

            if (prop != null && prop.CanWrite)
            {
                columnMap[columnName] = prop;
            }
        }

        while (reader.Read())
        {
            var obj = new T();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.IsDBNull(i)) continue;

                var columnName = reader.GetName(i);
                if (columnMap.TryGetValue(columnName, out var property))
                {
                    var value = reader.GetValue(i);

                    // New: handle string -> string[] mapping for fungestion CSV or JSON
                    if (property.PropertyType == typeof(string[]) && value is string strVal)
                    {
                        // if JSON array -> try deserialize
                        if (strVal.TrimStart().StartsWith("["))
                        {
                            try
                            {
                                var arr = JsonSerializer.Deserialize<string[]>(strVal) ?? Array.Empty<string>();
                                property.SetValue(obj, arr);
                                continue;
                            }
                            catch { /* fallthrough to CSV parse */ }
                        }

                        var arrCsv = strVal
                            .Split([','], StringSplitOptions.RemoveEmptyEntries)
                            .Select(x => x.Trim())
                            .ToArray();
                        property.SetValue(obj, arrCsv);
                        continue;
                    }

                    // Manejar conversión de tipos
                    if (value.GetType() != property.PropertyType)
                    {
                        if (property.PropertyType.IsGenericType &&
                            property.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                        {
                            var underlyingType = Nullable.GetUnderlyingType(property.PropertyType);
                            if(underlyingType!=null)
                                value = Convert.ChangeType(value, underlyingType);
                            value = Activator.CreateInstance(property.PropertyType, value);
                        }
                        else
                        {
                            value = Convert.ChangeType(value, property.PropertyType);
                        }
                    }

                    property.SetValue(obj, value);
                }
            }
            list.Add(obj);
        }

        return list;
    }
}