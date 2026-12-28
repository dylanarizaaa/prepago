using _3.TransaccionesNegocio.Negocio.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Seguridad;
using Microsoft.AspNetCore.Mvc;

namespace _1.TransaccionesServicios.Controllers
{
    [ApiController]
    [Route("api/Transacciones/[controller]")]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class MensajeriaController(INegocio negocioPrepago) : ControllerBase
    {
        [HttpPost]
        [Route("EnviarMensajeOTP")]
        public RespuestaGeneral<ResponseEnvioMensajeTransaccional> EnviarMensajeOTP(RequestEnvioMensajeTransaccional DatosEnvio)
        {
            return negocioPrepago.GenerarMensajeOTP(DatosEnvio);
        }
    }
}