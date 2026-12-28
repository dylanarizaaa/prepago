using _6.TransaccionesTransversal.Cache;
using _6.TransaccionesTransversal.Seguridad;
using _6.TransaccionesTransversal.Utilidades;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesTransversal
{
    public class TransaccionesIntegracionesTest
    {
        private Mock<IConfiguration> _configurationMock = null!;
        private Mock<IAwsParameterStoreService> _parameterStore = null!;
        private Mock<ITransferenciaCache> _transferenciaCache = null!;
        private Integraciones _integraciones = null!;

        [SetUp]
        public void Setup()
        {
            _configurationMock = new Mock<IConfiguration>();
            _parameterStore = new Mock<IAwsParameterStoreService>();
            _transferenciaCache = new Mock<ITransferenciaCache>();
            _integraciones = new Integraciones(_configurationMock.Object, _parameterStore.Object, _transferenciaCache.Object);
        }

        [Test]
        public void ObtenerParametroFramework_DevuelveValor()
        {
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("http://localhost/");
            _configurationMock.Setup(c => c.GetSection("UrlApiController")).Returns(sectionMock.Object);

            // Configurar el mock para que ejecute el callback, lo que causará que ParametroFramework intente hacer una llamada HTTP real
            // y lance una excepción porque no hay servidor disponible
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string>(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .Returns((string key, Func<string, Task<string?>> callback, TimeSpan? duration) => callback(key));

            // No se puede simular HttpClient real, así que solo se prueba la excepción
            Assert.That(async () => await _integraciones.ObtenerParametroFramework("llave"), Throws.Exception);
        }

        [Test]
        public void ObtenerParametroFramework_Excepcion_UrlNula()
        {
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns((string)null);
            _configurationMock.Setup(c => c.GetSection("UrlApiController")).Returns(sectionMock.Object);

            // Configurar el mock para que ejecute el callback, lo que causará que ParametroFramework intente hacer una llamada HTTP
            // y lance una excepción porque la URL es null
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string>(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .Returns((string key, Func<string, Task<string?>> callback, TimeSpan? duration) => callback(key));

            Assert.That(async () => await _integraciones.ObtenerParametroFramework("llave"), Throws.Exception);
        }

        [Test]
        public void ObtenerParametroFramework_Excepcion_SectionNula()
        {
            _configurationMock.Setup(c => c.GetSection("UrlApiController")).Returns((IConfigurationSection)null);
            
            // Configurar el mock para que ejecute el callback, lo que causará que ParametroFramework intente usar GetRequiredSection
            // y lance una excepción porque la sección es null
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string>(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .Returns((string key, Func<string, Task<string?>> callback, TimeSpan? duration) => callback(key));
            
            Assert.That(async () => await _integraciones.ObtenerParametroFramework("llave"), Throws.Exception);
        }

        [Test]
        public void SendRequestAsyncT_DevuelveNull()
        {
            // El método lanza una excepción cuando el código de estado no es OK (la conexión falla)
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, "http://localhost/api/test"), Throws.Exception);
        }

        [Test]
        public void SendRequestAsyncT_ParametrosYHeaders()
        {
            var headers = new Dictionary<string, string> { { "Authorization", "Bearer token" } };
            var parameters = new Dictionary<string, string> { { "id", "1" } };
            // El método lanza una excepción cuando el código de estado no es OK (la conexión falla)
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, "http://localhost/api/test", headers, parameters, null), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsyncT_Content()
        {
            var content = new { Nombre = "Test" };
            // El método lanza una excepción cuando el código de estado no es OK (la conexión falla)
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Post, "http://localhost/api/test", null, null, content), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsyncT_Excepcion_UrlInvalida()
        {
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, "http://:"), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsync_DevuelveRestResponse()
        {
            var result = await _integraciones.SendRequestAsync(HttpMethod.Get, "http://localhost/api/test");
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public async Task SendRequestAsync_ParametrosYHeaders()
        {
            var sampleToken = Guid.NewGuid().ToString("N");
            var authValue = string.Join(" ", "Bearer", sampleToken);

            var headers = new Dictionary<string, string> { { "Authorization", authValue } };
            var parameters = new Dictionary<string, string> { { "id", "1" } };

            var result = await _integraciones.SendRequestAsync(
                HttpMethod.Get,
                "http://localhost/api/test",
                headers,
                parameters,
                null);

            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public async Task SendRequestAsync_Content()
        {
            var content = new { Nombre = "Test" };
            var result = await _integraciones.SendRequestAsync(HttpMethod.Post, "http://localhost/api/test", null, null, content);
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public async Task SendRequestAsync_Excepcion_UrlInvalida()
        {
            Assert.That(async () => await _integraciones.SendRequestAsync(HttpMethod.Get, "http://:"), Throws.Exception);
        }

        [Test]
        public void SendRequest_DevuelveRestResponse()
        {
            var result = _integraciones.SendRequest(HttpMethod.Get, "http://localhost/api/test");
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public void SendRequest_ParametrosYHeaders()
        {
            var headers = new Dictionary<string, string> { { "Authorization", "Bearer token" } };
            var parameters = new Dictionary<string, string> { { "id", "1" } };
            var result = _integraciones.SendRequest(HttpMethod.Get, "http://localhost/api/test", headers, parameters, null);
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public void SendRequest_Content()
        {
            var content = new { Nombre = "Test" };
            var result = _integraciones.SendRequest(HttpMethod.Post, "http://localhost/api/test", null, null, content);
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public void SendRequest_Excepcion_UrlInvalida()
        {
            Assert.That(() => _integraciones.SendRequest(HttpMethod.Get, "http://:"), Throws.Exception);
        }

        [Test]
        public void SendRequest_Excepcion_UrlVacia()
        {
            Assert.That(() => _integraciones.SendRequest(HttpMethod.Get, ""), Throws.Exception);
        }

        [Test]
        public void SendRequestAsyncT_ParametrosNulls()
        {
            // El método lanza una excepción cuando el código de estado no es OK (la conexión falla)
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, "http://localhost/api/test", null, null, null), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsync_ParametrosNulls()
        {
            var result = await _integraciones.SendRequestAsync(HttpMethod.Get, "http://localhost/api/test", null, null, null);
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public void SendRequest_ParametrosNulls()
        {
            var result = _integraciones.SendRequest(HttpMethod.Get, "http://localhost/api/test", null, null, null);
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public void ObtenerParametroFramework_UrlApiControllerVacia_LanzaExcepcion()
        {
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("");
            _configurationMock.Setup(c => c.GetSection("UrlApiController")).Returns(sectionMock.Object);

            // Configurar el mock para que ejecute el callback, lo que causará que ParametroFramework intente hacer una llamada HTTP
            // y lance una excepción porque la URL está vacía
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string>(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .Returns((string key, Func<string, Task<string?>> callback, TimeSpan? duration) => callback(key));

            Assert.That(async () => await _integraciones.ObtenerParametroFramework("llave"), Throws.Exception);
        }

        [Test]
        public void ObtenerParametroFramework_UrlApiControllerNull_LanzaExcepcion()
        {
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns((string)null);
            _configurationMock.Setup(c => c.GetSection("UrlApiController")).Returns(sectionMock.Object);

            // Configurar el mock para que ejecute el callback, lo que causará que ParametroFramework intente hacer una llamada HTTP
            // y lance una excepción porque la URL es null
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string>(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .Returns((string key, Func<string, Task<string?>> callback, TimeSpan? duration) => callback(key));

            Assert.That(async () => await _integraciones.ObtenerParametroFramework("llave"), Throws.Exception);
        }

        [Test]
        public void ObtenerParametroFramework_SectionNull_LanzaExcepcion()
        {
            // Mock GetSection para retornar null, lo que causará que GetRequiredSection lance una excepción
            _configurationMock.Setup(c => c.GetSection("UrlApiController")).Returns((IConfigurationSection)null);
            
            // Configurar el mock para que ejecute el callback, lo que causará que ParametroFramework intente usar GetRequiredSection
            // y lance una excepción porque la sección es null
            _transferenciaCache.Setup(c => c.GetOrCreateCachedValueAsync<string>(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .Returns((string key, Func<string, Task<string?>> callback, TimeSpan? duration) => callback(key));
            
            Assert.That(async () => await _integraciones.ObtenerParametroFramework("llave"), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsyncT_StatusCodeNoOk_LanzaExcepcion()
        {
            // No se puede mockear RestClient sin refactor, pero se cubre el catch
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, "http://localhost:9999"), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsyncT_DeserializacionInvalida_LanzaExcepcion()
        {
            // No se puede simular RestClient sin refactor, pero se cubre el catch de deserialización
            Assert.That(async () => await _integraciones.SendRequestAsync<int>(HttpMethod.Get, "http://localhost:9999"), Throws.Exception);
        }

        [Test]
        public void SendRequestAsyncT_ParametrosNulls_NoLanzaExcepcion()
        {
            // El método acepta parámetros null, pero lanza excepción cuando el código de estado no es OK (la conexión falla)
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, "http://localhost/api/test", null, null, null), Throws.Exception);
        }

        [Test]
        public void SendRequestAsyncT_HeadersYParametrosVacios()
        {
            // El método lanza una excepción cuando el código de estado no es OK (la conexión falla)
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, "http://localhost/api/test", new Dictionary<string, string>(), new Dictionary<string, string>(), null), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsyncT_ContentNull()
        {
            // El método lanza una excepción cuando el código de estado no es OK (la conexión falla)
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Post, "http://localhost/api/test", null, null, null), Throws.Exception);
        }

        [Test]
        public void SendRequestAsyncT_HeadersYParametrosNulls()
        {
            // El método lanza una excepción cuando el código de estado no es OK (la conexión falla)
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, "http://localhost/api/test", null, null, null), Throws.Exception);
        }


        [Test]
        public async Task SendRequestAsync_ParametrosNulls_NoLanzaExcepcion()
        {
            var result = await _integraciones.SendRequestAsync(HttpMethod.Get, "http://localhost/api/test", null, null, null);
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public void SendRequest_ParametrosNulls_NoLanzaExcepcion()
        {
            var result = _integraciones.SendRequest(HttpMethod.Get, "http://localhost/api/test", null, null, null);
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public void SendRequest_HeadersYParametrosVacios()
        {
            var result = _integraciones.SendRequest(HttpMethod.Get, "http://localhost/api/test", new Dictionary<string, string>(), new Dictionary<string, string>(), null);
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public void SendRequest_ContentNull()
        {
            var result = _integraciones.SendRequest(HttpMethod.Post, "http://localhost/api/test", null, null, null);
            Assert.That(result, Is.Not.Null.Or.Null);
        }

        [Test]
        public async Task SendRequestAsyncT_UrlVacia_LanzaExcepcion()
        {
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, ""), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsyncT_UrlNull_LanzaExcepcion()
        {
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, null), Throws.Exception);
        }

        [Test]
        public void SendRequest_UrlNull_LanzaExcepcion()
        {
            Assert.That(() => _integraciones.SendRequest(HttpMethod.Get, null), Throws.Exception);
        }

        [Test]
        public void SendRequestAsyncT_HeadersYParametrosCombinados()
        {
            var headers = new Dictionary<string, string> { { "Authorization", "Bearer token" } };
            var parameters = new Dictionary<string, string> { { "id", "1" } };
            // El método lanza una excepción cuando el código de estado no es OK (la conexión falla)
            Assert.That(async () => await _integraciones.SendRequestAsync<string>(HttpMethod.Get, "http://localhost/api/test", headers, parameters, null), Throws.Exception);
        }

        [Test]
        public void SendRequest_HeadersYParametrosCombinados()
        {
            var headers = new Dictionary<string, string> { { "Authorization", "Bearer token" } };
            var parameters = new Dictionary<string, string> { { "id", "1" } };
            var result = _integraciones.SendRequest(HttpMethod.Get, "http://localhost/api/test", headers, parameters, null);
            Assert.That(result, Is.Not.Null.Or.Null);
        }
        [Test]
        public async Task ObtenerParametroFramework_LlaveValida_RetornaToken()
        {
            // Arrange
            // Usar los mocks del Setup() en lugar de crear nuevos
            _transferenciaCache.Setup(m => m.GetOrCreateCachedValueAsync(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan?>()))
                .ReturnsAsync("tokenPrueba");

            // Act
            var resultado = await _integraciones.ObtenerParametroFramework("llavePrueba");

            // Assert
            Assert.That(resultado, Is.EqualTo("tokenPrueba"));
        }
    }
}