using _3.TransaccionesNegocio.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Seguridad;
using Microsoft.AspNetCore.Mvc;

namespace _1.TransaccionesServicios.Controllers
{
    [ApiController]
    [Route("api/Transacciones/[controller]")]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class TransaccionesQRController(INegocioRecarga _negocioRecarga) : ControllerBase
    {
        /// <summary>
        /// Método que permite solicitar la generación de un código qr
        /// </summary>
        /// <param name="DatosCodigo">Información requerida para la generación del código Qr</param>
        /// <returns>Información del código qr en base 64</returns>
        [HttpPost]
        [Route("GenerarCodigoQRRecarga")]
        public async Task<RespuestaGeneral<ResponseGeneracionQR>?> GenerarCodigoQRRecarga(RequestGeneracionQR DatosCodigo)
        {
            RespuestaGeneral<ResponseGeneracionQR>? Respuesta;
            try
            {
                ArgumentNullException.ThrowIfNull(DatosCodigo);
                Respuesta = await _negocioRecarga.GenerarCodigoQRRecarga(DatosCodigo);
                return Respuesta;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                Respuesta = new()
                {
                    Error = true,
                    Mensaje = "Error al generar el código QR",
                    StatusCode = 500,
                    Descripcion = "Error al generar el código QR",
                    Resultado = null
                };
                return Respuesta;
            }

        }

        /// <summary>
        /// Consulta el estado de una transacción
        /// </summary>
        /// <param name="requestConsultaEstadoTransaccion"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ConsultaEstadoCodigoQRRecarga")]
        public async Task<RespuestaGeneral<ResponseConsultaCodigoQR>?> ConsultaEstadoCodigoQRRecarga(RequestConsultaCodigoQR DatosConsultaCodigoQR)
        {
            ArgumentNullException.ThrowIfNull(DatosConsultaCodigoQR);
            return await _negocioRecarga.ConsultaEstadoCodigoQRRecarga(DatosConsultaCodigoQR);
        }

        /// <summary>
        /// Cancelación código QR transacción
        /// </summary>
        /// <param name="requestConsultaEstadoTransaccion"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CancelacionCodigoQRRecarga")]
        public async Task<RespuestaGeneral<ResponseCancelarQR>?> CancelacionCodigoQRRecarga(RequestCancelarCodigoQR DatosCancelacionCodigoQR)
        {
            ArgumentNullException.ThrowIfNull(DatosCancelacionCodigoQR);
            return await _negocioRecarga.CancerlarCodigoQRRecarga(DatosCancelacionCodigoQR);
        }
    }
}
