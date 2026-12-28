using _2.CajaInterContratosDatos.ModelosPrepago;
using _3.CajaInterNegocio.Interface;
using _4.CajaInterDatos.Interface;
using _6.CajaInterTransversal.Entidades;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using _6.CajaInterTransversal.Interface;
using _6.CajaInterTransversal.Utilidades;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Net;
using System.Reflection;


namespace _3.CajaInterNegocio
{
    public class Negocio(IRepositorio repositorio, IUtilidades utilidades) : INegocio
    {
        #region DistribucionPagosPendientes
        /// <summary>
        /// Genera un archivo con la distribución de pagos pendientes por banco en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="NombreArchivo">Nombre del archivo a generar.</param>
        /// <returns>Archivo en formato byte array con la información de pagos pendientes.</returns>
        public async Task<byte[]> ObtenerArchivoDistribucionPagosPendientes(DateTime FechaInicio, DateTime FechaFin, string NombreArchivo)
        {
            List<SolicitudTransferenciaPrp> ListaPagos = await repositorio.ObtenerDistribucionPagosPendientes(FechaInicio, FechaFin);

            List<ResponseReportePagosPendientes> ListaDatos = [.. ListaPagos
                   .GroupBy(x => !String.IsNullOrEmpty(x.StpBancoTransferencia) ? utilidades.ReemplazarNumerosPorEspacio(x.StpBancoTransferencia).Trim() : string.Empty)
                   .OrderByDescending(g => g.Sum(s => s.StpValor))
                   .Select(x => new ResponseReportePagosPendientes() { Banco = x.Key ?? string.Empty, ValorPendiente = x.Sum(x => x.StpValor), FechaInicio = FechaInicio, FechaFin = FechaFin })];

            if (ListaDatos.Count == 0)
            {
                return [];
            }

            DataTable Tabla = ConvertirTabla(ListaDatos, ["Porcentaje"]);
            byte[] Resultado = utilidades.DescargarExcelCifrado(Tabla, utilidades.ObtenerUsuario(), NombreArchivo);

            if (Resultado.Length != 0)
            {
                GuardarHistorialDescarga(EnumTipoArchivo.ReporteDistribucionPagosPendientes, NombreArchivo);
            }

            return Resultado;
        }

        /// <summary>
        /// Obtiene un consolidado de los pagos pendientes agrupados por banco, mostrando el top 5 bancos con mayor valor pendiente.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Respuesta general con una lista de bancos y sus valores pendientes.</returns>
        public async Task<RespuestaGeneral<List<ResponseReportePagosPendientes>>> ObtenerConsolidadoDistribucionPagosPendientes(DateTime FechaInicio, DateTime FechaFin)
        {
            RespuestaGeneral<List<ResponseReportePagosPendientes>> Resultado = new();
            List<ResponseReportePagosPendientes> ListaBancos = [];
            List<SolicitudTransferenciaPrp> ListaPagos = await repositorio.ObtenerDistribucionPagosPendientes(FechaInicio, FechaFin);

            if (ListaPagos.Count != 0)
            {
                decimal ValorTotal = ListaPagos.Sum(s => s.StpValor);
                int CantidadBancos = 4;
                IEnumerable<ResponseReportePagosPendientes> ListaBancosAgrupado = ListaPagos
                    .GroupBy(x => !String.IsNullOrEmpty(x.StpBancoTransferencia) ? utilidades.ReemplazarNumerosPorEspacio(x.StpBancoTransferencia).Trim() : string.Empty)
                    .OrderByDescending(g => g.Sum(s => s.StpValor))
                    .Select(x => new ResponseReportePagosPendientes() { Banco = x.Key ?? string.Empty, ValorPendiente = x.Sum(x => x.StpValor), FechaInicio = FechaInicio, FechaFin = FechaFin, Porcentaje = ValorTotal > 0 ? (x.Sum(v => v.StpValor) / ValorTotal) * 100 : 0 });

                ListaBancos = [.. ListaBancosAgrupado.Take(CantidadBancos)];

                if (ListaBancosAgrupado.Count() > CantidadBancos)
                {
                    decimal ValorOtros = ListaBancosAgrupado.TakeLast(ListaBancosAgrupado.Count() - CantidadBancos).Sum(x => x.ValorPendiente);
                    ListaBancos.Add(new ResponseReportePagosPendientes() { Banco = "Otros", ValorPendiente = ValorOtros, FechaInicio = FechaInicio, FechaFin = FechaFin, Porcentaje = ValorTotal > 0 ? (ValorOtros / ValorTotal) * 100 : 0 });
                }
            }
            Resultado.Resultado = ListaBancos;
            return Resultado;
        }
        #endregion

