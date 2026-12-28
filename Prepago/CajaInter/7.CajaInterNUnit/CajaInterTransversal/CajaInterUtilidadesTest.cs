using Moq;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using System.Data;
using System.ComponentModel.DataAnnotations;
using _6.CajaInterTransversal.Utilidades;

namespace _7.CajaInterNUnit.CajaInterUtilidades
{
    public class CajaInterUtilidadesTest
    {
        private Mock<IConfiguration> _configMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Utilidades _utilidades;

        [SetUp]
        public void Setup()
        {
            _configMock = new Mock<IConfiguration>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _utilidades = new Utilidades(_configMock.Object, _httpContextAccessorMock.Object);
        }

        [Test]
        public void ObtenerFechaColombia_ConHorasRestantesConfig_DevuelveFechaAjustada()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["HorasRestantes"] = "2" })
                .Build();
            var utilidades = new Utilidades(config, _httpContextAccessorMock.Object);

            var expected = DateTime.UtcNow.AddHours(2).Hour;
            var result = utilidades.ObtenerFechaColombia();

            Assert.That(result.Hour, Is.EqualTo(expected).Within(1));
        }

        [Test]
        public void ObtenerFechaColombia_SinHorasRestantesConfig_DevuelveUtcMenos5()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["HorasRestantes"] = "" })
                .Build();
            var utilidades = new Utilidades(config, _httpContextAccessorMock.Object);

            var expected = DateTime.UtcNow.AddHours(-5).Hour;
            var result = utilidades.ObtenerFechaColombia();

            Assert.That(result.Hour, Is.EqualTo(expected).Within(1));
        }

        [Test]
        public void ObtenerUsuario_EncabezadoPresente_DevuelveUsuario()
        {
            var headers = new HeaderDictionary { { "Usuario", new StringValues("prueba") } };
            var contextMock = new Mock<HttpContext>();
            contextMock.Setup(c => c.Request.Headers).Returns(headers);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(contextMock.Object);

            var result = _utilidades.ObtenerUsuario();

            Assert.That(result, Is.EqualTo("prueba"));
        }

        [Test]
        public void ObtenerUsuario_Excepcion_DevuelveVacio()
        {
            _httpContextAccessorMock.Setup(h => h.HttpContext).Throws(new Exception("error"));

            var result = _utilidades.ObtenerUsuario();

            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void DescargarExcelCifrado_ExcelYZipCorrecto()
        {
            var dt = new DataTable("Test");
            dt.Columns.Add("Col1", typeof(string));
            dt.Columns.Add("Col2", typeof(int));
            dt.Rows.Add("A", 1);
            dt.Rows.Add("B", 2);

            var result = _utilidades.DescargarExcelCifrado(dt, "clave", "archivo");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.GreaterThan(0));
        }

        [Test]
        public void DescargarExcelCifrado_DataTableNull_NoLanzaExcepcion()
        {
            var result = _utilidades.DescargarExcelCifrado(null, "clave", "archivo");

            Assert.That(result, Is.Not.Null);
            // La implementación no retorna array vacío cuando DataTable es null
        }

        public enum TestEnum
        {
            [Display(Name = "Nombre Amigable")]
            ValorConDisplay,
            ValorSinDisplay
        }

        [Test]
        public void ObtenerDescripcionEnumerable_ConDisplayAttribute()
        {
            var result = _utilidades.ObtenerDescripcionEnumerable(TestEnum.ValorConDisplay);

            Assert.That(result, Is.EqualTo("Nombre Amigable"));
        }

        [Test]
        public void ObtenerDescripcionEnumerable_SinDisplayAttribute()
        {
            var result = _utilidades.ObtenerDescripcionEnumerable(TestEnum.ValorSinDisplay);

            Assert.That(result, Is.EqualTo("ValorSinDisplay"));
        }

        [Test]
        public void ReemplazarNumerosPorEspacio_EliminaNumeros()
        {
            var texto = "abc123def456";
            var result = _utilidades.ReemplazarNumerosPorEspacio(texto);

            Assert.That(result, Is.EqualTo("abcdef"));
        }

        [Test]
        public void DescargarExcelCifrado_NullDataTable_NoLanzaExcepcion()
        {
            var result = _utilidades.DescargarExcelCifrado(null, "clave", "archivo");
            Assert.That(result, Is.Not.Null);
            // La implementación genera archivo Excel cifrado incluso cuando DataTable es null
        }

        [Test]
        public void DescargarExcelCifrado_DataTableVacio_RetornaArrayNoVacio()
        {
            var dt = new DataTable("Test");
            dt.Columns.Add("Col1", typeof(string));
            // No se agregan filas; la implementación genera archivo Excel con estructura/encabezados
            var result = _utilidades.DescargarExcelCifrado(dt, "clave", "archivo");
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.GreaterThan(0), "La implementación genera archivo Excel cifrado incluso sin filas de datos.");
        }

        [Test]
        public void DescargarExcelCifrado_DataTableConDatos_RetornaArrayNoVacio()
        {
            var dt = new DataTable("Test");
            dt.Columns.Add("Col1", typeof(string));
            dt.Rows.Add("A");
            var result = _utilidades.DescargarExcelCifrado(dt, "clave", "archivo");
            Assert.That(result, Is.Not.Null, "El resultado no debe ser null.");
            Assert.That(result.Length, Is.GreaterThan(0), "El resultado debe tener datos cuando el DataTable tiene filas.");
        }

        [Test]
        public void ObtenerFechaColombia_WithInvalidHorasRestantes_DefaultsToMinus5()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["HorasRestantes"] = "no_es_numero" })
                .Build();
            var utilidades = new Utilidades(config, _httpContextAccessorMock.Object);

            var result = utilidades.ObtenerFechaColombia();
            var expected = DateTime.UtcNow.AddHours(-5).Hour;

            Assert.That(result.Hour, Is.EqualTo(expected).Within(1));
        }

        [Test]
        public void ObtenerUsuario_HeaderNotPresent_ReturnsEmptyString()
        {
            // Arrange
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
        public void DescargarExcelCifrado_WithEmptyPassword_GeneratesFile()
        {
            // Arrange
            var dt = new DataTable("Test");
            dt.Columns.Add("Col1", typeof(string));
            dt.Rows.Add("Test Data");

            // Act
            var result = _utilidades.DescargarExcelCifrado(dt, string.Empty, "test");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.GreaterThan(0));
        }

        [Test]
        public void DescargarExcelCifrado_WithSpecialCharactersInFileName_GeneratesFile()
        {
            // Arrange
            var dt = new DataTable("Test");
            dt.Columns.Add("Col1", typeof(string));
            dt.Rows.Add("Test Data");

            // Act
            var result = _utilidades.DescargarExcelCifrado(dt, "password", "archivo#123@test");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.GreaterThan(0));
        }

        [Test]
        public void ReemplazarNumerosPorEspacio_WithNullInput_LanzaArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _utilidades.ReemplazarNumerosPorEspacio(null));
        }

        [Test]
        public void ReemplazarNumerosPorEspacio_WithOnlyNumbers_ReturnsEmptyString()
        {
            // Arrange
            var texto = "1234567890";

            // Act
            var result = _utilidades.ReemplazarNumerosPorEspacio(texto);

            // Assert
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void ObtenerDescripcionEnumerable_WithNullEnum_LanzaNullReferenceException()
        {
            Assert.Throws<NullReferenceException>(() => _utilidades.ObtenerDescripcionEnumerable(null));
        }

        [Test]
        public void DescargarExcelCifrado_WithMultipleColumnsAndRows_GeneratesFile()
        {
            // Arrange
            var dt = new DataTable("Test");
            dt.Columns.Add("Col1", typeof(string));
            dt.Columns.Add("Col2", typeof(int));
            dt.Columns.Add("Col3", typeof(DateTime));
            for (int i = 0; i < 100; i++)
            {
                dt.Rows.Add($"Row{i}", i, DateTime.Now.AddDays(i));
            }

            // Act
            var result = _utilidades.DescargarExcelCifrado(dt, "password", "large_file");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.GreaterThan(0));
        }

        [Test]
        public void DescargarExcelCifrado_WithDifferentDataTypes_HandlesAllTypes()
        {
            // Arrange
            var dt = new DataTable("Test");
            dt.Columns.Add("String", typeof(string));
            dt.Columns.Add("Int", typeof(int));
            dt.Columns.Add("Double", typeof(double));
            dt.Columns.Add("Decimal", typeof(decimal));
            dt.Columns.Add("DateTime", typeof(DateTime));
            dt.Columns.Add("Bool", typeof(bool));

            dt.Rows.Add("Text", 1, 1.5, 2.5m, DateTime.Now, true);
            dt.Rows.Add(DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value);

            // Act
            var result = _utilidades.DescargarExcelCifrado(dt, "password", "data_types");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.GreaterThan(0));
        }

        [Test]
        public void ObtenerUsuario_HttpContextNull_ReturnsEmptyString()
        {
            // Arrange
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns((HttpContext)null);

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void DescargarExcelCifrado_WithVeryLongText_GeneratesFile()
        {
            // Arrange
            var dt = new DataTable("Test");
            dt.Columns.Add("LongText", typeof(string));
            var longText = new string('X', 10000);
            dt.Rows.Add(longText);

            // Act
            var result = _utilidades.DescargarExcelCifrado(dt, "password", "long_text");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.GreaterThan(0));
        }
    }
}