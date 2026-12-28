using _2.CajaInterContratosDatos.ModelosPrepago;
using _2.CajaInterContratosDatos.ModelosPrepago.Context;
using _4.CajaInterDatos.Interface;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using Microsoft.EntityFrameworkCore;

namespace _4.CajaInterDatos
{
    public class RepositorioInformes(PrepagoContext db) : IRepositorioInformes
    {
        public async Task<PrepagoClientePrp?> ObtenerPrepagoClientePorCedula(string cedula)
        {
            PrepagoClientePrp? resultado = await db.PrepagoClientePrps
                .Include(p => p.PpcIdClienteNavigation)
                .FirstOrDefaultAsync(p => p.PpcIdClienteNavigation.CppNumeroDocumento == cedula);

            return resultado;
        }

        public async Task<ResultadoPaginado<ResponseInformeDescuentoCliente>> ObtenerInformeDescuentoCliente(RequestInformeDescuentoCliente requestInforme)
        {
            IQueryable<InformeDescuentoCliente> query = FiltrarInforme(requestInforme.FechaInicio, requestInforme.FechaFinal, requestInforme.Cedula, requestInforme.TipoDescuento);
            return await PaginarInformeDescuentoCliente(query, requestInforme.NumeroPagina, requestInforme.TamanoPagina);
        }

        public async Task<List<ResponseInformeDescuentoCliente>> ObtenerInformeDescuentoClienteSinPaginar(RequestObtenerInformeDescuento request)
        {
            

            IQueryable<InformeDescuentoCliente> query = FiltrarInforme(request.FechaInicio, request.FechaFinal, request.Cedula, request.TipoDescuento);

            List<InformeDescuentoCliente> filas = await query
                .OrderBy(v => v.NombreCliente)
                .ToListAsync();

            return MapearInformeDescuentoCliente(filas);
        }

        private IQueryable<InformeDescuentoCliente> FiltrarInforme(DateTime fechaInicio, DateTime fechaFinal, string? cedula, EnumTipoDescuento? tipoDescuento = null)
        {
            string? documento = string.IsNullOrWhiteSpace(cedula) ? null : cedula.Trim();
            bool filtrarPorFechas = fechaInicio != default && fechaFinal != default;

            IQueryable<InformeDescuentoCliente> query = db.InformeDescuentoClientes;

            if (tipoDescuento == EnumTipoDescuento.Automático || tipoDescuento == EnumTipoDescuento.Personalizado)
            {
                string nombreTipo = tipoDescuento.ToString()!;
                query = query.Where(v => v.TipoDescuento == nombreTipo);
            }

            if (filtrarPorFechas)
            {
                DateTime inicio = fechaInicio.Date;
                DateTime final = fechaFinal.Date.AddDays(1).AddTicks(-1);

                query = query.Where(v =>
                    v.FechaInicialDescuento <= final
                    && v.FechaFinalDescuento >= inicio);
            }

            if (documento != null)
            {
                query = query.Where(v => v.NumeroIdentificacion == documento);
            }

            return query;
        }

        private async Task<ResultadoPaginado<ResponseInformeDescuentoCliente>> PaginarInformeDescuentoCliente(IQueryable<InformeDescuentoCliente> query, int numeroPaginaRequest, int tamanoPaginaRequest)
        {
            int cantidadRegistros = await query.CountAsync();

            query = query
                .OrderBy(v => v.NombreCliente)
                .ThenBy(v => v.FechaInicialDescuento)
                .ThenBy(v => v.IdRegistro);

            int numeroPagina;
            int tamanoPagina;
            List<InformeDescuentoCliente> filas;

            if (tamanoPaginaRequest <= 0)
            {
                filas = await query.ToListAsync();
                numeroPagina = 1;
                tamanoPagina = cantidadRegistros > 0 ? cantidadRegistros : 1;
            }
            else
            {
                numeroPagina = numeroPaginaRequest > 0 ? numeroPaginaRequest : 1;
                tamanoPagina = tamanoPaginaRequest;

                filas = await query
                    .Skip((numeroPagina - 1) * tamanoPagina)
                    .Take(tamanoPagina)
                    .ToListAsync();
            }

            return ResultadoPaginado<ResponseInformeDescuentoCliente>.CrearPaginado(
                MapearInformeDescuentoCliente(filas),
                numeroPagina,
                tamanoPagina,
                cantidadRegistros);
        }

        private static List<ResponseInformeDescuentoCliente> MapearInformeDescuentoCliente(List<InformeDescuentoCliente> filas)
        {

            return [.. filas.Select(f => new ResponseInformeDescuentoCliente
            {
                IdPrepagoCliente = f.IdPrepagoCliente,
                NumeroDocumento = f.NumeroIdentificacion,
                NombreCliente = f.NombreCliente,
                DescuentoPagoEnCasa = f.DescuentoPagoEnCasa,
                DescuentoFlete = f.DescuentoFlete,
                TipoDescuento = f.TipoDescuento,
                RangoDescuento = f.RangoDescuento,
                FechaInicialDescuento = f.FechaInicialDescuento,
                FechaFinalDescuento = f.FechaFinalDescuento,
                NumeroMovilizados = f.NumeroMovilizados,
                MovilizadosInterPay = f.CantidadGuias,
                Estado = f.Estado
            })];
        }

