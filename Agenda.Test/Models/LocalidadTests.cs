using Agenda.Models;
using Xunit;

namespace Agenda.Test
{
    public class LocalidadTests
    {
        [Fact]
        public void Localidad_Properties_ShouldBeAssignedAndRetrievedCorrectly()
        {
            // Arrange
            var localidad = new Localidad();

            // Act
            localidad.IdLocalidad = 100;
            localidad.CveLoc = "001";
            localidad.IdMunicipio = 5;
            localidad.Mun_Loc = "Tuxtla Gutiérrez";
            localidad.NomLoc = "Centro";
            localidad.POBTOT = "5000";
            localidad.POBMAS = "2400";
            localidad.POBFEM = "2600";

            // Assert
            Assert.Equal(100, localidad.IdLocalidad);
            Assert.Equal("001", localidad.CveLoc);
            Assert.Equal(5, localidad.IdMunicipio);
            Assert.Equal("Tuxtla Gutiérrez", localidad.Mun_Loc);
            Assert.Equal("Centro", localidad.NomLoc);
            Assert.Equal("5000", localidad.POBTOT);
            Assert.Equal("2400", localidad.POBMAS);
            Assert.Equal("2600", localidad.POBFEM);
        }

        [Fact]
        public void Localidad_StringProperties_CanBeNullOrEmpty()
        {
            var localidad = new Localidad();

            localidad.CveLoc = null;
            localidad.Mun_Loc = null;
            localidad.NomLoc = null;
            localidad.POBTOT = null;
            localidad.POBMAS = null;
            localidad.POBFEM = null;

            Assert.Null(localidad.CveLoc);
            Assert.Null(localidad.Mun_Loc);
            Assert.Null(localidad.NomLoc);
            Assert.Null(localidad.POBTOT);
            Assert.Null(localidad.POBMAS);
            Assert.Null(localidad.POBFEM);

            localidad.CveLoc = "";
            localidad.Mun_Loc = "";
            localidad.NomLoc = "";
            localidad.POBTOT = "";
            localidad.POBMAS = "";
            localidad.POBFEM = "";

            Assert.Equal("", localidad.CveLoc);
            Assert.Equal("", localidad.Mun_Loc);
            Assert.Equal("", localidad.NomLoc);
            Assert.Equal("", localidad.POBTOT);
            Assert.Equal("", localidad.POBMAS);
            Assert.Equal("", localidad.POBFEM);
        }
    }
}
