using _2.CajaInterContratosDatos.ModelosPrepago;
using _2.CajaInterContratosDatos.ModelosPrepago.Context;
using _4.CajaInterDatos;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using Newtonsoft.Json;
using System.Linq.Expressions;

namespace _7.CajaInterNUnit.CajaInterDatos
{
    public class CajaInterRepositorioInformesTest
    {
        private Mock<PrepagoContext> _dbMock;
        private RepositorioInformes _repositorio;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _dbMock = new Mock<PrepagoContext>(options) { CallBase = true };
            _repositorio = new RepositorioInformes(_dbMock.Object);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_FiltraPorRangoDeFechas()
        {
            // Arrange
            var fechaInicio = new DateTime(2025, 1, 1);
            var fechaFinal = new DateTime(2025, 1, 31);

            ConfigurarInformeDescuentoClientes(new List<InformeDescuentoCliente>
            {
                CrearRegistro(1, "111", "Cliente A", new DateTime(2025, 1, 10)),
                CrearRegistro(2, "222", "Cliente B", new DateTime(2024, 12, 31)),
                CrearRegistro(3, "333", "Cliente C", new DateTime(2025, 2, 1))
            });

            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = fechaInicio,
                FechaFinal = fechaFinal,
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            // Act
            var result = await _repositorio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.TotalElementos, Is.EqualTo(1));
            Assert.That(result.ListaResultado, Has.Count.EqualTo(1));
            Assert.That(result.ListaResultado[0].NumeroDocumento, Is.EqualTo("111"));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_FiltraPorCedula()
        {
            // Arrange
            ConfigurarInformeDescuentoClientes(new List<InformeDescuentoCliente>
            {
                CrearRegistro(1, "123456789", "Juan Perez", new DateTime(2025, 1, 10)),
                CrearRegistro(2, "987654321", "Ana Gomez", new DateTime(2025, 1, 15))
            });

            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                Cedula = "123456789",
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            // Act
            var result = await _repositorio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.TotalElementos, Is.EqualTo(1));
            Assert.That(result.ListaResultado[0].NombreCliente, Is.EqualTo("Juan Perez"));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_FiltraSoloPorCedulaSinFechas()
        {
            ConfigurarInformeDescuentoClientes(new List<InformeDescuentoCliente>
            {
                CrearRegistro(1, "123456789", "Juan Perez", new DateTime(2024, 6, 1)),
                CrearRegistro(2, "123456789", "Juan Perez", new DateTime(2025, 8, 15)),
                CrearRegistro(3, "987654321", "Ana Gomez", new DateTime(2025, 1, 15))
            });

            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                Cedula = "123456789",
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var result = await _repositorio.ObtenerInformeDescuentoCliente(request);

            Assert.That(result.TotalElementos, Is.EqualTo(2));
            Assert.That(result.ListaResultado.All(r => r.NumeroDocumento == "123456789"), Is.True);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_SinDatos_RetornaListaVacia()
        {
            // Arrange
            ConfigurarInformeDescuentoClientes(new List<InformeDescuentoCliente>());

            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            // Act
            var result = await _repositorio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.TotalElementos, Is.EqualTo(0));
            Assert.That(result.ListaResultado, Is.Empty);
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_PaginaCorrectamente()
        {
            // Arrange
            ConfigurarInformeDescuentoClientes(new List<InformeDescuentoCliente>
            {
                CrearRegistro(1, "111", "Ana", new DateTime(2025, 1, 5)),
                CrearRegistro(2, "222", "Bruno", new DateTime(2025, 1, 10)),
                CrearRegistro(3, "333", "Carlos", new DateTime(2025, 1, 15))
            });

            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                NumeroPagina = 2,
                TamanoPagina = 2
            };

            // Act
            var result = await _repositorio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.TotalElementos, Is.EqualTo(3));
            Assert.That(result.PaginaActual, Is.EqualTo(2));
            Assert.That(result.TamanioPagina, Is.EqualTo(2));
            Assert.That(result.ListaResultado, Has.Count.EqualTo(1));
            Assert.That(result.ListaResultado[0].NombreCliente, Is.EqualTo("Carlos"));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_TamanoPaginaCero_RetornaTodosLosRegistros()
        {
            // Arrange
            ConfigurarInformeDescuentoClientes(new List<InformeDescuentoCliente>
            {
                CrearRegistro(1, "111", "Ana", new DateTime(2025, 1, 5)),
                CrearRegistro(2, "222", "Bruno", new DateTime(2025, 1, 10))
            });

            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                NumeroPagina = 1,
                TamanoPagina = 0
            };

            // Act
            var result = await _repositorio.ObtenerInformeDescuentoCliente(request);

