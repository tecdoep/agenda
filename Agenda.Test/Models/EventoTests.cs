using Agenda.Models;
using Xunit;
using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Agenda.Test
{
    public class EventoTests
    {
        [Fact]
        public void Evento_Properties_ShouldBeAssignedAndRetrievedCorrectly()
        {
            // Arrange
            var evento = new Evento();

            // Act
            evento.id_evento = 1;
            evento.nombre_evento = "Conference";
            evento.fecha = new DateTime(2025, 11, 10, 9, 0, 0);
            evento.fin = new DateTime(2025, 11, 10, 17, 0, 0);
            evento.lugar = "Auditorium";
            evento.nombre_contacto = "Alice";
            evento.tel_contacto = "1234567890";
            evento.no_asistentes = 100;
            evento.idEstado = 5;
            evento.idMpio = 10;
            evento.idLocalidad = 20;
            evento.funcionario = 2;
            evento.tel_funcionario = "0987654321";
            evento.tipo_vestimenta = 1;
            evento.observaciones = "No remarks";
            evento.acuerdos = "Agreement signed";

            // Assert
            Assert.Equal(1, evento.id_evento);
            Assert.Equal("Conference", evento.nombre_evento);
            Assert.Equal(new DateTime(2025, 11, 10, 9, 0, 0), evento.fecha);
            Assert.Equal(new DateTime(2025, 11, 10, 17, 0, 0), evento.fin);
            Assert.Equal("Auditorium", evento.lugar);
            Assert.Equal("Alice", evento.nombre_contacto);
            Assert.Equal("1234567890", evento.tel_contacto);
            Assert.Equal(100, evento.no_asistentes);
            Assert.Equal(5, evento.idEstado);
            Assert.Equal(10, evento.idMpio);
            Assert.Equal(20, evento.idLocalidad);
            Assert.Equal(2, evento.funcionario);
            Assert.Equal("0987654321", evento.tel_funcionario);
            Assert.Equal(1, evento.tipo_vestimenta);
            Assert.Equal("No remarks", evento.observaciones);
            Assert.Equal("Agreement signed", evento.acuerdos);
        }

        [Fact]
        public void Evento_RequiredFields_ShouldFailValidation_IfMissing()
        {
            // Arrange
            var evento = new Evento(); // All required fields are missing

            // Act
            var context = new ValidationContext(evento);
            var results = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(evento, context, results, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(results, r => r.ErrorMessage.Contains("es requerido"));
        }

        [Fact]
        public void Evento_RequiredFields_ShouldPassValidation_IfPresent()
        {
            // Arrange
            var evento = new Evento
            {
                nombre_evento = "Conference",
                fecha = DateTime.Now,
                fin = DateTime.Now.AddHours(1),
                lugar = "Auditorium",
                nombre_contacto = "Alice",
                idEstado = 1,
                idMpio = 2,
                idLocalidad = 3,
                funcionario = 4
            };

            // Act
            var context = new ValidationContext(evento);
            var results = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(evento, context, results, true);

            // Assert
            Assert.True(isValid);
        }
    }
}
