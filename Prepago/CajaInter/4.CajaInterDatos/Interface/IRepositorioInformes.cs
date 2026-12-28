using _2.CajaInterContratosDatos.ModelosPrepago;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Generico;

namespace _4.CajaInterDatos.Interface
{
    public interface IRepositorioInformes
    {
        Task<PrepagoClientePrp?> ObtenerPrepagoClientePorCedula(string Cedula);
        Task<ResultadoPaginado<ResponseInformeDescuentoCliente>> ObtenerInformeDescuentoCliente(RequestInformeDescuentoCliente Request);
        Task<List<ResponseInformeDescuentoCliente>> ObtenerInformeDescuentoClienteSinPaginar(RequestObtenerInformeDescuento request);
        Task<List<string>> ObtenerGuiasPagadasInterPay(RequestDetalladoVentasDescuento request);
        Task<ResultadoPaginado<string>> ObtenerGuiasPagadasInterPayPaginado(RequestDetalladoVentasDescuento request);
        Task<List<ResponsePeriodoProcesado>> ObtenerPeriodosDescuento(int anio);
        Task<ResponseConsultarUltimaFecha> ObtenerUltimaFechaHistorialBusqueda(DateTime fechaFinPeriodo);
        ResultadoPaginado<ResponseInformeDetalladoVentasDescuento> PaginarDetalleVentas(List<ResponseInformeDetalladoVentasDescuento> datos, int pagina, int cantidadRegistros);
        Task<List<RangoFechasExcluidosDTO>> ObtenerRangosExcluidosPersonalizadosAsync(string numeroDocumento, DateTime fechaInicio, DateTime fechaFinal);
        Task<List<ObtenerCantidadRequestDto>> ConsultarFechasDescuentosPersonalizados(DateTime? fechaFinal,List<ResponseInformeDescuentoCliente> items);
    }
}
