using _3.TransaccionesNegocio.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Entidades.Payzen;
using _6.TransaccionesTransversal.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _1.TransaccionesServicios.Controllers
{
    [ApiController]
    [Route("api/Transacciones/[controller]")]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class TransaccionesPayzenController(INegocioRecarga _negocioRecarga) : ControllerBase
    {
        /// <summary>
        /// Método que permite la creación de una transacción PayZen
        /// </summary>
        [HttpPost]
        [Route("RecargaPayzen")]
        public async Task<ActionResult<RespuestaGeneral<ResponseRecargaPayzen>>> RecargaPayzen([FromBody] RequestRecargaInterpay request)
        {
            return await _negocioRecarga.RecargaPayzen(request);
        }

        /// <summary>
        /// Consulta el estado de una recarga Payzen en base de datos/servicio
        /// </summary>
        [HttpGet]
        [Route("ConsultaEstadoRecargaPayzen")]
        public async Task<RespuestaGeneral<ResponseConsultaEstadoRecarga>?> ConsultaEstadoRecargaPayzen([FromQuery] RequestConsultaEstadoRecarga DatosConsulta)
        {
            return await _negocioRecarga.ConsultaEstadoRecarga(DatosConsulta);
        }

        /// <summary>
        /// Controlador que recibe la notificación de estado de la recarga desde Payzen que envia medios de pago
        /// </summary>
        /// <param name="notificacion"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("RecibirEstadoRecarga")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaMediosDePago<ResponseNotificacionEstado>>> RecibirEstadoRecarga([FromBody] RequestNotificacionTransaccionMediosDePago notificacion)
        {
            return await _negocioRecarga.ProcesarNotificacionEstado(notificacion);
        }
    }
}
