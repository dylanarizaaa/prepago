using _2.CajaInterContratosDatos.ModelosPrepago;
using _2.CajaInterContratosDatos.ModelosPrepago.Context;
using _4.CajaInterDatos.Interface;
using _6.CajaInterTransversal.Entidades;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Data;

namespace _4.CajaInterDatos
{
    public class Repositorio(PrepagoContext db) : IRepositorio
    {
        #region DistribucionPagosPendientes
        /// <summary>
        /// Obtiene una lista de transferencias pendientes de distribución en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Lista de transferencias pendientes de distribución.</returns>
        public async Task<List<SolicitudTransferenciaPrp>> ObtenerDistribucionPagosPendientes(DateTime FechaInicio, DateTime FechaFin)
        {
            List<SolicitudTransferenciaPrp> resultado = await db.SolicitudTransferenciaPrps
                .Where(x => x.StpIdEstadoMovimiento == (int)EnumEstadoMovimiento.EnProceso
                && x.StpFechaSolicitud >= FechaInicio.Date
                && x.StpFechaSolicitud <= FechaFin.Date.AddHours(23).AddMinutes(59).AddSeconds(59)
                && x.StpIdSolicitudCpx != null)
                .ToListAsync();
            return resultado;
        }

        /// <summary>
        /// Obtiene una lista paginada de pagos pendientes según los filtros proporcionados.
        /// </summary>
        /// <param name="RequestConsulta">Objeto que contiene los filtros de consulta, como fechas y entidad.</param>
        /// <returns>Resultado paginado con la lista de pagos pendientes.</returns>
        public async Task<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>> ObtenerPagosPendientes(RequestReportePagosPendientesTransferencias RequestConsulta)
        {
            RequestConsulta.NumeroPagina = RequestConsulta.NumeroPagina > 0 ? RequestConsulta.NumeroPagina : 1;
            RequestConsulta.TamanioPagina = RequestConsulta.TamanioPagina > 0 ? RequestConsulta.TamanioPagina : 20;

            IQueryable<ResponseReportePagosPendientesTransferencias> ConsultaQuery = ObtenerDetallePagosPendientesFiltro(RequestConsulta);
            int CantidadRegistros = await ConsultaQuery.CountAsync();
            List<ResponseReportePagosPendientesTransferencias> ListaDatos = await ConsultaQuery.Skip((RequestConsulta.NumeroPagina - 1) * RequestConsulta.TamanioPagina).Take(RequestConsulta.TamanioPagina).ToListAsync();

            var listaDocumentoVentaPaginado = ResultadoPaginado<ResponseReportePagosPendientesTransferencias>.CrearPaginado(ListaDatos, RequestConsulta.NumeroPagina, RequestConsulta.TamanioPagina, CantidadRegistros);
            return listaDocumentoVentaPaginado;
        }
        #endregion

        #region PagosPendientes
        /// <summary>
        /// Obtiene una lista completa de pagos pendientes según los filtros proporcionados.
        /// </summary>
        /// <param name="RequestConsulta">Objeto que contiene los filtros de consulta, como fechas y entidad.</param>
        /// <returns>Lista de pagos pendientes.</returns>
        public async Task<List<ResponseReportePagosPendientesTransferencias>> ObtenerListaPagosPendientes(RequestReportePagosPendientesTransferencias RequestConsulta)
        {
            IQueryable<ResponseReportePagosPendientesTransferencias> ConsultaQuery = ObtenerDetallePagosPendientesFiltro(RequestConsulta);
            List<ResponseReportePagosPendientesTransferencias> ListaDatos = await ConsultaQuery.ToListAsync();
            return ListaDatos;
        }

