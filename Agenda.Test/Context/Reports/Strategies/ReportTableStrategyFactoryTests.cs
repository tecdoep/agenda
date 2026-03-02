using Agenda.Enums;
using Agenda.Models;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Reports.Strategies;

namespace Agenda.Test.Context.Reports.Strategies;

public class ReportTableStrategyFactoryTests
{
   
    [Fact]
    public void GetStrategy_ConTipoActividades_DebeRetornarActividadesTableStrategy()
    {
        // Act
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);

        // Assert
        Assert.NotNull(strategy);
        Assert.IsType<ActividadesTableStrategy>(strategy);
    }

    [Fact]
    public void GetStrategy_ConTipoGeneral_DebeRetornarGeneralTableStrategy()
    {
        // Act
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.General);

        // Assert
        Assert.NotNull(strategy);
        Assert.IsType<GeneralTableStrategy>(strategy);
    }

    [Fact]
    public void GetStrategy_ConTipoAgenda_DebeRetornarAgendaTableStrategy()
    {
        // Act
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Agenda);

        // Assert
        Assert.NotNull(strategy);
        Assert.IsType<AgendaTableStrategy>(strategy);
    }

    [Fact]
    public void GetStrategy_ConTipoInvalido_DebeLanzarArgumentException()
    {
        // Arrange
        var tipoInvalido = (TipoReporte)999;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            ReportTableStrategyFactory.GetStrategy(tipoInvalido)
        );

        Assert.Contains("Tipo de reporte no soportado", exception.Message);
        Assert.Contains("999", exception.Message);
        Assert.Equal("tipoReporte", exception.ParamName);
    }

    [Fact]
    public void GetStrategy_LlamadasMultiples_DebeRetornarLaMismaInstancia()
    {
        // Act
        var strategy1 = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);
        var strategy2 = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);

        // Assert
        Assert.Same(strategy1, strategy2);
    }

    [Fact]
    public void GetStrategy_TodasLasEstrategias_DebenImplementarInterfaz()
    {
        // Arrange
        var tiposReporte = Enum.GetValues<TipoReporte>();

        // Act & Assert
        foreach (var tipo in tiposReporte)
        {
            var strategy = ReportTableStrategyFactory.GetStrategy(tipo);
            Assert.IsAssignableFrom<IReportTableStrategy>(strategy);
        }
    }

  

    [Fact]
    public void ActividadesTableStrategy_GetHeaders_DebeRetornarCuatroColumnas()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);

        // Act
        var headers = strategy.GetHeaders();

        // Assert
        Assert.Equal(4, headers.Length);
        Assert.Equal("Hora", headers[0]);
        Assert.Equal("Evento", headers[1]);
        Assert.Equal("Lugar", headers[2]);
        Assert.Equal("Acuerdos", headers[3]);
    }

    [Fact]
    public void ActividadesTableStrategy_GetColumnWidths_DebeRetornarCuatroAnchos()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);

        // Act
        var widths = strategy.GetColumnWidths();

        // Assert
        Assert.Equal(4, widths.Length);
        Assert.Equal("400", widths[0]);
        Assert.Equal("1600", widths[1]);
        Assert.Equal("900", widths[2]);
        Assert.Equal("2100", widths[3]);
    }

    [Fact]
    public void ActividadesTableStrategy_GetMergeColumnsCount_DebeRetornarCuatro()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);

        // Act
        var count = strategy.GetMergeColumnsCount();

        // Assert
        Assert.Equal(4, count);
    }

    [Fact]
    public void ActividadesTableStrategy_GetCellData_DebeRetornarDatosCompletos()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);
        var evento = new Evento
        {
            fecha = new DateTime(2025, 12, 2, 14, 30, 0),
            nombre_evento = "Conferencia de Prensa",
            lugar = "Auditorio Principal",
            acuerdos = "Aprobar presupuesto 2026"
        };

        // Act
        var cellData = strategy.GetCellData(evento);

        // Assert
        Assert.Equal(4, cellData.Length);
        Assert.Equal("14:30", cellData[0]);
        Assert.Equal("Conferencia de Prensa", cellData[1]);
        Assert.Equal("Auditorio Principal", cellData[2]);
        Assert.Equal("Aprobar presupuesto 2026", cellData[3]);
    }

    [Fact]
    public void ActividadesTableStrategy_GetCellData_ConDatosNull_DebeRetornarCadenasVacias()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);
        var evento = new Evento
        {
            fecha = DateTime.Now,
            nombre_evento = null,
            lugar = null,
            acuerdos = null
        };

        // Act
        var cellData = strategy.GetCellData(evento);

        // Assert
        Assert.Equal("", cellData[1]);
        Assert.Equal("", cellData[2]);
        Assert.Equal("", cellData[3]);
    }

    [Fact]
    public void ActividadesTableStrategy_CellNameMerge_DebeRetornarD2()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);

        // Act
        var cellName = strategy.CellNameMerge();

        // Assert
        Assert.Equal("D2", cellName);
    }

    [Fact]
    public void ActividadesTableStrategy_ColumsToCenter_DebeRetornarAyC()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);

        // Act
        var columns = strategy.ColumsToCenter();

        // Assert
        Assert.Equal("A,C", columns);
    }

    [Fact]
    public void ActividadesTableStrategy_ShouldShowMunicipio_SoloColumna2DebeSerTrue()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);

        // Act & Assert
        Assert.False(strategy.ShouldShowMunicipio(0));
        Assert.False(strategy.ShouldShowMunicipio(1));
        Assert.True(strategy.ShouldShowMunicipio(2));
        Assert.False(strategy.ShouldShowMunicipio(3));
    }

  

    [Fact]
    public void GeneralTableStrategy_GetHeaders_DebeRetornarTresColumnas()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.General);

        // Act
        var headers = strategy.GetHeaders();

        // Assert
        Assert.Equal(3, headers.Length);
        Assert.Equal("Hora", headers[0]);
        Assert.Equal("Evento", headers[1]);
        Assert.Equal("Lugar", headers[2]);
    }

    [Fact]
    public void GeneralTableStrategy_GetColumnWidths_DebeRetornarTresAnchos()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.General);

        // Act
        var widths = strategy.GetColumnWidths();

        // Assert
        Assert.Equal(3, widths.Length);
        Assert.Equal("500", widths[0]);
        Assert.Equal("2500", widths[1]);
        Assert.Equal("2000", widths[2]);
    }

    [Fact]
    public void GeneralTableStrategy_GetMergeColumnsCount_DebeRetornarTres()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.General);

        // Act
        var count = strategy.GetMergeColumnsCount();

        // Assert
        Assert.Equal(3, count);
    }

    [Fact]
    public void GeneralTableStrategy_GetCellData_DebeRetornarTresDatos()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.General);
        var evento = new Evento
        {
            fecha = new DateTime(2025, 12, 2, 9, 0, 0),
            nombre_evento = "Reunión de Trabajo",
            lugar = "Sala de Juntas"
        };

        // Act
        var cellData = strategy.GetCellData(evento);

        // Assert
        Assert.Equal(3, cellData.Length);
        Assert.Equal("09:00", cellData[0]);
        Assert.Equal("Reunión de Trabajo", cellData[1]);
        Assert.Equal("Sala de Juntas", cellData[2]);
    }

    [Fact]
    public void GeneralTableStrategy_CellNameMerge_DebeRetornarC2()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.General);

        // Act
        var cellName = strategy.CellNameMerge();

        // Assert
        Assert.Equal("C2", cellName);
    }

    [Fact]
    public void GeneralTableStrategy_ColumsToCenter_DebeRetornarA()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.General);

        // Act
        var columns = strategy.ColumsToCenter();

        // Assert
        Assert.Equal("A", columns);
    }

    [Fact]
    public void GeneralTableStrategy_ShouldShowMunicipio_SoloColumna2DebeSerTrue()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.General);

        // Act & Assert
        Assert.False(strategy.ShouldShowMunicipio(0));
        Assert.False(strategy.ShouldShowMunicipio(1));
        Assert.True(strategy.ShouldShowMunicipio(2));
    }


    [Fact]
    public void AgendaTableStrategy_GetHeaders_DebeRetornarDosColumnas()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Agenda);

        // Act
        var headers = strategy.GetHeaders();

        // Assert
        Assert.Equal(2, headers.Length);
        Assert.Equal("ACTIVIDADES", headers[0]);
        Assert.Equal("ACUERDOS", headers[1]);
    }

    [Fact]
    public void AgendaTableStrategy_GetColumnWidths_DebeRetornarDosAnchos()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Agenda);

        // Act
        var widths = strategy.GetColumnWidths();

        // Assert
        Assert.Equal(2, widths.Length);
        Assert.Equal("2700", widths[0]);
        Assert.Equal("2300", widths[1]);
    }

    [Fact]
    public void AgendaTableStrategy_GetMergeColumnsCount_DebeRetornarDos()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Agenda);

        // Act
        var count = strategy.GetMergeColumnsCount();

        // Assert
        Assert.Equal(2, count);
    }

    [Fact]
    public void AgendaTableStrategy_GetCellData_DebeRetornarDosDatos()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Agenda);
        var evento = new Evento
        {
            nombre_evento = "Sesión Ordinaria",
            acuerdos = "Aprobar orden del día"
        };

        // Act
        var cellData = strategy.GetCellData(evento);

        // Assert
        Assert.Equal(2, cellData.Length);
        Assert.Equal("Sesión Ordinaria", cellData[0]);
        Assert.Equal("Aprobar orden del día", cellData[1]);
    }

    [Fact]
    public void AgendaTableStrategy_CellNameMerge_DebeRetornarC2()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Agenda);

        // Act
        var cellName = strategy.CellNameMerge();

        // Assert
        Assert.Equal("C2", cellName);
    }

    [Fact]
    public void AgendaTableStrategy_ColumsToCenter_DebeRetornarCadenaVacia()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Agenda);

        // Act
        var columns = strategy.ColumsToCenter();

        // Assert
        Assert.Equal("", columns);
    }

    [Fact]
    public void AgendaTableStrategy_ShouldShowMunicipio_TodasLasColumnasDebenSerFalse()
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(TipoReporte.Agenda);

        // Act & Assert
        Assert.False(strategy.ShouldShowMunicipio(0));
        Assert.False(strategy.ShouldShowMunicipio(1));
    }
    /*
    public static IEnumerable<object[]> GetColumnJustificationData()
    {
        yield return new object[] { TipoReporte.Actividades, 0, "Center" };
        yield return new object[] { TipoReporte.Actividades, 1, "Left" };
        yield return new object[] { TipoReporte.Actividades, 2, "Center" };
        yield return new object[] { TipoReporte.Actividades, 3, "Center" };
        yield return new object[] { TipoReporte.General, 0, "Center" };
        yield return new object[] { TipoReporte.General, 1, "Left" };
        yield return new object[] { TipoReporte.General, 2, "Center" };
        yield return new object[] { TipoReporte.Agenda, 0, "Both" };
        yield return new object[] { TipoReporte.Agenda, 1, "Center" };
    }
   

    [Theory]
    [MemberData(nameof(GetColumnJustificationData))]
    public void GetColumnJustification_DebeRetornarJustificacionCorrecta(
        TipoReporte tipoReporte,
        int columnIndex,
        DocumentFormat.OpenXml.Wordprocessing.JustificationValues expectedJustification)
    {
        // Arrange
        var strategy = ReportTableStrategyFactory.GetStrategy(tipoReporte);

        // Act
        var justification = strategy.GetColumnJustification(columnIndex);

        // Assert
        Assert.Equal(expectedJustification, justification);
    }

    */
    [Fact]
    public void Factory_ConTodosLosTiposDeReporte_DebeRetornarEstrategiasValidas()
    {
        // Arrange
        var tiposReporte = new[]
        {
            TipoReporte.Actividades,
            TipoReporte.General,
            TipoReporte.Agenda
        };

        // Act & Assert
        foreach (var tipo in tiposReporte)
        {
            var strategy = ReportTableStrategyFactory.GetStrategy(tipo);

            Assert.NotNull(strategy);
            Assert.NotNull(strategy.GetHeaders());
            Assert.NotNull(strategy.GetColumnWidths());
            Assert.True(strategy.GetMergeColumnsCount() > 0);
            Assert.NotEmpty(strategy.CellNameMerge());

            // Verificar que headers y widths tienen la misma cantidad
            Assert.Equal(strategy.GetHeaders().Length, strategy.GetColumnWidths().Length);
            Assert.Equal(strategy.GetHeaders().Length, strategy.GetMergeColumnsCount());
        }
    }

    [Fact]
    public void Factory_EstrategiasRetornadas_DebenSerSingleton()
    {
        // Arrange & Act
        var actividades1 = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);
        var actividades2 = ReportTableStrategyFactory.GetStrategy(TipoReporte.Actividades);
        
        var general1 = ReportTableStrategyFactory.GetStrategy(TipoReporte.General);
        var general2 = ReportTableStrategyFactory.GetStrategy(TipoReporte.General);
        
        var agenda1 = ReportTableStrategyFactory.GetStrategy(TipoReporte.Agenda);
        var agenda2 = ReportTableStrategyFactory.GetStrategy(TipoReporte.Agenda);

        // Assert
        Assert.Same(actividades1, actividades2);
        Assert.Same(general1, general2);
        Assert.Same(agenda1, agenda2);
    }

    [Fact]
    public void Factory_TodasLasEstrategias_DebenTenerAnchosTotalesConsistentes()
    {
        // Arrange
        var tiposReporte = Enum.GetValues<TipoReporte>();

        // Act & Assert
        foreach (var tipo in tiposReporte)
        {
            var strategy = ReportTableStrategyFactory.GetStrategy(tipo);
            var widths = strategy.GetColumnWidths();

            foreach (var width in widths)
            {
                Assert.True(int.TryParse(width, out var widthValue));
                Assert.True(widthValue > 0, $"El ancho debe ser positivo para {tipo}");
            }
        }
    }

    [Fact]
    public void GetCellData_ConEventoVacio_NoDebeLanzarExcepcion()
    {
        // Arrange
        var tiposReporte = Enum.GetValues<TipoReporte>();
        var evento = new Evento();

        // Act & Assert
        foreach (var tipo in tiposReporte)
        {
            var strategy = ReportTableStrategyFactory.GetStrategy(tipo);
            var cellData = strategy.GetCellData(evento);

            Assert.NotNull(cellData);
            Assert.True(cellData.Length > 0);
        }
    }

    [Fact]
    public void GetHeaders_TodasLasEstrategias_DebenRetornarHeadersNoVacios()
    {
        // Arrange
        var tiposReporte = Enum.GetValues<TipoReporte>();

        // Act & Assert
        foreach (var tipo in tiposReporte)
        {
            var strategy = ReportTableStrategyFactory.GetStrategy(tipo);
            var headers = strategy.GetHeaders();

            Assert.NotNull(headers);
            Assert.All(headers, header => Assert.False(string.IsNullOrWhiteSpace(header)));
        }
    }
}