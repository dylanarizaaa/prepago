using _6.DescuentoTransversal.Utilidades;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.DescuentoNUnit.DescuentoTransversal
{
    public class DescuentoUtilidadesTest
    {
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Utilidades _utilidades;

        [SetUp]
        public void Setup()
        {
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        }

        private void SetupUtilidades(Dictionary<string, string> configData)
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(configData)
                .Build();
            _utilidades = new Utilidades(configuration, _httpContextAccessorMock.Object);
        }

        [Test]
        public void ObtenerFechaColombia_ConfigValida_DevuelveFechaAjustada()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string> { { "HorasRestantes", "2" } });
            var expected = DateTime.UtcNow.AddHours(2).Hour;

            // Act
            var result = _utilidades.ObtenerFechaColombia();

            // Assert
            Assert.That(result.Hour, Is.EqualTo(expected).Within(1));
        }

        [Test]
        public void ObtenerFechaColombia_ConfigInvalida_DevuelveUtcMenos5()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string> { { "HorasRestantes", "no-numero" } });
            var expected = DateTime.UtcNow.AddHours(-5).Hour;

            // Act
            var result = _utilidades.ObtenerFechaColombia();

            // Assert
            Assert.That(result.Hour, Is.EqualTo(expected).Within(1));
        }

        [Test]
        public void ObtenerFechaColombia_SectionNull_DevuelveUtcMenos5()
        {
            // Arrange - Clave faltante para que GetRequiredSection falle o retorne error según implementación
            // Nota: GetRequiredSection lanza InvalidOperationException si no existe. 
            // Pero en Utilidades.cs:33 se llama a GetRequiredSection, y luego se hace tryParse sobre .Value.
            SetupUtilidades(new Dictionary<string, string>()); 

            // Act & Assert
            // El código original de Utilidades.cs usa GetRequiredSection("HorasRestantes").
            // Si la sección falta, GetRequiredSection lanza InvalidOperationException.
            Assert.Throws<InvalidOperationException>(() => _utilidades.ObtenerFechaColombia());
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderPresente_DevuelveId()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "IdAplicacion", new StringValues("123") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(123));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderNoEsNumero_Else()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "IdAplicacion", new StringValues("abc") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerIdAplicacion_Excepcion_Else()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            _httpContextAccessorMock.Setup(h => h.HttpContext).Throws(new Exception("error"));

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerUsuario_HeaderPresente_DevuelveUsuario()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "Usuario", new StringValues("usuarioTest") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo("usuarioTest"));
        }

        [Test]
        public void ObtenerUsuario_HeaderNoPresente_DevuelveVacio()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary();
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void ObtenerUsuario_Excepcion_Else()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            _httpContextAccessorMock.Setup(h => h.HttpContext).Throws(new Exception("error"));

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void ObtenerFechaColombia_ConfigCeroHoras_DevuelveUtc()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string> { { "HorasRestantes", "0" } });

            // Act
            var result = _utilidades.ObtenerFechaColombia();

            // Assert
            Assert.That(result.Hour, Is.EqualTo(DateTime.UtcNow.Hour).Within(1));
        }

        [Test]
        public void ObtenerFechaColombia_ConfigHorasNegativas_DevuelveFechaAjustada()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string> { { "HorasRestantes", "-3" } });
            var expected = DateTime.UtcNow.AddHours(-3).Hour;

            // Act
            var result = _utilidades.ObtenerFechaColombia();

            // Assert
            Assert.That(result.Hour, Is.EqualTo(expected).Within(1));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderVacio_DevuelveCero()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "IdAplicacion", new StringValues("") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderConEspacios_DevuelveCero()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "IdAplicacion", new StringValues("   ") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderConNumeroGrande_DevuelveNumero()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "IdAplicacion", new StringValues("2147483647") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(int.MaxValue));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderConNumeroNegativo_DevuelveNumero()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "IdAplicacion", new StringValues("-123") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(-123));
        }

        [Test]
        public void ObtenerUsuario_HeaderConEspacios_DevuelveStringConEspacios()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "Usuario", new StringValues("  usuario con espacios  ") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo("  usuario con espacios  "));
        }

        [Test]
        public void ObtenerUsuario_HeaderConCaracteresEspeciales_DevuelveStringCorrecto()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "Usuario", new StringValues("usuario@123#") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo("usuario@123#"));
        }

        [Test]
        public void ObtenerUsuario_HttpContextNull_DevuelveVacio()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns((HttpContext)null!);

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void ObtenerIdAplicacion_HttpContextNull_DevuelveCero()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns((HttpContext)null!);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerFechaColombia_ConfigHorasGrande_DevuelveFechaAjustada()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string> { { "HorasRestantes", "1000" } });
            var expected = DateTime.UtcNow.AddHours(1000).Hour;

            // Act
            var result = _utilidades.ObtenerFechaColombia();

            // Assert
            Assert.That(result.Hour, Is.EqualTo(expected).Within(1));
        }

        [Test]
        public void ObtenerFechaColombia_ConfigHorasDecimal_DevuelveUtcMenos5()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string> { { "HorasRestantes", "5.5" } });
            var expected = DateTime.UtcNow.AddHours(-5).Hour;

            // Act
            var result = _utilidades.ObtenerFechaColombia();

            // Assert
            Assert.That(result.Hour, Is.EqualTo(expected).Within(1));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderConNumeroDecimal_DevuelveCero()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "IdAplicacion", new StringValues("123.45") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderConNumeroCero_DevuelveCero()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "IdAplicacion", new StringValues("0") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerUsuario_HeaderConStringVacio_DevuelveStringVacio()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "Usuario", new StringValues("") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void ObtenerUsuario_HeaderConNull_DevuelveStringVacio()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "Usuario", new StringValues((string)null) } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderConNull_DevuelveCero()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "IdAplicacion", new StringValues((string)null) } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderConNumeroMayorAIntMax_DevuelveCero()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var headers = new HeaderDictionary { { "IdAplicacion", new StringValues("2147483648") } }; // int.MaxValue + 1
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerFechaColombia_ConfigConValorNoNumerico_DevuelveUtcMenos5()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string> { { "HorasRestantes", "ABC123" } });
            var expected = DateTime.UtcNow.AddHours(-5).Hour;

            // Act
            var result = _utilidades.ObtenerFechaColombia();

            // Assert
            Assert.That(result.Hour, Is.EqualTo(expected).Within(1));
        }

        [Test]
        public void ObtenerIdAplicacion_RequestHeadersNull_DevuelveCero()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns((IHeaderDictionary)null);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerUsuario_RequestHeadersNull_DevuelveVacio()
        {
            // Arrange
            SetupUtilidades(new Dictionary<string, string>());
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns((IHeaderDictionary)null);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo(string.Empty));
        }
    }
}
