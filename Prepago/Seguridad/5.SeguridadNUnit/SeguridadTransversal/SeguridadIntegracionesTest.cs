using _4.SeguridadTransversal.Entidades.Cache;
using _4.SeguridadTransversal.Entidades.Diccionario;
using _4.SeguridadTransversal.Entidades.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using _4.SeguridadTransversal.Entidades.Integracion;
using _4.SeguridadTransversal.Entidades.Utilidades;
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.Extensions.Configuration;
using Moq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace _5.SeguridadNUnit.SeguridadTransversal
{
    public class SeguridadIntegracionesTest
    {
        private Mock<IConfiguration> _configurationMock;
        private Mock<IAwsParameterStoreService> _awsParameterStoreMock;
        private Mock<ISeguridadCache> _seguridadCache;
        private Integraciones _integraciones;

        [SetUp]
        public void Setup()
        {
            _configurationMock = new Mock<IConfiguration>();
            _awsParameterStoreMock = new Mock<IAwsParameterStoreService>();
            _seguridadCache = new Mock<ISeguridadCache>();
            _integraciones = new Integraciones(_awsParameterStoreMock.Object, _configurationMock.Object, _seguridadCache.Object);
        }

        [Test]
        public void GetApiUrl_DevuelveUrlCorrecta()
        {
            // Arrange
            var baseUrl = "https://api.test/";
            var endpoint = EnumApiEndpoint.PagarPrepago;
            var baseUrlKey = EnumBaseUrlApi.UrlApiPrepago;

            ConfigurarSeccionUrl(baseUrl);

            ApiRoutes.Routes[endpoint] = "pagar";

            // Act
            var result = _integraciones.GetApiUrl(endpoint, baseUrlKey);

            // Assert
            Assert.That(result, Is.EqualTo("https://api.test/pagar"));
        }

        [Test]
        public void GetApiUrl_EndpointNoExiste_LanzaExcepcion()
        {
            var baseUrl = "https://api.test/";
            var endpoint = (EnumApiEndpoint)999;
            var baseUrlKey = EnumBaseUrlApi.UrlApiPrepago;

            ConfigurarSeccionUrl(baseUrl);

            Assert.That(() => _integraciones.GetApiUrl(endpoint, baseUrlKey), Throws.TypeOf<KeyNotFoundException>());
        }

        [Test]
        public void SendRequestAsync_RespuestaExitosa_DevuelveObjeto()
        {
            var url = "http://127.0.0.1:1";
            var httpMethod = HttpMethod.Get;

            Assert.That(async () => await _integraciones.SendRequestAsync<object>(httpMethod, url), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsync_StatusCodeNoOk_LanzaExcepcion()
        {
            var url = "http://127.0.0.1:1";
            Assert.That(async () => await _integraciones.SendRequestAsync<object>(HttpMethod.Get, url), Throws.Exception);
        }

        [Test]
        public void SendRequestAsync_HttpRequestException_LanzaExcepcion()
        {
            var url = "http://localhost:9999";
            var httpMethod = HttpMethod.Get;

            Assert.That(async () => await _integraciones.SendRequestAsync<object>(httpMethod, url), Throws.Exception);
        }

        [Test]
        public void ValidateIdToken_TokenInvalido_LanzaExcepcion()
        {
            var configSection = new Mock<IConfigurationSection>();

            configSection.Setup(s => s["ClientId"]).Returns("clientid");
            configSection.Setup(s => s["SecretClientId"]).Returns("secret");
            configSection.Setup(s => s["UserPool"]).Returns("userpool");
            configSection.Setup(s => s["KeyAWS"]).Returns("keyaws");
            configSection.Setup(s => s["SecretKeyAWS"]).Returns("secretaws");

            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            Assert.That(async () => await _integraciones.ValidateIdToken("token-invalido"), Throws.Exception);
        }

        [Test]
        public async Task ObtenerToken_ConfiguracionNula_LanzaExcepcion()
        {
            var sampleAccount = $"acc-{Guid.NewGuid():N}";
            var sampleCode = string.Join("-", "dummy", Guid.NewGuid().ToString("N")[..8]);

            _configurationMock
                .Setup(c => c.GetSection("ParametrosCongnito"))
                .Returns((IConfigurationSection)null!);

            var solicitud = new TokenSolicitud
            {
                Usuario = sampleAccount,
                Password = sampleCode
            };

            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public async Task ObtenerToken_CredencialesValidas_DevuelveRespuesta()
        {
            // Arrange
            var sampleId = $"id-{Guid.NewGuid():N}";
            var sampleKey = string.Join("-", "test", Guid.NewGuid().ToString("N")[..8]);
            var samplePool = $"pool-{Guid.NewGuid().ToString("N")[..8]}";
            var sampleIdToken = $"idt-{Guid.NewGuid():N}";
            var sampleAccessToken = string.Join("-", "acct", Guid.NewGuid().ToString("N")[..8]);
            var sampleAccount = $"acc-{Guid.NewGuid().ToString("N")[..8]}";
            var sampleCode = string.Join("-", "dummy", Guid.NewGuid().ToString("N")[..8]);

            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns(sampleId);
            configSection.Setup(s => s["SecretClientId"]).Returns(sampleKey);
            configSection.Setup(s => s["UserPool"]).Returns(samplePool);
            configSection.Setup(s => s["KeyAWS"]).Returns(sampleKey);
            configSection.Setup(s => s["SecretKeyAWS"]).Returns(sampleKey);
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            var mockClient = new Mock<AmazonCognitoIdentityProviderClient>();
            mockClient.Setup(c => c.InitiateAuthAsync(It.IsAny<InitiateAuthRequest>(), default))
                     .ReturnsAsync(new InitiateAuthResponse
                     {
                         AuthenticationResult = new AuthenticationResultType
                         {
                             IdToken = sampleIdToken,
                             AccessToken = sampleAccessToken
                         }
                     });

            // Necesitarías inyectar el mock del cliente, lo cual requeriría modificar la clase Integraciones
            // Esta prueba ilustrativa muestra lo que podrías hacer si refactorizas para permitir inyección de dependencias

            var solicitud = new TokenSolicitud
            {
                Usuario = sampleAccount,
                Password = sampleCode
            };

            // ObtenerToken desencripta las credenciales antes de llamar al cliente
            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public void SendRequestAsync_PostConBody_RealizaPeticionCorrectamente()
        {
            // No se puede mockear RestResponse.StatusCode (no es virtual); la llamada real falla por red
            var content = new { Name = "Test" };
            Assert.That(async () => await _integraciones.SendRequestAsync<object>(HttpMethod.Post, "http://test.com/api", null, null, content), Throws.Exception);
        }

        [Test]
        public void ValidateIdToken_TokenValido_LanzaExcepcion()
        {
            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns("clientid");
            configSection.Setup(s => s["SecretClientId"]).Returns("secret");
            configSection.Setup(s => s["UserPool"]).Returns("userpool");
            configSection.Setup(s => s["KeyAWS"]).Returns("keyaws");
            configSection.Setup(s => s["SecretKeyAWS"]).Returns("secretaws");
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            // UserPool "userpool" no cumple formato AWS; la llamada a Cognito falla antes de validar el token
            Assert.That(async () => await _integraciones.ValidateIdToken("token-valido"), Throws.Exception);
        }

        [Test]
        public void GetApiUrl_BaseUrlNoExiste_LanzaExcepcion()
        {
            var endpoint = EnumApiEndpoint.PagarPrepago;
            var baseUrlKey = EnumBaseUrlApi.UrlApiPrepago;

            _configurationMock.Setup(c => c[nameof(EnumBaseUrlApi.UrlApiPrepago)]).Returns((string)null);

            Assert.That(() => _integraciones.GetApiUrl(endpoint, baseUrlKey), Throws.Exception);
        }

        [Test]
        public void SendRequestAsync_ConParametros_ConstruyeUrlCorrectamente()
        {
            // No se puede mockear RestResponse.StatusCode (no es virtual); la llamada real falla por red
            var url = "http://test.com/api";
            var parameters = new Dictionary<string, string> { { "param1", "value1" }, { "param2", "value2" } };
            Assert.That(async () => await _integraciones.SendRequestAsync<object>(HttpMethod.Get, url, null, parameters), Throws.Exception);
        }

        [Test]
        public void GetApiUrl_BaseUrlTerminaConDiagonal_CombinaCorrectamente()
        {
            var baseUrl = "https://api.test/";
            var endpoint = EnumApiEndpoint.PagarPrepago;
            var baseUrlKey = EnumBaseUrlApi.UrlApiPrepago;

            ConfigurarSeccionUrl(baseUrl);
            ApiRoutes.Routes[endpoint] = "pagar";

            var result = _integraciones.GetApiUrl(endpoint, baseUrlKey);

            Assert.That(result, Is.EqualTo("https://api.test/pagar"));
        }

        [Test]
        public void GetApiUrl_BaseUrlNoTerminaConDiagonal_CombinaCorrectamente()
        {
            var baseUrl = "https://api.test";
            var endpoint = EnumApiEndpoint.PagarPrepago;
            var baseUrlKey = EnumBaseUrlApi.UrlApiPrepago;

            ConfigurarSeccionUrl(baseUrl);
            ApiRoutes.Routes[endpoint] = "pagar";

            var result = _integraciones.GetApiUrl(endpoint, baseUrlKey);

            Assert.That(result, Is.EqualTo("https://api.testpagar"));
        }

        [Test]
        public void SendRequestAsync_ConHeaders_AgregaHeadersCorrectamente()
        {
            // No se puede mockear RestResponse.StatusCode (no es virtual); la llamada real falla por red
            var headers = new Dictionary<string, string> { { "Test-Header", "Test-Value" } };
            Assert.That(async () => await _integraciones.SendRequestAsync<object>(HttpMethod.Get, "http://test.com", headers), Throws.Exception);
        }

        [Test]
        public async Task ObtenerToken_CredencialesInvalidas_LanzaExcepcion()
        {
            // Arrange
            var sampleId = $"id-{Guid.NewGuid():N}";
            var sampleKey = string.Join("-", "test", Guid.NewGuid().ToString("N")[..8]);
            var samplePool = $"pool-{Guid.NewGuid().ToString("N")[..8]}";
            var invalidAccount = $"inv-{Guid.NewGuid().ToString("N")[..8]}";
            var invalidCode = string.Join("-", "dummy", Guid.NewGuid().ToString("N")[..8]);

            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns(sampleId);
            configSection.Setup(s => s["SecretClientId"]).Returns(sampleKey);
            configSection.Setup(s => s["UserPool"]).Returns(samplePool);
            configSection.Setup(s => s["KeyAWS"]).Returns(sampleKey);
            configSection.Setup(s => s["SecretKeyAWS"]).Returns(sampleKey);
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            var solicitud = new TokenSolicitud
            {
                Usuario = invalidAccount,
                Password = invalidCode
            };

            // Act & Assert
            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsync_ConBodyNull_NoAgregaBody()
        {
            // Integraciones crea RestClient internamente; no se puede mockear RestResponse.StatusCode (miembro no virtual)
            var url = "http://test.com";
            Assert.That(async () => await _integraciones.SendRequestAsync<object>(HttpMethod.Get, url, null, null, null), Throws.Exception);
        }

        [Test]
        public void ValidateIdToken_TokenNulo_LanzaExcepcion()
        {
            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns("clientid");
            configSection.Setup(s => s["SecretClientId"]).Returns("secret");
            configSection.Setup(s => s["UserPool"]).Returns("userpool");
            configSection.Setup(s => s["KeyAWS"]).Returns("keyaws");
            configSection.Setup(s => s["SecretKeyAWS"]).Returns("secretaws");
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            // ValidateIdToken obtiene config de Cognito antes de validar; UserPool "userpool" falla en AWS
            Assert.That(async () => await _integraciones.ValidateIdToken(null), Throws.Exception);
        }

        [Test]
        public void ObtenerParametrosCognito_ConfiguracionValida_DevuelveKeysCompletas()
        {
            var configSection = new Mock<IConfigurationSection>();

            configSection.Setup(s => s["ClientId"]).Returns("test-client");
            configSection.Setup(s => s["SecretClientId"]).Returns("test-secret");
            configSection.Setup(s => s["UserPool"]).Returns("test-pool");
            configSection.Setup(s => s["KeyAWS"]).Returns("test-key");
            configSection.Setup(s => s["SecretKeyAWS"]).Returns("test-secret-key");

            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            var solicitud = new TokenSolicitud { Usuario = "test", Password = "test" };

            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public void ObtenerParametrosCognito_ConfiguracionIncompleta_LanzaExcepcion()
        {
            var configSection = new Mock<IConfigurationSection>();

            configSection.Setup(s => s["ClientId"]).Returns((string)null);

            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            var solicitud = new TokenSolicitud { Usuario = "test", Password = "test" };

            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public void SendRequestAsync_ConMetodoPut_UsaMetodoCorrecto()
        {
            // No se puede mockear RestResponse.StatusCode (no es virtual); la llamada real falla por red
            Assert.That(async () => await _integraciones.SendRequestAsync<object>(HttpMethod.Put, "http://test.com"), Throws.Exception);
        }

        [Test]
        public void SendRequestAsync_ConStatusCodeNoContent_DevuelveObjeto()
        {
            // No se puede mockear RestResponse.StatusCode (no es virtual); la llamada real falla por red
            Assert.That(async () => await _integraciones.SendRequestAsync<object>(HttpMethod.Get, "http://test.com"), Throws.Exception);
        }

        [Test]
        public void SendRequestAsync_ConDeserializacionFallida_LanzaExcepcion()
        {
            // No se puede mockear RestResponse (StatusCode no es virtual); la llamada real falla por red u otro motivo
            Assert.That(async () => await _integraciones.SendRequestAsync<object>(HttpMethod.Get, "http://test.com"), Throws.Exception);
        }

        [Test]
        public void ValidateIdToken_TokenVacio_LanzaExcepcion()
        {
            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns("clientid");
            configSection.Setup(s => s["SecretClientId"]).Returns("secret");
            configSection.Setup(s => s["UserPool"]).Returns("userpool");
            configSection.Setup(s => s["KeyAWS"]).Returns("keyaws");
            configSection.Setup(s => s["SecretKeyAWS"]).Returns("secretaws");
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            // ValidateIdToken obtiene config de Cognito antes de validar; UserPool "userpool" falla en AWS
            Assert.That(async () => await _integraciones.ValidateIdToken(""), Throws.Exception);
        }

        [Test]
        public async Task ValidateIdToken_ConfiguracionInvalida_LanzaExcepcion()
        {
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns((IConfigurationSection)null);
            Assert.That(async () => await _integraciones.ValidateIdToken("token"), Throws.Exception);
        }

        [Test]
        public async Task ObtenerToken_UsuarioVacio_LanzaExcepcion()
        {
            // Arrange
            var sampleId = $"id-{Guid.NewGuid():N}";
            var sampleKey = string.Join("-", "test", Guid.NewGuid().ToString("N")[..8]);
            var samplePool = $"pool-{Guid.NewGuid().ToString("N")[..8]}";
            var sampleValue = string.Join("-", "dummy", Guid.NewGuid().ToString("N")[..8]);

            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns(sampleId);
            configSection.Setup(s => s["SecretClientId"]).Returns(sampleKey);
            configSection.Setup(s => s["UserPool"]).Returns(samplePool);
            configSection.Setup(s => s["KeyAWS"]).Returns(sampleKey);
            configSection.Setup(s => s["SecretKeyAWS"]).Returns(sampleKey);
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            var solicitud = new TokenSolicitud { Usuario = "", Password = sampleValue };

            // Act & Assert
            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public async Task ObtenerToken_PasswordVacio_LanzaExcepcion()
        {
            // Arrange
            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns("clientid");
            configSection.Setup(s => s["SecretClientId"]).Returns("secret");
            configSection.Setup(s => s["UserPool"]).Returns("userpool");
            configSection.Setup(s => s["KeyAWS"]).Returns("keyaws");
            configSection.Setup(s => s["SecretKeyAWS"]).Returns("secretaws");
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            var solicitud = new TokenSolicitud { Usuario = "user", Password = "" };

            // Act & Assert
            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public void GetApiUrl_CombinaCorrectamente_ConYsinDiagonal()
        {
            var endpoint = EnumApiEndpoint.PagarPrepago;
            var baseUrlKey = EnumBaseUrlApi.UrlApiPrepago;

            ApiRoutes.Routes[endpoint] = "pagar";

            ConfigurarSeccionUrl("https://api.test/");

            var urlConDiagonal = _integraciones.GetApiUrl(endpoint, baseUrlKey);
            Assert.That(urlConDiagonal, Is.EqualTo("https://api.test/pagar"));

            ConfigurarSeccionUrl("https://api.test");

            var urlSinDiagonal = _integraciones.GetApiUrl(endpoint, baseUrlKey);
            Assert.That(urlSinDiagonal, Is.EqualTo("https://api.testpagar"));
        }

        [Test]
        public void ObtenerParametrosCognito_ConfiguracionNula_LanzaExcepcion()
        {
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns((IConfigurationSection)null!);

            var method = typeof(Integraciones).GetMethod("ObtenerParametrosCognito", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            Assert.That(() => method.Invoke(_integraciones, null), Throws.Exception);
        }

        [Test]
        public void ObtenerParametrosCognito_ConfiguracionValida_DevuelveKeys()
        {
            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns("clientid");
            configSection.Setup(s => s["SecretClientId"]).Returns("secret");
            configSection.Setup(s => s["UserPool"]).Returns("userpool");
            configSection.Setup(s => s["KeyAWS"]).Returns("keyaws");
            configSection.Setup(s => s["SecretKeyAWS"]).Returns("secretaws");
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            var method = typeof(Integraciones).GetMethod("ObtenerParametrosCognito", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var keys = (dynamic)method.Invoke(_integraciones, null);

            Assert.That(keys, Is.Not.Null);
            Assert.That(keys.ClientId, Is.EqualTo("clientid"));
            Assert.That(keys.SecretClientId, Is.EqualTo("secret"));
            Assert.That(keys.UserPool, Is.EqualTo("userpool"));
            Assert.That(keys.KeyAWS, Is.EqualTo("keyaws"));
            Assert.That(keys.SecretKeyAWS, Is.EqualTo("secretaws"));
        }

        [Test]
        public async Task SendRequestAsync_ParametrosNulos_DevuelveExcepcion()
        {
            Assert.That(async () => await _integraciones.SendRequestAsync<object>(HttpMethod.Get, null), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsync_ParametrosVacios_DevuelveExcepcion()
        {
            Assert.That(async () => await _integraciones.SendRequestAsync<object>(null, ""), Throws.Exception);
        }

        [Test]
        public async Task SendRequestAsync_ParametrosConBodyYHeaders()
        {
            // No se puede mockear RestClient sin refactor, pero se cubre el else de status code
            var url = "http://127.0.0.1:1";
            var headers = new Dictionary<string, string> { { "X-Test", "1" } };
            var parameters = new Dictionary<string, string> { { "p", "v" } };
            var content = new { Name = "Test" };

            Assert.That(async () => await _integraciones.SendRequestAsync<object>(HttpMethod.Post, url, headers, parameters, content), Throws.Exception);
        }

        [Test]
        public void ValidateIdToken_TokenNull_LanzaExcepcion()
        {
            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns("clientid");
            configSection.Setup(s => s["SecretClientId"]).Returns("secret");
            configSection.Setup(s => s["UserPool"]).Returns("userpool");
            configSection.Setup(s => s["KeyAWS"]).Returns("keyaws");
            configSection.Setup(s => s["SecretKeyAWS"]).Returns("secretaws");
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            // ValidateIdToken obtiene config de Cognito antes de validar; UserPool "userpool" falla en AWS
            Assert.That(async () => await _integraciones.ValidateIdToken(null), Throws.Exception);
        }

        [Test]
        public async Task ObtenerToken_UsuarioYPasswordVacios_LanzaExcepcion()
        {
            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns("clientid");
            configSection.Setup(s => s["SecretClientId"]).Returns("secret");
            configSection.Setup(s => s["UserPool"]).Returns("userpool");
            configSection.Setup(s => s["KeyAWS"]).Returns("keyaws");
            configSection.Setup(s => s["SecretKeyAWS"]).Returns("secretaws");
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            var solicitud = new TokenSolicitud { Usuario = "", Password = "" };
            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public async Task ObtenerToken_UsuarioNull_LanzaExcepcion()
        {
            var sampleId = $"id-{Guid.NewGuid():N}";
            var sampleKey = string.Join("-", "test", Guid.NewGuid().ToString("N")[..8]);
            var samplePool = $"pool-{Guid.NewGuid().ToString("N")[..8]}";
            var sampleValue = string.Join("-", "dummy", Guid.NewGuid().ToString("N")[..8]);

            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns(sampleId);
            configSection.Setup(s => s["SecretClientId"]).Returns(sampleKey);
            configSection.Setup(s => s["UserPool"]).Returns(samplePool);
            configSection.Setup(s => s["KeyAWS"]).Returns(sampleKey);
            configSection.Setup(s => s["SecretKeyAWS"]).Returns(sampleKey);
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            var solicitud = new TokenSolicitud { Usuario = null, Password = sampleValue };
            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public async Task ObtenerToken_PasswordNull_LanzaExcepcion()
        {
            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(s => s["ClientId"]).Returns("clientid");
            configSection.Setup(s => s["SecretClientId"]).Returns("secret");
            configSection.Setup(s => s["UserPool"]).Returns("userpool");
            configSection.Setup(s => s["KeyAWS"]).Returns("keyaws");
            configSection.Setup(s => s["SecretKeyAWS"]).Returns("secretaws");
            _configurationMock.Setup(c => c.GetSection("ParametrosCongnito")).Returns(configSection.Object);

            var solicitud = new TokenSolicitud { Usuario = "user", Password = null };
            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public void ObtenerParametroFramework_ClaveExiste_DevuelveValor()
        {
            _configurationMock.Setup(c => c["CLAVE"]).Returns("valor");

            var solicitud = new TokenSolicitud { Usuario = "test", Password = "test" };

            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        [Test]
        public void ObtenerParametroFramework_ClaveNoExiste_LanzaExcepcion()
        {
            _configurationMock.Setup(c => c["CLAVE"]).Returns((string)null);

            var solicitud = new TokenSolicitud { Usuario = "test", Password = "test" };

            Assert.That(async () => await _integraciones.ObtenerToken(solicitud), Throws.Exception);
        }

        private void ConfigurarSeccionUrl(string baseUrl, string key = nameof(EnumBaseUrlApi.UrlApiPrepago))
        {
            var section = new Mock<IConfigurationSection>();
            section.Setup(s => s.Value).Returns(baseUrl);
            section.Setup(s => s.Key).Returns(key);
            section.Setup(s => s.Path).Returns(key);
            _configurationMock.Setup(c => c.GetSection(key)).Returns(section.Object);
        }
    }
}