        public async Task<List<string>> ObtenerGuiasPagadasInterPay(RequestDetalladoVentasDescuento request)
        {
            IQueryable<string> queryGuias = FiltrarGuiasPagadasInterPay(request);
            return await queryGuias.ToListAsync();
        }

        public async Task<ResultadoPaginado<string>> ObtenerGuiasPagadasInterPayPaginado(RequestDetalladoVentasDescuento request)
        {
            int pagina = request.Pagina <= 0 ? 1 : request.Pagina;
            int cantidadRegistros = request.CantidadRegistros <= 0 ? 10 : request.CantidadRegistros;
            cantidadRegistros = cantidadRegistros > 10 ? 10 : cantidadRegistros;

            IQueryable<string> queryGuias = FiltrarGuiasPagadasInterPay(request);
            int totalElementos = await queryGuias.CountAsync();

            List<string> guiasPagina = await queryGuias
                .Skip((pagina - 1) * cantidadRegistros)
                .Take(cantidadRegistros)
                .ToListAsync();

            return ResultadoPaginado<string>.CrearPaginado(
                guiasPagina,
                pagina,
                cantidadRegistros,
                totalElementos);
        }

        private IQueryable<string> FiltrarGuiasPagadasInterPay(RequestDetalladoVentasDescuento request)
        {
            DateTime inicio = request.FechaInicio.Date;
            DateTime fin = request.FechaFin.Date.AddDays(1);
            string? cedula = string.IsNullOrWhiteSpace(request.Cedula) ? null : request.Cedula.Trim();

            IQueryable<MovimientoPrp> movimientos = db.MovimientoPrps
                .AsNoTracking()
                .Where(x =>
                    (x.MppIdTipoMovimiento == 3 || x.MppIdTipoMovimiento == 4) &&
                    x.MppFecha >= inicio &&
                    x.MppFecha <= fin);

            if (cedula != null)
            {
                movimientos = movimientos.Where(x =>
                    x.MppIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppNumeroDocumento == cedula);
            }

            return movimientos
                .SelectMany(x => x.MovimientoDetallePrps)
                .Where(d => d.MppdIdLineaProducto == (int)EnumLineaProducto.Guia)
                .Select(d => d.MppdCodigoProducto!)
                .Distinct()
                .OrderBy(g => g);
        }

        public async Task<List<ResponsePeriodoProcesado>> ObtenerPeriodosDescuento(int anio)
        {
            DateTime inicioAnio = new(anio, 1, 1);
            DateTime finAnio = inicioAnio.AddYears(1);
            short[] estadosBusqueda = EstadosBusquedaHistorial.EstadoActivosBusqueda;

            List<HistorialEjecucionDescuentoAutomaticoPrp> historiales = await db.HistorialEjecucionDescuentoAutomaticoPrps
                .AsNoTracking()
                .Where(historial =>
                    estadosBusqueda.Contains(historial.HedIdEstadoHistorialEjecucion)
                    && historial.HedFechaInicioPeriodo < finAnio
                    && historial.HedFechaFinPeriodo >= inicioAnio)
                .OrderByDescending(historial => historial.HedFechaInicioPeriodo)
                .ThenByDescending(historial => historial.HedId)
                .ToListAsync();

            return [.. historiales
        .GroupBy(h => h.HedIdPeriodo)
        .Select(g => g.First())
        .Select(historial => new ResponsePeriodoProcesado
        {
            IdPeriodo = historial.HedIdPeriodo,
            FechaInicioPeriodo = historial.HedFechaInicioPeriodo,
            FechaFinPeriodo = historial.HedFechaFinPeriodo
        })];
        }

        public ResultadoPaginado<ResponseInformeDetalladoVentasDescuento> PaginarDetalleVentas(List<ResponseInformeDetalladoVentasDescuento> datos, int pagina, int cantidadRegistros)
        {
            pagina = pagina <= 0 ? 1 : pagina;
            cantidadRegistros = cantidadRegistros <= 0 ? 10 : cantidadRegistros;
            cantidadRegistros = cantidadRegistros > 10 ? 10 : cantidadRegistros;

            int totalElementos = datos.Count;

            List<ResponseInformeDetalladoVentasDescuento> resultadoPaginado = datos
                .Skip((pagina - 1) * cantidadRegistros)
                .Take(cantidadRegistros)
                .ToList();

            return ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>.CrearPaginado(
                resultadoPaginado,
                pagina,
                cantidadRegistros,
                totalElementos);
        }