        #region PagosPendientes
        /// <summary>
        /// Obtiene una lista paginada de pagos pendientes según los filtros proporcionados.
        /// </summary>
        /// <param name="RequestConsulta">Objeto que contiene los filtros de consulta, como fechas y entidad.</param>
        /// <returns>Respuesta general con un resultado paginado de pagos pendientes.</returns>
        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>>> ObtenerPagosPendientes(RequestReportePagosPendientesTransferencias RequestConsulta)
        {
            RespuestaGeneral<ResultadoPaginado<ResponseReportePagosPendientesTransferencias>> Resultado = new();
            ResultadoPaginado<ResponseReportePagosPendientesTransferencias> ListaDatos = await repositorio.ObtenerPagosPendientes(RequestConsulta);
            if (ListaDatos.ListaResultado.Count != 0)
            {
                foreach (ResponseReportePagosPendientesTransferencias item in ListaDatos.ListaResultado)
                {
                    item.Entidad = !String.IsNullOrEmpty(item.Entidad) ? utilidades.ReemplazarNumerosPorEspacio(item.Entidad).Trim() : string.Empty;
                }
            }
            Resultado.Resultado = ListaDatos;

            return Resultado;
        }

        /// <summary>
        /// Genera un archivo con la lista de pagos pendientes en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="Entidad">Entidad bancaria para filtrar los resultados.</param>
        /// <param name="NombreArchivo">Nombre del archivo a generar.</param>
        /// <returns>Archivo en formato byte array con la información de pagos pendientes.</returns>
        public async Task<byte[]> ObtenerArchivoPagosPendientes(DateTime FechaInicio, DateTime FechaFin, string? Entidad, string NombreArchivo)
        {

            RequestReportePagosPendientesTransferencias RequestConsulta = new()
            {
                FechaInicial = FechaInicio,
                FechaFinal = FechaFin,
                Entidad = Entidad
            };
            List<ResponseReportePagosPendientesTransferencias> ListaDatos = await repositorio.ObtenerListaPagosPendientes(RequestConsulta);

            if (ListaDatos.Count == 0)
            {
                return [];
            }

            foreach (ResponseReportePagosPendientesTransferencias item in ListaDatos)
            {
                item.Entidad = !String.IsNullOrEmpty(item.Entidad) ? utilidades.ReemplazarNumerosPorEspacio(item.Entidad).Trim() : string.Empty;
            }

            DataTable Tabla = ConvertirTabla(ListaDatos);
            byte[] Resultado = utilidades.DescargarExcelCifrado(Tabla, utilidades.ObtenerUsuario(), NombreArchivo);

            if (Resultado.Length != 0)
            {
                GuardarHistorialDescarga(EnumTipoArchivo.ReportePagosPendientes, NombreArchivo);
            }
            return Resultado;
        }
        #endregion

        #region Transversal
        /// <summary>
        /// Registra un historial de descargas en la base de datos.
        /// </summary>
        /// <param name="TipoArchivo">Tipo de archivo descargado.</param>
        /// <param name="NombreArchivo">Nombre del archivo descargado.</param>
        private void GuardarHistorialDescarga(EnumTipoArchivo TipoArchivo, string NombreArchivo)
        {
            HistorialDescargaPrp Request = new()
            {
                HdpFechaCreacion = utilidades.ObtenerFechaColombia(),
                HdpNombreArchivo = NombreArchivo,
                HdpTipoArchivo = TipoArchivo.ToString(),
                HdpUsuarioDescarga = utilidades.ObtenerUsuario()
            };

            repositorio.GuardarHistorialDescarga(Request);
        }