        /// <summary>
        /// Aplica los filtros para obtener los detalles de pagos pendientes.
        /// </summary>
        /// <param name="RequestConsulta">Objeto que contiene los filtros de consulta, como fechas y entidad.</param>
        /// <returns>Consulta filtrada de pagos pendientes.</returns>
        private IQueryable<ResponseReportePagosPendientesTransferencias> ObtenerDetallePagosPendientesFiltro(RequestReportePagosPendientesTransferencias RequestConsulta)
        {
            IQueryable<ResponseReportePagosPendientesTransferencias> resultado = db.SolicitudTransferenciaPrps
                .Include(x => x.StpIdPrePagoClienteNavigation)
                .Include(x => x.StpIdPrePagoClienteNavigation.PpcIdClienteNavigation)
                .Where(x => x.StpIdEstadoMovimiento == (int)EnumEstadoMovimiento.EnProceso
                && x.StpFechaSolicitud >= RequestConsulta.FechaInicial.Date
                && x.StpFechaSolicitud <= RequestConsulta.FechaFinal.Date.AddHours(23).AddMinutes(59).AddSeconds(59)
                && (string.IsNullOrEmpty(RequestConsulta.Entidad) || x.StpBancoTransferencia == null || x.StpBancoTransferencia.Contains(RequestConsulta.Entidad))
                && x.StpIdSolicitudCpx != null)
                .OrderByDescending(x => x.StpIdSolicitudTransferencia)
                .Select(x => new ResponseReportePagosPendientesTransferencias()
                {
                    IdMovimiento = x.StpIdSolicitudTransferencia,
                    IdSolicitudCPX = x.StpIdSolicitudCpx ?? string.Empty,
                    Cedula = x.StpIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppNumeroDocumento,
                    Entidad = x.StpBancoTransferencia ?? string.Empty,
                    TipoMovimiento = "Transferencia",
                    Valor = x.StpValor,
                }).AsQueryable();
            return resultado;
        }
        #endregion

        #region Transversal
        /// <summary>
        /// Guarda un registro en el historial de descargas.
        /// </summary>
        /// <param name="Request">Objeto que contiene los datos del historial de descarga.</param>
        public void GuardarHistorialDescarga(HistorialDescargaPrp Request)
        {
            db.Add(Request);
            db.SaveChanges();
        }
        #endregion

        #region PagosRealizados
        /// <summary>
        /// Obtiene una lista de pagos realizados en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Lista de pagos realizados.</returns>
        public async Task<List<SolicitudTransferenciaPrp>> ObtenerPagosRealizados(DateTime FechaInicio, DateTime FechaFin)
        {
            List<SolicitudTransferenciaPrp> resultado = await db.SolicitudTransferenciaPrps
                .Where(x => x.StpIdEstadoMovimiento == (int)EnumEstadoMovimiento.Aprobado
                && x.StpFechaPago >= FechaInicio.Date
                && x.StpFechaPago <= FechaFin.Date.AddHours(23).AddMinutes(59).AddSeconds(59))
                .ToListAsync();
            return resultado;
        }

        /// <summary>
        /// Obtiene una lista de pagos realizados en un rango de fechas evaluada por la fecha de solicitud.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Lista de pagos realizados.</returns>
        public async Task<List<SolicitudTransferenciaPrp>> ObtenerPagosRealizadosporFechaSolicitud(DateTime FechaInicio, DateTime FechaFin)
        {
            List<SolicitudTransferenciaPrp> resultado = await db.SolicitudTransferenciaPrps
                .Where(x => x.StpIdEstadoMovimiento == (int)EnumEstadoMovimiento.Aprobado
                && x.StpFechaSolicitud >= FechaInicio
                && x.StpFechaSolicitud <= FechaFin.Date.AddHours(23).AddMinutes(59).AddSeconds(59)
                && !string.IsNullOrEmpty(x.StpIdSolicitudCpx))
                .ToListAsync();
            return resultado;
        }
        #endregion

        #region DineroMovido
        /// <summary>
        /// Obtiene una lista de transferencias de dinero movido en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Lista de transferencias de dinero movido.</returns>
        public async Task<List<SolicitudTransferenciaPrp>> ObtenerDineroMovido(DateTime FechaInicio, DateTime FechaFin)
        {
            List<SolicitudTransferenciaPrp> resultado = await db.SolicitudTransferenciaPrps
                .Include(x => x.StpIdEstadoMovimientoNavigation)
                .Where(x => x.StpFechaSolicitud >= FechaInicio.Date
                && x.StpFechaSolicitud <= FechaFin.Date.AddHours(23).AddMinutes(59).AddSeconds(59)
                && x.StpIdSolicitudCpx != null)
                .ToListAsync();
            return resultado;
        }
        #endregion

