
namespace Agenda.Test;

using Agenda.Models;
using Xunit;

public class EstadoTests
{
    [Fact]
    public void Estado_Propiedades_DeberianAsignarseYRecuperarseCorrectamente()
    {
        // Arrange
        var estado = new Estado();

        // Act
        estado.idEstado = 1;
        estado.estado = "Activo";

        // Assert
        Assert.Equal(1, estado.idEstado);
        Assert.Equal("Activo", estado.estado);
    }

    [Fact]
    public void Estado_PropiedadEstado_PuedeSerNull()
    {
        // Arrange
        var estado = new Estado();

        // Act
        estado.estado = null;

        // Assert
        Assert.Null(estado.estado);
    }

    [Fact]
    public void Estado_PropiedadEstado_PuedeSerCadenaVacia()
    {
        // Arrange
        var estado = new Estado();

        // Act
        estado.estado = "";

        // Assert
        Assert.Equal("", estado.estado);
    }
}
