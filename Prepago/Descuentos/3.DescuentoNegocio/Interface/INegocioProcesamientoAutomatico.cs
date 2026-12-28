using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProyeccionDescuento;
using _6.DescuentoTransversal.Enumerables;

namespace _3.DescuentoNegocio.Interface
{
    public interface INegocioProcesamientoAutomatico
    {
        public Task<RespuestaGeneral<bool>> EjecucionDescuentoAutomaticoHoy();
        public Task<RespuestaGeneral<bool>> EjecucionDescuentoAutomaticoPorFecha(DateTime fechaEjecucion, EnumEstadoHistorialEjecucion? estadoEjecucion = null);
        public Task<RespuestaGeneral<ResponseDescuentoBeneficio>> EvaluarDescuentosCliente(RequestEvaluarBeneficiosCliente request);
    }
}