            // Assert
            Assert.That(result.TotalElementos, Is.EqualTo(2));
            Assert.That(result.ListaResultado, Has.Count.EqualTo(2));
            Assert.That(result.PaginaActual, Is.EqualTo(1));
            Assert.That(result.TamanioPagina, Is.EqualTo(2));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_MapeaPropiedadesYGuias()
        {
            // Arrange
            ConfigurarInformeDescuentoClientes(new List<InformeDescuentoCliente>
            {
                new()
                {
                    Origen = "A",
                    IdPeriodo = 10,
                    IdRegistro = 1,
                    IdDescuento = 100,
                    IdPrepagoCliente = 500,
                    NumeroIdentificacion = "123",
                    NombreCliente = "Cliente Test",
                    DescuentoPagoEnCasa = 10.5m,
                    DescuentoFlete = 20.75m,
                    TipoDescuento = "Automático",
                    RangoDescuento = "5% - 10%",
                    FechaInicialDescuento = new DateTime(2025, 1, 1),
                    FechaFinalDescuento = new DateTime(2025, 1, 31),
                    NumeroMovilizados = 12,
                    CantidadGuias = 2
                }
            });

            var request = new RequestInformeDescuentoCliente
            {
                TipoDescuento = EnumTipoDescuento.Automático,
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            // Act
            var result = await _repositorio.ObtenerInformeDescuentoCliente(request);

            // Assert
            var item = result.ListaResultado[0];
            Assert.That(item.IdPrepagoCliente, Is.EqualTo(500));
            Assert.That(item.DescuentoPagoEnCasa, Is.EqualTo(10.5m));
            Assert.That(item.DescuentoFlete, Is.EqualTo(20.75m));
            Assert.That(item.TipoDescuento, Is.EqualTo("Automático"));
            Assert.That(item.NumeroMovilizados, Is.EqualTo(12));
            Assert.That(item.MovilizadosInterPay, Is.EqualTo(2));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_FiltraPorTipoDescuento()
        {
            InformeDescuentoCliente personalizado = CrearRegistro(1, "111", "Cliente A", new DateTime(2025, 1, 10));
            personalizado.TipoDescuento = EnumTipoDescuento.Personalizado.ToString();

            InformeDescuentoCliente automatico = CrearRegistro(2, "222", "Cliente B", new DateTime(2025, 1, 15));
            automatico.TipoDescuento = EnumTipoDescuento.Automático.ToString();

            ConfigurarInformeDescuentoClientes([personalizado, automatico]);

            ResultadoPaginado<ResponseInformeDescuentoCliente> result = await _repositorio.ObtenerInformeDescuentoCliente(
                new RequestInformeDescuentoCliente
                {
                    TipoDescuento = EnumTipoDescuento.Personalizado,
                    FechaInicio = new DateTime(2025, 1, 1),
                    FechaFinal = new DateTime(2025, 1, 31),
                    NumeroPagina = 1,
                    TamanoPagina = 10
                });

            Assert.That(result.TotalElementos, Is.EqualTo(1));
            Assert.That(result.ListaResultado[0].NumeroDocumento, Is.EqualTo("111"));
            Assert.That(result.ListaResultado[0].TipoDescuento, Is.EqualTo(EnumTipoDescuento.Personalizado.ToString()));
        }

        [Test]
        public async Task ObtenerInformeDescuentoCliente_Personalizado_ExigeFechaFinalFiltroDentroDelDescuento()
        {
            InformeDescuentoCliente cubreFiltro = CrearRegistro(1, "111", "Cubre", new DateTime(2025, 1, 10));
            cubreFiltro.TipoDescuento = EnumTipoDescuento.Personalizado.ToString();
            cubreFiltro.FechaFinalDescuento = new DateTime(2025, 2, 15);

            InformeDescuentoCliente terminaAntes = CrearRegistro(2, "222", "Corto", new DateTime(2025, 1, 10));
            terminaAntes.TipoDescuento = EnumTipoDescuento.Personalizado.ToString();
            terminaAntes.FechaFinalDescuento = new DateTime(2025, 1, 20);

            ConfigurarInformeDescuentoClientes([cubreFiltro, terminaAntes]);

            ResultadoPaginado<ResponseInformeDescuentoCliente> result = await _repositorio.ObtenerInformeDescuentoCliente(
                new RequestInformeDescuentoCliente
                {
                    TipoDescuento = EnumTipoDescuento.Personalizado,
                    FechaInicio = new DateTime(2025, 1, 1),
                    FechaFinal = new DateTime(2025, 1, 31),
                    NumeroPagina = 1,
                    TamanoPagina = 10
                });

            Assert.That(result.TotalElementos, Is.EqualTo(1));
            Assert.That(result.ListaResultado[0].NumeroDocumento, Is.EqualTo("111"));
        }

        [Test]
        public async Task ObtenerPrepagoClientePorCedula_ClienteExistente_RetornaPrepagoCliente()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using (var context = new PrepagoContext(options))
            {
                context.ClientePrps.Add(new ClientePrp
                {
                    CppIdCliente = 1,
                    CppPrimerNombre = "Juan",
                    CppPrimerApellido = "Perez",
                    CppIdTipoDocumento = "CC",
                    CppNumeroDocumento = "123456789",
                    CppUsuarioCreacion = "test"
                });
                context.PrepagoClientePrps.Add(new PrepagoClientePrp
                {
                    PpcIdPrepagoCliente = 10,
                    PpcIdCliente = 1,
                    PpcIdTipoPrepago = 1,
                    PpcIdEstadoPrepago = 1,
                    PpcIuc = "test"
                });
                await context.SaveChangesAsync();
            }

            using (var context = new PrepagoContext(options))
            {
                var repo = new RepositorioInformes(context);

                // Act
                var result = await repo.ObtenerPrepagoClientePorCedula("123456789");

                // Assert
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.PpcIdPrepagoCliente, Is.EqualTo(10));
                Assert.That(result.PpcIdClienteNavigation.CppNumeroDocumento, Is.EqualTo("123456789"));
            }
        }

