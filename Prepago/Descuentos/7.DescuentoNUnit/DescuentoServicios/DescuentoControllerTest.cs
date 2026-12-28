using _1.DescuentoServicios.Controllers;
using _3.DescuentoNegocio.Interface;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Generico;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net;

namespace _7.DescuentoNUnit.DescuentoServicios
{
    public class DescuentoControllerTest
    {
        private Mock<INegocio> _negocioMock;
        private DescuentoController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioMock = new Mock<INegocio>();
            _controller = new DescuentoController(_negocioMock.Object);
        }

        #region AgregarDescuento
        [Test]
        public async Task AgregarDescuento_ConDatosValidos_RetornaOk()
        {
            var request = new RequestDescuento
            {
                IdCliente = 1,
                Acta = "ACTA1",
                FechaVigencia = DateTime.Now.AddDays(30),
                ConceptoDescuento = new List<ConceptoDescuento>
                {
                    new ConceptoDescuento
                    {
                        IdConcepto = 1,
                        PorcentajeDescuentoConcepto = 10
                    }
                }
            };

            var respuesta = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se agrega descuento correctamente",
                Descripcion = "Exitoso"
            };

            _negocioMock.Setup(n => n.AgregarDescuento(It.IsAny<RequestDescuento>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.InsertarDescuentos(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Resultado, Is.True);
            Assert.That(result.Value.Error, Is.False);
            _negocioMock.Verify(n => n.AgregarDescuento(It.Is<RequestDescuento>(r => r.IdCliente == 1)), Times.Once);
        }

        [Test]
        public async Task AgregarDescuento_ConError_RetornaError()
        {
            var request = new RequestDescuento
            {
                IdCliente = 1,
                Acta = "ACTA1",
                FechaVigencia = DateTime.Now.AddDays(30),
                ConceptoDescuento = new List<ConceptoDescuento>()
            };

            var respuesta = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = true,
                StatusCode = (int)HttpStatusCode.UnprocessableEntity,
                Mensaje = "Error al agregar descuento personalizado",
                Descripcion = "Fallido"
            };

            _negocioMock.Setup(n => n.AgregarDescuento(It.IsAny<RequestDescuento>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.InsertarDescuentos(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Resultado, Is.False);
            Assert.That(result.Value.Error, Is.True);
            Assert.That(result.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.UnprocessableEntity));
        }
        #endregion

        #region EliminarDescuento
        [Test]
        public async Task EliminarDescuento_ConIdClienteValido_RetornaOk()
        {
            var idCliente = 1L;
            var respuesta = new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Descuento Eliminado",
                Descripcion = "Exitoso"
            };

            _negocioMock.Setup(n => n.EliminarDescuento(It.IsAny<long>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.EliminarDescuento(idCliente);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Resultado, Is.True);
            Assert.That(result.Value.Error, Is.False);
            _negocioMock.Verify(n => n.EliminarDescuento(idCliente), Times.Once);
        }

        [Test]
        public async Task EliminarDescuento_SinDescuentos_RetornaError()
        {
            var idCliente = 1L;
            var respuesta = new RespuestaGeneral<bool>
            {
                Resultado = false,
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = "El cliente no tiene descuentos personalizados actualmente",
                Descripcion = "Fallido"
            };

            _negocioMock.Setup(n => n.EliminarDescuento(It.IsAny<long>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.EliminarDescuento(idCliente);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Resultado, Is.False);
            Assert.That(result.Value.Error, Is.True);
            Assert.That(result.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
        }
        #endregion

        #region ListarDescuentosCliente
        [Test]
        public async Task ListarDescuentosCliente_ConDatosValidos_RetornaPaginado()
        {
            var request = new RequestPaginarDescuentos
            {
                NumeroIdentificacion = 123,
                TipoIdentificacion = EnumTipoDocumento.CC,
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var listaDescuentos = new List<ResponseDescuento>
            {
                new ResponseDescuento
                {
                    IdDescuento = 1,
                    TipoDescuento = EnumTipoDescuento.Personalizado,
                    Acta = "ACTA1",
                    Estado = true,
                    FechaCambio = DateTime.Now
                }
            };

            var listadoDescuentos = new ResponseConsultaDescuentosPaginado
            {
                Cliente = new ResponseCliente
                {
                    IdCliente = 1,
                    DocumentoCliente = "123",
                    NombreCliente = "Juan Pérez"
                },
                ListadoDescuentos = ResultadoPaginado<ResponseDescuento>.CrearPaginado(
                    listaDescuentos,
                    1,
                    10,
                    1)
            };

            var respuesta = new RespuestaGeneral<ResponseConsultaDescuentosPaginado>
            {
                Resultado = listadoDescuentos,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Exitoso",
                Descripcion = "Exitoso"
            };

            _negocioMock.Setup(n => n.ListarDescuentosCliente(It.IsAny<RequestPaginarDescuentos>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.ConsultarListadoDescuentos(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Resultado, Is.Not.Null);
            Assert.That(result.Value.Resultado.Cliente, Is.Not.Null);
            Assert.That(result.Value.Resultado.Cliente.IdCliente, Is.EqualTo(1));
            Assert.That(result.Value.Resultado.ListadoDescuentos, Is.Not.Null);
            Assert.That(result.Value.Resultado.ListadoDescuentos.TotalElementos, Is.EqualTo(1));
            _negocioMock.Verify(n => n.ListarDescuentosCliente(It.Is<RequestPaginarDescuentos>(r => r.NumeroIdentificacion == 123)), Times.Once);
        }

        [Test]
        public async Task ListarDescuentosCliente_SinCuentaPrepago_RetornaError()
        {
            var request = new RequestPaginarDescuentos
            {
                NumeroIdentificacion = 123,
                TipoIdentificacion = EnumTipoDocumento.CC,
                NumeroPagina = 1,
                TamanoPagina = 10
            };

            var respuesta = new RespuestaGeneral<ResponseConsultaDescuentosPaginado>
            {
                Resultado = new ResponseConsultaDescuentosPaginado(),
                Error = true,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "El cliente no tiene una cuenta prepago activa.",
                Descripcion = "Cuenta prepago no encontrada"
            };

            _negocioMock.Setup(n => n.ListarDescuentosCliente(It.IsAny<RequestPaginarDescuentos>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.ConsultarListadoDescuentos(request);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Error, Is.True);
            Assert.That(result.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
        }
        #endregion

        #region ConsultaDetalleDescuento
        [Test]
        public async Task ConsultaDetalleDescuento_ConDescuentoValido_RetornaDetalle()
        {
            var idCliente = 1L;
            var idDescuento = 1;

            var detalleDescuento = new ResponseDescuentoDetalle
            {
                DetalleDescuento = new List<ConceptoDescuento>
                {
                    new ConceptoDescuento
                    {
                        IdConcepto = 1,
                        NombreConcepto = "Flete",
                        PorcentajeDescuentoConcepto = 10
                    }
                }
            };

            var respuesta = new RespuestaGeneral<ResponseDescuentoDetalle>
            {
                Resultado = detalleDescuento,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Exitoso",
                Descripcion = "Exitoso"
            };

            _negocioMock.Setup(n => n.ConsultaDetalleDescuento(It.IsAny<long>(), It.IsAny<int>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.ConsultaDetalleDescuento(idCliente, idDescuento);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Resultado, Is.Not.Null);
            Assert.That(result.Value.Resultado.DetalleDescuento, Is.Not.Null);
            Assert.That(result.Value.Resultado.DetalleDescuento.Count, Is.EqualTo(1));
            _negocioMock.Verify(n => n.ConsultaDetalleDescuento(idCliente, idDescuento), Times.Once);
        }

        [Test]
        public async Task ConsultaDetalleDescuento_SinDetalle_RetornaNotFound()
        {
            var idCliente = 1L;
            var idDescuento = 1;

            var respuesta = new RespuestaGeneral<ResponseDescuentoDetalle>
            {
                Resultado = null,
                Error = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Mensaje = "El descuento no cuenta con detalle",
                Descripcion = "Fallido"
            };

            _negocioMock.Setup(n => n.ConsultaDetalleDescuento(It.IsAny<long>(), It.IsAny<int>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.ConsultaDetalleDescuento(idCliente, idDescuento);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Resultado, Is.Null);
            Assert.That(result.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
        }
        #endregion

        #region ConsultarDescuentoCliente
        [Test]
        public async Task ConsultarDescuentoCliente_ConDescuento_RetornaClienteYDescuento()
        {
            var numeroIdentificacion = "123";
            var tipoIdentificacion = EnumTipoDocumento.CC;
            var tipoPrepago = EnumTipoPrepago.PortalClientes;

            var clienteDescuento = new ResponseClienteDescuentoConsumoExterno
            {
                Cliente = new ResponseCliente
                {
                    IdCliente = 1,
                    DocumentoCliente = "123",
                    NombreCliente = "Juan Pérez"
                },
                Descuento = new ResponseDescuentoConsumoExterno
                {
                    FechaCambio = DateTime.Now,
                    Acta = "ACTA1",
                    Conceptos = new List<ResponseDetalleConcepto>
                    {
                        new ResponseDetalleConcepto
                        {
                            CodigoConcepto = "FLETE",
                            Porcentaje = 10
                        }
                    }
                }
            };

            var respuesta = new RespuestaGeneral<ResponseClienteDescuentoConsumoExterno>
            {
                Resultado = clienteDescuento,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Exitoso",
                Descripcion = "Exitoso"
            };

            _negocioMock.Setup(n => n.ConsultarUltimoDescuentoxIdentificacion(
                It.IsAny<string>(),
                It.IsAny<EnumTipoDocumento>(),
                It.IsAny<EnumTipoPrepago>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.ConsultarDescuentos(numeroIdentificacion, tipoIdentificacion, tipoPrepago);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Resultado, Is.Not.Null);
            Assert.That(result.Value.Resultado.Cliente, Is.Not.Null);
            Assert.That(result.Value.Resultado.Cliente.IdCliente, Is.EqualTo(1));
            Assert.That(result.Value.Resultado.Descuento, Is.Not.Null);
            Assert.That(result.Value.Resultado.Descuento.Conceptos, Is.Not.Null);
            Assert.That(result.Value.Resultado.Descuento.Conceptos.Count, Is.EqualTo(1));
            _negocioMock.Verify(n => n.ConsultarUltimoDescuentoxIdentificacion(
                numeroIdentificacion,
                tipoIdentificacion,
                tipoPrepago), Times.Once);
        }

        [Test]
        public async Task ConsultarDescuentoCliente_ClienteNoExiste_RetornaError()
        {
            var numeroIdentificacion = "999";
            var tipoIdentificacion = EnumTipoDocumento.CC;
            var tipoPrepago = EnumTipoPrepago.PortalClientes;

            var respuesta = new RespuestaGeneral<ResponseClienteDescuentoConsumoExterno>
            {
                Resultado = new ResponseClienteDescuentoConsumoExterno(),
                Error = true,
                StatusCode = (int)HttpStatusCode.NoContent,
                Mensaje = "El cliente no existe o no se encuentra activo",
                Descripcion = "No se encontraron registros válidos del cliente"
            };

            _negocioMock.Setup(n => n.ConsultarUltimoDescuentoxIdentificacion(
                It.IsAny<string>(),
                It.IsAny<EnumTipoDocumento>(),
                It.IsAny<EnumTipoPrepago>()))
                .ReturnsAsync(respuesta);
            var result = await _controller.ConsultarDescuentos(numeroIdentificacion, tipoIdentificacion, tipoPrepago);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Error, Is.True);
            Assert.That(result.Value.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
        }

        [Test]
        public async Task ConsultarDescuentoCliente_ConTipoPrepagoDefault_UsaPortalClientes()
        {
            var numeroIdentificacion = "123";
            var tipoIdentificacion = EnumTipoDocumento.CC;

            var respuesta = new RespuestaGeneral<ResponseClienteDescuentoConsumoExterno>
            {
                Resultado = new ResponseClienteDescuentoConsumoExterno
                {
                    Cliente = new ResponseCliente { IdCliente = 1 },
                    Descuento = new ResponseDescuentoConsumoExterno()
                },
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Exitoso",
                Descripcion = "Exitoso"
            };

            _negocioMock.Setup(n => n.ConsultarUltimoDescuentoxIdentificacion(
                It.IsAny<string>(),
                It.IsAny<EnumTipoDocumento>(),
                It.IsAny<EnumTipoPrepago>()))
                .ReturnsAsync(respuesta);

            var result = await _controller.ConsultarDescuentos(numeroIdentificacion, tipoIdentificacion);

            Assert.That(result, Is.Not.Null);
            _negocioMock.Verify(n => n.ConsultarUltimoDescuentoxIdentificacion(
                numeroIdentificacion,
                tipoIdentificacion,
                EnumTipoPrepago.PortalClientes), Times.Once);
        }
        #endregion
    }
}