        #region CajaInterpay
        /// <summary>
        /// Obtiene una lista paginada de movimientos de Caja Interpay según los filtros proporcionados.
        /// </summary>
        /// <param name="request">Objeto que contiene los filtros de consulta, como fechas, tipo de movimiento y naturaleza.</param>
        /// <returns>Resultado paginado con la lista de movimientos de Caja Interpay.</returns>
        public async Task<ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>> ObtenerMovimientosCajaInterpay(RequestReporteCajaInterpay request)
        {

            request.NumeroPagina = request.NumeroPagina > 0 ? request.NumeroPagina : 1;
            request.TamanoPagina = request.TamanoPagina > 0 ? request.TamanoPagina : 20;

            IQueryable<ResponseReporteMovimientoCajaInterpay> ConsultaQuery = ObtenerMovimientosCajaInterpayFiltro(request);

            int CantidadRegistros = await ConsultaQuery.CountAsync();

            List<ResponseReporteMovimientoCajaInterpay> ListaDatos = await ConsultaQuery.Skip((request.NumeroPagina - 1) * request.TamanoPagina).Take(request.TamanoPagina).ToListAsync();
            var listaDocumentoVentaPaginado = ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>.CrearPaginado(ListaDatos, request.NumeroPagina, request.TamanoPagina, CantidadRegistros);

            return listaDocumentoVentaPaginado;
        }


        /// <summary>
        /// Obtiene una lista completa de movimientos de Caja Interpay según los filtros proporcionados.
        /// </summary>
        /// <param name="RequestConsulta">Objeto que contiene los filtros de consulta, como fechas, tipo de movimiento y naturaleza.</param>
        /// <returns>Lista de movimientos de Caja Interpay.</returns>
        public async Task<List<ResponseReporteMovimientoCajaInterpay>> ObtenerListadoMovimientosCajaInterpay(RequestReporteCajaInterpay RequestConsulta)
        {
            IQueryable<ResponseReporteMovimientoCajaInterpay> ConsultaQuery = ObtenerMovimientosCajaInterpayFiltro(RequestConsulta);
            List<ResponseReporteMovimientoCajaInterpay> ListaDatos = await ConsultaQuery.ToListAsync();

            return ListaDatos;
        }


        /// <summary>
        /// Aplica los filtros para obtener los detalles de movimientos de Caja Interpay.
        /// </summary>
        /// <param name="request">Objeto que contiene los filtros de consulta, como fechas, tipo de movimiento y naturaleza.</param>
        /// <returns>Consulta filtrada de movimientos de Caja Interpay.</returns>
        private IQueryable<ResponseReporteMovimientoCajaInterpay> ObtenerMovimientosCajaInterpayFiltro(RequestReporteCajaInterpay request)
        {

            IQueryable<ResponseReporteMovimientoCajaInterpay> resultado = db.DetalleMovimientosCajas
                .Where(x => x.FechaMovimiento >= request.FechaInicio.Date
                && x.FechaMovimiento <= request.FechaFin.Date.AddHours(23).AddMinutes(59).AddSeconds(59)
                && (request.TipoMovimiento == default || x.IdTipoMovimiento == (short)request.TipoMovimiento)
                && (request.Naturaleza == default || x.Naturaleza == request.Naturaleza.ToString())
                && (request.TipoDocumento == default || x.TipoIdentificacionCliente == request.TipoDocumento.Trim())
                && (request.NumeroDocumento == default || x.IdentificacionCliente == request.NumeroDocumento.Trim())
                )
                .OrderByDescending(x => x.IdMovimiento)
                .Select(x => new ResponseReporteMovimientoCajaInterpay()
                {
                    TipoMovimiento = x.TipoMovimiento,
                    FechaMovimiento = x.FechaMovimiento,
                    Usuario = x.Usuario,
                    Valor = x.Valor,
                    Naturaleza = x.Naturaleza,
                    IdentificacionCliente = x.IdentificacionCliente,
                    NombreCliente = x.NombreCliente,
                    TipoIdentificacionCliente = x.TipoIdentificacionCliente,
                    DetallePago = JsonConvert.DeserializeObject<List<ResponseDetallePago>>(x.DetallePago ?? ""),
                    IdAprobacion = x.IdAprobacion,
                    IdTransaccion = x.IdTransaccion,
                }).AsQueryable();

            return resultado;
        }