        /// <summary>
        /// Convierte una lista de datos en un objeto DataTable.
        /// </summary>
        /// <typeparam name="T">Tipo de los datos en la lista.</typeparam>
        /// <param name="data">Lista de datos a convertir.</param>
        /// <param name="ListaColumnasOmitir">Lista de nombres de columnas a omitir en la conversión.</param>
        /// <returns>Objeto DataTable con los datos convertidos.</returns>
        public static DataTable ConvertirTabla<T>(List<T> data, List<string>? ListaColumnasOmitir = null)
        {
            DataTable dataTable = new(typeof(T).Name);
            PropertyInfo[] properties = typeof(T).GetProperties();
            string Nombre;
            object[] Atributos;

            // Agregar columnas al DataTable
            foreach (PropertyInfo property in properties)
            {
                if (ListaColumnasOmitir != null && ListaColumnasOmitir.Contains(property.Name))
                {
                    continue;
                }

                Atributos = property.GetCustomAttributes(typeof(DisplayAttribute), false);
                Nombre = (((DisplayAttribute[])Atributos).Length > 0 ? ((DisplayAttribute[])Atributos)[0].Name : property.Name) ?? property.Name;
                dataTable.Columns.Add(Nombre, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
            }

            // Agregar filas al DataTable
            foreach (T item in data)
            {
                DataRow row = dataTable.NewRow();
                foreach (PropertyInfo property in properties)
                {
                    if (ListaColumnasOmitir != null && ListaColumnasOmitir.Contains(property.Name))
                    {
                        continue;
                    }

                    Atributos = property.GetCustomAttributes(typeof(DisplayAttribute), false);
                    Nombre = (((DisplayAttribute[])Atributos).Length > 0 ? ((DisplayAttribute[])Atributos)[0].Name : property.Name) ?? property.Name;
                    row[Nombre] = property.GetValue(item, null) ?? DBNull.Value;
                }
                dataTable.Rows.Add(row);
            }

            return dataTable;
        }
        #endregion

        #region PagosRealizados
        /// <summary>
        /// Obtiene un consolidado de los pagos realizados en un rango de fechas, agrupados por banco.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Respuesta general con una lista de bancos y sus valores realizados.</returns>
        public async Task<RespuestaGeneral<List<ResponseReportePagosRealizadosDashboard>>> ObtenerPagosRealizados(DateTime FechaInicio, DateTime FechaFin)
        {
            RespuestaGeneral<List<ResponseReportePagosRealizadosDashboard>> Resultado = new();
            List<ResponseReportePagosRealizadosDashboard> ListaBancos = [];
            List<SolicitudTransferenciaPrp> resultadoPagosRealizados = await repositorio.ObtenerPagosRealizados(FechaInicio, FechaFin);
            if (resultadoPagosRealizados.Count > 0)
            {
                int CantidadBancos = 4;
                IEnumerable<ResponseReportePagosRealizadosDashboard> ListaBancosResultado = resultadoPagosRealizados
                    .GroupBy(x => !String.IsNullOrEmpty(x.StpBancoTransferencia) ? utilidades.ReemplazarNumerosPorEspacio(x.StpBancoTransferencia).Trim() : string.Empty)
                    .OrderByDescending(g => g.Sum(s => s.StpValor))
                    .Select(x => new ResponseReportePagosRealizadosDashboard() { Banco = x.Key ?? string.Empty, ValorTotal = x.Sum(x => x.StpValor), TotalRegistros = x.Count() });
                ListaBancos = [.. ListaBancosResultado.Take(CantidadBancos)];

                if (resultadoPagosRealizados.Count > CantidadBancos)
                {
                    decimal ValorOtros = ListaBancosResultado.TakeLast(ListaBancosResultado.Count() - CantidadBancos).Sum(x => x.ValorTotal);
                    int TotalRegistrosOtros = ListaBancosResultado.TakeLast(ListaBancosResultado.Count() - CantidadBancos).Sum(x => x.TotalRegistros);
                    ListaBancos.Add(new ResponseReportePagosRealizadosDashboard() { Banco = "Otros", ValorTotal = ValorOtros, TotalRegistros = TotalRegistrosOtros });
                }
            }

            Resultado.Resultado = ListaBancos;
            return Resultado;
        }

        /// <summary>
        /// Genera un archivo con la lista de pagos realizados en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="NombreArchivo">Nombre del archivo a generar.</param>
        /// <returns>Archivo en formato byte array con la información de pagos realizados.</returns>
        public async Task<byte[]> ObtenerArchivoPagosRealizados(DateTime FechaInicio, DateTime FechaFin, string NombreArchivo)
        {
            List<SolicitudTransferenciaPrp> resultadoPagosRealizados = await repositorio.ObtenerPagosRealizados(FechaInicio, FechaFin);

            if (resultadoPagosRealizados.Count == 0)
            {
                return [];
            }

            List<ResponseReportePagosRealizados> ListaDatos = [.. resultadoPagosRealizados.Select(x => new ResponseReportePagosRealizados{
                FechaPago = x.StpFechaPago,
                IdMovimiento = x.StpIdMovimiento,
                Banco = !String.IsNullOrEmpty(x.StpBancoTransferencia) ? utilidades.ReemplazarNumerosPorEspacio(x.StpBancoTransferencia).Trim() : string.Empty,
                ValorPagado = x.StpValor,
            }).ToList()];

            DataTable Tabla = ConvertirTabla(ListaDatos);
            byte[] Resultado = utilidades.DescargarExcelCifrado(Tabla, utilidades.ObtenerUsuario(), NombreArchivo);

            if (Resultado.Length != 0)
            {
                GuardarHistorialDescarga(EnumTipoArchivo.ReporteDistribucionPagosRealizados, NombreArchivo);
            }
            return Resultado;
        }
        #endregion

        #region TiempoPago
        /// <summary>
        /// Genera un archivo con la lista de tiempos de pago de varios movimientos en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="NombreArchivo">Nombre del archivo a generar.</param>
        /// <returns>Archivo en formato byte array con la información de tiempos de pago.</returns>
        public async Task<byte[]> ObtenerArchivoTiempoPago(DateTime FechaInicio, DateTime FechaFin, string NombreArchivo)
        {
            var PagosRealizados = await repositorio.ObtenerPagosRealizadosporFechaSolicitud(FechaInicio, FechaFin);

            List<ResponseTiempoPago> ListaDatos = [.. PagosRealizados.Select(x => new ResponseTiempoPago
            {
                FechaDesde = x.StpFechaSolicitud,
                FechaHasta = x.StpFechaPago,
                IdMovimiento = x.StpIdMovimiento,
                TiempoEnPagar = (int)x.StpFechaPago.Value.Date.Subtract(x.StpFechaSolicitud.Date).TotalDays
            }).ToList()];

            DataTable Tabla = ConvertirTabla(ListaDatos);
            byte[] Resultado = utilidades.DescargarExcelCifrado(Tabla, utilidades.ObtenerUsuario(), NombreArchivo);

            if (Resultado.Length != 0)
            {
                GuardarHistorialDescarga(EnumTipoArchivo.ReportePagosPendientes, NombreArchivo);
            }
            return Resultado;
        }

        /// <summary>
        /// Obtiene el tiempo promedio que se tarda en pagar movimientos en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Un número entero que representa el tiempo promedio en días.</returns>
        public async Task<RespuestaGeneral<int>> ObtenerTiemposPagos(DateTime FechaInicio, DateTime FechaFin)
        {
            RespuestaGeneral<int> Resultado = new();
            var PagosRealizados = await repositorio.ObtenerPagosRealizadosporFechaSolicitud(FechaInicio, FechaFin);

            List<int> PagosValidos = [.. PagosRealizados
                .Where(p => p.StpFechaPago != null)
                .Select(p => (int)p.StpFechaPago!.Value.Date.Subtract(p.StpFechaSolicitud.Date).TotalDays)];

            int total = PagosValidos.Count;
            int sumatoria = PagosValidos.Sum();

            if (sumatoria == 0)
                Resultado.Resultado = 0;
            else
                Resultado.Resultado = sumatoria / total;

            return Resultado;
        }
        #endregion

        #region CajaInterpay
        /// <summary>
        /// Genera un archivo con los movimientos de la caja Interpay en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="NombreArchivo">Nombre del archivo a generar.</param>
        /// <param name="TipoMovimiento">Tipo de movimiento para filtrar los resultados (opcional).</param>
        /// <param name="Naturaleza">Naturaleza del movimiento para filtrar los resultados (opcional).</param>
        /// <returns>Archivo en formato byte array con la información de los movimientos.</returns>
        public async Task<byte[]> ObtenerArchivoCajaInterpay(DateTime FechaInicio, DateTime FechaFin, string NombreArchivo, EnumTipoMovimiento? TipoMovimiento, EnumNaturalezaMovimiento? Naturaleza, string? TipoDocumento, string? NumeroDocumento)
        {
            List<ResponseArchivoReporteMovimientoCajaInterpay> responseArchivoReporteMovimientoCajaInterpays = [];
            RequestReporteCajaInterpay RequestConsulta = new()
            {
                FechaInicio = FechaInicio,
                FechaFin = FechaFin,
                TipoMovimiento = TipoMovimiento == null ? 0 : (EnumTipoMovimiento)TipoMovimiento,
                Naturaleza = Naturaleza == null ? 0 : (EnumNaturalezaMovimiento)Naturaleza,
                TipoDocumento = TipoDocumento ?? null,
                NumeroDocumento = NumeroDocumento ?? null,
            };

            List<ResponseReporteMovimientoCajaInterpay> movimientoCajaInterpays = await repositorio.ObtenerListadoMovimientosCajaInterpay(RequestConsulta);

            if (movimientoCajaInterpays.Count != 0)
            {
                responseArchivoReporteMovimientoCajaInterpays.AddRange(
                    movimientoCajaInterpays.Select(item => new ResponseArchivoReporteMovimientoCajaInterpay
                    {
                        TipoDocumento = item.TipoIdentificacionCliente,
                        Cedula = item.IdentificacionCliente,
                        NombreCliente = item.NombreCliente,
                        Fecha = DateOnly.FromDateTime(item.FechaMovimiento),
                        Hora = TimeOnly.FromDateTime(item.FechaMovimiento),
                        Naturaleza = item.Naturaleza,
                        TipoMovimiento = item.TipoMovimiento,
                        Valor = item.Valor,
                        DetallePago = item.DetallePago != null && item.DetallePago.Count != 0
                            ? string.Join(", ", item.DetallePago.Select(x => x.T))
                            : string.Empty,
                        IdAprobacion = item.IdAprobacion,
                        IdTransaccion = item.IdTransaccion,
                    })
                );
            }

            DataTable Tabla = ConvertirTabla(responseArchivoReporteMovimientoCajaInterpays);
            byte[] Resultado = utilidades.DescargarExcelCifrado(Tabla, utilidades.ObtenerUsuario(), NombreArchivo);

            if (Resultado.Length != 0)
            {
                GuardarHistorialDescarga(EnumTipoArchivo.ReportePagosPendientes, NombreArchivo);
            }
            return Resultado;
        }

        /// <summary>
        /// Obtiene una lista paginada de movimientos de la caja Interpay según los filtros proporcionados.
        /// </summary>
        /// <param name="Request">Objeto que contiene los filtros de consulta, como fechas, tipo de movimiento y naturaleza.</param>
        /// <returns>Una respuesta general con un resultado paginado de movimientos de Caja Interpay.</returns>
        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>>> ObtenerReporteCajaInterpay(RequestReporteCajaInterpay Request)
        {
            RespuestaGeneral<ResultadoPaginado<ResponseReporteMovimientoCajaInterpay>> Resultado = new()
            {
                Resultado = await repositorio.ObtenerMovimientosCajaInterpay(Request)
            };

            return Resultado;
        }

        /// <summary>
        /// Obtiene el saldo de Caja Interpay en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Una respuesta general con el saldo total de Caja Interpay.</returns>
        public async Task<RespuestaGeneral<long>> ObtenerSaldoCajaInterpay(DateTime? FechaInicio, DateTime? FechaFin)
        {
            RespuestaGeneral<long> resultado = new()
            {
                Resultado = await repositorio.ObtenerSaldoCajaInterpay(FechaInicio, FechaFin)
            };
            return resultado;
        }

        public async Task<RespuestaGeneral<List<ResponseCliente>>> BuscarClientes(string Filtro)
        {
            if(string.IsNullOrEmpty(Filtro))
            {
                return new RespuestaGeneral<List<ResponseCliente>>
                {
                    Resultado = [],
                    Error = true,
                    Descripcion = "El filtro no puede estar vacío.",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Mensaje = "Debe especificar el nombre o número de documento del cliente a buscar."
                };
            }

            List<ClientePrp> clientesEncontrados = await repositorio.BuscarClientesAsync(Filtro);

            if (clientesEncontrados == null || clientesEncontrados.Count == 0)
            {
                return new RespuestaGeneral<List<ResponseCliente>>
                {
                    Resultado = [],
                    Error = false,
                    Descripcion = "No se encontraron clientes con el filtro especificado.",
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Mensaje = "Clientes no encontrados."
                };
            }

            List<ResponseCliente> resultado = [.. clientesEncontrados.Take(5).Select(c => new ResponseCliente
            {
                NombreCliente = (
                (c.CppPrimerNombre ?? "") + " " +
                (c.CppSegundoNombre ?? "") + " " +
                (c.CppPrimerApellido ?? "") + " " +
                (c.CppSegundoApellido ?? "")
            ).Trim(),
                NumeroDocumento = c.CppNumeroDocumento
            })];

            return new RespuestaGeneral<List<ResponseCliente>>
            {
                Resultado = resultado,
                Error = false,
                Descripcion = "Clientes encontrados exitosamente.",
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Búsqueda exitosa."
            };
        }

        public async Task<RespuestaGeneral<ResultadoPaginado<ResumenMovimientosCliente>>> ObtenerResumenMovimientos(RequestReporteMovimientosCliente request)
        {
            ResultadoPaginado<ResumenMovimientosCliente> resultadoPaginado = await repositorio.ObtenertenerResumenMovimientosAsync(request);

            if (resultadoPaginado == null || resultadoPaginado.ListaResultado.Count == 0)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResumenMovimientosCliente>>
                {
                    Resultado = null,
                    Error = false,
                    Descripcion = "No se encontraron movimientos con los filtros especificados.",
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Mensaje = "Datos no encontrados."
                };
            }

            return new RespuestaGeneral<ResultadoPaginado<ResumenMovimientosCliente>>
            {
                Resultado = resultadoPaginado,
                Error = false,
                Descripcion = "Consulta exitosa.",
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontraron movimientos."
            };
        }

