using _3.DescuentoNegocio.Interface;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace _1.DescuentoServicios.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class DescuentoController(INegocio negocioPrepago) : ControllerBase
    {
        [HttpPost]
        [Route("InsertarDescuentos")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaGeneral<bool>>> InsertarDescuentos([FromBody][Required] RequestDescuento datos)
        {
            return await negocioPrepago.AgregarDescuento(datos);
        }

        [HttpGet]
        [Route("EliminarDescuento")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaGeneral<bool>>> EliminarDescuento([Required] long idCliente)
        {
            return await negocioPrepago.EliminarDescuento(idCliente);
        }

        [HttpGet]
        [Route("ConsultarListadoDescuentos")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaGeneral<ResponseConsultaDescuentosPaginado>>> ConsultarListadoDescuentos([FromQuery] RequestPaginarDescuentos datos)
        {
            return await negocioPrepago.ListarDescuentosCliente(datos);
        }
        [HttpGet]
        [Route("ConsultarDetalleDescuento")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaGeneral<ResponseDescuentoDetalle>>> ConsultaDetalleDescuento(long idCliente, int idDescuento)
        {
            return await negocioPrepago.ConsultaDetalleDescuento(idCliente, idDescuento);
        }

        [HttpGet]
        [Route("ConsultarDescuentos")]
        public async Task<ActionResult<RespuestaGeneral<ResponseClienteDescuentoConsumoExterno>>> ConsultarDescuentos(string numeroIdentificacion, EnumTipoDocumento tipoIdentificacion, EnumTipoPrepago tipoPrepago = EnumTipoPrepago.PortalClientes)
        {
            return await negocioPrepago.ConsultarUltimoDescuentoxIdentificacion(numeroIdentificacion, tipoIdentificacion, tipoPrepago);
        }
    }
}
