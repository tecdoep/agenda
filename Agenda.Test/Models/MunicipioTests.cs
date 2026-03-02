using Agenda.Models;
using Xunit;

namespace Agenda.Test
{
    public class MunicipioTests
    {
        [Fact]
        public void Municipio_Properties_ShouldBeAssignedAndRetrievedCorrectly()
        {
            // Arrange
            var municipio = new Municipio();

            // Act
            municipio.idMpio = 5;
            municipio.municipio = "Tuxtla Gutiérrez";
            municipio.id_inegi = 123;
            municipio.id_m = 456;
            municipio.IdRegion = 7;
            municipio.idEstado = 1;

            // Assert
            Assert.Equal(5, municipio.idMpio);
            Assert.Equal("Tuxtla Gutiérrez", municipio.municipio);
            Assert.Equal(123, municipio.id_inegi);
            Assert.Equal(456, municipio.id_m);
            Assert.Equal(7, municipio.IdRegion);
            Assert.Equal(1, municipio.idEstado);
        }

        [Fact]
        public void Municipio_Name_CanBeNullOrEmpty()
        {
            var municipio = new Municipio();

            municipio.municipio = null;
            Assert.Null(municipio.municipio);

            municipio.municipio = "";
            Assert.Equal("", municipio.municipio);
        }
    }
}
