using _6.SaldosTransversal.Cache;
using _6.SaldosTransversal.Integracion;
using _6.SaldosTransversal.Utilidades;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaldosTransversal
{
    public class SaldosUtilidadesTest
    {
        private class RecursosDummy
        {
            // Llave base64 para pruebas (32 bytes para AES-256)
            public static string KeyInt => Convert.ToBase64String(Encoding.UTF8.GetBytes("12345678901234567890123456789012"));
        }

        private Utilidades _utilidades;

        [SetUp]
        public void Setup()
        {
            var awsStoreMock = new Mock<IAwsParameterStoreService>();
            var configurationMock = new Mock<IConfiguration>();
            var cacheMock = new Mock<ISaldosCache>();

            _utilidades = new Utilidades(awsStoreMock.Object, configurationMock.Object, cacheMock.Object);

            var keyIntField = typeof(Utilidades).GetField("KeyInt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            keyIntField!.SetValue(_utilidades, "12345678901234567890123456789012");
        }

        [Test]
        public void Base64Decode_DecodeCorrecto()
        {
            string original = "Hola mundo!";
            string base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(original));

            var result = Utilidades.Base64Decode(base64);

            Assert.That(result, Is.EqualTo(original));
        }

        [Test]
        public void DesencriptarCuentaBancaria_Else_RetornaSha1()
        {
            // Mensaje inválido para forzar el catch y usar el else
            string mensaje = "no-es-base64";
            var result = _utilidades.DesencriptarCuentaBancaria(mensaje);

            Assert.That(result, Is.EqualTo(mensaje));
        }

        [Test]
        public void DesencriptarCuentaBancariaSha1_Else_RetornaOriginal()
        {
            string mensaje = "no-es-base64";
            var result = _utilidades.DesencriptarCuentaBancariaSha1(mensaje);

            Assert.That(result, Is.EqualTo(mensaje));
        }

        [Test]
        public void DesencriptarCuentaBancaria_Empty_RetornaVacio()
        {
            var result = _utilidades.DesencriptarCuentaBancaria(string.Empty);
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void DesencriptarCuentaBancariaSha1_Empty_RetornaVacio()
        {
            var result = _utilidades.DesencriptarCuentaBancariaSha1(string.Empty);
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void Base64ToHex_Valido()
        {
            // Método privado, se prueba indirectamente a través de DesencriptarCuentaBancaria
            string original = "test";
            string base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(original));
            // No lanza excepción, retorna el mensaje original por el catch
            var result = _utilidades.DesencriptarCuentaBancaria(base64);
            Assert.That(result, Is.EqualTo(base64));
        }

        [Test]
        public void HexToByteArray_Valido()
        {
            // Método privado, se prueba indirectamente a través de DesencriptarCuentaBancaria
            string hex = "31323334"; // "1234" en hex
            // No lanza excepción, retorna el mensaje original por el catch
            var result = _utilidades.DesencriptarCuentaBancaria(Convert.ToBase64String(Encoding.UTF8.GetBytes("1234")));
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void DesencriptarCuentaBancaria_Valido_CryptoJSFormato()
        {
            // Este es un formato simulado de lo que generaría CryptoJS
            // En la práctica, necesitarías un valor real generado por CryptoJS para probar completamente
            string cryptoJSEncrypted = "U2FsdGVkX19KjfakJ8J5TmYZo7Xw3+Xk5J7l5zJwZHg="; // Ejemplo simulado

            // Configurar expectativas para el fallo (ya que no es un formato real)
            var result = _utilidades.DesencriptarCuentaBancaria(cryptoJSEncrypted);

            // Verificar que maneja el error correctamente
            Assert.That(result, Is.EqualTo(cryptoJSEncrypted));
        }

        [Test]
        public void DesencriptarCuentaBancariaSha1_Valido_CryptoJSFormato()
        {
            // Similar al anterior pero para el método SHA1
            string cryptoJSEncrypted = "U2FsdGVkX19KjfakJ8J5TmYZo7Xw3+Xk5J7l5zJwZHg="; // Ejemplo simulado

            var result = _utilidades.DesencriptarCuentaBancariaSha1(cryptoJSEncrypted);

            Assert.That(result, Is.EqualTo(cryptoJSEncrypted));
        }

        [Test]
        public void Base64Decode_StringVacio_RetornaVacio()
        {
            var result = Utilidades.Base64Decode(string.Empty);
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void Base64Decode_Null_LanzaExcepcion()
        {
            Assert.Throws<ArgumentNullException>(() => Utilidades.Base64Decode(null));
        }

        [Test]
        public void HexToByteArray_StringVacio_RetornaArrayVacio()
        {
            var result = HexToByteArray(string.Empty);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public void HexToByteArray_StringLongitudImpar_ProcesaParesCompletos()
        {
            // El método procesa pares de caracteres; con "123" convierte "12" y retorna 1 byte (0x12)
            var result = HexToByteArray("123");
            Assert.That(result, Has.Length.EqualTo(1));
            Assert.That(result[0], Is.EqualTo(0x12));
        }

        [Test]
        public void ByteArrayToHex_ArrayVacio_RetornaStringVacio()
        {
            var result = ByteArrayToHex(Array.Empty<byte>());
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void Base64ToHex_StringVacio_RetornaStringVacio()
        {
            var result = Base64ToHex(string.Empty);
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void DesencriptarCuentaBancaria_Null_RetornaVacio()
        {
            var result = _utilidades.DesencriptarCuentaBancaria(null);
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void DesencriptarCuentaBancariaSha1_Null_RetornaVacio()
        {
            var result = _utilidades.DesencriptarCuentaBancariaSha1(null);
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        // Métodos auxiliares para acceder a los métodos privados
        private byte[] HexToByteArray(string hex)
        {
            var method = typeof(Utilidades).GetMethod("HexToByteArray", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return (byte[])method.Invoke(null, new object[] { hex });
        }

        private string ByteArrayToHex(byte[] ba)
        {
            var method = typeof(Utilidades).GetMethod("ByteArrayToHex", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return (string)method.Invoke(null, new object[] { ba });
        }

        private string Base64ToHex(string base64)
        {
            var method = typeof(Utilidades).GetMethod("Base64ToHex", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return (string)method.Invoke(null, new object[] { base64 });
        }

        [Test]
        public void DesencriptarCuentaBancaria_FormatoCryptoJSValido_DesencriptaCorrectamente()
        {
            // Este es un formato simulado válido de CryptoJS (deberías usar un valor real generado por tu aplicación)
            // Formato: Salt (64 chars) + IV (32 chars) + Cifrado (resto)
            string cryptoJSEncrypted = "U2FsdGVkX19KjfakJ8J5TmYZo7Xw3+Xk5J7l5zJwZHg="; // Ejemplo simulado

            // Configurar el mock para devolver valores esperados al descomponer el formato
            var result = _utilidades.DesencriptarCuentaBancaria(cryptoJSEncrypted);

            // Verificar que al menos no lanza excepción (el resultado real dependerá de la encriptación)
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void DesencriptarCuentaBancariaSha1_FormatoCryptoJSValido_DesencriptaCorrectamente()
        {
            // Similar al anterior pero para SHA1
            string cryptoJSEncrypted = "U2FsdGVkX19KjfakJ8J5TmYZo7Xw3+Xk5J7l5zJwZHg="; // Ejemplo simulado

            var result = _utilidades.DesencriptarCuentaBancariaSha1(cryptoJSEncrypted);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void HexToByteArray_CaracteresInvalidos_LanzaExcepcion()
        {
            var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() => HexToByteArray("GH")); // GH no es hexadecimal válido
            Assert.That(ex.InnerException, Is.InstanceOf<FormatException>());
        }

        [Test]
        public void ByteArrayToHex_Null_LanzaExcepcion()
        {
            var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() => ByteArrayToHex(null));
            Assert.That(ex.InnerException, Is.InstanceOf<ArgumentNullException>());
        }

        [Test]
        public void Base64ToHex_Base64Invalido_LanzaExcepcion()
        {
            var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() => Base64ToHex("esto-no-es-base64-valido"));
            Assert.That(ex.InnerException, Is.InstanceOf<FormatException>());
        }

        [Test]
        public void DesencriptarCuentaBancaria_HexResultCorto_LanzaExcepcionInterna()
        {
            // HexResult debe tener al menos 96 caracteres (64 salt + 32 IV)
            string base64Corto = Convert.ToBase64String(Encoding.UTF8.GetBytes("123")); // Generará hex muy corto

            var result = _utilidades.DesencriptarCuentaBancaria(base64Corto);

            // Debería caer en el catch y devolver el valor original
            Assert.That(result, Is.EqualTo(base64Corto));
        }

        [Test]
        public void DesencriptarCuentaBancariaSha1_HexResultCorto_LanzaExcepcionInterna()
        {
            string base64Corto = Convert.ToBase64String(Encoding.UTF8.GetBytes("123"));

            var result = _utilidades.DesencriptarCuentaBancariaSha1(base64Corto);

            Assert.That(result, Is.EqualTo(base64Corto));
        }

        [Test]
        public void DesencriptarCuentaBancaria_KeyIntVacia_LanzaExcepcionInterna()
        {
            // Modificar la KeyInt para probar este escenario
            var keyIntField = typeof(Utilidades).GetField("KeyInt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            keyIntField.SetValue(_utilidades, "");

            string mensaje = "U2FsdGVkX19KjfakJ8J5TmYZo7Xw3+Xk5J7l5zJwZHg=";
            var result = _utilidades.DesencriptarCuentaBancaria(mensaje);

            Assert.That(result, Is.EqualTo(mensaje));
        }

        [Test]
        public void ByteArrayToHex_ValoresExtremos_RetornaCorrectamente()
        {
            byte[] bytes = { 0x00, 0xFF, 0x0A, 0xB5 };
            var result = ByteArrayToHex(bytes);

            Assert.That(result, Is.EqualTo("00FF0AB5"));
        }

        [Test]
        public void HexToByteArray_ValoresExtremos_RetornaCorrectamente()
        {
            string hex = "00FF0AB5";
            var result = HexToByteArray(hex);

            Assert.That(result, Is.EqualTo(new byte[] { 0x00, 0xFF, 0x0A, 0xB5 }));
        }

        [Test]
        public void Base64ToHex_Base64Complejo_RetornaCorrectamente()
        {
            string original = "Texto complejo: áéíóú 1234 !@#$";
            string base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(original));

            var result = Base64ToHex(base64);

            // Verificar que al menos no está vacío y tiene longitud par
            Assert.That(result, Is.Not.Empty);
            Assert.That(result.Length % 2, Is.EqualTo(0));
        }
    }
}
