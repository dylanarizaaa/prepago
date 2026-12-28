using _3.DescuentoNegocio.Interface;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Seguridad;
using Microsoft.AspNetCore.Mvc;

namespace _1.DescuentoServicios.Controllers
{
    [Route("api/Descuento/[controller]")]
    [ApiController]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class DescuentoPreenviosController(INegocio negocioPrepago) : ControllerBase
    {
        [HttpGet]
        [Route("ConsultarDescuentosPreenvios")]
        public async Task<ActionResult<RespuestaGeneral<ResponseClienteDescuentoConsumoExterno>>> ConsultarDescuentoClientePreenvios(string numeroIdentificacion, EnumTipoDocumento tipoIdentificacion, EnumTipoPrepago tipoPrepago = EnumTipoPrepago.PortalClientes)
        {
           return await negocioPrepago.ConsultarUltimoDescuentoxIdentificacion(numeroIdentificacion, tipoIdentificacion, tipoPrepago);
        }
    }
}
