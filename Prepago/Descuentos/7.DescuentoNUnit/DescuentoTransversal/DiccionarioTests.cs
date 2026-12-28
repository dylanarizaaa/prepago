using _6.DescuentoTransversal.Diccionario;
using _6.DescuentoTransversal.Enumerables;

namespace _7.DescuentoNUnit.DescuentoTransversal
{
    [TestFixture]
    public class DiccionarioTests
    {
        [Test]
        public void Routes_DebeEstarInicializadoYNoVacio()
        {
            // Assert
            Assert.That(ApiMensajes.Routes, Is.Not.Null);
            Assert.That(ApiMensajes.Routes.Count, Is.GreaterThan(0));
        }

        [Test]
        [TestCase(EnumMensajes.SinDatos, "El cuerpo de la solicitud no puede estar vacío.")]
        [TestCase(EnumMensajes.ErrorPorcentajeEnCero, "El valor del descuento debe ser mayor a cero")]
        [TestCase(EnumMensajes.CrecionReglaExitosa, "Regla creada con éxito")]
        public void Routes_DebeContenerMensajesEspecificos(EnumMensajes clave, string mensajeEsperado)
        {
            // Assert
            Assert.That(ApiMensajes.Routes.ContainsKey(clave), Is.True);
            Assert.That(ApiMensajes.Routes[clave], Is.EqualTo(mensajeEsperado));
        }

        [Test]
        public void Routes_ErrorCantidadReglas_DebeContenerMarcadorDeFormato()
        {
            // Arrange
            var clave = EnumMensajes.ErrorCantidadReglas;

            // Act
            var mensaje = ApiMensajes.Routes[clave];

            // Assert
            Assert.That(mensaje, Does.Contain("{0}"), "El mensaje de cantidad de reglas debe permitir formateo con un valor numérico.");

            // Ejemplo de uso
            var mensajeFormateado = string.Format(mensaje!, 5);
            Assert.That(mensajeFormateado, Is.EqualTo("No se puede agregar más de 5 rangos de descuentos automáticos"));
        }

        [Test]
        public void Routes_DebeContenerTodasLasDescripcionesDeSolapamiento()
        {
            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(ApiMensajes.Routes.ContainsKey(EnumMensajes.ErrorSolapamientoRangosInterno), Is.True);
                Assert.That(ApiMensajes.Routes.ContainsKey(EnumMensajes.DescripcionSolapamientoRangosInterno), Is.True);
                Assert.That(ApiMensajes.Routes.ContainsKey(EnumMensajes.ErrorSolapamientoReglaActiva), Is.True);
                Assert.That(ApiMensajes.Routes.ContainsKey(EnumMensajes.DescripcionSolapamientoReglaActiva), Is.True);
            });
        }

        [Test]
        public void Routes_NoDebeContenerMensajesNulosOVacios()
        {
            // Assert
            foreach (var item in ApiMensajes.Routes)
            {
                Assert.That(string.IsNullOrEmpty(item.Value), Is.False, $"El mensaje para {item.Key} está vacío o es nulo.");
            }
        }
    }
}