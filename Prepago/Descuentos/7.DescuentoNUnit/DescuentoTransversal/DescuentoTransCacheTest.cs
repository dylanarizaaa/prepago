using _6.DescuentoTransversal.Cache;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace _7.DescuentoNUnit.DescuentoTransversal
{
    public class DescuentoTransCacheTest
    {
        private Mock<IMemoryCache> _memoryCacheMock;
        private DescuentosCache _cache;

        [SetUp]
        public void Setup()
        {
            _memoryCacheMock = new Mock<IMemoryCache>();
            _cache = new DescuentosCache(_memoryCacheMock.Object);
        }

        public class DummyEntity
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = string.Empty;
        }

        #region GetCache Tests

        [Test]
        public void GetCache_ValorExistente_DevuelveObjeto()
        {
            // Arrange
            var key = "dummyKey";
            var expected = new DummyEntity { Id = 1, Nombre = "Test" };
            
            object? outValue = expected;
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(true);

            // Act
            var result = _cache.GetCache<DummyEntity>(key);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(1));
            Assert.That(result.Nombre, Is.EqualTo("Test"));
        }

        [Test]
        public void GetCache_ValorNoExistente_DevuelveNull()
        {
            // Arrange
            var key = "dummyKey";
            object? outValue = null;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(false);

            // Act
            var result = _cache.GetCache<DummyEntity>(key);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void GetCache_KeyNull_DevuelveNull()
        {
            // Arrange
            object? outValue = null;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(It.IsAny<string>(), out outValue))
                .Returns(false);

            // Act
            var result = _cache.GetCache<DummyEntity>(null);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void GetCache_KeyVacia_DevuelveNull()
        {
            // Arrange
            var key = "";
            object? outValue = null;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(false);

            // Act
            var result = _cache.GetCache<DummyEntity>(key);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void GetCache_ValorCacheNull_DevuelveNull()
        {
            // Arrange
            var key = "nullValueKey";
            object? outValue = null;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(true);

            // Act
            var result = _cache.GetCache<DummyEntity>(key);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void GetCache_ConInt_DevuelveInt()
        {
            // Arrange
            var key = "intKey";
            int expectedValue = 42;
            object? outValue = expectedValue;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(true);

            // Act
            var result = _cache.GetCache<int>(key);

            // Assert
            Assert.That(result, Is.EqualTo(42));
        }

        [Test]
        public void GetCache_ConBool_DevuelveBool()
        {
            // Arrange
            var key = "boolKey";
            bool expectedValue = true;
            object? outValue = expectedValue;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(true);

            // Act
            var result = _cache.GetCache<bool>(key);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void GetCache_ConDouble_DevuelveDouble()
        {
            // Arrange
            var key = "doubleKey";
            double expectedValue = 123.456;
            object? outValue = expectedValue;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(true);

            // Act
            var result = _cache.GetCache<double>(key);

            // Assert
            Assert.That(result, Is.EqualTo(123.456));
        }

        [Test]
        public void GetCache_ConDecimal_DevuelveDecimal()
        {
            // Arrange
            var key = "decimalKey";
            decimal expectedValue = 999.99m;
            object? outValue = expectedValue;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(true);

            // Act
            var result = _cache.GetCache<decimal>(key);

            // Assert
            Assert.That(result, Is.EqualTo(999.99m));
        }

        [Test]
        public void GetCache_ConDateTime_DevuelveDateTime()
        {
            // Arrange
            var key = "dateTimeKey";
            DateTime expectedValue = new DateTime(2025, 12, 15, 10, 30, 0);
            object? outValue = expectedValue;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(true);

            // Act
            var result = _cache.GetCache<DateTime>(key);

            // Assert
            Assert.That(result, Is.EqualTo(expectedValue));
        }

        [Test]
        public void GetCache_ConLista_DevuelveLista()
        {
            // Arrange
            var key = "listaKey";
            var expectedList = new List<int> { 1, 2, 3, 4, 5 };
            object? outValue = expectedList;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(true);

            // Act
            var result = _cache.GetCache<List<int>>(key);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Has.Count.EqualTo(5));
            Assert.That(result![0], Is.EqualTo(1));
            Assert.That(result[4], Is.EqualTo(5));
        }

        [Test]
        public void GetCache_ConDictionary_DevuelveDictionary()
        {
            // Arrange
            var key = "dictKey";
            var expectedDict = new Dictionary<string, int> { { "uno", 1 }, { "dos", 2 } };
            object? outValue = expectedDict;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(true);

            // Act
            var result = _cache.GetCache<Dictionary<string, int>>(key);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result!["uno"], Is.EqualTo(1));
            Assert.That(result["dos"], Is.EqualTo(2));
        }

        [Test]
        public void GetCache_ConObjetoComplejo_DevuelveObjetoCompleto()
        {
            // Arrange
            var key = "complejoKey";
            var expected = new DummyEntity 
            { 
                Id = 100, 
                Nombre = "Objeto Complejo con muchos datos" 
            };
            object? outValue = expected;
            
            _memoryCacheMock
                .Setup(m => m.TryGetValue(key, out outValue))
                .Returns(true);

            // Act
            var result = _cache.GetCache<DummyEntity>(key);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(100));
            Assert.That(result.Nombre, Is.EqualTo("Objeto Complejo con muchos datos"));
        }

        #endregion

        #region SetCache Tests

        [Test]
        public void SetCache_ClaveYValorValidos_AlmacenaEnCache()
        {
            // Arrange
            var key = "dummyKey";
            var value = new DummyEntity { Id = 2, Nombre = "Nuevo" };
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();
            TimeSpan? capturedAbsoluteExpirationRelativeToNow = null;

            cacheEntryMock
                .SetupSet(m => m.AbsoluteExpirationRelativeToNow = It.IsAny<TimeSpan?>())
                .Callback<TimeSpan?>(ts => capturedAbsoluteExpirationRelativeToNow = ts);

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            Assert.That(capturedAbsoluteExpirationRelativeToNow, Is.Not.Null);
            Assert.That(capturedAbsoluteExpirationRelativeToNow!.Value.TotalHours, Is.EqualTo(74));
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ClaveVacia_NoAlmacena()
        {
            // Arrange
            var value = new DummyEntity { Id = 3, Nombre = "SinClave" };

            // Act
            _cache.SetCache("", value);

            // Assert - No debe crear entrada en cache
            _memoryCacheMock.Verify(m => m.CreateEntry(It.IsAny<object>()), Times.Never);
        }

        [Test]
        public void SetCache_ClaveNull_NoAlmacena()
        {
            // Arrange
            var value = new DummyEntity { Id = 4, Nombre = "Clave nula" };

            // Act
            _cache.SetCache(null, value);

            // Assert - No debe crear entrada en cache
            _memoryCacheMock.Verify(m => m.CreateEntry(It.IsAny<object>()), Times.Never);
        }

        [Test]
        public void SetCache_ClaveSoloEspacios_AlmacenaCorrectamente()
        {
            // Arrange
            // Nota: string.IsNullOrEmpty("   ") retorna false, por lo que SÍ se almacena
            var key = "   ";
            var value = new DummyEntity { Id = 5, Nombre = "Clave con solo espacios" };
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert - string.IsNullOrEmpty retorna false para solo espacios, así que SÍ se almacena
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ValorNull_NoAlmacena()
        {
            // Arrange
            var key = "dummyKey";

            // Act
            _cache.SetCache(key, null);

            // Assert - No debe crear entrada en cache
            _memoryCacheMock.Verify(m => m.CreateEntry(It.IsAny<object>()), Times.Never);
        }

        [Test]
        public void SetCache_ClaveConEspacios_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "  dummy key with spaces  ";
            var value = new DummyEntity { Id = 6, Nombre = "Con espacios" };
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_TimeSpanCorrecto_Usa74Horas()
        {
            // Arrange
            var key = "timeSpanKey";
            var value = new DummyEntity { Id = 7, Nombre = "TimeSpan Test" };
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();
            TimeSpan? capturedTimeSpan = null;

            cacheEntryMock
                .SetupSet(m => m.AbsoluteExpirationRelativeToNow = It.IsAny<TimeSpan?>())
                .Callback<TimeSpan?>(ts => capturedTimeSpan = ts);

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            Assert.That(capturedTimeSpan, Is.Not.Null);
            Assert.That(capturedTimeSpan!.Value.TotalHours, Is.EqualTo(74));
        }

        [Test]
        public void SetCache_ConString_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "stringKey";
            var value = "Este es un string";
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ConInt_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "intKey";
            int value = 123;
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ConBool_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "boolKey";
            bool value = true;
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ConDouble_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "doubleKey";
            double value = 123.456;
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ConDecimal_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "decimalKey";
            decimal value = 999.99m;
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ConDateTime_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "dateTimeKey";
            DateTime value = new DateTime(2025, 12, 15, 10, 30, 0);
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ConLista_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "listaKey";
            var value = new List<string> { "uno", "dos", "tres" };
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ConDictionary_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "dictKey";
            var value = new Dictionary<string, int> { { "uno", 1 }, { "dos", 2 } };
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ConArray_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "arrayKey";
            var value = new string[] { "a", "b", "c" };
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ConObjetoComplejo_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "complejoKey";
            var value = new DummyEntity 
            { 
                Id = 200, 
                Nombre = "Objeto complejo para almacenar" 
            };
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        [Test]
        public void SetCache_ConObjetoAnonimo_AlmacenaCorrectamente()
        {
            // Arrange
            var key = "anonimoKey";
            var value = new { Id = 7, Nombre = "Anónimo" };
            var cacheEntryMock = new Mock<ICacheEntry>();
            cacheEntryMock.SetupAllProperties();

            _memoryCacheMock
                .Setup(m => m.CreateEntry(key))
                .Returns(cacheEntryMock.Object);

            // Act
            _cache.SetCache(key, value);

            // Assert
            cacheEntryMock.VerifySet(m => m.Value = value, Times.Once);
            cacheEntryMock.Verify(m => m.Dispose(), Times.Once);
        }

        #endregion
    }
}
