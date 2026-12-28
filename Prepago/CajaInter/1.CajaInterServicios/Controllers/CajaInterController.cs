using _2.CajaInterContratosDatos.ModelosPrepago;
using _3.CajaInterNegocio.Interface;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using _6.CajaInterTransversal.Interface;
using _6.CajaInterTransversal.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace _1.CajaInterServicios.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ValidarRolPorMetodo("Rol_CP_Inter_Interpay")]
    public class CajaInterController(INegocio negocio, IUtilidades utilidades) : ControllerBase
    {
        #region DistribucionPagosPendientes
        /// <summary>
        /// Genera un archivo con la distribución de pagos pendientes en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>
        /// Un archivo en formato Excel (.xls) con la información de pagos pendientes si existen datos,
        /// de lo contrario, devuelve un mensaje indicando que no se encontró información.
        /// </returns>
        /// <response code="200">Archivo generado exitosamente.</response>
        /// <response code="204">No se encontró información para el rango de fechas proporcionado.</response>
        /// <response code="401">El usuario no está autorizado para realizar la descarga.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerArchivoDistribucionPagosPendientes?FechaInicio=2025-04-01&FechaFin=2025-04-15
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerArchivoDistribucionPagosPendientes")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerArchivoDistribucionPagosPendientes(DateTime FechaInicio, DateTime FechaFin)
        {
            RespuestaGeneral<bool> respuesta = new();

            if (utilidades.ObtenerUsuario() != string.Empty)
            {
                DateTime FechaActual = utilidades.ObtenerFechaColombia();
                string NombreArchivo = string.Concat(utilidades.ObtenerDescripcionEnumerable(EnumTipoArchivo.ReporteDistribucionPagosPendientes), "_", FechaActual.Day.ToString("00"), FechaActual.Month.ToString("00"), FechaActual.Year.ToString()[2..]);
                byte[] archivoBytes = await negocio.ObtenerArchivoDistribucionPagosPendientes(FechaInicio, FechaFin, NombreArchivo);

                if (archivoBytes.Length != 0)
                {
                    return File(
                        fileContents: archivoBytes,
                        contentType: "application/zip",
                        fileDownloadName: string.Concat(NombreArchivo, ".zip")
                        );
                }

                respuesta.Error = false;
                respuesta.Mensaje = "No se encontró información";
                respuesta.StatusCode = (int)HttpStatusCode.NoContent;

                return Ok(respuesta);

            }

            respuesta.Error = true;
            respuesta.Mensaje = "Agregar información del usuario que realiza la descarga";
            respuesta.StatusCode = (int)HttpStatusCode.Unauthorized;


            return Unauthorized(respuesta);

        }

        /// <summary>
        /// Obtiene un consolidado de la distribución de pagos pendientes agrupados por banco.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>
        /// Una respuesta general con una lista de bancos y sus valores pendientes.
        /// </returns>
        /// <response code="200">Consolidado de pagos pendientes obtenido exitosamente.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerConsolidadoDistribucionPagosPendientes?FechaInicio=2025-04-01&FechaFin=2025-04-15
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerConsolidadoDistribucionPagosPendientes")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<List<ResponseReportePagosPendientes>>> ObtenerConsolidadoDistribucionPagosPendientes(DateTime FechaInicio, DateTime FechaFin)
        {
            return await negocio.ObtenerConsolidadoDistribucionPagosPendientes(FechaInicio, FechaFin);
        }
        #endregion

        #region PagosPendientes
        /// <summary>
        /// Obtiene una lista paginada de pagos pendientes según los filtros proporcionados.
        /// </summary>
        /// <param name="RequestConsulta">Objeto que contiene los filtros de consulta, como fechas y entidad.</param>
        /// <returns>
        /// Una respuesta general con un resultado paginado de pagos pendientes.
        /// </returns>
        /// <response code="200">Lista paginada de pagos pendientes obtenida exitosamente.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// POST /api/CajaInter/ObtenerPagosPendientes
        /// Body:
        /// {
        ///     "FechaInicial": "2025-04-01",
        ///     "FechaFinal": "2025-04-15",
        ///     "Entidad": "Banco XYZ",
        ///     "NumeroPagina": 1,
        ///     "TamanioPagina": 10
        /// }
        /// </code>
        /// </example>
        [HttpPost]
        [Route("ObtenerPagosPendientes")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>>> ObtenerPagosPendientes(RequestReportePagosPendientesTransferencias RequestConsulta)
        {
            RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>> respuesta = await negocio.ObtenerPagosPendientes(RequestConsulta);
            return respuesta;
        }

        /// <summary>
        /// Genera y descarga un archivo con la lista de pagos pendientes en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="Entidad">Entidad bancaria para filtrar los resultados.</param>
        /// <returns>
        /// Un archivo en formato Excel (.xls) con la información de pagos pendientes si existen datos,
        /// de lo contrario, devuelve un mensaje indicando que no se encontró información.
        /// </returns>
        /// <response code="200">Archivo generado exitosamente.</response>
        /// <response code="204">No se encontró información para el rango de fechas proporcionado.</response>
        /// <response code="401">El usuario no está autorizado para realizar la descarga.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerArchivoPagosPendientes?FechaInicio=2025-04-01&FechaFin=2025-04-15&Entidad=BancoXYZ
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerArchivoPagosPendientes")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerArchivoPagosPendientes(DateTime FechaInicio, DateTime FechaFin, string? Entidad)
        {
            RespuestaGeneral<bool> respuesta = new();


            if (utilidades.ObtenerUsuario() != string.Empty)
            {
                DateTime FechaActual = utilidades.ObtenerFechaColombia();
                string NombreArchivo = string.Concat(utilidades.ObtenerDescripcionEnumerable(EnumTipoArchivo.ReportePagosPendientes), "_", FechaActual.Day.ToString("00"), FechaActual.Month.ToString("00"), FechaActual.Year.ToString()[2..]);
                byte[] archivoBytes = await negocio.ObtenerArchivoPagosPendientes(FechaInicio, FechaFin, Entidad, NombreArchivo);

                if (archivoBytes.Length != 0)
                {
                    return File(
                        fileContents: archivoBytes,
                        contentType: "application/zip",
                        fileDownloadName: string.Concat(NombreArchivo, ".zip")
                        );
                }

                respuesta.Error = false;
                respuesta.Mensaje = "No se encontró información";
                respuesta.StatusCode = (int)HttpStatusCode.NoContent;

                return Ok(respuesta);
            }

            respuesta.Error = true;
            respuesta.Mensaje = "Agregar información del usuario que realiza la descarga.";
            respuesta.StatusCode = (int)HttpStatusCode.Unauthorized;

            return Unauthorized(respuesta);
        }
        #endregion

        #region PagosRealizados
        /// <summary>
        /// Obtiene un consolidado de los pagos realizados en un rango de fechas, agrupados por banco.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>
        /// Una respuesta general con una lista de bancos y sus valores realizados.
        /// </returns>
        /// <response code="200">Consolidado de pagos realizados obtenido exitosamente.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerListaPagosRealizados?FechaInicio=2025-04-01&FechaFin=2025-04-15
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerListaPagosRealizados")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<List<ResponseReportePagosRealizadosDashboard>>> ObtenerPagosRealizados(DateTime FechaInicio, DateTime FechaFin)
        {
            return await negocio.ObtenerPagosRealizados(FechaInicio, FechaFin);
        }

        /// <summary>
        /// Genera y descarga un archivo con la lista de pagos realizados en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>
        /// Un archivo en formato Excel (.xls) con la información de pagos realizados si existen datos,
        /// de lo contrario, devuelve un mensaje indicando que no se encontró información.
        /// </returns>
        /// <response code="200">Archivo generado exitosamente.</response>
        /// <response code="204">No se encontró información para el rango de fechas proporcionado.</response>
        /// <response code="401">El usuario no está autorizado para realizar la descarga.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerArchivoPagosRealizados?FechaInicio=2025-04-01&FechaFin=2025-04-15
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerArchivoPagosRealizados")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerArchivoPagosRealizados(DateTime FechaInicio, DateTime FechaFin)
        {
            RespuestaGeneral<bool> respuesta = new();

            if (utilidades.ObtenerUsuario() != string.Empty)
            {
                DateTime FechaActual = utilidades.ObtenerFechaColombia();
                string FechaReporte = string.Concat(FechaActual.Day.ToString("00"), FechaActual.Month.ToString("00"), FechaActual.Year.ToString().AsSpan(2));
                string NombreArchivo = string.Concat(utilidades.ObtenerDescripcionEnumerable(EnumTipoArchivo.ReporteDistribucionPagosRealizados), "_", FechaReporte);
                byte[] archivoBytes = await negocio.ObtenerArchivoPagosRealizados(FechaInicio, FechaFin, NombreArchivo);

                if (archivoBytes.Length != 0)
                {
                    return File(
                        fileContents: archivoBytes,
                        contentType: "application/zip",
                        fileDownloadName: string.Concat(NombreArchivo, ".zip")
                        );
                }

                respuesta.Error = false;
                respuesta.Mensaje = "No se encontró información";
                respuesta.StatusCode = (int)HttpStatusCode.NoContent;

                return Ok(respuesta);
            }

            respuesta.Error = true;
            respuesta.Mensaje = "Agregar información del usuario que realiza la descarga.";
            respuesta.StatusCode = (int)HttpStatusCode.Unauthorized;

            return Unauthorized(respuesta);
        }
        #endregion

        #region TiempoPago
        /// <summary>
        /// Obtienes un archivo donde encuentras un reporte de movimientos pagados con la cantidad de dias que se tardaron en pagar.
        /// </summary>
        /// <param name="FechaInicio">Fecha de Inicio de busqueda</param>
        /// <param name="FechaFin">Fecha de fin de la busqueda</param>
        /// <returns>Un archivo en formato .xls</returns>
        /// <response code="200">Archivo generado exitosamente.</response>
        /// <response code="204">No se encontró información para el rango de fechas proporcionado.</response>
        /// <response code="401">El usuario no está autorizado para realizar la descarga.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerArchivoTiempoPago?FechaInicio=2025-04-01&FechaFin=2025-04-15
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerArchivoTiempoPago")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerArchivoTiempoPago(DateTime FechaInicio, DateTime FechaFin)
        {
            RespuestaGeneral<bool> respuesta = new();

            if (utilidades.ObtenerUsuario() != string.Empty)
            {
                DateTime FechaActual = utilidades.ObtenerFechaColombia();
                string NombreArchivo = string.Concat(utilidades.ObtenerDescripcionEnumerable(EnumTipoArchivo.ReporteTiempoPago), "_", FechaActual.Day.ToString("00"), FechaActual.Month.ToString("00"), FechaActual.Year.ToString()[2..]);
                byte[] archivoBytes = await negocio.ObtenerArchivoTiempoPago(FechaInicio, FechaFin, NombreArchivo);

                if (archivoBytes.Length != 0)
                {
                    return File(
                        fileContents: archivoBytes,
                        contentType: "application/zip",
                        fileDownloadName: string.Concat(NombreArchivo, ".zip")
                        );
                }

                respuesta.Error = false;
                respuesta.Mensaje = "No se encontró información";
                respuesta.StatusCode = (int)HttpStatusCode.NoContent;

                return Ok(respuesta);
            }

            respuesta.Error = true;
            respuesta.Mensaje = "Agregar información del usuario que realiza la descarga";
            respuesta.StatusCode = (int)HttpStatusCode.Unauthorized;

            return Unauthorized(respuesta);
        }

        /// <summary>
        /// Metodo que retorna de un periodo de fechas el tiempo promedio que se tarda en pagar movimientos.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio de consulta</param>
        /// <param name="FechaFin">Fecha final de consulta</param>
        /// <returns>Un numero entero que muestra el primedio</returns>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerTiempoPago?FechaInicio=2025-04-01&FechaFin=2025-04-15
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerTiempoPago")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<int>> ObtenerTiempoPago(DateTime FechaInicio, DateTime FechaFin)
        {
            return await negocio.ObtenerTiemposPagos(FechaInicio, FechaFin);
        }
        #endregion

        #region DineroMovido
        /// <summary>
        /// Obtiene un consolidado del dinero movido en un rango de fechas, agrupado por estado de movimiento.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>
        /// Una respuesta general con una lista de estados y sus valores movidos.
        /// </returns>
        /// <response code="200">Consolidado de dinero movido obtenido exitosamente.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerDineroMovido?FechaInicio=2025-04-01&FechaFin=2025-04-15
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerDineroMovido")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<List<ResponseDineroMovido>>> ObtenerDineroMovido(DateTime FechaInicio, DateTime FechaFin)
        {
            return await negocio.ObtenerDineroMovido(FechaInicio, FechaFin);
        }

        /// <summary>
        /// Genera y descarga un archivo con la lista de dinero movido en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>
        /// Un archivo en formato Excel (.xls) con la información de dinero movido si existen datos,
        /// de lo contrario, devuelve un mensaje indicando que no se encontró información.
        /// </returns>
        /// <response code="200">Archivo generado exitosamente.</response>
        /// <response code="204">No se encontró información para el rango de fechas proporcionado.</response>
        /// <response code="401">El usuario no está autorizado para realizar la descarga.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerArchivoDineroMovido?FechaInicio=2025-04-01&FechaFin=2025-04-15
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerArchivoDineroMovido")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerArchivoDineroMovido(DateTime FechaInicio, DateTime FechaFin)
        {
            RespuestaGeneral<bool> respuesta = new();

            if (utilidades.ObtenerUsuario() != string.Empty)
            {
                DateTime FechaActual = utilidades.ObtenerFechaColombia();
                string FechaReporte = string.Concat(FechaActual.Day.ToString("00"), FechaActual.Month.ToString("00"), FechaActual.Year.ToString().AsSpan(2));
                string NombreArchivo = string.Concat(utilidades.ObtenerDescripcionEnumerable(EnumTipoArchivo.ReporteDineroMovido), "_", FechaReporte);
                byte[] archivoBytes = await negocio.ObtenerArchivoDineroMovido(FechaInicio, FechaFin, NombreArchivo);

                if (archivoBytes.Length != 0)
                {
                    return File(
                        fileContents: archivoBytes,
                        contentType: "application/zip",
                        fileDownloadName: string.Concat(NombreArchivo, ".zip")
                        );
                }

                respuesta.Error = false;
                respuesta.Mensaje = "No se encontró información";
                respuesta.StatusCode = (int)HttpStatusCode.NoContent;

                return Ok(respuesta);
            }

            respuesta.Error = true;
            respuesta.Mensaje = "Agregar información del usuario que realiza la descarga.";
            respuesta.StatusCode = (int)HttpStatusCode.Unauthorized;

            return Unauthorized(respuesta);
        }
        #endregion

        #region CajaInterpay

        /// <summary>
        /// Genera y descarga un archivo con los movimientos de Caja Interpay en un rango de fechas y filtros seleccionados.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="TipoMovimiento">Tipo de movimiento para filtrar los resultados (opcional).</param>
        /// <param name="Naturaleza">Naturaleza del movimiento para filtrar los resultados (opcional).</param>
        /// <returns>
        /// Un archivo en formato Excel (.xls) con la información de los movimientos si existen datos,
        /// de lo contrario, devuelve un mensaje indicando que no se encontró información.
        /// </returns>
        /// <response code="200">Archivo generado exitosamente.</response>
        /// <response code="204">No se encontró información para el rango de fechas proporcionado.</response>
        /// <response code="401">El usuario no está autorizado para realizar la descarga.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerArchivoCajaInterpay?FechaInicio=2025-04-01&FechaFin=2025-04-15&TipoMovimiento=1&Naturaleza=2
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerArchivoCajaInterpay")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerArchivoMovimientoCajaInterpay(DateTime FechaInicio, DateTime FechaFin, EnumTipoMovimiento? TipoMovimiento, EnumNaturalezaMovimiento? Naturaleza, string? TipoDocumento, string? NumeroDocumento)
        {
            RespuestaGeneral<bool> respuesta = new();

            if (utilidades.ObtenerUsuario() != string.Empty)
            {
                DateTime FechaActual = utilidades.ObtenerFechaColombia();
                string NombreArchivo = string.Concat(utilidades.ObtenerDescripcionEnumerable(EnumTipoArchivo.ReporteCajaInterpay), "_", FechaActual.Day.ToString("00"), FechaActual.Month.ToString("00"), FechaActual.Year.ToString()[2..]);
                byte[] archivoBytes = await negocio.ObtenerArchivoCajaInterpay(FechaInicio, FechaFin, NombreArchivo, TipoMovimiento, Naturaleza, TipoDocumento, NumeroDocumento);

                if (archivoBytes.Length != 0)
                {
                    return File(
                        fileContents: archivoBytes,
                        contentType: "application/zip",
                        fileDownloadName: string.Concat(NombreArchivo, ".zip")
                        );
                }

                respuesta.Error = false;
                respuesta.Mensaje = "No se encontró información";
                respuesta.StatusCode = (int)HttpStatusCode.NoContent;

                return Ok(respuesta);
            }

            respuesta.Error = true;
            respuesta.Mensaje = "Agregar información del usuario que realiza la descarga";
            respuesta.StatusCode = (int)HttpStatusCode.Unauthorized;

            return Unauthorized(respuesta);
        }

        /// <summary>
        /// Obtiene una lista paginada de movimientos de Caja Interpay según los filtros proporcionados.
        /// </summary>
        /// <param name="Request">Objeto que contiene los filtros de consulta, como fechas, tipo de movimiento y naturaleza.</param>
        /// <returns>
        /// Una respuesta general con un resultado paginado de movimientos de Caja Interpay.
        /// </returns>
        /// <response code="200">Lista paginada de movimientos obtenida exitosamente.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// POST /api/CajaInter/ObtenerMovimientosCajaInterpay
        /// Body:
        /// {
        ///     "FechaInicio": "2025-04-01",
        ///     "FechaFin": "2025-04-15",
        ///     "TipoMovimiento": 1,
        ///     "Naturaleza": 2,
        ///     "NumeroPagina": 1,
        ///     "TamanoPagina": 10
        /// }
        /// </code>
        /// </example>
        [HttpPost]
        [Route("ObtenerMovimientosCajaInterpay")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>>> ObtenerMovimientoCajaInterpay(RequestReporteCajaInterpay Request)
        {
            return await negocio.ObtenerReporteCajaInterpay(Request);
        }

        /// <summary>
        /// Obtiene el saldo de Caja Interpay en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>
        /// Una respuesta general con el saldo total de Caja Interpay.
        /// </returns>
        /// <response code="200">Saldo obtenido exitosamente.</response>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// GET /api/CajaInter/ObtenerSaldoCajaInterpay?FechaInicio=2025-04-01&FechaFin=2025-04-15
        /// </code>
        /// </example>
        [HttpGet]
        [Route("ObtenerSaldoCajaInterpay")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<long>> ObtenerSaldoCajaInterpay(DateTime? FechaInicio, DateTime? FechaFin)
        {
            return await negocio.ObtenerSaldoCajaInterpay(FechaInicio, FechaFin);
        }

        [HttpGet]
        [Route("BuscarClientes")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<List<ResponseCliente>>> BuscarClientes(string Filtro)
        {
            return await negocio.BuscarClientes(Filtro);
        }

        [HttpGet]
        [Route("ObtenerResumenMovimientos")]
        [AllowAnonymous]
        public async Task<RespuestaGeneral<ResultadoPaginado<ResumenMovimientosCliente>>> ObtenerResumenMovimientos([FromQuery] RequestReporteMovimientosCliente request)
        {
            return await negocio.ObtenerResumenMovimientos(request);
        }

        [HttpGet]
        [Route("ObtenerArchivoMovimientosCliente")]
        [AllowAnonymous]
        public async Task<IActionResult> DescargarResumenMovimientos(string? Cedula, int? Anio)
        {
            string usuario = utilidades.ObtenerUsuario();
            if (string.IsNullOrWhiteSpace(usuario))
            {
                RespuestaGeneral<bool> respuesta = new()
                {
                    Error = true,
                    Mensaje = "El usuario no está autenticado.",
                    StatusCode = (int)HttpStatusCode.Unauthorized
                };
                return Unauthorized(respuesta);
            }

            RequestReporteMovimientosCliente request = new()
            {
                Cedula = Cedula,
                Anio = Anio
            };

            byte[] archivoBytes = await negocio.ObtenerArchivoMovimientosCliente(request);

            if (archivoBytes.Length > 0)
            {
                string anioSeleccionado = (request.Anio ?? DateTime.Now.Year).ToString();
                string nombreArchivo = $"MovimientousuarioInterPay_{anioSeleccionado}.zip";

                return File(
                    fileContents: archivoBytes,
                    contentType: "application/zip",
                    fileDownloadName: nombreArchivo
                );
            }

            return NoContent();
        }
        #endregion
    }
}