        public async Task<byte[]> ObtenerArchivoMovimientosCliente(RequestReporteMovimientosCliente request)
        {
            if(string.IsNullOrWhiteSpace(request.Cedula) && !request.Anio.HasValue)
            {
                request.Anio = DateTime.Now.Year;
            }

            List<ResumenMovimientosCliente> movimientos = await repositorio.ObtenertenerArchivoMovimientos(request.Cedula, request.Anio);

            if (movimientos == null || movimientos.Count == 0)
            {
                return [];
            }

            DataTable tabla = ConvertirTabla(movimientos);

            string usuario = utilidades.ObtenerUsuario();
            string anioSeleccionado = (request.Anio ?? DateTime.Now.Year).ToString();
            string nombreArchivo = $"MovimientousuarioInterPay_{anioSeleccionado}";
            string contrasena = $"{usuario}*";

            byte[] resultado = utilidades.DescargarExcelCifrado(tabla, contrasena, nombreArchivo);

            return resultado;
        }

        #endregion

        #region DineroMovido
        /// <summary>
        /// Obtiene un consolidado del dinero movido en un rango de fechas, agrupado por estado de movimiento.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <returns>Respuesta general con una lista de estados y sus valores movidos.</returns>
        public async Task<RespuestaGeneral<List<ResponseDineroMovido>>> ObtenerDineroMovido(DateTime FechaInicio, DateTime FechaFin)
        {
            RespuestaGeneral<List<ResponseDineroMovido>> Resultado = new();
            List<ResponseDineroMovido> ListaDineroMovidoAgrupado = [];
            List<SolicitudTransferenciaPrp> ListaPagos = await repositorio.ObtenerDineroMovido(FechaInicio, FechaFin);

            if (ListaPagos.Count != 0)
            {
                decimal ValorTotal = ListaPagos.Sum(s => s.StpValor);

                ListaDineroMovidoAgrupado = [.. ListaPagos
                    .GroupBy(x => new {x.StpIdEstadoMovimiento , x.StpIdEstadoMovimientoNavigation.EmpNombreEstadoMovimientoPrp})
                    .Select(x => new ResponseDineroMovido()
                        {
                            IdEstado = x.Key.StpIdEstadoMovimiento,
                            Estado = x.Key.EmpNombreEstadoMovimientoPrp,
                            Valor = x.Sum(x => x.StpValor),
                            FechaInicio = FechaInicio,
                            FechaFin = FechaFin,
                            Porcentaje = ValorTotal > 0 ? (x.Sum(v => v.StpValor) / ValorTotal) * 100 : 0
                        })];

                if (ListaDineroMovidoAgrupado.Count == 0)
                {
                    Resultado.Mensaje = "No se encontraron movimientos para el rango de fechas seleccionado.";
                }
            }

            Resultado.Resultado = ListaDineroMovidoAgrupado;

            return Resultado;
        }

