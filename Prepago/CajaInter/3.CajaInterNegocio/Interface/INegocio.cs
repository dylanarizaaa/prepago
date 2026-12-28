using _2.CajaInterContratosDatos.ModelosPrepago;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.CajaInterNegocio.Interface
{
    public interface INegocio
    {
        /// <summary>
        /// Genera un archivo con la distribución de pagos pendientes por banco en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="NombreArchivo">Nombre del archivo a generar.</param>
        /// <returns>Archivo en formato byte array con la información de pagos pendientes.</returns>
        public Task<byte[]> ObtenerArchivoDistribucionPagosPendientes(DateTime FechaInicio, DateTime FechaFin, string NombreArchivo);

        /// <summary>
        /// Obtiene un consolidado de los pagos pendientes agrupados por banco, mostrando el top 5 bancos con mayor valor pendiente.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Respuesta general con una lista de bancos y sus valores pendientes.</returns>
        public Task<RespuestaGeneral<List<ResponseReportePagosPendientes>>> ObtenerConsolidadoDistribucionPagosPendientes(DateTime FechaInicio, DateTime FechaFin);

        /// <summary>
        /// Obtiene una lista paginada de pagos pendientes según los filtros proporcionados.
        /// </summary>
        /// <param name="RequestConsulta">Objeto que contiene los filtros de consulta, como fechas y entidad.</param>
        /// <returns>Respuesta general con un resultado paginado de pagos pendientes.</returns>
        public Task<RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>>> ObtenerPagosPendientes(RequestReportePagosPendientesTransferencias RequestConsulta);

        /// <summary>
        /// Genera un archivo con la lista de pagos pendientes en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="Entidad">Entidad bancaria para filtrar los resultados.</param>
        /// <param name="NombreArchivo">Nombre del archivo a generar.</param>
        /// <returns>Archivo en formato byte array con la información de pagos pendientes.</returns>
        public Task<byte[]> ObtenerArchivoPagosPendientes(DateTime FechaInicio, DateTime FechaFin, string? Entidad, string NombreArchivo);

        /// <summary>
        /// Obtiene un consolidado de los pagos realizados en un rango de fechas, agrupados por banco.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Respuesta general con una lista de bancos y sus valores realizados.</returns>
        public Task<RespuestaGeneral<List<ResponseReportePagosRealizadosDashboard>>> ObtenerPagosRealizados(DateTime FechaInicio, DateTime FechaFin);

        /// <summary>
        /// Genera un archivo con la lista de pagos realizados en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="NombreArchivo">Nombre del archivo a generar.</param>
        /// <returns>Archivo en formato byte array con la información de pagos realizados.</returns>
        public Task<byte[]> ObtenerArchivoPagosRealizados(DateTime FechaInicio, DateTime FechaFin, string NombreArchivo);

        /// <summary>
        /// Obtiene un consolidado del dinero movido en un rango de fechas, agrupado por estado de movimiento.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Respuesta general con una lista de estados y sus valores movidos.</returns>
        public Task<RespuestaGeneral<List<ResponseDineroMovido>>> ObtenerDineroMovido(DateTime FechaInicio, DateTime FechaFin);

        /// <summary>
        /// Genera un archivo con la lista de dinero movido en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="NombreArchivo">Nombre del archivo a generar.</param>
        /// <returns>Archivo en formato byte array con la información de dinero movido.</returns>
        public Task<byte[]> ObtenerArchivoDineroMovido(DateTime FechaInicio, DateTime FechaFin, string NombreArchivo);
        public Task<byte[]> ObtenerArchivoTiempoPago(DateTime FechaInicio, DateTime FechaFin, string NombreArchivo);
        public Task<RespuestaGeneral<int>> ObtenerTiemposPagos(DateTime FechaInicio, DateTime FechaFin);
        public Task<byte[]> ObtenerArchivoCajaInterpay(DateTime FechaInicio, DateTime FechaFin, string NombreArchivo , EnumTipoMovimiento? TipoMovimiento, EnumNaturalezaMovimiento? Naturaleza, string? TipoDocumento, string? NumeroDocumento);
        public Task<RespuestaGeneral<ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>>> ObtenerReporteCajaInterpay(RequestReporteCajaInterpay Request);
        Task<RespuestaGeneral<long>> ObtenerSaldoCajaInterpay(DateTime? FechaInicio, DateTime? FechaFin);
        public Task<RespuestaGeneral<List<ResponseCliente>>> BuscarClientes(string Filtro);
        public Task<RespuestaGeneral<ResultadoPaginado<ResumenMovimientosCliente>>> ObtenerResumenMovimientos(RequestReporteMovimientosCliente request);
        public Task<byte[]> ObtenerArchivoMovimientosCliente(RequestReporteMovimientosCliente request);
    }
}
