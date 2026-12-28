using _2.CajaInterContratosDatos.ModelosPrepago;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Generico;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.CajaInterDatos.Interface
{
    public interface IRepositorio
    {
        /// <summary>
        /// Obtiene una lista de transferencias pendientes de distribución en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Lista de transferencias pendientes de distribución.</returns>
        public Task<List<SolicitudTransferenciaPrp>> ObtenerDistribucionPagosPendientes(DateTime FechaInicio, DateTime FechaFin);

        /// <summary>
        /// Obtiene una lista paginada de pagos pendientes según los filtros proporcionados.
        /// </summary>
        /// <param name="RequestConsulta">Objeto que contiene los filtros de consulta, como fechas y entidad.</param>
        /// <returns>Resultado paginado con la lista de pagos pendientes.</returns>
        public Task<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>> ObtenerPagosPendientes(RequestReportePagosPendientesTransferencias RequestConsulta);

        /// <summary>
        /// Obtiene una lista completa de pagos pendientes según los filtros proporcionados.
        /// </summary>
        /// <param name="RequestConsulta">Objeto que contiene los filtros de consulta, como fechas y entidad.</param>
        /// <returns>Lista de pagos pendientes.</returns>
        public Task<List<ResponseReportePagosPendientesTransferencias>> ObtenerListaPagosPendientes(RequestReportePagosPendientesTransferencias RequestConsulta);

        /// <summary>
        /// Guarda un registro en el historial de descargas.
        /// </summary>
        /// <param name="Request">Objeto que contiene los datos del historial de descarga.</param>
        public void GuardarHistorialDescarga(HistorialDescargaPrp Request);

        /// <summary>
        /// Obtiene una lista de pagos realizados en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Lista de pagos realizados.</returns>
        public Task<List<SolicitudTransferenciaPrp>> ObtenerPagosRealizados(DateTime FechaInicio, DateTime FechaFin);
        public Task<List<SolicitudTransferenciaPrp>> ObtenerPagosRealizadosporFechaSolicitud(DateTime FechaInicio, DateTime FechaFin);
        public Task<ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>> ObtenerMovimientosCajaInterpay(RequestReporteCajaInterpay request);
        public Task<List<ResponseReporteMovimientoCajaInterpay>> ObtenerListadoMovimientosCajaInterpay(RequestReporteCajaInterpay RequestConsulta);
        public Task<long> ObtenerSaldoCajaInterpay(DateTime? FechaInicio, DateTime? FechaFin);
       
        /// <summary>
        /// Obtiene una lista de transferencias de dinero movido en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Lista de transferencias de dinero movido.</returns>
        public Task<List<SolicitudTransferenciaPrp>> ObtenerDineroMovido(DateTime FechaInicio, DateTime FechaFin);

        public Task<List<ClientePrp>> BuscarClientesAsync(string Filtro);
        public Task<ResultadoPaginado<ResumenMovimientosCliente>> ObtenertenerResumenMovimientosAsync(RequestReporteMovimientosCliente request);
        public Task<List<ResumenMovimientosCliente>> ObtenertenerArchivoMovimientos(string? Cedula, int? Anio);
    }
}
