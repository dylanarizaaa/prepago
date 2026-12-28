using _3.DescuentoNegocio.Interface;
using _6.DescuentoTransversal.Diccionario;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Generico;
using _6.DescuentoTransversal.Interface;
using _6.DescuentoTransversal.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace _1.DescuentoServicios.Controllers
{
    [Route("api/Descuento/[controller]")]
    [ApiController]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class DescuentoAutomaticoController(INegocio negocio, IUtilidades utilidades) : ControllerBase
    {
        #region DescuentoAutomatico

        [HttpGet]
        [Route("ConsultarListaConceptos")]
        [AllowAnonymous]
        public RespuestaGeneral<List<ResponseConceptos>> ConsultarListaConceptos()
        {
            return negocio.ObtenerListaDeConceptos();
        }

        [HttpGet]
        [Route("ConsultarReglaRangosDescuento")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<List<RangoDetalle>>> ConsultarReglaRangosDescuento(int idPeriodo)
        {
           return await negocio.ConsultarRangosDescuentoPeriodo(idPeriodo);
        }

        [HttpPost]
        [Route("InsertarPeriodoDescuento")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaGeneral<bool>>> InsertarPeriodoDescuento(RequestRangoEnvioDescuento Request)
        {
            if (utilidades.ObtenerUsuario() == string.Empty || Request == null)
            {
                ApiMensajes.Routes.TryGetValue(EnumMensajes.SinDatos, out string? MensajeRespuesta);

                return BadRequest(new RespuestaGeneral<bool>
                {
                    Error = true,
                    Mensaje = MensajeRespuesta,
                    StatusCode = 400
                });
            }

            return await negocio.InsertarPeriodoDescuento(Request);
        }

        [HttpGet]
        [Route("ConsultarReglasDescuento")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>>> ConsultarReglasDescuento([FromQuery] RequestPaginarDatos request)
        {
            return await negocio.ConsultarReglasDescuento(request);
        }

        [HttpGet]
        [Route("ConsultarHistoricoReglas")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>>> ConsultarHistoricoReglas([FromQuery] RequestPaginarDatosHistorico request)
        {
            if ((request.Desde.HasValue && !request.Hasta.HasValue) || (!request.Desde.HasValue && request.Hasta.HasValue))
            {
                return BadRequest(new RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>
                {
                    Error = true,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Mensaje = "Fechas incompletas.",
                    Descripcion = "Si envía una fecha, debe enviar también la otra (Desde y Hasta).",
                });
            }

            if (request.Desde.HasValue && request.Hasta.HasValue && request.Desde.Value.Date > request.Hasta.Value.Date)
            {
                return BadRequest(new RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>
                {
                    Error = true,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Mensaje = "Rango de fechas inválido.",
                    Descripcion = "La fecha Desde no puede ser mayor que la fecha Hasta.",
                });
            }

            return await negocio.ConsultarHistoricoReglas(request);
        }

        [HttpPut]
        [Route("ModificarEstadoRegla")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaGeneral<bool>>> ModificarEstadoRegla([FromBody]RequestDecisionRegla request)
        {
            if (utilidades.ObtenerUsuario() == string.Empty || request == null)
            {
                ApiMensajes.Routes.TryGetValue(EnumMensajes.SinDatos, out string? MensajeRespuesta);

                return BadRequest(new RespuestaGeneral<bool>
                {
                    Error = true,
                    Mensaje = MensajeRespuesta,
                    StatusCode = 400
                });
            }

            return await negocio.ModificarEstadoRegla(request);
        }
        #endregion

        #region NotificacionUsuarios
        [HttpGet]
        [Route("VerificarCorreoUsuario")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaGeneral<bool>>> VerificarCorreoUsuario()
        {
            if (utilidades.ObtenerUsuario() == string.Empty)
            {
                return BadRequest(new RespuestaGeneral<bool>
                {
                    Error = true,
                    Mensaje = "El cuerpo de la solicitud no puede estar vacío.",
                    StatusCode = 400
                });
            }

            return await negocio.VerificarCorreoUsuario();
        }

        [HttpGet]
        [Route("ConsultarUsuariosNotificacion")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>>> ConsultarUsuariosNotificacion()
        {
            return await negocio.ConsultarUsuariosNotificacion();
        }

        [HttpPost]
        [Route("CrearUsuariosNotificacion")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaGeneral<bool>>> CrearUsuariosNotificacion([FromBody] RequestNotificacionesUsuariosDescuentos request)
        {
            if (utilidades.ObtenerUsuario() == string.Empty || request == null)
            {
                return BadRequest(new RespuestaGeneral<bool>
                {
                    Error = true,
                    Mensaje = "El cuerpo de la solicitud no puede estar vacío.",
                    StatusCode = 400
                });
            }

            return await negocio.CrearUsuariosNotificacion(request);
        }

        [HttpPost]
        [Route("EliminarUsuariosNotificacion")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaGeneral<bool>>> EliminarUsuariosNotificacion([FromBody] RequestEliminarUsuarioNotificacion request)
        {
            if (utilidades.ObtenerUsuario() == string.Empty || request == null)
            {
                return BadRequest(new RespuestaGeneral<bool>
                {
                    Error = true,
                    Mensaje = "El cuerpo de la solicitud no puede estar vacío.",
                    StatusCode = 400
                });
            }

            return await negocio.EliminarUsuariosNotificacion(request);
        }
        #endregion
    }
}