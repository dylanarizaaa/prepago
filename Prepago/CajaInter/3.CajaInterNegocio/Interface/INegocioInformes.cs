using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;

namespace _3.CajaInterNegocio.Interface
{
    public interface INegocioInformes
    {
        Task<RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>> ObtenerInformeDescuentoCliente(RequestInformeDescuentoCliente request);
        Task<RespuestaGeneral<List<string>>> ObtenerGuiasPagadasInterPay(RequestDetalladoVentasDescuento request);
        Task<RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>> ObtenerDetalladoVentasDescuento(RequestDetalladoVentasDescuento request);
        Task<RespuestaGeneral<ResponseObtenerInformeDescuento>> ObtenerInformeDescuento(RequestObtenerInformeDescuento request);
        Task<RespuestaGeneral<ResponseObtenerInformeDescuento>> EnviarInformeDescuentoCliente(RequestEnviarInformeDescuentoCliente request);
        Task<RespuestaGeneral<List<ResponsePeriodoProcesado>>> ObtenerPeriodosDescuento(int anio);
        Task EnriquecerConMovilizadosAsync(List<ResponseInformeDescuentoCliente>? items,DateTime fechaInicio,DateTime fechaFinal, EnumTipoDescuento? descuentos, EnumTipoInformeDescuento? TipoInforme);
    }
}
