using _1.TransaccionesServicios.Controllers;
using _3.TransaccionesNegocio.Negocio.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.TransaccionesNUnit.TransaccionesServicios
{
    public class MensajeriaControllerTest
    {
        private Mock<INegocio> _negocioMock;
        private MensajeriaController _controller;

        [SetUp]
        public void Setup()
        {
            _negocioMock = new Mock<INegocio>();
            _controller = new MensajeriaController(_negocioMock.Object);
        }

        [Test]
        public void EnviarMensajeOTP_DevuelveRespuesta()
        {
            var request = new RequestEnvioMensajeTransaccional
            {
                TipoDocumento = EnumTipoDocumento.CC,
                NumeroDocumento = "123",
                TipoPrepago = EnumTipoPrepago.PortalClientes,
                TipoEnvio = EnumCanalEnvioMensajeTransaccional.Sms
            };
            var respuesta = new RespuestaGeneral<ResponseEnvioMensajeTransaccional>
            {
                Error = false,
                Mensaje = "ok",
                Resultado = new ResponseEnvioMensajeTransaccional
                {
                    TiempoExpiracionCodigoTransaccional = 10,
                    TiempoBloqueoEnvioMensajes = 2,
                    MaxMensajesEnviadosCodTrans = 3,
                    FechaCreacionCodigo = System.DateTime.Now,
                    EstadosValidacionEnvioCodigoTransaccional = EnumEstadosEnvioCodigoTransaccional.EnviadoCorrectamente
                },
                StatusCode = 200,
                Descripcion = "desc"
            };
            _negocioMock.Setup(n => n.GenerarMensajeOTP(request)).Returns(respuesta);

            var result = _controller.EnviarMensajeOTP(request);

            Assert.That(result, Is.EqualTo(respuesta));
        }
    }
}
