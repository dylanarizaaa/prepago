using _1.DescuentoServicios.Controllers;
using _3.DescuentoNegocio.Interface;
using _6.DescuentoTransversal.Diccionario;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Generico;
using _6.DescuentoTransversal.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace _7.DescuentoNUnit.DescuentoServicios
{
    public class DescuentoAutomaticoControllerTest
    {
        private Mock<INegocio> _negocioMock;
        private Mock<IUtilidades> _utilidadesMock;
        private DescuentoAutomaticoController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioMock = new Mock<INegocio>();
            _utilidadesMock = new Mock<IUtilidades>();
            _controller = new DescuentoAutomaticoController(_negocioMock.Object, _utilidadesMock.Object);
            
            // Configurar HttpContext para que Request no sea null
            var httpContext = new DefaultHttpContext();
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
        }

        #region DescuentoAutomatico

        [Test]
        public void ConsultarListaConceptos_RetornaListaConceptos()
        {
            var conceptosEsperados = new List<ResponseConceptos>
            {
                new ResponseConceptos { IdConcepto = 1, NombreConcepto = "Concepto A" },
                new ResponseConceptos { IdConcepto = 2, NombreConcepto = "Concepto B" }
            };

            var respuestaEsperada = new RespuestaGeneral<List<ResponseConceptos>>
            {
                Resultado = conceptosEsperados,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Exitoso"
            };

            _negocioMock
                .Setup(n => n.ObtenerListaDeConceptos())
                .Returns(respuestaEsperada);

            RespuestaGeneral<List<ResponseConceptos>> resultado = _controller.ConsultarListaConceptos();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado, Has.Count.EqualTo(2));
                Assert.That(resultado.Resultado[0].IdConcepto, Is.EqualTo(1));
                Assert.That(resultado.Resultado[1].NombreConcepto, Is.EqualTo("Concepto B"));
            });

            _negocioMock.Verify(n => n.ObtenerListaDeConceptos(), Times.Once);
        }

        [Test]
        public void ConsultarListaConceptos_ListaVacia_RetornaListaVacia()
        {
            var respuestaEsperada = new RespuestaGeneral<List<ResponseConceptos>>
            {
                Resultado = new List<ResponseConceptos>(),
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "No se encontraron conceptos creados."
            };

            _negocioMock
                .Setup(n => n.ObtenerListaDeConceptos())
                .Returns(respuestaEsperada);

            RespuestaGeneral<List<ResponseConceptos>> resultado = _controller.ConsultarListaConceptos();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado, Is.Empty);
            });

            _negocioMock.Verify(n => n.ObtenerListaDeConceptos(), Times.Once);
        }

        [Test]
        public async Task ConsultarReglaRangosDescuento_ConRangos_RetornaListaRangos()
        {
            const int idPeriodo = 5;
            var rangosEsperados = new List<RangoDetalle>
            {
                new RangoDetalle
                {
                    IdRango = 1,
                    RangoDesde = 1,
                    RangoHasta = 5,
                    RangoDesdePromedio = 0.2m,
                    RangoHastaPromedio = 1.0m,
                    Conceptos = new List<RangoConceptoDetalle>
                    {
                        new RangoConceptoDetalle
                        {
                            IdConcepto = 1,
                            CodigoConcepto = "C1",
                            NombreConcepto = "Concepto prueba",
                            PorcentajeDescuento = 5m
                        }
                    }
                },
                new RangoDetalle
                {
                    IdRango = 2,
                    RangoDesde = 6,
                    RangoHasta = 10,
                    RangoDesdePromedio = 1.2m,
                    RangoHastaPromedio = 2.0m,
                    Conceptos = new List<RangoConceptoDetalle>()
                }
            };

            var respuestaEsperada = new RespuestaGeneral<List<RangoDetalle>>
            {
                Resultado = rangosEsperados,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontro una regla creada.",
                Descripcion = "Consulta exitosa."
            };

            _negocioMock
                .Setup(n => n.ConsultarRangosDescuentoPeriodo(idPeriodo))
                .ReturnsAsync(respuestaEsperada);

            RespuestaGeneral<List<RangoDetalle>> resultado = await _controller.ConsultarReglaRangosDescuento(idPeriodo);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado, Has.Count.EqualTo(2));
                Assert.That(resultado.Resultado[0].IdRango, Is.EqualTo(1));
                Assert.That(resultado.Resultado[0].RangoDesde, Is.EqualTo(1));
                Assert.That(resultado.Resultado[0].RangoHasta, Is.EqualTo(5));
                Assert.That(resultado.Resultado[1].IdRango, Is.EqualTo(2));
            });

            _negocioMock.Verify(n => n.ConsultarRangosDescuentoPeriodo(idPeriodo), Times.Once);
        }

        [Test]
        public async Task ConsultarReglaRangosDescuento_SinRangos_RetornaNotFound()
        {
            const int idPeriodo = 10;

            var respuestaEsperada = new RespuestaGeneral<List<RangoDetalle>>
            {
                Resultado = null,
                Error = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "Datos no encontrados.",
                Descripcion = "No se encontraron registros de ese periodo"
            };

            _negocioMock
                .Setup(n => n.ConsultarRangosDescuentoPeriodo(idPeriodo))
                .ReturnsAsync(respuestaEsperada);

            RespuestaGeneral<List<RangoDetalle>> resultado = await _controller.ConsultarReglaRangosDescuento(idPeriodo);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Resultado, Is.Null);
                Assert.That(resultado.Mensaje, Is.EqualTo("Datos no encontrados."));
            });

            _negocioMock.Verify(n => n.ConsultarRangosDescuentoPeriodo(idPeriodo), Times.Once);
        }

        [Test]
        public async Task ConsultarReglaRangosDescuento_ListaVacia_RetornaListaVacia()
        {
            const int idPeriodo = 15;

            var respuestaEsperada = new RespuestaGeneral<List<RangoDetalle>>
            {
                Resultado = new List<RangoDetalle>(),
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontro una regla creada.",
                Descripcion = "Consulta exitosa."
            };

            _negocioMock
                .Setup(n => n.ConsultarRangosDescuentoPeriodo(idPeriodo))
                .ReturnsAsync(respuestaEsperada);

            RespuestaGeneral<List<RangoDetalle>> resultado = await _controller.ConsultarReglaRangosDescuento(idPeriodo);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado, Is.Empty);
            });

            _negocioMock.Verify(n => n.ConsultarRangosDescuentoPeriodo(idPeriodo), Times.Once);
        }

        [Test]
        public async Task InsertarPeriodoDescuento_UsuarioVacio_RetornaBadRequest()
        {
            var request = new RequestRangoEnvioDescuento
            {
                FechaVigenciaDesde = DateTime.UtcNow.AddDays(5),
                FechaVigenciaHasta = DateTime.UtcNow.AddDays(10),
                IdFormaDescuento = 1,
                Periodicidad = 1,
                DiasPeriodo = 5,
                ConfirmarAnulacion = false,
                Rangos = new List<RequestRangos>
                {
                    new RequestRangos
                    {
                        RangoDesde = 1,
                        RangoHasta = 5,
                        RangoConcepto = new List<RequestRangoConcepto>
                        {
                            new RequestRangoConcepto
                            {
                                IdConcepto = 1,
                                PorcentajeDescuento = 10m
                            }
                        }
                    }
                }
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.InsertarPeriodoDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<bool>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo(400));
            });

            _negocioMock.Verify(n => n.InsertarPeriodoDescuento(It.IsAny<RequestRangoEnvioDescuento>()), Times.Never);
        }

        [Test]
        public async Task InsertarPeriodoDescuento_RequestNull_RetornaBadRequest()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.InsertarPeriodoDescuento(null!);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<bool>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo(400));
            });

            _negocioMock.Verify(n => n.InsertarPeriodoDescuento(It.IsAny<RequestRangoEnvioDescuento>()), Times.Never);
        }

        [Test]
        public async Task InsertarPeriodoDescuento_Valido_RetornaOk()
        {
            DateTime fechaSistema = new(2025, 12, 15);
            var request = new RequestRangoEnvioDescuento
            {
                FechaVigenciaDesde = fechaSistema.AddDays(5),
                FechaVigenciaHasta = fechaSistema.AddDays(10),
                IdFormaDescuento = 1,
                Periodicidad = 1,
                DiasPeriodo = 5,
                ConfirmarAnulacion = false,
                Rangos = new List<RequestRangos>
                {
                    new RequestRangos
                    {
                        RangoDesde = 1,
                        RangoHasta = 5,
                        RangoConcepto = new List<RequestRangoConcepto>
                        {
                            new RequestRangoConcepto
                            {
                                IdConcepto = 1,
                                PorcentajeDescuento = 10m
                            }
                        }
                    }
                }
            };

            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Regla creada con éxito",
                Descripcion = "Regla creada con éxito"
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.InsertarPeriodoDescuento(It.IsAny<RequestRangoEnvioDescuento>()))
                .ReturnsAsync(respuestaEsperada);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.InsertarPeriodoDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.False);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Value.Resultado, Is.True);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("Regla creada con éxito"));
            });

            _negocioMock.Verify(n => n.InsertarPeriodoDescuento(
                It.Is<RequestRangoEnvioDescuento>(r =>
                    r.FechaVigenciaDesde == request.FechaVigenciaDesde &&
                    r.FechaVigenciaHasta == request.FechaVigenciaHasta &&
                    r.IdFormaDescuento == request.IdFormaDescuento &&
                    r.Rangos.Count == request.Rangos.Count)),
                Times.Once);
        }

        [Test]
        public async Task InsertarPeriodoDescuento_NegocioRetornaError_RetornaError()
        {
            var request = new RequestRangoEnvioDescuento
            {
                FechaVigenciaDesde = DateTime.UtcNow.AddDays(5),
                FechaVigenciaHasta = DateTime.UtcNow.AddDays(10),
                IdFormaDescuento = 1,
                Periodicidad = 1,
                DiasPeriodo = 5,
                ConfirmarAnulacion = false,
                Rangos = new List<RequestRangos>
                {
                    new RequestRangos
                    {
                        RangoDesde = 1,
                        RangoHasta = 5,
                        RangoConcepto = new List<RequestRangoConcepto>
                        {
                            new RequestRangoConcepto
                            {
                                IdConcepto = 1,
                                PorcentajeDescuento = 10m
                            }
                        }
                    }
                }
            };

            var respuestaError = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = "Error de validación",
                Descripcion = "Error de validación"
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.InsertarPeriodoDescuento(It.IsAny<RequestRangoEnvioDescuento>()))
                .ReturnsAsync(respuestaError);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.InsertarPeriodoDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.True);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Value.Resultado, Is.False);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("Error de validación"));
            });

            _negocioMock.Verify(n => n.InsertarPeriodoDescuento(It.IsAny<RequestRangoEnvioDescuento>()), Times.Once);
        }

        [Test]
        public async Task ConsultarReglasDescuento_ConRegistros_RetornaListaPaginada()
        {
            var request = new RequestPaginarDatos
            {
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var registros = new List<ResponseReglasDescuento>
            {
                new ResponseReglasDescuento
                {
                    Numero = 1,
                    Periodo = 1,
                    Tipo = "Tipo A",
                    Desde = DateTime.UtcNow,
                    Hasta = DateTime.UtcNow.AddDays(5),
                    UsuarioCreador = "usuario1",
                    FechaCreacion = DateTime.UtcNow,
                    Estado = "Pendiente"
                },
                new ResponseReglasDescuento
                {
                    Numero = 2,
                    Periodo = 2,
                    Tipo = "Tipo B",
                    Desde = DateTime.UtcNow.AddDays(1),
                    Hasta = DateTime.UtcNow.AddDays(6),
                    UsuarioCreador = "usuario2",
                    FechaCreacion = DateTime.UtcNow,
                    Estado = "Aprobado"
                }
            };

            var resultadoPaginado = ResultadoPaginado<ResponseReglasDescuento>.CrearPaginado(
                registros,
                request.NumeroPagina,
                request.TamanoPagina,
                registros.Count);

            var respuestaEsperada = new RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>>
            {
                Resultado = resultadoPaginado,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontraron reglas pendientes.",
                Descripcion = "Consulta exitosa."
            };

            _negocioMock
                .Setup(n => n.ConsultarReglasDescuento(request))
                .ReturnsAsync(respuestaEsperada);

            RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>> resultado =
                await _controller.ConsultarReglasDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado!.ListaResultado, Has.Count.EqualTo(2));
                Assert.That(resultado.Resultado.ListaResultado[0].Periodo, Is.EqualTo(1));
                Assert.That(resultado.Resultado.ListaResultado[1].Periodo, Is.EqualTo(2));
                Assert.That(resultado.Mensaje, Is.EqualTo("Se encontraron reglas pendientes."));
            });

            _negocioMock.Verify(n => n.ConsultarReglasDescuento(request), Times.Once);
        }

        [Test]
        public async Task ConsultarReglasDescuento_SinRegistros_RetornaNotFound()
        {
            var request = new RequestPaginarDatos
            {
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var resultadoPaginado = ResultadoPaginado<ResponseReglasDescuento>.CrearPaginado(
                new List<ResponseReglasDescuento>(),
                request.NumeroPagina,
                request.TamanoPagina,
                0);

            var respuestaEsperada = new RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>>
            {
                Resultado = null,
                Error = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "Datos no encontrados.",
                Descripcion = "No se encontraron reglas pendientes."
            };

            _negocioMock
                .Setup(n => n.ConsultarReglasDescuento(request))
                .ReturnsAsync(respuestaEsperada);

            RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>> resultado =
                await _controller.ConsultarReglasDescuento(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Resultado, Is.Null);
                Assert.That(resultado.Mensaje, Is.EqualTo("Datos no encontrados."));
                Assert.That(resultado.Descripcion, Is.EqualTo("No se encontraron reglas pendientes."));
            });

            _negocioMock.Verify(n => n.ConsultarReglasDescuento(request), Times.Once);
        }

        [Test]
        public async Task ConsultarReglasDescuento_VerificaPasoParametros()
        {
            var request = new RequestPaginarDatos
            {
                NumeroPagina = 2,
                TamanoPagina = 5
            };

            var resultadoPaginado = ResultadoPaginado<ResponseReglasDescuento>.CrearPaginado(
                new List<ResponseReglasDescuento>(),
                request.NumeroPagina,
                request.TamanoPagina,
                0);

            var respuestaEsperada = new RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>>
            {
                Resultado = resultadoPaginado,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontraron reglas pendientes."
            };

            _negocioMock
                .Setup(n => n.ConsultarReglasDescuento(It.IsAny<RequestPaginarDatos>()))
                .ReturnsAsync(respuestaEsperada);

            await _controller.ConsultarReglasDescuento(request);

            _negocioMock.Verify(n => n.ConsultarReglasDescuento(
                It.Is<RequestPaginarDatos>(r =>
                    r.NumeroPagina == request.NumeroPagina &&
                    r.TamanoPagina == request.TamanoPagina)),
                Times.Once);
        }

        [Test]
        public async Task ConsultarHistoricoReglas_ConRegistros_RetornaListaPaginada()
        {
            var request = new RequestPaginarDatosHistorico
            {
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var registros = new List<ResponseReglasHistorico>
    {
        new ResponseReglasHistorico
        {
            Numero = 1,
            Periodo = 10,
            Tipo = "Tipo A",
            Desde = DateTime.UtcNow,
            Hasta = DateTime.UtcNow.AddDays(5),
            UsuarioCreador = "usuario1",
            FechaCreacion = DateTime.UtcNow,
            Estado = "Pendiente",
            FechaGestion = DateTime.UtcNow.AddDays(1)
        },
        new ResponseReglasHistorico
        {
            Numero = 2,
            Periodo = 11,
            Tipo = "Tipo B",
            Desde = DateTime.UtcNow.AddDays(1),
            Hasta = DateTime.UtcNow.AddDays(6),
            UsuarioCreador = "usuario2",
            FechaCreacion = DateTime.UtcNow,
            Estado = "Aprobado",
            FechaGestion = DateTime.UtcNow.AddDays(2)
        }
    };

            var resultadoPaginado = ResultadoPaginado<ResponseReglasHistorico>.CrearPaginado(
                registros,
                request.NumeroPagina,
                request.TamanoPagina,
                registros.Count);

            var respuestaEsperada = new RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>
            {
                Resultado = resultadoPaginado,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontraron registros históricos.",
                Descripcion = "Consulta exitosa."
            };

            _negocioMock
                .Setup(n => n.ConsultarHistoricoReglas(request))
                .ReturnsAsync(respuestaEsperada);

            ActionResult<RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>> resultado =
                await _controller.ConsultarHistoricoReglas(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                var respuesta = resultado.Value;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.False);
                Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(respuesta.Resultado, Is.Not.Null);
                Assert.That(respuesta.Resultado!.ListaResultado, Has.Count.EqualTo(2));
                Assert.That(respuesta.Resultado.ListaResultado[0].Periodo, Is.EqualTo(10));
                Assert.That(respuesta.Resultado.ListaResultado[1].Periodo, Is.EqualTo(11));
                Assert.That(respuesta.Resultado.ListaResultado[0].FechaGestion, Is.Not.Null);
                Assert.That(respuesta.Mensaje, Is.EqualTo("Se encontraron registros históricos."));
            });

            _negocioMock.Verify(n => n.ConsultarHistoricoReglas(request), Times.Once);
        }

        [Test]
        public async Task ConsultarHistoricoReglas_SinRegistros_RetornaNoContent()
        {
            var request = new RequestPaginarDatosHistorico
            {
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var respuestaEsperada = new RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>
            {
                Resultado = null,
                Error = false,
                StatusCode = (int)HttpStatusCode.NoContent,
                Mensaje = "Datos no encontrados.",
                Descripcion = "No se encontraron registros en el histórico."
            };

            _negocioMock
                .Setup(n => n.ConsultarHistoricoReglas(request))
                .ReturnsAsync(respuestaEsperada);

            ActionResult<RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>> resultado =
                await _controller.ConsultarHistoricoReglas(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                var respuesta = resultado.Value;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.False);
                Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
                Assert.That(respuesta.Resultado, Is.Null);
                Assert.That(respuesta.Mensaje, Is.EqualTo("Datos no encontrados."));
                Assert.That(respuesta.Descripcion, Is.EqualTo("No se encontraron registros en el histórico."));
            });

            _negocioMock.Verify(n => n.ConsultarHistoricoReglas(request), Times.Once);
        }

        [Test]
        public async Task ConsultarHistoricoReglas_VerificaPasoParametros()
        {
            var request = new RequestPaginarDatosHistorico
            {
                NumeroPagina = 3,
                TamanoPagina = 20
            };

            var resultadoPaginado = ResultadoPaginado<ResponseReglasHistorico>.CrearPaginado(
                new List<ResponseReglasHistorico>(),
                request.NumeroPagina,
                request.TamanoPagina,
                0);

            var respuestaEsperada = new RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>
            {
                Resultado = resultadoPaginado,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontraron registros históricos."
            };

            _negocioMock
                .Setup(n => n.ConsultarHistoricoReglas(It.IsAny<RequestPaginarDatosHistorico>()))
                .ReturnsAsync(respuestaEsperada);

            await _controller.ConsultarHistoricoReglas(request);

            _negocioMock.Verify(n => n.ConsultarHistoricoReglas(
                It.Is<RequestPaginarDatosHistorico>(r =>
                    r.NumeroPagina == request.NumeroPagina &&
                    r.TamanoPagina == request.TamanoPagina)),
                Times.Once);
        }

        [Test]
        public async Task ConsultarHistoricoReglas_SoloDesde_RetornaBadRequest()
        {
            var request = new RequestPaginarDatosHistorico
            {
                NumeroPagina = 1,
                TamanoPagina = 10,
                Desde = DateTime.UtcNow
            };

            ActionResult<RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>> resultado =
                await _controller.ConsultarHistoricoReglas(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(respuesta.Mensaje, Is.EqualTo("Fechas incompletas."));
                Assert.That(respuesta.Descripcion, Is.EqualTo("Si envía una fecha, debe enviar también la otra (Desde y Hasta)."));
            });

            _negocioMock.Verify(n => n.ConsultarHistoricoReglas(It.IsAny<RequestPaginarDatosHistorico>()), Times.Never);
        }

        [Test]
        public async Task ConsultarHistoricoReglas_SoloHasta_RetornaBadRequest()
        {
            var request = new RequestPaginarDatosHistorico
            {
                NumeroPagina = 1,
                TamanoPagina = 10,
                Hasta = DateTime.UtcNow
            };

            ActionResult<RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>> resultado =
                await _controller.ConsultarHistoricoReglas(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(respuesta.Mensaje, Is.EqualTo("Fechas incompletas."));
                Assert.That(respuesta.Descripcion, Is.EqualTo("Si envía una fecha, debe enviar también la otra (Desde y Hasta)."));
            });

            _negocioMock.Verify(n => n.ConsultarHistoricoReglas(It.IsAny<RequestPaginarDatosHistorico>()), Times.Never);
        }

        [Test]
        public async Task ConsultarHistoricoReglas_DesdeMayorQueHasta_RetornaBadRequest()
        {
            var request = new RequestPaginarDatosHistorico
            {
                NumeroPagina = 1,
                TamanoPagina = 10,
                Desde = DateTime.UtcNow.AddDays(5),
                Hasta = DateTime.UtcNow
            };

            ActionResult<RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>> resultado =
                await _controller.ConsultarHistoricoReglas(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(respuesta.Mensaje, Is.EqualTo("Rango de fechas inválido."));
                Assert.That(respuesta.Descripcion, Is.EqualTo("La fecha Desde no puede ser mayor que la fecha Hasta."));
            });

            _negocioMock.Verify(n => n.ConsultarHistoricoReglas(It.IsAny<RequestPaginarDatosHistorico>()), Times.Never);
        }

        [Test]
        public async Task ModificarEstadoRegla_UsuarioVacio_RetornaBadRequest()
        {
            var request = new RequestDecisionRegla
            {
                IdPeriodo = 1,
                Estado = true,
                Comentario = null
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.ModificarEstadoRegla(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<bool>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo(400));
            });

            _negocioMock.Verify(n => n.ModificarEstadoRegla(It.IsAny<RequestDecisionRegla>()), Times.Never);
        }

        [Test]
        public async Task ModificarEstadoRegla_RequestNull_RetornaBadRequest()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.ModificarEstadoRegla(null!);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<bool>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo(400));
            });

            _negocioMock.Verify(n => n.ModificarEstadoRegla(It.IsAny<RequestDecisionRegla>()), Times.Never);
        }

        [Test]
        public async Task ModificarEstadoRegla_Aprobacion_RetornaOk()
        {
            var request = new RequestDecisionRegla
            {
                IdPeriodo = 1,
                Estado = true,
                Comentario = null
            };

            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Actualización exitosa",
                Descripcion = "Regla aprobada correctamente."
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.ModificarEstadoRegla(It.IsAny<RequestDecisionRegla>()))
                .ReturnsAsync(respuestaEsperada);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.ModificarEstadoRegla(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.False);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Value.Resultado, Is.True);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("Actualización exitosa"));
                Assert.That(resultado.Value.Descripcion, Is.EqualTo("Regla aprobada correctamente."));
            });

            _negocioMock.Verify(n => n.ModificarEstadoRegla(
                It.Is<RequestDecisionRegla>(r =>
                    r.IdPeriodo == request.IdPeriodo &&
                    r.Estado == request.Estado &&
                    r.Comentario == request.Comentario)),
                Times.Once);
        }

        [Test]
        public async Task ModificarEstadoRegla_Rechazo_RetornaOk()
        {
            var request = new RequestDecisionRegla
            {
                IdPeriodo = 2,
                Estado = false,
                Comentario = "No cumple con los requisitos"
            };

            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Actualización exitosa",
                Descripcion = "Regla rechazada correctamente."
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.ModificarEstadoRegla(It.IsAny<RequestDecisionRegla>()))
                .ReturnsAsync(respuestaEsperada);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.ModificarEstadoRegla(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.False);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Value.Resultado, Is.True);
                Assert.That(resultado.Value.Descripcion, Is.EqualTo("Regla rechazada correctamente."));
            });

            _negocioMock.Verify(n => n.ModificarEstadoRegla(
                It.Is<RequestDecisionRegla>(r =>
                    r.IdPeriodo == request.IdPeriodo &&
                    r.Estado == request.Estado &&
                    r.Comentario == request.Comentario)),
                Times.Once);
        }

        [Test]
        public async Task ModificarEstadoRegla_NegocioRetornaError_RetornaError()
        {
            var request = new RequestDecisionRegla
            {
                IdPeriodo = 3,
                Estado = true,
                Comentario = null
            };

            var respuestaError = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = true,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "No se encontro el registro",
                Descripcion = "No se encuentra el registro del Período de Descuento"
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.ModificarEstadoRegla(It.IsAny<RequestDecisionRegla>()))
                .ReturnsAsync(respuestaError);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.ModificarEstadoRegla(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.True);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
                Assert.That(resultado.Value.Resultado, Is.False);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("No se encontro el registro"));
            });

            _negocioMock.Verify(n => n.ModificarEstadoRegla(It.IsAny<RequestDecisionRegla>()), Times.Once);
        }

        #endregion

        #region NotificacionUsuarios

        [Test]
        public async Task VerificarCorreoUsuario_UsuarioVacio_RetornaBadRequest()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.VerificarCorreoUsuario();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<bool>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo(400));
                Assert.That(respuesta.Mensaje, Is.EqualTo("El cuerpo de la solicitud no puede estar vacío."));
            });

            _negocioMock.Verify(n => n.VerificarCorreoUsuario(), Times.Never);
        }

        [Test]
        public async Task VerificarCorreoUsuario_UsuarioValido_RetornaOk()
        {
            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Usuario tiene correo",
                Descripcion = "El usuario tiene correo configurado"
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.VerificarCorreoUsuario())
                .ReturnsAsync(respuestaEsperada);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.VerificarCorreoUsuario();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.False);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Value.Resultado, Is.True);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("Usuario tiene correo"));
            });

            _negocioMock.Verify(n => n.VerificarCorreoUsuario(), Times.Once);
        }

        [Test]
        public async Task VerificarCorreoUsuario_UsuarioSinCorreo_RetornaFalse()
        {
            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Usuario no tiene correo",
                Descripcion = "El usuario no tiene correo configurado"
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-sin-correo");

            _negocioMock
                .Setup(n => n.VerificarCorreoUsuario())
                .ReturnsAsync(respuestaEsperada);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.VerificarCorreoUsuario();

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.False);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Value.Resultado, Is.False);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("Usuario no tiene correo"));
            });

            _negocioMock.Verify(n => n.VerificarCorreoUsuario(), Times.Once);
        }

        [Test]
        public async Task ConsultarUsuariosNotificacion_ConUsuarios_RetornaLista()
        {
            var usuariosEsperados = new List<ResponseUsuarioNotificacionDescuento>
            {
                new ResponseUsuarioNotificacionDescuento
                {
                    IdUsuarioNotificacion = 1,
                    Correo = "usuario1@test.com"
                },
                new ResponseUsuarioNotificacionDescuento
                {
                    IdUsuarioNotificacion = 2,
                    Correo = "usuario2@test.com"
                },
                new ResponseUsuarioNotificacionDescuento
                {
                    IdUsuarioNotificacion = 3,
                    Correo = "usuario3@test.com"
                }
            };

            var respuestaEsperada = new RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>>
            {
                Resultado = usuariosEsperados,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Consulta exitosa",
                Descripcion = "Se consulto los usuarios a notificar"
            };

            _negocioMock
                .Setup(n => n.ConsultarUsuariosNotificacion())
                .ReturnsAsync(respuestaEsperada);

            RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>> resultado = 
                await _controller.ConsultarUsuariosNotificacion();

            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Consulta exitosa"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Se consulto los usuarios a notificar"));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado, Has.Count.EqualTo(3));
                Assert.That(resultado.Resultado[0].IdUsuarioNotificacion, Is.EqualTo(1));
                Assert.That(resultado.Resultado[0].Correo, Is.EqualTo("usuario1@test.com"));
                Assert.That(resultado.Resultado[1].IdUsuarioNotificacion, Is.EqualTo(2));
                Assert.That(resultado.Resultado[1].Correo, Is.EqualTo("usuario2@test.com"));
            });

            _negocioMock.Verify(n => n.ConsultarUsuariosNotificacion(), Times.Once);
        }

        [Test]
        public async Task ConsultarUsuariosNotificacion_ListaVacia_RetornaListaVacia()
        {
            var respuestaEsperada = new RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>>
            {
                Resultado = new List<ResponseUsuarioNotificacionDescuento>(),
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Consulta exitosa",
                Descripcion = "Se consulto los usuarios a notificar"
            };

            _negocioMock
                .Setup(n => n.ConsultarUsuariosNotificacion())
                .ReturnsAsync(respuestaEsperada);

            RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>> resultado = 
                await _controller.ConsultarUsuariosNotificacion();

            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Consulta exitosa"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Se consulto los usuarios a notificar"));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado, Is.Empty);
            });

            _negocioMock.Verify(n => n.ConsultarUsuariosNotificacion(), Times.Once);
        }

        [Test]
        public async Task ConsultarUsuariosNotificacion_UnSoloUsuario_RetornaListaConUnElemento()
        {
            var usuarioEsperado = new List<ResponseUsuarioNotificacionDescuento>
            {
                new ResponseUsuarioNotificacionDescuento
                {
                    IdUsuarioNotificacion = 10,
                    Correo = "unico@test.com"
                }
            };

            var respuestaEsperada = new RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>>
            {
                Resultado = usuarioEsperado,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Consulta exitosa",
                Descripcion = "Se consulto los usuarios a notificar"
            };

            _negocioMock
                .Setup(n => n.ConsultarUsuariosNotificacion())
                .ReturnsAsync(respuestaEsperada);

            RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>> resultado = 
                await _controller.ConsultarUsuariosNotificacion();

            Assert.Multiple(() =>
            {
                Assert.That(resultado, Is.Not.Null);
                Assert.That(resultado.Error, Is.False);
                Assert.That(resultado.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Mensaje, Is.EqualTo("Consulta exitosa"));
                Assert.That(resultado.Descripcion, Is.EqualTo("Se consulto los usuarios a notificar"));
                Assert.That(resultado.Resultado, Is.Not.Null);
                Assert.That(resultado.Resultado, Has.Count.EqualTo(1));
                Assert.That(resultado.Resultado[0].IdUsuarioNotificacion, Is.EqualTo(10));
                Assert.That(resultado.Resultado[0].Correo, Is.EqualTo("unico@test.com"));
            });

            _negocioMock.Verify(n => n.ConsultarUsuariosNotificacion(), Times.Once);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_UsuarioVacio_RetornaBadRequest()
        {
            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = "test@test.com",
                Parametrizador = false
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.CrearUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<bool>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo(400));
                Assert.That(respuesta.Mensaje, Is.EqualTo("El cuerpo de la solicitud no puede estar vacío."));
            });

            _negocioMock.Verify(n => n.CrearUsuariosNotificacion(It.IsAny<RequestNotificacionesUsuariosDescuentos>()), Times.Never);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_RequestNull_RetornaBadRequest()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.CrearUsuariosNotificacion(null!);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<bool>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo(400));
                Assert.That(respuesta.Mensaje, Is.EqualTo("El cuerpo de la solicitud no puede estar vacío."));
            });

            _negocioMock.Verify(n => n.CrearUsuariosNotificacion(It.IsAny<RequestNotificacionesUsuariosDescuentos>()), Times.Never);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_Valido_RetornaOk()
        {
            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = "nuevo@test.com",
                Parametrizador = false
            };

            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Usuarios creados exitosamente",
                Descripcion = "Se crearon los usuarios de notificación correctamente"
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.CrearUsuariosNotificacion(It.IsAny<RequestNotificacionesUsuariosDescuentos>()))
                .ReturnsAsync(respuestaEsperada);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.CrearUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.False);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Value.Resultado, Is.True);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("Usuarios creados exitosamente"));
            });

            _negocioMock.Verify(n => n.CrearUsuariosNotificacion(
                It.Is<RequestNotificacionesUsuariosDescuentos>(r =>
                    r.Correo == request.Correo &&
                    r.Parametrizador == request.Parametrizador)),
                Times.Once);
        }

        [Test]
        public async Task CrearUsuariosNotificacion_NegocioRetornaError_RetornaError()
        {
            var request = new RequestNotificacionesUsuariosDescuentos
            {
                Correo = "invalido",
                Parametrizador = false
            };

            var respuestaError = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = "Error de validación",
                Descripcion = "El correo no es válido"
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.CrearUsuariosNotificacion(It.IsAny<RequestNotificacionesUsuariosDescuentos>()))
                .ReturnsAsync(respuestaError);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.CrearUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.True);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Value.Resultado, Is.False);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("Error de validación"));
            });

            _negocioMock.Verify(n => n.CrearUsuariosNotificacion(It.IsAny<RequestNotificacionesUsuariosDescuentos>()), Times.Once);
        }

        [Test]
        public async Task EliminarUsuariosNotificacion_UsuarioVacio_RetornaBadRequest()
        {
            var request = new RequestEliminarUsuarioNotificacion
            {
                UsuariosNotificacion = new List<UsuarioAEliminar>
                {
                    new UsuarioAEliminar { Id = 1, Correo = "test@test.com" }
                }
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.EliminarUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<bool>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo(400));
                Assert.That(respuesta.Mensaje, Is.EqualTo("El cuerpo de la solicitud no puede estar vacío."));
            });

            _negocioMock.Verify(n => n.EliminarUsuariosNotificacion(It.IsAny<RequestEliminarUsuarioNotificacion>()), Times.Never);
        }

        [Test]
        public async Task EliminarUsuariosNotificacion_RequestNull_RetornaBadRequest()
        {
            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns(string.Empty);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.EliminarUsuariosNotificacion(null!);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Result, Is.InstanceOf<BadRequestObjectResult>());
                var badRequestResult = resultado.Result as BadRequestObjectResult;
                Assert.That(badRequestResult, Is.Not.Null);
                var respuesta = badRequestResult!.Value as RespuestaGeneral<bool>;
                Assert.That(respuesta, Is.Not.Null);
                Assert.That(respuesta!.Error, Is.True);
                Assert.That(respuesta.StatusCode, Is.EqualTo(400));
                Assert.That(respuesta.Mensaje, Is.EqualTo("El cuerpo de la solicitud no puede estar vacío."));
            });

            _negocioMock.Verify(n => n.EliminarUsuariosNotificacion(It.IsAny<RequestEliminarUsuarioNotificacion>()), Times.Never);
        }

        [Test]
        public async Task EliminarUsuariosNotificacion_Valido_RetornaOk()
        {
            var request = new RequestEliminarUsuarioNotificacion
            {
                UsuariosNotificacion = new List<UsuarioAEliminar>
                {
                    new UsuarioAEliminar { Id = 1, Correo = "usuario1@test.com" },
                    new UsuarioAEliminar { Id = 2, Correo = "usuario2@test.com" }
                }
            };

            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se eliminaron usuarios notificacion correctamente.",
                Descripcion = "Eliminación correos completada."
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.EliminarUsuariosNotificacion(It.IsAny<RequestEliminarUsuarioNotificacion>()))
                .ReturnsAsync(respuestaEsperada);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.EliminarUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.False);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Value.Resultado, Is.True);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("Se eliminaron usuarios notificacion correctamente."));
                Assert.That(resultado.Value.Descripcion, Is.EqualTo("Eliminación correos completada."));
            });

            _negocioMock.Verify(n => n.EliminarUsuariosNotificacion(
                It.Is<RequestEliminarUsuarioNotificacion>(r =>
                    r.UsuariosNotificacion.Count == request.UsuariosNotificacion.Count &&
                    r.UsuariosNotificacion[0].Id == request.UsuariosNotificacion[0].Id &&
                    r.UsuariosNotificacion[0].Correo == request.UsuariosNotificacion[0].Correo)),
                Times.Once);
        }

        [Test]
        public async Task EliminarUsuariosNotificacion_ListaVacia_RetornaOk()
        {
            var request = new RequestEliminarUsuarioNotificacion
            {
                UsuariosNotificacion = new List<UsuarioAEliminar>()
            };

            var respuestaEsperada = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "No hay correos a eliminar",
                Descripcion = "Lista de ids vacia"
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.EliminarUsuariosNotificacion(It.IsAny<RequestEliminarUsuarioNotificacion>()))
                .ReturnsAsync(respuestaEsperada);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.EliminarUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.False);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
                Assert.That(resultado.Value.Resultado, Is.True);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("No hay correos a eliminar"));
            });

            _negocioMock.Verify(n => n.EliminarUsuariosNotificacion(It.IsAny<RequestEliminarUsuarioNotificacion>()), Times.Once);
        }

        [Test]
        public async Task EliminarUsuariosNotificacion_NegocioRetornaError_RetornaError()
        {
            var request = new RequestEliminarUsuarioNotificacion
            {
                UsuariosNotificacion = new List<UsuarioAEliminar>
                {
                    new UsuarioAEliminar { Id = 999, Correo = "inexistente@test.com" }
                }
            };

            var respuestaError = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = "Error al eliminar usuarios",
                Descripcion = "No se pudieron eliminar los usuarios"
            };

            _utilidadesMock.Setup(u => u.ObtenerUsuario()).Returns("usuario-test");

            _negocioMock
                .Setup(n => n.EliminarUsuariosNotificacion(It.IsAny<RequestEliminarUsuarioNotificacion>()))
                .ReturnsAsync(respuestaError);

            ActionResult<RespuestaGeneral<bool>> resultado = await _controller.EliminarUsuariosNotificacion(request);

            Assert.Multiple(() =>
            {
                Assert.That(resultado.Value, Is.Not.Null);
                Assert.That(resultado.Value!.Error, Is.True);
                Assert.That(resultado.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
                Assert.That(resultado.Value.Resultado, Is.False);
                Assert.That(resultado.Value.Mensaje, Is.EqualTo("Error al eliminar usuarios"));
            });

            _negocioMock.Verify(n => n.EliminarUsuariosNotificacion(It.IsAny<RequestEliminarUsuarioNotificacion>()), Times.Once);
        }

        #endregion
    }
}
