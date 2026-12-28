using _2.SeguridadNegocio.Interface;
using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace _1.SeguridadServicios.Controllers
{

    [Route("api/Seguridad/[controller]")]
    [ApiController]
    public class SaldosController(INegocio _negocioPrepago) : ControllerBase
    {

        /// <summary>
        /// Método que permite consultar si un documento tiene cuenta prepago
        /// </summary>
        /// <param name="TipoDocumento">Tipo documento</param>
        /// <param name="NumeroDocumento">Numero de documento</param>
        /// <param name="TipoPrepago">Tipo de cuenta</param>
        /// <returns></returns>
        [HttpGet]
        [Route("ConsultarCuentaPrepago")]
        public async Task<ActionResult<RespuestaGeneral<ResponseCuentaPrepago>?>> ConsultarCuentaPrepago([Required] EnumTipoDocumento TipoDocumento, [Required] string? NumeroDocumento, [Required] EnumTipoPrepago TipoPrepago)
        {
            return await _negocioPrepago.ConsultarCuentaPrepago(TipoDocumento, NumeroDocumento, TipoPrepago);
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
        public async Task<RespuestaGeneral<List<ResponseValorTransferencia>>> ConsultarPreciosSolcitudTransferencia(List<string?> ListaSolicitudes)
        {
            return await _negocioPrepago.ConsultarPreciosSolcitudTransferencia(ListaSolicitudes);
        }
    }
}
