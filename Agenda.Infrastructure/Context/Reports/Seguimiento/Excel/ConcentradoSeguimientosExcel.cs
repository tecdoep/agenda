using Agenda.Core.Dtos.Seguimiento;
using Agenda.Infrastructure.Context.Reports.Agenda.Excel;
using ClosedXML.Excel;

namespace Agenda.Infrastructure.Context.Reports.Seguimiento.Excel;

public class ConcentradoSeguimientosExcel
{
    readonly int headerRow = 2;
    public void CreateEventsTable(IXLWorksheet worksheet, IEnumerable<EventoConSeguimientosDto> eventos)
    {
        int counter = 3;

        if (!eventos.Any())
            return;

        SetTitle(worksheet, "Concentrado de Seguimiento de Eventos", "O1");

        CreateTableHeader(worksheet, HeaderList());

        foreach (var evento in eventos)
        {
            AddEventRow(worksheet, RowList(evento), counter);
            counter++;
        }

        ExcelStyles.ApplyTableBorders(worksheet);
        ExcelStyles.ConfigurePrintArea(worksheet);
        ExcelStyles.CenterColumns(worksheet, "A,C,J");
        worksheet.Columns().AdjustToContents();
        ExcelStyles.DefaultWith(worksheet, "K:P");

    }
    private static void SetTitle(IXLWorksheet worksheet, string title, string cellMerge)
    {
        worksheet.Range("A1:" + cellMerge)
            .Merge().SetValue(title)
            .Style.Font.SetFontSize(20)
            .Font.SetBold(true)
            .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        worksheet.Row(2).Height = 25;
    }
    private void CreateTableHeader(IXLWorksheet worksheet, string[] headers)
    {
        for (int i = 0; i < headers.Length; i++)
        {
            worksheet.Cell(headerRow, i + 1).Value = headers[i];
        }

        int lastColumn = headers.Length;
        var headerRange = worksheet.Range(headerRow, 1, headerRow, lastColumn);

        headerRange.Style
            .Alignment.SetWrapText(true)
            .Font.SetBold(true)
            .Fill.SetBackgroundColor(XLColor.Black)
            .Font.SetFontColor(XLColor.White)
            .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
            .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

        worksheet.Row(2).Height = 18;
    }
    private static void AddEventRow(IXLWorksheet worksheet, string[] cellData, int counter)
    {

        for (int i = 0; i < cellData.Length; i++)
        {
            worksheet.Cell(counter, i + 1).Value = cellData[i];            
        }

    }

    private static string[] HeaderList() =>
         [
            "Id",
            "Evento",
            "Fecha",
            "Lugar",           
            "Contacto",
            "Tel Contacto",
            "Estado",
            "Municipio",
            "Funcionario Seguimiento",
            "Estatus Seguimiento",
            "Proyecto",
            "Acuerdos",
            "Resultados",
            "Observaciones",
            "Mejoras",
            "Personas Beneficiadas"
        ];

    private static string[] RowList(EventoConSeguimientosDto evento) {
        var seguimiento = evento.Seguimientos?.ElementAtOrDefault(0);

        return [
            evento.IdEvento.ToString(),
            evento.NombreEvento,
            evento.Fecha.ToString("dd/MM/yyyy"),
            evento.Lugar,            
            evento.NombreContacto ?? "S/C",
            evento.TelContacto ?? "",
            evento.NombreEstado,
            evento.NombreMunicipio,
            evento.NombreFuncionarioSeguimiento,
            seguimiento?.Estatus ?? "Asignado",
            seguimiento?.Proyecto ?? "",
            seguimiento?.Acuerdos ?? "",
            seguimiento?.Resultados ?? "",
            seguimiento?.Observaciones ?? "",
            seguimiento?.Mejoras ?? "",
            string.Join(", ", seguimiento?.SeguimientoPersona.Select(p => p.Nombre) ?? [])
        ];
        }

}
