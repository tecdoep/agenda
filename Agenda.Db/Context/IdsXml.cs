using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace Agenda.Db.Context;

/// <summary>
/// Serializa listas de enteros como XML para pasarlas en un único parámetro SQL.
/// Evita las listas IN con cientos/miles de parámetros (SQL Server 2008 tarda segundos
/// compilando el plan cuando el IN tiene >100 parámetros).
///
/// IMPORTANTE: el parámetro debe enviarse con SqlDbType.Xml. Si se envía como
/// nvarchar y se hace CAST a XML en SQL, el optimizador de SQL Server 2008 puede
/// tardar ~12 s en listas de ~1600 ids (vs ~50 ms tipado como Xml).
///
/// Uso en SQL:
///   col IN (SELECT T.c.value('.', 'int') FROM (VALUES (CAST(@idsXml AS XML))) v(x) CROSS APPLY v.x.nodes('/r/i') T(c))
/// Los ids son enteros, no hay riesgo de inyección XML.
/// </summary>
public static class IdsXml
{
    public static string ToXml(IEnumerable<int> ids)
    {
        var sb = new StringBuilder("<r>");
        foreach (var id in ids)
        {
            sb.Append("<i>").Append(id).Append("</i>");
        }
        sb.Append("</r>");
        return sb.ToString();
    }

    /// <summary>
    /// Parámetro SQL tipado como Xml. SqlExecutor usa el UserName del parámetro como
    /// clave del diccionario de parámetros.
    /// </summary>
    public static SqlParameter ToParameter(IEnumerable<int> ids)
    {
        return new SqlParameter
        {
            SqlDbType = SqlDbType.Xml,
            Value = ToXml(ids)
        };
    }
}
