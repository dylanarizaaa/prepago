using _3.TransaccionesNegocio.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _1.TransaccionesServicios.Controllers
{
    [ApiController]
    [Route("api/Transacciones/[controller]")]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class TransaccionesNequiController(INegocioRecarga _negocioRecarga) : ControllerBase
    {
        [HttpPost]
        [Route("RecargaNequi")]
        public async Task<ActionResult<RespuestaGeneral<ResponseRecargaNequi>>> RecargaNequi([FromBody] RequestRecargaInterpay request)
        {
            return await _negocioRecarga.RecargaNequi(request);
        }

        [HttpPost]
        [Route("RecibirEstadoRecarga")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaMediosDePago<ResponseNotificacionEstado>>> RecibirEstadoRecarga([FromBody] RequestNotificacionTransaccionMediosDePago notificacion)
        {
            return await _negocioRecarga.ProcesarNotificacionEstado(notificacion);
        }

        [HttpGet]
        [Route("ConsultaEstadoRecarga")]
        public async Task<RespuestaGeneral<ResponseConsultaEstadoRecarga>?> ConsultaEstadoRecarga([FromQuery]RequestConsultaEstadoRecarga DatosConsulta)
        {
            return await _negocioRecarga.ConsultaEstadoRecarga(DatosConsulta);
        }
    }
}
