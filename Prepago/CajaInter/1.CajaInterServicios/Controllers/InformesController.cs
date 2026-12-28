using _3.CajaInterNegocio.Interface;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Generico;
using _6.CajaInterTransversal.Seguridad;
using Microsoft.AspNetCore.Mvc;

namespace _1.CajaInterServicios.Controllers
{
    [ApiController]
    [Route("api/CajaInter/[controller]")]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class InformesController(INegocioInformes negocio) : ControllerBase
    {
        [HttpGet]
        [Route("ObtenerInformeDescuentoCliente")]
        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>> ObtenerInformeDescuentoCliente([FromQuery] RequestInformeDescuentoCliente request)
        {
            return await negocio.ObtenerInformeDescuentoCliente(request);
        }

        [HttpPost]
        [Route("ObtenerInformeDescuento")]
        public async Task<RespuestaGeneral<ResponseObtenerInformeDescuento>> ObtenerInformeDescuento([FromBody] RequestObtenerInformeDescuento request)
        {
            return await negocio.ObtenerInformeDescuento(request);
        }

        [HttpGet]
        [Route("ObtenerInformeDetalladoVentasDescuento")]
        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>> ObtenerInformeDetalladoVentasDescuento([FromQuery] RequestDetalladoVentasDescuento request)
        {
            return await negocio.ObtenerDetalladoVentasDescuento(request);
        }

        [HttpGet]
        [Route("ObtenerPeriodosDescuento")]
        [ValidarQueryEstricta]
        public async Task<RespuestaGeneral<List<ResponsePeriodoProcesado>>> ObtenerPeriodosDescuento([FromQuery] int anio)
        {
            return await negocio.ObtenerPeriodosDescuento(anio);
        }
    }
}