        [Test]
        public async Task ObtenerPrepagoClientePorCedula_ClienteInexistente_RetornaNull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new PrepagoContext(options);
            var repo = new RepositorioInformes(context);

            // Act
            var result = await repo.ObtenerPrepagoClientePorCedula("000000000");

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task ObtenerInformeDescuentoClienteSinPaginar_FiltraPorRangoDeFechas()
        {
            ConfigurarInformeDescuentoClientes(new List<InformeDescuentoCliente>
            {
                CrearRegistro(1, "111", "Cliente A", new DateTime(2025, 1, 10)),
                CrearRegistro(2, "222", "Cliente B", new DateTime(2024, 12, 31))
            });

            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31)
            };

            var result = await _repositorio.ObtenerInformeDescuentoClienteSinPaginar(request);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].NumeroDocumento, Is.EqualTo("111"));
        }

        [Test]
        public async Task ObtenerInformeDescuentoClienteSinPaginar_FiltraPorCedula()
        {
            ConfigurarInformeDescuentoClientes(new List<InformeDescuentoCliente>
            {
                CrearRegistro(1, "123456789", "Juan Perez", new DateTime(2025, 1, 10)),
                CrearRegistro(2, "987654321", "Ana Gomez", new DateTime(2025, 1, 15))
            });

            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31),
                Cedula = " 123456789 "
            };

            var result = await _repositorio.ObtenerInformeDescuentoClienteSinPaginar(request);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].NombreCliente, Is.EqualTo("Juan Perez"));
        }

        [Test]
        public async Task ObtenerInformeDescuentoClienteSinPaginar_SinDatos_RetornaListaVacia()
        {
            ConfigurarInformeDescuentoClientes([]);

            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31)
            };

            var result = await _repositorio.ObtenerInformeDescuentoClienteSinPaginar(request);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task ObtenerInformeDescuentoClienteSinPaginar_MapeaPropiedadesYGuias()
        {
            ConfigurarInformeDescuentoClientes(new List<InformeDescuentoCliente>
            {
                new()
                {
                    Origen = "A",
                    IdPeriodo = 10,
                    IdRegistro = 1,
                    IdDescuento = 100,
                    IdPrepagoCliente = 500,
                    NumeroIdentificacion = "123",
                    NombreCliente = "Cliente Test",
                    DescuentoPagoEnCasa = 10.5m,
                    DescuentoFlete = 20.75m,
                    TipoDescuento = "Automático",
                    RangoDescuento = "5% - 10%",
                    FechaInicialDescuento = new DateTime(2025, 1, 1),
                    FechaFinalDescuento = new DateTime(2025, 1, 31),
                    CantidadGuias = 2
                }
            });

            var request = new RequestObtenerInformeDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFinal = new DateTime(2025, 1, 31)
            };

            var result = await _repositorio.ObtenerInformeDescuentoClienteSinPaginar(request);

            Assert.That(result[0].MovilizadosInterPay, Is.EqualTo(2));
            Assert.That(result[0].DescuentoFlete, Is.EqualTo(20.75m));
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPay_ExtraeGuiasOrdenadas()
        {
            var detallePago = JsonConvert.SerializeObject(new[]
            {
                new { T = "GUIA002", V = "100" },
                new { T = "GUIA001", V = "200" },
                new { T = "GUIA002", V = "300" }
            });

            ConfigurarMovimientoPrps(new List<MovimientoPrp>
            {
                CrearMovimiento(1, 3, new DateTime(2025, 1, 15), detallePago),
                CrearMovimiento(2, 1, new DateTime(2025, 1, 15), detallePago)
            });

            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31)
            };

            var result = await _repositorio.ObtenerGuiasPagadasInterPay(request);

            Assert.That(result, Is.EqualTo(new List<string> { "GUIA001", "GUIA002" }));
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPay_SinMovimientos_RetornaListaVacia()
        {
            ConfigurarMovimientoPrps([]);

            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31)
            };

            var result = await _repositorio.ObtenerGuiasPagadasInterPay(request);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPay_FiltraPorRangoDeFechas()
        {
            var detallePago = JsonConvert.SerializeObject(new[] { new { T = "GUIA001", V = "100" } });

            ConfigurarMovimientoPrps(new List<MovimientoPrp>
            {
                CrearMovimiento(1, 3, new DateTime(2025, 1, 15), detallePago),
                CrearMovimiento(2, 4, new DateTime(2025, 2, 5), detallePago)
            });

            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31)
            };

            var result = await _repositorio.ObtenerGuiasPagadasInterPay(request);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0], Is.EqualTo("GUIA001"));
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPay_FiltraPorCedula()
        {
            string detalleCliente = JsonConvert.SerializeObject(new[] { new { T = "GUIA001", V = "100" } });
            string detalleOtro = JsonConvert.SerializeObject(new[] { new { T = "GUIA002", V = "100" } });

            MovimientoPrp delCliente = CrearMovimiento(1, 3, new DateTime(2025, 1, 15), detalleCliente);
            delCliente.MppIdPrePagoClienteNavigation = CrearPrepagoConCedula("123456789");
            MovimientoPrp deOtro = CrearMovimiento(2, 4, new DateTime(2025, 1, 16), detalleOtro);
            deOtro.MppIdPrePagoClienteNavigation = CrearPrepagoConCedula("987654321");

            ConfigurarMovimientoPrps([delCliente, deOtro]);

            List<string> result = await _repositorio.ObtenerGuiasPagadasInterPay(new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31),
                Cedula = "123456789"
            });

            Assert.That(result, Is.EqualTo(new List<string> { "GUIA001" }));
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPayPaginado_PaginaCorrectamente()
        {
            var detallePago = JsonConvert.SerializeObject(
                Enumerable.Range(1, 15).Select(i => new { T = $"GUIA{i:D3}" }));

            ConfigurarMovimientoPrps([
                CrearMovimiento(1, 3, new DateTime(2025, 1, 15), detallePago)
            ]);

            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31),
                Pagina = 2,
                CantidadRegistros = 10
            };

            ResultadoPaginado<string> result = await _repositorio.ObtenerGuiasPagadasInterPayPaginado(request);

            Assert.That(result.PaginaActual, Is.EqualTo(2));
            Assert.That(result.TamanioPagina, Is.EqualTo(10));
            Assert.That(result.TotalElementos, Is.EqualTo(15));
            Assert.That(result.ListaResultado, Has.Count.EqualTo(5));
            Assert.That(result.ListaResultado[0], Is.EqualTo("GUIA011"));
        }

        [Test]
        public void PaginarDetalleVentas_PaginaCorrectamente()
        {
            var datos = Enumerable.Range(1, 15)
                .Select(i => new ResponseInformeDetalladoVentasDescuento { Guia = $"GUIA{i:D3}" })
                .ToList();

            var result = _repositorio.PaginarDetalleVentas(datos, 2, 5);

            Assert.That(result.PaginaActual, Is.EqualTo(2));
            Assert.That(result.TamanioPagina, Is.EqualTo(5));
            Assert.That(result.TotalElementos, Is.EqualTo(15));
            Assert.That(result.ListaResultado, Has.Count.EqualTo(5));
            Assert.That(result.ListaResultado[0].Guia, Is.EqualTo("GUIA006"));
        }

        [Test]
        public void PaginarDetalleVentas_PaginaCero_DefaultsToUno()
        {
            var datos = new List<ResponseInformeDetalladoVentasDescuento>
            {
                new() { Guia = "GUIA001" }
            };

            var result = _repositorio.PaginarDetalleVentas(datos, 0, 10);

            Assert.That(result.PaginaActual, Is.EqualTo(1));
        }

        [Test]
        public void PaginarDetalleVentas_CantidadRegistrosCero_DefaultsToDiez()
        {
            var datos = Enumerable.Range(1, 12)
                .Select(i => new ResponseInformeDetalladoVentasDescuento { Guia = $"GUIA{i:D3}" })
                .ToList();

            var result = _repositorio.PaginarDetalleVentas(datos, 1, 0);

            Assert.That(result.TamanioPagina, Is.EqualTo(10));
            Assert.That(result.ListaResultado, Has.Count.EqualTo(10));
        }

        [Test]
        public void PaginarDetalleVentas_CantidadRegistrosMayorADiez_LimitaADiez()
        {
            var datos = Enumerable.Range(1, 20)
                .Select(i => new ResponseInformeDetalladoVentasDescuento { Guia = $"GUIA{i:D3}" })
                .ToList();

            var result = _repositorio.PaginarDetalleVentas(datos, 1, 25);

            Assert.That(result.TamanioPagina, Is.EqualTo(10));
            Assert.That(result.ListaResultado, Has.Count.EqualTo(10));
        }

        [Test]
        public void PaginarDetalleVentas_ListaVacia_RetornaPaginadorVacio()
        {
            var result = _repositorio.PaginarDetalleVentas([], 1, 10);

            Assert.That(result.TotalElementos, Is.EqualTo(0));
            Assert.That(result.ListaResultado, Is.Empty);
        }
        [Test]
        public async Task ObtenerPeriodosDescuento_RetornaSoloEstadoProcesado()
        {
            short estadoProcesado = (short)EnumEstadoHistorialEjecucion.Procesado;
            short estadoNoProcesado = 0;

            ConfigurarHistorialEjecucion(new List<HistorialEjecucionDescuentoAutomaticoPrp>
              {
                  CrearHistorial(1, 10, new DateTime(2025, 1, 1), new DateTime(2025, 1, 31), estadoProcesado, 12),
                  CrearHistorial(2, 11, new DateTime(2025, 2, 1), new DateTime(2025, 2, 28), estadoNoProcesado, 0),
                  CrearHistorial(3, 12, new DateTime(2025, 3, 1), new DateTime(2025, 3, 31), estadoProcesado, 8)
              });

            List<ResponsePeriodoProcesado> result = await _repositorio.ObtenerPeriodosDescuento(2025);

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result[0].IdPeriodo, Is.EqualTo(12));
            Assert.That(result[0].FechaInicioPeriodo, Is.EqualTo(new DateTime(2025, 3, 1)));
            Assert.That(result[0].FechaFinPeriodo, Is.EqualTo(new DateTime(2025, 3, 31)));
            Assert.That(result[1].IdPeriodo, Is.EqualTo(10));
        }

        [Test]
        public async Task ObtenerPeriodosDescuento_FiltraPorAnio()
        {
            ConfigurarHistorialEjecucion(new List<HistorialEjecucionDescuentoAutomaticoPrp>
            {
                CrearHistorial(1, 10, new DateTime(2024, 12, 1), new DateTime(2024, 12, 31), 3, 4),
                CrearHistorial(2, 11, new DateTime(2025, 1, 1), new DateTime(2025, 1, 31), 3, 6)
            });

            List<ResponsePeriodoProcesado> result = await _repositorio.ObtenerPeriodosDescuento(2025);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].IdPeriodo, Is.EqualTo(11));
        }

        private void ConfigurarHistorialEjecucion(List<HistorialEjecucionDescuentoAutomaticoPrp> data)
        {
            var queryable = data.AsQueryable();
            var dbSetMock = new Mock<DbSet<HistorialEjecucionDescuentoAutomaticoPrp>>();

            dbSetMock.As<IAsyncEnumerable<HistorialEjecucionDescuentoAutomaticoPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<HistorialEjecucionDescuentoAutomaticoPrp>(queryable.GetEnumerator()));

            dbSetMock.As<IQueryable<HistorialEjecucionDescuentoAutomaticoPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<HistorialEjecucionDescuentoAutomaticoPrp>(queryable.Provider));
            dbSetMock.As<IQueryable<HistorialEjecucionDescuentoAutomaticoPrp>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<HistorialEjecucionDescuentoAutomaticoPrp>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<HistorialEjecucionDescuentoAutomaticoPrp>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

            _dbMock.Setup(x => x.HistorialEjecucionDescuentoAutomaticoPrps).Returns(dbSetMock.Object);
        }

        private static HistorialEjecucionDescuentoAutomaticoPrp CrearHistorial(int id, int idPeriodo, DateTime fechaInicio, DateTime fechaFin, short estado, int registros)
        {
            return new HistorialEjecucionDescuentoAutomaticoPrp
            {
                HedId = id,
                HedIdPeriodo = idPeriodo,
                HedFechaInicioPeriodo = fechaInicio,
                HedFechaFinPeriodo = fechaFin,
                HedFechaInicioEjecucion = fechaFin,
                HedFechaFinEjecucion = fechaFin.AddHours(1),
                HedIdEstadoHistorialEjecucion = estado,
                HedUsuarioEjecutor = "EventBridgeInterPay",
                HedRegistrosProcesados = registros
            };
        }

        private void ConfigurarInformeDescuentoClientes(List<InformeDescuentoCliente> data)
        {
            var queryable = data.AsQueryable();
            var dbSetMock = new Mock<DbSet<InformeDescuentoCliente>>();

            dbSetMock.As<IAsyncEnumerable<InformeDescuentoCliente>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<InformeDescuentoCliente>(queryable.GetEnumerator()));

            dbSetMock.As<IQueryable<InformeDescuentoCliente>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<InformeDescuentoCliente>(queryable.Provider));
            dbSetMock.As<IQueryable<InformeDescuentoCliente>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<InformeDescuentoCliente>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<InformeDescuentoCliente>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

            _dbMock.Setup(x => x.InformeDescuentoClientes).Returns(dbSetMock.Object);
        }

        private static InformeDescuentoCliente CrearRegistro(int idRegistro, string cedula, string nombre, DateTime fechaInicial)
        {
            return new InformeDescuentoCliente
            {
                Origen = "A",
                IdPeriodo = 1,
                IdRegistro = idRegistro,
                IdDescuento = idRegistro,
                IdPrepagoCliente = idRegistro,
                NumeroIdentificacion = cedula,
                NombreCliente = nombre,
                DescuentoPagoEnCasa = 0,
                DescuentoFlete = 100,
                TipoDescuento = "Automático",
                RangoDescuento = "5%",
                FechaInicialDescuento = fechaInicial,
                FechaFinalDescuento = fechaInicial.AddDays(30),
                CantidadGuias = 1
            };
        }

        private void ConfigurarMovimientoPrps(List<MovimientoPrp> data)
        {
            var queryable = data.AsQueryable();
            var dbSetMock = new Mock<DbSet<MovimientoPrp>>();

            dbSetMock.As<IAsyncEnumerable<MovimientoPrp>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<MovimientoPrp>(queryable.GetEnumerator()));

            dbSetMock.As<IQueryable<MovimientoPrp>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<MovimientoPrp>(queryable.Provider));
            dbSetMock.As<IQueryable<MovimientoPrp>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<MovimientoPrp>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<MovimientoPrp>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

            _dbMock.Setup(x => x.MovimientoPrps).Returns(dbSetMock.Object);
        }

        private static MovimientoPrp CrearMovimiento(long id, short tipoMovimiento, DateTime fecha, string detallePago)
        {
            List<MovimientoDetallePrp> detalles = [];
            if (!string.IsNullOrWhiteSpace(detallePago))
            {
                List<GuiaDetallePago>? guias = JsonConvert.DeserializeObject<List<GuiaDetallePago>>(detallePago);
                detalles = guias?
                    .Where(g => !string.IsNullOrWhiteSpace(g.T))
                    .Select(g => new MovimientoDetallePrp
                    {
                        MppIdMovimiento = id,
                        MppdIdLineaProducto = (int)EnumLineaProducto.Guia,
                        MppdCodigoProducto = g.T
                    })
                    .ToList() ?? [];
            }

            return new MovimientoPrp
            {
                MppIdMovimiento = id,
                MppIdPrePagoCliente = 1,
                MppIdTipoMovimiento = tipoMovimiento,
                MppFecha = fecha,
                MppDescripcionCorta = "Pago",
                MppDescripcion = "Pago guía",
                MppValor = 100,
                MppDetallePago = detallePago,
                MppUsuarioCreacion = "test",
                MppIdAplicacion = 1,
                MovimientoDetallePrps = detalles
            };
        }

        private sealed class GuiaDetallePago
        {
            public string? T { get; set; }
        }

        private static PrepagoClientePrp CrearPrepagoConCedula(string cedula)
        {
            return new PrepagoClientePrp
            {
                PpcIdPrepagoCliente = 1,
                PpcIuc = "IUC",
                PpcIdClienteNavigation = new ClientePrp
                {
                    CppNumeroDocumento = cedula,
                    CppPrimerNombre = "Cliente",
                    CppPrimerApellido = "Prueba",
                    CppIdTipoDocumento = "CC",
                    CppUsuarioCreacion = "test"
                }
            };
        }

        [Test]
        public async Task ObtenerGuiasPagadasInterPayPaginado_PaginaYLimitaMaximoA10()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new PrepagoContext(options);
            var detalles = Enumerable.Range(1, 12)
                .Select(i => new MovimientoDetallePrp
                {
                    MppdIdLineaProducto = (int)EnumLineaProducto.Guia,
                    MppdCodigoProducto = $"GUIA-{i:00}",
                    MppdUsuarioCreacion = "usuario.test"
                })
                .ToList();

            context.MovimientoPrps.Add(new MovimientoPrp
            {
                MppIdMovimiento = 1,
                MppIdTipoMovimiento = 3,
                MppFecha = new DateTime(2025, 1, 15),
                MppDescripcion = "Movimiento de prueba",
                MppDescripcionCorta = "Mov prueba",
                MppUsuarioCreacion = "usuario.test",
                MovimientoDetallePrps = detalles
            });
            await context.SaveChangesAsync();

            var repo = new RepositorioInformes(context);
            var request = new RequestDetalladoVentasDescuento
            {
                FechaInicio = new DateTime(2025, 1, 1),
                FechaFin = new DateTime(2025, 1, 31),
                Pagina = 2,
                CantidadRegistros = 20 // Debe ajustarse al máximo de 10
            };

            var result = await repo.ObtenerGuiasPagadasInterPayPaginado(request);

            Assert.That(result.TotalElementos, Is.EqualTo(12));
            Assert.That(result.PaginaActual, Is.EqualTo(2));
            Assert.That(result.TamanioPagina, Is.EqualTo(10));
            Assert.That(result.ListaResultado, Has.Count.EqualTo(2));
            Assert.That(result.ListaResultado, Is.EqualTo(new List<string> { "GUIA-11", "GUIA-12" }));
        }

        [Test]
        public async Task ObtenerPeriodosDescuento_FiltraProcesadosPorAnioYOrdenaDescendente()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new PrepagoContext(options);
            short procesado = (short)EnumEstadoHistorialEjecucion.Procesado;

            context.HistorialEjecucionDescuentoAutomaticoPrps.AddRange(
                new HistorialEjecucionDescuentoAutomaticoPrp
                {
                    HedId = 1,
                    HedIdPeriodo = 101,
                    HedIdEstadoHistorialEjecucion = procesado,
                    HedFechaInicioPeriodo = new DateTime(2025, 1, 1),
                    HedFechaFinPeriodo = new DateTime(2025, 1, 31),
                    HedUsuarioEjecutor = "usuario.test"
                },
                new HistorialEjecucionDescuentoAutomaticoPrp
                {
                    HedId = 2,
                    HedIdPeriodo = 102,
                    HedIdEstadoHistorialEjecucion = procesado,
                    HedFechaInicioPeriodo = new DateTime(2025, 3, 1),
                    HedFechaFinPeriodo = new DateTime(2025, 3, 31),
                    HedUsuarioEjecutor = "usuario.test"
                },
                new HistorialEjecucionDescuentoAutomaticoPrp
                {
                    HedId = 3,
                    HedIdPeriodo = 103,
                    HedIdEstadoHistorialEjecucion = 0, 
                    HedFechaInicioPeriodo = new DateTime(2025, 4, 1),
                    HedFechaFinPeriodo = new DateTime(2025, 4, 30),
                    HedUsuarioEjecutor = "usuario.test"
                },
                new HistorialEjecucionDescuentoAutomaticoPrp
                {
                    HedId = 4,
                    HedIdPeriodo = 201,
                    HedIdEstadoHistorialEjecucion = procesado,
                    HedFechaInicioPeriodo = new DateTime(2024, 12, 1),
                    HedFechaFinPeriodo = new DateTime(2024, 12, 31),
                    HedUsuarioEjecutor = "usuario.test"
                });

            await context.SaveChangesAsync();

            var repo = new RepositorioInformes(context);

            var result = await repo.ObtenerPeriodosDescuento(2025);

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result[0].IdPeriodo, Is.EqualTo(102));
            Assert.That(result[1].IdPeriodo, Is.EqualTo(101));
        }

        [Test]
        public void PaginarDetalleVentas_ValoresInvalidos_AplicaValoresPorDefectoYLimite()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new PrepagoContext(options);
            var repo = new RepositorioInformes(context);

            var datos = Enumerable.Range(1, 15)
                .Select(i => new ResponseInformeDetalladoVentasDescuento { CedulaRemitente = i.ToString() })
                .ToList();

            // pagina <= 0 -> 1; cantidadRegistros > 10 -> 10
            var result = repo.PaginarDetalleVentas(datos, pagina: 0, cantidadRegistros: 50);

            Assert.That(result.TotalElementos, Is.EqualTo(15));
            Assert.That(result.PaginaActual, Is.EqualTo(1));
            Assert.That(result.TamanioPagina, Is.EqualTo(10));
            Assert.That(result.ListaResultado, Has.Count.EqualTo(10));
            Assert.That(result.ListaResultado.First().CedulaRemitente, Is.EqualTo("1"));
            Assert.That(result.ListaResultado.Last().CedulaRemitente, Is.EqualTo("10"));
        }

       
        [Test]
        public async Task ObtenerUltimaFechaHistorialBusqueda_SinHistorialPrevio_RetornaNull()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new PrepagoContext(options);
            var repo = new RepositorioInformes(context);

            var result = await repo.ObtenerUltimaFechaHistorialBusqueda(new DateTime(2025, 1, 31));

            Assert.That(result, Is.Null);
        }
        [Test]
        public async Task ObtenerRangosExcluidosPersonalizadosAsync_FiltraPorDocumentoTipoYRangoOrdenado()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            DateTime fechaInicio = new DateTime(2025, 2, 1);
            DateTime fechaFin = new DateTime(2025, 2, 28);

            var datos = new List<InformeDescuentoCliente>
    {
        new InformeDescuentoCliente
        {
            NumeroIdentificacion = "123456",
            TipoDescuento = "Personalizado",
            FechaInicialDescuento = new DateTime(2025, 2, 15),
            FechaFinalDescuento = new DateTime(2025, 2, 20)
        },
        new InformeDescuentoCliente
        {
            NumeroIdentificacion = "123456",
            TipoDescuento = "Personalizado",
            FechaInicialDescuento = new DateTime(2025, 2, 5),
            FechaFinalDescuento = new DateTime(2025, 2, 10)
        },
        new InformeDescuentoCliente
        {
            NumeroIdentificacion = "123456",
            TipoDescuento = "Estandar",
            FechaInicialDescuento = new DateTime(2025, 2, 1),
            FechaFinalDescuento = new DateTime(2025, 2, 5)
        },
        new InformeDescuentoCliente
        {
            NumeroIdentificacion = "999999",
            TipoDescuento = "Personalizado",
            FechaInicialDescuento = new DateTime(2025, 2, 1),
            FechaFinalDescuento = new DateTime(2025, 2, 5)
        },
        new InformeDescuentoCliente
        {
            NumeroIdentificacion = "123456",
            TipoDescuento = "Personalizado",
            FechaInicialDescuento = new DateTime(2025, 3, 1),
            FechaFinalDescuento = new DateTime(2025, 3, 5)
        }
    };

            Mock<DbSet<InformeDescuentoCliente>> dbSetMock = CrearDbSetMock(datos);

            var contextMock = new Mock<PrepagoContext>(options) { CallBase = true };
            contextMock.Setup(c => c.InformeDescuentoClientes).Returns(dbSetMock.Object);

            var repo = new RepositorioInformes(contextMock.Object);

            List<RangoFechasExcluidosDTO> result =
                await repo.ObtenerRangosExcluidosPersonalizadosAsync("123456", fechaInicio, fechaFin);

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result[0].fechaInicio, Is.EqualTo(new DateTime(2025, 2, 5)));
            Assert.That(result[0].fechaFin, Is.EqualTo(new DateTime(2025, 2, 10)));
            Assert.That(result[1].fechaInicio, Is.EqualTo(new DateTime(2025, 2, 15)));
            Assert.That(result[1].fechaFin, Is.EqualTo(new DateTime(2025, 2, 20)));
        }

        [Test]
        public async Task ConsultarFechasDescuentosPersonalizados_FechaFinalNulaOItemsVacios_RetornaListaVacia()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new PrepagoContext(options);
            var repo = new RepositorioInformes(context);

            List<ObtenerCantidadRequestDto> sinFecha =
                await repo.ConsultarFechasDescuentosPersonalizados(null, new List<ResponseInformeDescuentoCliente>
                {
            new ResponseInformeDescuentoCliente { NumeroDocumento = "123456" }
                });

            List<ObtenerCantidadRequestDto> sinItems =
                await repo.ConsultarFechasDescuentosPersonalizados(DateTime.Today, new List<ResponseInformeDescuentoCliente>());

            Assert.That(sinFecha, Is.Empty);
            Assert.That(sinItems, Is.Empty);
        }
        private static Mock<DbSet<T>> CrearDbSetMock<T>(List<T> datos) where T : class
        {
            IQueryable<T> queryable = datos.AsQueryable();
            var dbSetMock = new Mock<DbSet<T>>();

            dbSetMock.As<IAsyncEnumerable<T>>()
                .Setup(d => d.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<T>(queryable.GetEnumerator()));

            dbSetMock.As<IQueryable<T>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<T>(queryable.Provider));

            dbSetMock.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());

            return dbSetMock;
        }

        private sealed class TestAsyncEnumerator<T>(IEnumerator<T> inner) : IAsyncEnumerator<T>
        {
            public T Current => inner.Current;

            public ValueTask<bool> MoveNextAsync() => ValueTask.FromResult(inner.MoveNext());

            public ValueTask DisposeAsync()
            {
                inner.Dispose();
                return ValueTask.CompletedTask;
            }
        }

        private sealed class TestAsyncQueryProvider<TEntity>(IQueryProvider inner) : IAsyncQueryProvider
        {
            public IQueryable CreateQuery(Expression expression) => new TestAsyncEnumerable<TEntity>(expression);

            public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => new TestAsyncEnumerable<TElement>(expression);

            public object? Execute(Expression expression) => inner.Execute(expression);

            public TResult Execute<TResult>(Expression expression) => inner.Execute<TResult>(expression);

            public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
            {
                Type expectedResultType = typeof(TResult).GetGenericArguments()[0];
                object? executionResult = typeof(IQueryProvider)
                    .GetMethod(
                        name: nameof(IQueryProvider.Execute),
                        genericParameterCount: 1,
                        types: [typeof(Expression)])!
                    .MakeGenericMethod(expectedResultType)
                    .Invoke(inner, [expression]);

                return (TResult)typeof(Task)
                    .GetMethod(nameof(Task.FromResult))!
                    .MakeGenericMethod(expectedResultType)
                    .Invoke(null, [executionResult])!;
            }
        }

        private sealed class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
        {
            public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable) { }

            public TestAsyncEnumerable(Expression expression) : base(expression) { }

            public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
                new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());

            IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
        }
        [Test]
        public async Task ConsultarFechasDescuentosPersonalizados_AgrupaPorDocumentoDeduplicaRangosYUsaUltimaFecha()
        {
            var options = new DbContextOptionsBuilder<PrepagoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            DateTime fechaFinal = new DateTime(2025, 2, 1);
            DateTime ultimaFechaEsperada = new DateTime(2025, 3, 31);
            short procesado = (short)EnumEstadoHistorialEjecucion.Procesado;

            var informesDescuentoDatos = new List<InformeDescuentoCliente>
    {
        new InformeDescuentoCliente
        {
            NumeroIdentificacion = "123456",
            TipoDescuento = "Personalizado",
            FechaInicialDescuento = new DateTime(2025, 2, 10),
            FechaFinalDescuento = new DateTime(2025, 2, 15)
        },
        // Duplicado exacto de rango para verificar DistinctBy
        new InformeDescuentoCliente
        {
            NumeroIdentificacion = "123456",
            TipoDescuento = "Personalizado",
            FechaInicialDescuento = new DateTime(2025, 2, 10),
            FechaFinalDescuento = new DateTime(2025, 2, 15)
        },
        new InformeDescuentoCliente
        {
            NumeroIdentificacion = "123456",
            TipoDescuento = "Personalizado",
            FechaInicialDescuento = new DateTime(2025, 2, 20),
            FechaFinalDescuento = new DateTime(2025, 2, 25)
        }
       };

            Mock<DbSet<InformeDescuentoCliente>> informeDbSetMock = CrearDbSetMock(informesDescuentoDatos);

            var contextMock = new Mock<PrepagoContext>(options) { CallBase = true };
            contextMock.Setup(c => c.InformeDescuentoClientes).Returns(informeDbSetMock.Object);

            PrepagoContext context = contextMock.Object;
            context.HistorialEjecucionDescuentoAutomaticoPrps.AddRange(
  new HistorialEjecucionDescuentoAutomaticoPrp
  {
      HedId = 1,
      HedIdPeriodo = 1,
      HedIdEstadoHistorialEjecucion = procesado,
      HedFechaInicioPeriodo = new DateTime(2025, 1, 1),
      HedFechaFinPeriodo = fechaFinal, // 2025-02-01
      HedUsuarioEjecutor = "test"
  },
  new HistorialEjecucionDescuentoAutomaticoPrp
  {
      HedId = 2,
      HedIdPeriodo = 2,
      HedIdEstadoHistorialEjecucion = procesado,
      HedFechaInicioPeriodo = ultimaFechaEsperada, // 2025-02-28
      HedFechaFinPeriodo = new DateTime(2025, 3, 31),
      HedUsuarioEjecutor = "test"
  });
            await context.SaveChangesAsync();

            var repo = new RepositorioInformes(context);
            var items = new List<ResponseInformeDescuentoCliente>
    {
        new ResponseInformeDescuentoCliente { NumeroDocumento = " 123456 " },
        new ResponseInformeDescuentoCliente { NumeroDocumento = "123456" },
        new ResponseInformeDescuentoCliente { NumeroDocumento = "789012" }
    };

            List<ObtenerCantidadRequestDto> result =
                await repo.ConsultarFechasDescuentosPersonalizados(fechaFinal, items);

            Assert.That(result, Has.Count.EqualTo(2));

            ObtenerCantidadRequestDto cliente1 = result.First(r => r.idCliente == "123456");
            Assert.That(cliente1.fechaInicio, Is.EqualTo(fechaFinal));
            Assert.That(cliente1.fechaFin, Is.EqualTo(ultimaFechaEsperada));
            Assert.That(cliente1.rangoFechasExcluidos, Has.Count.EqualTo(2));

            ObtenerCantidadRequestDto cliente2 = result.First(r => r.idCliente == "789012");
            Assert.That(cliente2.rangoFechasExcluidos, Is.Empty);
        }
    }
}