        /// <summary>
        /// Obtiene el saldo total de Caja Interpay en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Saldo total de Caja Interpay.</returns>
        public async Task<long> ObtenerSaldoCajaInterpay(DateTime? FechaInicio, DateTime? FechaFin)
        {
            // 1. Inicia la consulta base
            var query = db.MovimientoCajaInterpayPrps
                .Include(x => x.MciIdTipoMovimientoNavigation)
                .AsQueryable();

            // 2. Aplica los filtros de fecha de forma condicional
            if (FechaInicio.HasValue && FechaFin.HasValue)
            {
                // Asegúrate de que FechaFin incluya todo el día
                DateTime fechaFinCompleta = FechaFin.Value.Date.AddDays(1).AddSeconds(-1);

                query = query.Where(x => x.MciFecha >= FechaInicio.Value.Date && x.MciFecha <= fechaFinCompleta);
            }

            // 3. Ejecuta la consulta y obtén el resultado
            long resultado = await query
                .Select(x => (long)x.MciValorIngreso + (long)x.MciValorEgreso)
                .SumAsync();

            return resultado;
        }

        public async Task<List<ClientePrp>> BuscarClientesAsync(string Filtro)
        {
            string filtroNormalizado = Filtro.ToLower();

            List<ClientePrp> resultado = await db.ClientePrps
                .Where(c => c.CppNumeroDocumento.ToLower().Contains(filtroNormalizado) ||
                    (
                        (c.CppPrimerNombre ?? "") + " " +
                        (c.CppSegundoNombre ?? "") + " " +
                        (c.CppPrimerApellido ?? "") + " " +
                        (c.CppSegundoApellido ?? "")
                    )
                    .Replace("  ", " ").Trim().ToLower().Contains(filtroNormalizado)
                )
                .ToListAsync();

            return resultado;
        }

        public async Task<ResultadoPaginado<ResumenMovimientosCliente>> ObtenertenerResumenMovimientosAsync(RequestReporteMovimientosCliente request)
        {
            request.NumeroPagina = request.NumeroPagina > 0 ? request.NumeroPagina : 1;
            request.TamanoPagina = request.TamanoPagina > 0 ? request.TamanoPagina : 10;

            IQueryable<ResumenMovimientosCliente> query = db.ResumenMovimientosClientes;

            if (!string.IsNullOrWhiteSpace(request.Cedula))
            {
                string filtroNormalizado = request.Cedula.ToLower();
                query = query.Where(c =>
                    c.NumeroDocumento.ToLower().Contains(filtroNormalizado)
                );
            }

            if (request.Anio.HasValue)
            {
                query = query.Where(c => c.Anio == request.Anio.Value);
            }

            int cantidadRegistros = await query.CountAsync();

            query = query.OrderByDescending(c => c.Anio);

            List<ResumenMovimientosCliente> listaDatos = await query
                .Skip((request.NumeroPagina - 1) * request.TamanoPagina)
                .Take(request.TamanoPagina)
                .ToListAsync();

            var listaPaginada = ResultadoPaginado<ResumenMovimientosCliente>.CrearPaginado(
                listaDatos,
                request.NumeroPagina,
                request.TamanoPagina,
                cantidadRegistros);

            return listaPaginada;
        }

        public async Task<List<ResumenMovimientosCliente>> ObtenertenerArchivoMovimientos(string? Cedula, int? Anio)
        {
            IQueryable<ResumenMovimientosCliente> query = db.ResumenMovimientosClientes;

            if (!string.IsNullOrWhiteSpace(Cedula))
            {
                string filtroNormalizado = Cedula.ToLower();
                query = query.Where(c =>
                    c.NumeroDocumento.ToLower().Contains(filtroNormalizado)
                );
            }

            if (Anio.HasValue)
            {
                query = query.Where(c => c.Anio == Anio.Value);
            }

            List<ResumenMovimientosCliente> resultado = await query.ToListAsync();

            return resultado;
        }
        #endregion
    }
}
