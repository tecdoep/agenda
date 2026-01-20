using Agenda.Core.Enums;
using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Reports;

/// <summary>
/// Define la estrategia para construir tablas según el tipo de reporte
/// </summary>
public interface IReportTableStrategy
{
    /// <summary>
    /// Obtiene los encabezados de las columnas
    /// </summary>
    string[] GetHeaders();

    /// <summary>
    /// Obtiene los anchos de las columnas (en porcentaje * 100)
    /// </summary>
    string[] GetColumnWidths();

    /// <summary>
    /// Obtiene el número de columnas a combinar en filas de fecha
    /// </summary>
    int GetMergeColumnsCount();

    /// <summary>
    /// Obtiene los datos de las celdas para un evento
    /// </summary>
    string[] GetCellData(Evento evento);

    HorizontalAlignment GetColumnHorizontalAlignment(int columnIndex);

    /// <summary>
    /// Determina la justificación de una columna específica
    /// </summary>
   // DocumentFormat.OpenXml.Wordprocessing.JustificationValues GetColumnJustification(int columnIndex);

    //public iText.Layout.Properties.TextAlignment GetColumnTextJustification(int columnIndex);

    /// <summary>
    /// Determina si debe mostrar el municipio en la columna de lugar
    /// </summary>
    bool ShouldShowMunicipio(int columnIndex);

    string CellNameMerge();

    string ColumsToCenter();
}