        /// <summary>
        /// Genera un archivo con la lista de dinero movido en un rango de fechas.
        /// </summary>
        /// <param name="FechaInicio">Fecha de inicio del rango de consulta.</param>
        /// <param name="FechaFin">Fecha de fin del rango de consulta.</param>
        /// <param name="NombreArchivo">Nombre del archivo a generar.</param>
        /// <returns>Archivo en formato byte array con la información de dinero movido.</returns>
        public async Task<byte[]> ObtenerArchivoDineroMovido(DateTime FechaInicio, DateTime FechaFin, string NombreArchivo)
        {
            List<SolicitudTransferenciaPrp> ListaDatos = await repositorio.ObtenerDineroMovido(FechaInicio, FechaFin);
            List<ResponseDineroMovido> ListaDineroMovido = [.. ListaDatos.Select(x => new ResponseDineroMovido() { Valor = x.StpValor, IdMovimiento = x.StpIdMovimiento, Estado = x.StpIdEstadoMovimientoNavigation.EmpNombreEstadoMovimientoPrp, FechaInicio = FechaInicio, FechaFin = FechaFin })];

            if (ListaDineroMovido.Count == 0)
            {
                return [];
            }

            DataTable Tabla = ConvertirTabla(ListaDineroMovido, ["IdEstado", "Porcentaje"]);
            byte[] Resultado = utilidades.DescargarExcelCifrado(Tabla, utilidades.ObtenerUsuario(), NombreArchivo);

            if (Resultado.Length != 0)
            {
                GuardarHistorialDescarga(EnumTipoArchivo.ReporteDineroMovido, NombreArchivo);
            }
            return Resultado;
        }
        #endregion
    }
}

