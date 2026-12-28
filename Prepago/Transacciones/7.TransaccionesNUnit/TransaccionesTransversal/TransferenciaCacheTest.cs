using _6.TransaccionesTransversal.Cache;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesTransversal
{
    public class TransferenciaCacheTest
    {
        private Mock<IMemoryCache> _memoryCacheMock;
        private TransferenciaCache _cache;

        [SetUp]
        public void Setup()
        {
            _memoryCacheMock = new Mock<IMemoryCache>();
            _cache = new TransferenciaCache(_memoryCacheMock.Object);
        }

        [Test]
        public void GetCache_ValorEnCache_DevuelveValor()
        {
            var key = "testKey";
            var expected = new TestClass { Valor = "ok" };
            object outObj = expected;
            _memoryCacheMock.Setup(m => m.TryGetValue(key, out outObj)).Returns(true);

            var result = _cache.GetCache<TestClass>(key);

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void GetCache_ValorNoEnCache_DevuelveNull()
        {
            var key = "testKey";
            object outObj = null;
            _memoryCacheMock.Setup(m => m.TryGetValue(key, out outObj)).Returns(false);

            var result = _cache.GetCache<TestClass>(key);

            Assert.That(result, Is.Null);
        }

        [Test]
        public void SetCache_ClaveYValorValidos_InvocaSet()
        {
            var key = "testKey";
            var value = new TestClass { Valor = "ok" };
            // Set es método de extensión; la extensión usa CreateEntry. Mockeamos CreateEntry para que no lance.
            var entryMock = new Mock<ICacheEntry>();
            entryMock.SetupAllProperties();
            _memoryCacheMock.Setup(m => m.CreateEntry(It.IsAny<object>())).Returns(entryMock.Object);

            Assert.That(() => _cache.SetCache(key, value), Throws.Nothing);
        }

        [Test]
        public void SetCache_ClaveVacia_NoInvocaSet()
        {
            var value = new TestClass { Valor = "ok" };
            // No se debe invocar Set si la clave es nula o vacía
            Assert.That(() => _cache.SetCache("", value), Throws.Nothing);
            Assert.That(() => _cache.SetCache(null, value), Throws.Nothing);
        }

        [Test]
        public void SetCache_ValorNull_NoInvocaSet()
        {
            var key = "testKey";
            Assert.That(() => _cache.SetCache(key, null), Throws.Nothing);
        }

        [Test]
        public void SetCache_ConfiguraTiempoExpiracionCorrecto()
        {
            var key = "expirationKey";
            var value = new TestClass { Valor = "expirationTest" };
            // Set es método de extensión (no mockeable); la extensión usa CreateEntry. Capturamos la expiración con SetupSet.
            TimeSpan? expirationCaptured = null;
            var entryMock = new Mock<ICacheEntry>();
            entryMock.SetupAllProperties();
            entryMock.SetupSet(e => e.AbsoluteExpirationRelativeToNow = It.IsAny<TimeSpan?>())
                .Callback<TimeSpan?>(ts => expirationCaptured = ts);
            _memoryCacheMock.Setup(m => m.CreateEntry(It.IsAny<object>())).Returns(entryMock.Object);

            _cache.SetCache(key, value);

            Assert.That(expirationCaptured, Is.Not.Null);
            Assert.That(expirationCaptured?.TotalHours, Is.EqualTo(74));
        }

        [Test]
        public void GetCache_ConDiferentesTipos_DevuelveTipoCorrecto()
        {
            // Prueba con int
            var intKey = "intKey";
            int expectedInt = 123;
            object outInt = expectedInt;
            _memoryCacheMock.Setup(m => m.TryGetValue(intKey, out outInt)).Returns(true);
            var intResult = _cache.GetCache<int>(intKey);
            Assert.That(intResult, Is.EqualTo(expectedInt));

            // Prueba con lista
            var listKey = "listKey";
            var expectedList = new List<string> { "item1", "item2" };
            object outList = expectedList;
            _memoryCacheMock.Setup(m => m.TryGetValue(listKey, out outList)).Returns(true);
            var listResult = _cache.GetCache<List<string>>(listKey);
            Assert.That(listResult, Is.EqualTo(expectedList));
        }

        [Test]
        public void GetCache_ConTipoIncorrectoEnCache_DevuelveDefault()
        {
            var key = "wrongTypeKey";
            object outObj = "this is a string"; // Cache tiene string
            _memoryCacheMock.Setup(m => m.TryGetValue(key, out outObj)).Returns(true);

            // Intentamos obtener un int
            var result = _cache.GetCache<int>(key);

            Assert.That(result, Is.EqualTo(default(int)));
        }

        [Test]
        public void SetCache_ConKeyMuyLarga_NoGeneraError()
        {
            var longKey = new string('a', 1000); // Key de 1000 caracteres
            var value = new TestClass { Valor = "long key test" };
            var entryMock = new Mock<ICacheEntry>();
            entryMock.SetupAllProperties();
            // Coincidir explícitamente con la clave para que CreateEntry no devuelva null en la extensión Set
            _memoryCacheMock.Setup(m => m.CreateEntry(longKey)).Returns(entryMock.Object);

            Assert.That(() => _cache.SetCache(longKey, value), Throws.Nothing);
        }

        public class TestClass
        {
            public string Valor { get; set; } = string.Empty;
        }
    }
}
