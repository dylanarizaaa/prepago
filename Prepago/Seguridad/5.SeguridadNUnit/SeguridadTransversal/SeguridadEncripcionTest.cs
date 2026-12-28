using _4.SeguridadTransversal.Entidades.Recursos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace _5.SeguridadNUnit.SeguridadTransversal
{
    public class SeguridadEncripcionTest
    {
        private const string KeyBase64 = "MTIzNDU2Nzg5MDEyMzQ1Njc4OTAxMjM0NTY3ODkwMTI="; // "12345678901234567890123456789012" en base64
        private const string PdbBase64 = "QUJDREVGR0hJSktMTU5PUA=="; // "ABCDEFGHIJKLMNOP" en base64

        [SetUp]
        public void Setup()
        {
            // Mock estático de RecursosAplicacion.KeyEncryipt y PDB usando reflexión
            var type = Type.GetType("_4.SeguridadTransversal.Entidades.Recursos.RecursosAplicacion, _4.SeguridadTransversal");
            if (type != null)
            {
                var keyField = type.GetField("KeyEncryipt", BindingFlags.Static | BindingFlags.Public);
                var pdbField = type.GetField("PDB", BindingFlags.Static | BindingFlags.Public);
                if (keyField != null) keyField.SetValue(null, KeyBase64);
                if (pdbField != null) pdbField.SetValue(null, PdbBase64);
            }
        }

        [Test]
        public void GetSecretHash_DevuelveHash()
        {
            string username = "usuario";
            string clientId = "cliente";
            string secret = "secreto";
            var hash = Encripcion.GetSecretHash(username, clientId, secret);

            Assert.That(hash, Is.Not.Null.And.Not.Empty);
        }

        [Test]
        public void HmacSHA256_DevuelveBytes()
        {
            byte[] data = Encoding.UTF8.GetBytes("data");
            byte[] key = Encoding.UTF8.GetBytes("key");
            var result = Encripcion.HmacSHA256(data, key);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.EqualTo(32));
        }

        [Test]
        public void Base64Decode_Valido()
        {
            string original = "Hola mundo!";
            string base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(original));
            var result = Encripcion.Base64Decode(base64);

            Assert.That(result, Is.EqualTo(original));
        }

        [Test]
        public void Base64Decode_Invalido_Else()
        {
            var result = Encripcion.Base64Decode("no-es-base64");
            Assert.That(result, Is.EqualTo(""));
        }

        [Test]
        public void Encrypt_And_Decrypt_DevuelveOriginal()
        {
            // Arrange
            var encripcion = new Encripcion();
            string texto = "Texto a cifrar 123!";

            // Act
            string cifrado = encripcion.Encrypt(texto);
            string descifrado = encripcion.Decrypt(cifrado);

            // Assert
            Assert.That(cifrado, Is.Not.Null.And.Not.Empty);
            Assert.That(descifrado, Is.EqualTo(texto));
        }

        [Test]
        public void Decrypt_Else_EntradaInvalida()
        {
            var encripcion = new Encripcion();
            // Cadena que no es base64 válida
            Assert.That(() => encripcion.Decrypt("no-es-base64"), Throws.TypeOf<FormatException>());
        }
    }
}
