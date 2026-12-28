using _3.SaldosNegocio.Interface;
using _6.SaldosTransversal.Entidades;
using _6.SaldosTransversal.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _1.SaldosServicios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class SaldosController(INegocio negocioPrepago) : ControllerBase
    {
        [HttpGet]
        [Route("ConsultarSaldo")]
        public ActionResult<RespuestaGeneral<decimal>> ConsultarSaldo([FromQuery] RequestDatosUsuario request)
        {
            return negocioPrepago.ConsultarSaldo(request);
        }

        [HttpGet]
        [Route("ConsultarMovimientos")]
        public async Task<ActionResult<RespuestaGeneral<ResponseConsultarMovimientos>>> ConsultarMovimientos([FromQuery]RequestConsultarMovimientos request)
        {
            RespuestaGeneral<ResponseConsultarMovimientos> respuesta = await negocioPrepago.ConsultarMovimientos(request);

            if (request.DescargarArchivo && !respuesta.Error && respuesta.Resultado != null && respuesta.Resultado.ArchivoBytes != null)
            {
                return File(
                    respuesta.Resultado.ArchivoBytes,
                    respuesta.Resultado.ContentType ?? "application/octet-stream",
                    respuesta.Resultado.NombreArchivo
                );
            }

            return respuesta;
        }

        [HttpGet]
        [Route("ConsultarCuentaPrepago")]
        public ActionResult<RespuestaGeneral<ResponseCuentaPrepago>> ConsultarCuentaPrepago([FromQuery]RequestDatosUsuario request)
        {
            return negocioPrepago.ConsultarCuentaPrepago(request);
        }

        [HttpGet]
        [Route("ConsultarNumeroBolsillo")]
        public async Task<RespuestaGeneral<ResponseNumeroBolsillo>> ConsultarNumeroBolsillo([FromQuery] RequestDatosUsuario request)
        {
            return await negocioPrepago.ConsultarBolsilloUsuario(request);
        }

        [HttpGet]
        [Route("ConsultaPreciosRecargaQr")]
        public ActionResult<RespuestaGeneral<List<decimal>>> ConsultaPreciosRecargaQr()
        {
            return negocioPrepago.ConsultaPreciosRecargaQr();
        }


        /// <summary>
        /// Consulta los valores de transferencia asociados a una lista de solicitudes.
        /// </summary>
        /// <param name="ListaSolicitudes">Lista de identificadores de solicitudes de transferencia.</param>
        /// <returns>
        /// Un objeto que contiene la lista de valores de transferencia encontrados.
        /// Si no se encuentran datos, la respuesta tendrá la propiedad <c>Error</c> en <c>true</c> y un mensaje descriptivo.
        /// </returns>
        [HttpPost]
        [Route("ConsultarPreciosSolcitudTransferencia")]
        public ActionResult<RespuestaGeneral<List<ResponseValorTransferencia>>> ConsultarPreciosSolcitudTransferencia(List<string?> ListaSolicitudes)
        {
            return negocioPrepago.ConsultarPreciosSolcitudTransferencia(ListaSolicitudes);
        }
    }
}