        public async Task<ResponseConsultarUltimaFecha> ObtenerUltimaFechaHistorialBusqueda(DateTime fechaFinPeriodo)
        {
            DateTime limiteSuperior = fechaFinPeriodo.Date.AddDays(1);
            short[] estadosBusqueda = EstadosBusquedaHistorial.EstadoActivosBusqueda;

            HistorialEjecucionDescuentoAutomaticoPrp? ultimoHistorial = await db.HistorialEjecucionDescuentoAutomaticoPrps
                .AsNoTracking()
                .Where(historial => estadosBusqueda.Contains(historial.HedIdEstadoHistorialEjecucion)  &&
                    historial.HedFechaFinPeriodo < limiteSuperior)
                .OrderByDescending(historial => historial.HedFechaFinPeriodo)
                .ThenByDescending(historial => historial.HedId)
                .FirstOrDefaultAsync();

            if (ultimoHistorial == null)
            {
                return null!;
            }

            DateTime? siguienteFechaInicio = await db.HistorialEjecucionDescuentoAutomaticoPrps
                .AsNoTracking()
                .Where(siguiente =>
                    estadosBusqueda.Contains(siguiente.HedIdEstadoHistorialEjecucion) &&
                    (siguiente.HedFechaFinPeriodo > ultimoHistorial.HedFechaFinPeriodo ||
                     (siguiente.HedFechaFinPeriodo == ultimoHistorial.HedFechaFinPeriodo &&
                      siguiente.HedId > ultimoHistorial.HedId)))
                .OrderBy(siguiente => siguiente.HedFechaFinPeriodo)
                .ThenBy(siguiente => siguiente.HedId)
                .Select(siguiente => (DateTime?)siguiente.HedFechaFinPeriodo)
                .FirstOrDefaultAsync();

            return new ResponseConsultarUltimaFecha
            {
                UltimaFecha = siguienteFechaInicio ?? DateTime.Now
            };
        }
        public async Task<List<RangoFechasExcluidosDTO>> ObtenerRangosExcluidosPersonalizadosAsync(string numeroDocumento,DateTime fechaInicio,DateTime fechaFin)
        {
            return await db.InformeDescuentoClientes
                .AsNoTracking()
                .Where(x =>
                    x.NumeroIdentificacion == numeroDocumento &&
                    x.TipoDescuento == "Personalizado" &&
                    x.FechaInicialDescuento >= fechaInicio &&
                    x.FechaInicialDescuento <= fechaFin)
                .OrderBy(x => x.FechaInicialDescuento)
                .Select(x => new RangoFechasExcluidosDTO
                {
                    fechaInicio = x.FechaInicialDescuento,
                    fechaFin = x.FechaFinalDescuento
                })
                .ToListAsync();
        }

        public async Task<List<ObtenerCantidadRequestDto>> ConsultarFechasDescuentosPersonalizados(DateTime? fechaFinal,List<ResponseInformeDescuentoCliente> items)
        {
            if (fechaFinal == null || items is null or { Count: 0 })
                return [];

            ResponseConsultarUltimaFecha ultimaFecha = await ObtenerUltimaFechaHistorialBusqueda(fechaFinal.Value);

            DateTime fechaFinConsulta = ultimaFecha?.UltimaFecha ?? fechaFinal.Value;

            List<string> documentos = items
                .Where(x => !string.IsNullOrWhiteSpace(x.NumeroDocumento))
                .Select(x => x.NumeroDocumento.Trim())
                .Distinct()
                .ToList();

            List<InformeDescuentoCliente> descuentosPersonalizadosBd = await db.InformeDescuentoClientes
                .AsNoTracking()
                .Where(x =>
                    documentos.Contains(x.NumeroIdentificacion) &&
                    x.TipoDescuento == "Personalizado" &&
                    x.FechaInicialDescuento >= fechaFinal &&
                    x.FechaInicialDescuento <= fechaFinConsulta)
                .OrderBy(x => x.FechaInicialDescuento)
                .ToListAsync();

            List<ObtenerCantidadRequestDto> bodyRequest = items
                .GroupBy(x => x.NumeroDocumento.Trim())
                .Select(grupo =>
                {
                    List<RangoFechasExcluidosDTO> excluidos = descuentosPersonalizadosBd
                        .Where(d => d.NumeroIdentificacion == grupo.Key)
                        .Select(d => new RangoFechasExcluidosDTO
                        {
                            fechaInicio = d.FechaInicialDescuento,
                            fechaFin = d.FechaFinalDescuento
                        })
                        .DistinctBy(r => new { r.fechaInicio, r.fechaFin })
                        .ToList();

                    return new ObtenerCantidadRequestDto
                    {
                        idCliente = grupo.Key,
                        fechaInicio = fechaFinal.Value,
                        fechaFin = fechaFinConsulta,
                        rangoFechasExcluidos = excluidos
                    };
                })
                .ToList();

            return bodyRequest;
        }


    }
}
