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
    public class DescuentoController(INegocioDescuento _negocioDescuento) : ControllerBase
    {
        [HttpGet]
        [Route("ConsultarDescuentos")]
        public async Task<ActionResult<RespuestaGeneral<ResponseClienteDescuento>?>> ConsultarDescuentoCliente([Required] string numeroIdentificacion,[Required] EnumTipoDocumento tipoIdentificacion)
        {
            return await _negocioDescuento.ConsultarDescuentoCliente(numeroIdentificacion, tipoIdentificacion);
        }
    }
}
