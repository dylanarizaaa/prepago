using _3.DescuentoNegocio.Interface;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProyeccionDescuento;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace _1.DescuentoServicios.Controllers
{
    [Route("api/Descuento/[controller]")]
    [ApiController]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class ProcesamientoAutomaticoController(INegocioProcesamientoAutomatico negocio, ILogger<ProcesamientoAutomaticoController> _registrador) : ControllerBase
    { 
        [HttpGet]
        [Route("EjecucionDescuentoAutomatico")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<bool>> EjecucionDescuentoAutomatico()
        {
            _registrador.LogInformation("📩 [Entrada] EjecucionDescuentoAutomaticoHoy");
            RespuestaGeneral<bool> respuesta = await negocio.EjecucionDescuentoAutomaticoHoy();
            _registrador.LogInformation("📩 [Salida] EjecucionDescuentoAutomatico: ${@respuesta}", JsonSerializer.Serialize(respuesta));

            return respuesta;
        }        
        
        [HttpGet]
        [Route("EjecucionDescuentoAutomaticoPorFecha")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<bool>> EjecucionDescuentoAutomatico([FromQuery] DateTime FechaEjecucion, [FromQuery][Optional] EnumEstadoHistorialEjecucion? estadoEjecucion)
        {
            RespuestaGeneral<bool> respuesta = new();
            _registrador.LogInformation("📩 [Entrada] EjecucionDescuentoAutomaticoAlPorFecha: fechaEjecucion: ${@fechaEjecucion} estadoEjecucion: ${@estadoEjecucion}", FechaEjecucion, estadoEjecucion);
            if ( FechaEjecucion == null)
            {
                respuesta = new()
                {
                    Mensaje = "El parametro FechaEjecucion es requerido",
                    Descripcion = "El parametro FechaEjecucion es requerido",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
                return respuesta;
            };

            respuesta = await negocio.EjecucionDescuentoAutomaticoPorFecha(FechaEjecucion, estadoEjecucion);
            _registrador.LogInformation("📩 [Salida] EjecucionDescuentoAutomatico: ${@respuesta}", JsonSerializer.Serialize(respuesta));

            return respuesta;
        }

        [HttpPost]
        [Route("EvaluarBeneficiosCliente")]
        public async Task<RespuestaGeneral<ResponseDescuentoBeneficio>> EvaluarBeneficiosCliente([FromBody] RequestEvaluarBeneficiosCliente request)
        {
            return await negocio.EvaluarDescuentosCliente(request);
        }
    }
}
