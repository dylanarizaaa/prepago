using _1.SeguridadServicios.Controllers;
using _2.SeguridadNegocio.Interface;
using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5.SeguridadNUnit.SeguridadServicios
{
    public class SaldosControllerTest
    {
        private Mock<INegocio> _negocioMock;
        private SaldosController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioMock = new Mock<INegocio>();
            _controller = new SaldosController(_negocioMock.Object);
        }

        [Test]
        public async Task ConsultarCuentaPrepago_DevuelveRespuesta()
        {
            var respuesta = new RespuestaGeneral<ResponseCuentaPrepago>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseCuentaPrepago
                {
                    IdCuentaPrepago = 1,
                    Correo = "correo@correo.com",
                    Celular = "3001234567",
                    TieneCuentaPrepago = true,
                    TieneCuentaCorreo = true,
                    TieneCuentaCelular = true
                },
                StatusCode = 200,
                Descripcion = "desc"
            };

            _negocioMock.Setup(n => n.ConsultarCuentaPrepago(EnumTipoDocumento.CC, "123", EnumTipoPrepago.PortalClientes))
                .ReturnsAsync(respuesta);

            var result = await _controller.ConsultarCuentaPrepago(EnumTipoDocumento.CC, "123", EnumTipoPrepago.PortalClientes);

            Assert.That(result.Value, Is.EqualTo(respuesta));
        }

        [Test]
        public async Task ConsultarCuentaPrepago_RespuestaNula()
        {
            _negocioMock.Setup(n => n.ConsultarCuentaPrepago(EnumTipoDocumento.CC, "123", EnumTipoPrepago.PortalClientes))
                .ReturnsAsync((RespuestaGeneral<ResponseCuentaPrepago>?)null);

            var result = await _controller.ConsultarCuentaPrepago(EnumTipoDocumento.CC, "123", EnumTipoPrepago.PortalClientes);

            Assert.That(result.Value, Is.Null);
        }
    }
}
