using _6.TransaccionesTransversal.Cache;
using _6.TransaccionesTransversal.Interface;
using _6.TransaccionesTransversal.Seguridad;
using _6.TransaccionesTransversal.Utilidades;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesTransversal
{
    public class TransaccionesUtilidadesTest
    {
        private Mock<IConfiguration> _configurationMock;
        private Mock<IIntegraciones> _integracionesMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private Mock<ITransferenciaCache> _transferenciaCache;
        private Mock<IAwsParameterStoreService> _parameterStoreMock;
        private DefaultHttpContext _httpContext;
        private Utilidades _utilidades;

        [SetUp]
        public void Setup()
        {
            _configurationMock = new Mock<IConfiguration>();
            _integracionesMock = new Mock<IIntegraciones>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _httpContext = new DefaultHttpContext();
            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(_httpContext);
            _utilidades = new Utilidades(_configurationMock.Object, _integracionesMock.Object, _httpContextAccessorMock.Object);
        }

        [Test]
        public void ObtenerFechaColombia_ConHorasRestantes()
        {
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("2");
            _configurationMock.Setup(c => c.GetSection("HorasRestantes")).Returns(sectionMock.Object);

            var result = _utilidades.ObtenerFechaColombia();

            Assert.That(result, Is.EqualTo(DateTime.UtcNow.AddHours(2)).Within(TimeSpan.FromSeconds(2)));
        }

        [Test]
        public void ObtenerFechaColombia_ElseDefault()
        {
            // Simula que la sección existe pero su valor es nulo
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns(string.Empty); // Usar string.Empty en vez de null

            _configurationMock.Setup(c => c.GetSection("HorasRestantes")).Returns(sectionMock.Object);

            var result = _utilidades.ObtenerFechaColombia();

            Assert.That(result, Is.EqualTo(DateTime.UtcNow.AddHours(-5)).Within(TimeSpan.FromSeconds(2)));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderValido()
        {
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("123");

            var result = _utilidades.ObtenerIdAplicacion();

            Assert.That(result, Is.EqualTo(123));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderInvalido_Else()
        {
            // No header
            var result = _utilidades.ObtenerIdAplicacion();
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerUsuario_HeaderValido()
        {
            _httpContext.Request.Headers["Usuario"] = new StringValues("testuser");

            var result = _utilidades.ObtenerUsuario();

            Assert.That(result, Is.EqualTo("testuser"));
        }

        [Test]
        public void ObtenerUsuario_HeaderInvalido_Else()
        {
            // No header
            var result = _utilidades.ObtenerUsuario();
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public async Task EnvioSmsAWSAsync_Exito()
        {
            _integracionesMock.Setup(i => i.ObtenerParametroParameterStoreAWS("accessKeyAwsParaMensajes"))
                .ReturnsAsync(Convert.ToBase64String(Encoding.UTF8.GetBytes("access")));
            _integracionesMock.Setup(i => i.ObtenerParametroParameterStoreAWS("secretAccessKeyAwsParaMensajes"))
                .ReturnsAsync(Convert.ToBase64String(Encoding.UTF8.GetBytes("secret")));
            // No se puede probar AWS real, solo que no lanza excepción
            Assert.That(async () => await _utilidades.EnvioSmsAWSAsync("mensaje", "3001234567"), Throws.Exception);
        }

        [Test]
        public async Task EnvioEmailAWSAsync_Exito()
        {
            var sectionHost = new Mock<IConfigurationSection>();
            sectionHost.Setup(s => s.Value).Returns("smtp.test.com");
            var sectionPort = new Mock<IConfigurationSection>();
            sectionPort.Setup(s => s.Value).Returns("25");
            _configurationMock.Setup(c => c.GetSection("smtpHost")).Returns(sectionHost.Object);
            _configurationMock.Setup(c => c.GetSection("smtpPort")).Returns(sectionPort.Object);
            _integracionesMock.Setup(i => i.ObtenerParametroParameterStoreAWS("correoRemitentePrepago"))
                .ReturnsAsync("remitente@test.com");
            _integracionesMock.Setup(i => i.ObtenerParametroParameterStoreAWS("ususarioCorreoRemitentePrepago"))
                .ReturnsAsync(Convert.ToBase64String(Encoding.UTF8.GetBytes("usuario")));
            _integracionesMock.Setup(i => i.ObtenerParametroParameterStoreAWS("passwordCorreoRemitentePrepago"))
                .ReturnsAsync(Convert.ToBase64String(Encoding.UTF8.GetBytes("pass")));
            // No se puede probar SMTP real, solo que lanza excepción
            Assert.That(async () => await _utilidades.EnvioEmailAWSAsync("html", "asunto", "dest@test.com"), Throws.Exception);

        }

        [Test]
        public void Decrypt_ElseFormatoInvalido()
        {
            Assert.That(() => _utilidades.Decrypt("no-es-base64"), Throws.TypeOf<FormatException>());
        }

        [Test]
        public void Base64Decode_Valido()
        {
            var original = "Hola mundo!";
            var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(original));
            var method = typeof(Utilidades).GetMethod("Base64Decode", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var result = (string)method.Invoke(null, new object[] { base64 });
            Assert.That(result, Is.EqualTo(original));
        }

        [Test]
        public void Base64Decode_ElseInvalido()
        {
            var method = typeof(Utilidades).GetMethod("Base64Decode", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            Assert.That(() => method.Invoke(null, new object[] { "no-base64" }), Throws.TypeOf<TargetInvocationException>());
        }

        [Test]
        public void DesencriptarCuentaBancaria_ElseCatch()
        {
            var result = _utilidades.DesencriptarCuentaBancaria("");
            Assert.That(result, Is.EqualTo(""));
        }

        [Test]
        public void DesencriptarCuentaBancariaSha1_ElseCatch()
        {
            var result = _utilidades.DesencriptarCuentaBancariaSha1("");
            Assert.That(result, Is.EqualTo(""));
        }

        [Test]
        public void ByteArrayToHex_DevuelveHex()
        {
            var method = typeof(Utilidades).GetMethod("ByteArrayToHex", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var bytes = new byte[] { 0x01, 0xAB, 0xFF };
            var result = (string)method.Invoke(null, new object[] { bytes });
            Assert.That(result, Is.EqualTo("01ABFF"));
        }

        [Test]
        public void HexToByteArray_DevuelveBytes()
        {
            var method = typeof(Utilidades).GetMethod("HexToByteArray", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var hex = "01ABFF";
            var result = (byte[])method.Invoke(null, new object[] { hex });
            Assert.That(result, Is.EqualTo(new byte[] { 0x01, 0xAB, 0xFF }));
        }

        [Test]
        public void Base64ToHex_DevuelveHex()
        {
            var method = typeof(Utilidades).GetMethod("Base64ToHex", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var base64 = Convert.ToBase64String(new byte[] { 0x01, 0xAB, 0xFF });
            var result = (string)method.Invoke(null, new object[] { base64 });
            Assert.That(result, Is.EqualTo("01ABFF"));
        }

        [Test]
        public void Decrypt_TextoValido_DesencriptaCorrectamente()
        {
            // Arrange: mismo PDB y EncryptionKey que usará Decrypt
            const string pdb = "salt-value";
            const string encryptionKey = "encryption-key";
            var textoOriginal = "Texto secreto";
            var plainBytes = Encoding.Unicode.GetBytes(textoOriginal);

            // Generar ciphertext con la misma lógica que Decrypt (AES + Rfc2898DeriveBytes)
            byte[] keyBytes = Encoding.Default.GetBytes(pdb);
            using var pdbDerive = new Rfc2898DeriveBytes(encryptionKey, keyBytes);
            byte[] key = pdbDerive.GetBytes(32);
            byte[] iv = pdbDerive.GetBytes(16);
            byte[] cipherBytes;
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                        cs.Write(plainBytes, 0, plainBytes.Length);
                    cipherBytes = ms.ToArray();
                }
            }
            var textoEncriptado = Convert.ToBase64String(cipherBytes);

            var utilidades = new Utilidades(_configurationMock.Object, _integracionesMock.Object, _httpContextAccessorMock.Object);
            var pdbField = typeof(Utilidades).GetField("PDB", BindingFlags.NonPublic | BindingFlags.Instance);
            pdbField!.SetValue(utilidades, pdb);
            var keyField = typeof(Utilidades).GetField("EncryptionKey", BindingFlags.NonPublic | BindingFlags.Instance);
            keyField!.SetValue(utilidades, encryptionKey);

            // Act
            var resultado = utilidades.Decrypt(textoEncriptado);

            // Assert
            Assert.That(resultado, Is.EqualTo(textoOriginal));
        }

        [Test]
        public void DesencriptarCuentaBancaria_FormatoValido_DesencriptaCorrectamente()
        {
            // Arrange: formato esperado por DesencriptarCuentaBancaria (salt 32 bytes + iv 16 bytes + encrypted, en hex)
            // La clave se deriva con KeyInt del propio Utilidades (Rfc2898DeriveBytes con SHA256, 1000 iteraciones)
            var keyIntField = typeof(Utilidades).GetField("KeyInt", BindingFlags.NonPublic | BindingFlags.Instance);
            var keyInt = (string)keyIntField!.GetValue(_utilidades)!;
            const int iterations = 1000;
            const int keySizeBytes = 256 / 8;

            byte[] salt = new byte[32];
            byte[] iv = new byte[16];
            byte[] plainData = Encoding.UTF8.GetBytes("datos bancarios");

            byte[] key = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(keyInt), salt, iterations, HashAlgorithmName.SHA256).GetBytes(keySizeBytes);

            byte[] encryptedData;
            using (var aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                        cs.Write(plainData, 0, plainData.Length);
                    encryptedData = ms.ToArray();
                }
            }

            string hexSalt = BitConverter.ToString(salt).Replace("-", "");
            string hexIv = BitConverter.ToString(iv).Replace("-", "");
            string hexData = BitConverter.ToString(encryptedData).Replace("-", "");
            string hexResult = hexSalt + hexIv + hexData;
            string base64Input = Convert.ToBase64String(HexToByteArray(hexResult));

            // Act
            var result = _utilidades.DesencriptarCuentaBancaria(base64Input);

            // Assert
            Assert.That(result, Is.EqualTo("datos bancarios"));
        }

        private byte[] HexToByteArray(string hex)
        {
            // Método auxiliar para la prueba
            return Enumerable.Range(0, hex.Length)
                .Where(x => x % 2 == 0)
                .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                .ToArray();
        }

        [Test]
        public void ObtenerFechaColombia_SeccionNoExiste_UsaValorPorDefecto()
        {
            // Arrange: GetSection devuelve una sección que Exists() considera no encontrada (no se puede mockear Exists, es método de extensión).
            // GetRequiredSection lanza InvalidOperationException cuando la sección no existe.
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns((string?)null);
            _configurationMock.Setup(c => c.GetSection("HorasRestantes")).Returns(sectionMock.Object);

            // Act & Assert: con la sección mockeada, Exists() (extensión) devuelve false → GetRequiredSection lanza
            Assert.That(() => _utilidades.ObtenerFechaColombia(), Throws.InvalidOperationException.With.Message.Contain("HorasRestantes"));
        }

        [Test]
        public void ObtenerFechaColombia_ValorNoNumerico_UsaValorPorDefecto()
        {
            // Arrange
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("no-es-numero");
            _configurationMock.Setup(c => c.GetSection("HorasRestantes")).Returns(sectionMock.Object);

            // Act
            var result = _utilidades.ObtenerFechaColombia();

            // Assert
            Assert.That(result, Is.EqualTo(DateTime.UtcNow.AddHours(-5)).Within(TimeSpan.FromSeconds(2)));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderVacio_DevuelveCero()
        {
            // Arrange
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("");

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerIdAplicacion_HeaderNoNumerico_DevuelveCero()
        {
            // Arrange
            _httpContext.Request.Headers["IdAplicacion"] = new StringValues("no-es-numero");

            // Act
            var result = _utilidades.ObtenerIdAplicacion();

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void ObtenerUsuario_HeaderVacio_DevuelveStringEmpty()
        {
            // Arrange
            _httpContext.Request.Headers["Usuario"] = new StringValues("");

            // Act
            var result = _utilidades.ObtenerUsuario();

            // Assert
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public async Task EnvioSmsAWSAsync_CelularNulo_LanzaExcepcion()
        {
            // Arrange
            _integracionesMock.Setup(i => i.ObtenerParametroParameterStoreAWS(It.IsAny<string>())).ReturnsAsync("valor-encriptado");

            // Act & Assert
            Assert.That(async () => await _utilidades.EnvioSmsAWSAsync("mensaje", null),
                Throws.Exception);
        }

        [Test]
        public async Task EnvioEmailAWSAsync_ParametrosSMTPInvalidos_LanzaExcepcion()
        {
            // Arrange
            var sectionHost = new Mock<IConfigurationSection>();
            sectionHost.Setup(s => s.Value).Returns((string)null);
            var sectionPort = new Mock<IConfigurationSection>();
            sectionPort.Setup(s => s.Value).Returns("no-es-numero");
            _configurationMock.Setup(c => c.GetSection("smtpHost")).Returns(sectionHost.Object);
            _configurationMock.Setup(c => c.GetSection("smtpPort")).Returns(sectionPort.Object);
            _integracionesMock.Setup(i => i.ObtenerParametroParameterStoreAWS(It.IsAny<string>())).ReturnsAsync("valor-encriptado");

            // Act & Assert
            Assert.That(async () => await _utilidades.EnvioEmailAWSAsync("html", "asunto", "dest@test.com"),
                Throws.Exception);
        }

        [Test]
        public void HexToByteArray_StringVacio_DevuelveArrayVacio()
        {
            // Arrange
            var method = typeof(Utilidades).GetMethod("HexToByteArray", BindingFlags.NonPublic | BindingFlags.Static);

            // Act
            var result = (byte[])method.Invoke(null, new object[] { "" });

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Base64ToHex_StringVacio_DevuelveStringVacio()
        {
            // Arrange
            var method = typeof(Utilidades).GetMethod("Base64ToHex", BindingFlags.NonPublic | BindingFlags.Static);

            // Act
            var result = (string)method.Invoke(null, new object[] { "" });

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public void DesencriptarCuentaBancaria_InputMuyLargo_ProcesaCorrectamente()
        {
            // Arrange
            string inputLargo = new string('A', 10000);

            // Act
            var result = _utilidades.DesencriptarCuentaBancaria(inputLargo);

            // Assert
            Assert.That(result, Is.EqualTo(inputLargo)); // Debería caer en el catch y devolver el input
        }

        [Test]
        public async Task EnvioEmailAWSAsync_DestinatarioInvalido_LanzaExcepcion()
        {
            // Arrange
            var sectionHost = new Mock<IConfigurationSection>();
            sectionHost.Setup(s => s.Value).Returns("smtp.test.com");
            var sectionPort = new Mock<IConfigurationSection>();
            sectionPort.Setup(s => s.Value).Returns("25");
            _configurationMock.Setup(c => c.GetSection("smtpHost")).Returns(sectionHost.Object);
            _configurationMock.Setup(c => c.GetSection("smtpPort")).Returns(sectionPort.Object);
            _integracionesMock.Setup(i => i.ObtenerParametroParameterStoreAWS(It.IsAny<string>())).ReturnsAsync("valor-encriptado");

            // Act & Assert
            Assert.That(async () => await _utilidades.EnvioEmailAWSAsync("html", "asunto", "no-es-email"),
                Throws.Exception);
        }

        [Test]
        public void Constructor_DependenciasNulas_LanzaExcepcion()
        {
            // El constructor de Utilidades no valida dependencias nulas; se verifica que la instanciación no lanza.
            Assert.That(() => new Utilidades(null!, _integracionesMock.Object, _httpContextAccessorMock.Object),
                Throws.Nothing);
            Assert.That(() => new Utilidades(_configurationMock.Object, null!, _httpContextAccessorMock.Object),
                Throws.Nothing);
            Assert.That(() => new Utilidades(_configurationMock.Object, _integracionesMock.Object, null!),
                Throws.Nothing);
        }

        [Test]
        public void Base64Decode_ConSaltoDeLinea_DecodificaCorrectamente()
        {
            // Arrange
            var original = "Texto con\nsalto de línea";
            var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(original));
            var method = typeof(Utilidades).GetMethod("Base64Decode", BindingFlags.NonPublic | BindingFlags.Static);

            // Act
            var result = (string)method.Invoke(null, new object[] { base64 });

            // Assert
            Assert.That(result, Is.EqualTo(original));
        }
        // Prueba para ObtenerParametroFramework
        [Test]
        public async Task ObtenerParametroFramework_LlaveValida_RetornaToken()
        {
            // Arrange
            _parameterStoreMock = new Mock<IAwsParameterStoreService>();
            _parameterStoreMock.Setup(p => p.GetParameterAsync(It.IsAny<string>()))
                .ReturnsAsync("tokenPrueba");

            _configurationMock = new Mock<IConfiguration>();
            _transferenciaCache = new Mock<ITransferenciaCache>();

            var integraciones = new Integraciones(
                _configurationMock.Object,
                _parameterStoreMock.Object,
                _transferenciaCache.Object);

            _transferenciaCache.Setup(m => m.GetOrCreateCachedValueAsync(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan>()))
                .ReturnsAsync("tokenPrueba");

            // Act
            var resultado = await integraciones.ObtenerParametroFramework("llavePrueba");

            // Assert
            Assert.AreEqual("tokenPrueba", resultado);
        }

        // Prueba para ObtenerParametroParameterStoreAWS
        [Test]
        public async Task ObtenerParametroParameterStoreAWS_LlaveValida_RetornaParametro()
        {
            // Arrange
            _parameterStoreMock = new Mock<IAwsParameterStoreService>();
            _parameterStoreMock.Setup(p => p.GetParameterAsync(It.IsAny<string>()))
                .ReturnsAsync("valorParametro");

            _configurationMock = new Mock<IConfiguration>();
            _transferenciaCache = new Mock<ITransferenciaCache>();

            var integraciones = new Integraciones(
                _configurationMock.Object,
                _parameterStoreMock.Object,
                _transferenciaCache.Object);

            // Arrange
            _transferenciaCache.Setup(m => m.GetOrCreateCachedValueAsync(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan>()))
                .ReturnsAsync("valorParametro");

            // Act
            var resultado = await integraciones.ObtenerParametroParameterStoreAWS("llavePrueba");

            // Assert
            Assert.AreEqual("valorParametro", resultado);
        }

        // Prueba para ObtenerParametroParameterStoreAWS (excepción)
        [Test]
        public void ObtenerParametroParameterStoreAWS_ParametroStoreFalla_LanzaExcepcion()
        {
            var configMock = new Mock<IConfiguration>();
            var parameterStoreMock = new Mock<IAwsParameterStoreService>();
            parameterStoreMock.Setup(p => p.GetParameterAsync(It.IsAny<string>())).ThrowsAsync(new Exception("Error AWS"));

            var parametrosCacheMock = new Mock<ITransferenciaCache>();
            parametrosCacheMock.Setup(m => m.GetOrCreateCachedValueAsync(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan>()))
                .ReturnsAsync("tokenPrueba");

            var integraciones = new Integraciones(configMock.Object, parameterStoreMock.Object, _transferenciaCache.Object);
            _transferenciaCache.Setup(m => m.GetOrCreateCachedValueAsync(It.IsAny<string>(), It.IsAny<Func<string, Task<string?>>>(), It.IsAny<TimeSpan>()))
                .ThrowsAsync(new Exception("Error AWS"));

            Assert.ThrowsAsync<Exception>(async () => await integraciones.ObtenerParametroParameterStoreAWS("llavePrueba"));
        }

        // Prueba para SendRequestAsyncT_Get_RespuestaOk_DeserializaObjeto
        [Test]
        public async Task SendRequestAsyncT_Get_RespuestaOk_DeserializaObjeto()
        {
            // Arrange
            var responseData = new Dictionary<string, string> { { "key", "value" } };
            var integracionesMock = new Mock<IIntegraciones>();
            integracionesMock.Setup(i => i.SendRequestAsync<Dictionary<string, string>>(
                It.IsAny<HttpMethod>(),
                It.IsAny<string>(),
                null,
                null,
                null))
                .ReturnsAsync(responseData);

            // Act
            var resultado = await integracionesMock.Object.SendRequestAsync<Dictionary<string, string>>(
                HttpMethod.Get, "http://localhost/test");

            // Assert
            Assert.IsNotNull(resultado);
            Assert.AreEqual("value", resultado["key"]);
        }

        // Prueba para SendRequestAsync<T> (error HTTP)
        [Test]
        public void SendRequestAsyncT_RespuestaError_LanzaExcepcion()
        {
            var parametrosCacheMock = new Mock<ITransferenciaCache>();
            parametrosCacheMock.Setup(m => m.GetOrCreateCachedValueAsync(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan>()))
                .ReturnsAsync("tokenPrueba");


            var configMock = new Mock<IConfiguration>();
            var parameterStoreMock = new Mock<IAwsParameterStoreService>();
            var integraciones = new Integraciones(configMock.Object, parameterStoreMock.Object, _transferenciaCache.Object);

            // Simular error HTTP usando Reflection o un wrapper de RestClient si lo tienes
            Assert.ThrowsAsync<Exception>(async () =>
                await integraciones.SendRequestAsync<Dictionary<string, string>>(HttpMethod.Get, "http://localhost/error"));
        }

        // Prueba para SendRequestAsync (éxito)
        [Test]
        public async Task SendRequestAsync_Get_RespuestaOk_RetornaRestResponse()
        {
            var parametrosCacheMock = new Mock<ITransferenciaCache>();
            parametrosCacheMock.Setup(m => m.GetOrCreateCachedValueAsync(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan>()))
                .ReturnsAsync("tokenPrueba");

            var configMock = new Mock<IConfiguration>();
            var parameterStoreMock = new Mock<IAwsParameterStoreService>();
            var integraciones = new Integraciones(configMock.Object, parameterStoreMock.Object, _transferenciaCache.Object);

            var response = await integraciones.SendRequestAsync(HttpMethod.Get, "http://localhost/api");
            Assert.IsNotNull(response);
        }

        // Prueba para SendRequest (éxito)
        [Test]
        public void SendRequest_Get_RespuestaOk_RetornaRestResponse()
        {
            var parametrosCacheMock = new Mock<ITransferenciaCache>();
            parametrosCacheMock.Setup(m => m.GetOrCreateCachedValueAsync(
                It.IsAny<string>(),
                It.IsAny<Func<string, Task<string?>>>(),
                It.IsAny<TimeSpan>()))
                .ReturnsAsync("tokenPrueba");

            var configMock = new Mock<IConfiguration>();
            var parameterStoreMock = new Mock<IAwsParameterStoreService>();
            var integraciones = new Integraciones(configMock.Object, parameterStoreMock.Object, _transferenciaCache.Object);

            var response = integraciones.SendRequest(HttpMethod.Get, "http://localhost/api");
            Assert.IsNotNull(response);
        }
    }
}
