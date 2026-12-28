using _2.SaldosContratosDatos.ModelosPrepago;
using _4.SaldosDatos.Interface;
using _6.SaldosTransversal.Entidades;
using Microsoft.EntityFrameworkCore;

namespace _4.SaldosDatos
{
    public class Repositorio(PrepagoContext _db) : IRepositorio
    {
        /// <summary>
        /// Método que permite consultar el saldo de una cuenta
        /// </summary>
        /// <param name="NumeroDocumento">Número de identificación</param>
        /// <param name="IdTipoDocumento">Tipo identificación</param>
        /// <param name="TipoPrepago">Tipo cuenta prepago</param>
        /// <returns>Saldo de la cuenta</returns>
        public decimal ConsultarSaldo(string? NumeroDocumento, string? IdTipoDocumento, short? TipoPrepago)
        {
            decimal Saldo = _db.SaldoClientePrps
                .Where(x => x.ScIdTipoPrepago == TipoPrepago
                         && x.ScIdClienteNavigation.CppIdTipoDocumento == IdTipoDocumento
                         && x.ScIdClienteNavigation.CppNumeroDocumento == NumeroDocumento)
                .Select(x => x.ScSaldo)
                .FirstOrDefault();

            return Saldo;
        }

        public async Task<ResultadoPaginado<DetalleMovimientosPorCuentum>> ConsultarMovimientos(RequestConsultarMovimientos request, List<int> idTiposMovimiento, List<short> idEstadosMovimiento)
        {
            int pagina = request.Pagina > 0 ? request.Pagina.Value : 1;
            int tamanoPagina = request.CantidadRegistros > 0 ? request.CantidadRegistros.Value : 10;
            string tipoDocumentoStr = request.TipoDocumento.ToString();

            IQueryable<DetalleMovimientosPorCuentum> query = _db.DetalleMovimientosPorCuenta.AsNoTracking();

            query = query.Where(x => x.IdTipoPrepago == (int)request.TipoPrepago
                                  && x.IdTipoDocumentoClientePrepago == tipoDocumentoStr
                                  && x.NumeroDocumentoClientePrepago == request.NumeroDocumento);

            // Filtro de Fechas
            if (request.FechaInicio is { } fechaInicio && request.FechaFinal is { } fechaFinal && fechaFinal != new DateTime())
            {
                DateTime fechaFinalAjustada = fechaFinal.AddHours(23).AddMinutes(59);
                query = query.Where(x => x.Fecha >= fechaInicio && x.Fecha <= fechaFinalAjustada);
            }

            // Filtro por Tipos de Movimiento
            if (idTiposMovimiento != null && idTiposMovimiento.Count > 0)
            {
                query = query.Where(x => idTiposMovimiento.Contains(x.IdTipoMovimiento));
            }

            // Filtro por Estado del Movimiento
            if (idEstadosMovimiento != null && idEstadosMovimiento.Count > 0)
            {
                query = query.Where(x => x.IdEstadoMovimiento != null && idEstadosMovimiento.Contains((short)x.IdEstadoMovimiento));
            }

            query = query.OrderByDescending(m => m.Fecha);

            List<DetalleMovimientosPorCuentum> listaDatos;
            int cantidadRegistros;

            if (request.DescargarArchivo)
            {
                listaDatos = await query.ToListAsync();
                cantidadRegistros = listaDatos.Count;

                return ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(listaDatos, 1, cantidadRegistros > 0 ? cantidadRegistros : 1, cantidadRegistros);
            }

            cantidadRegistros = await query.CountAsync();

            listaDatos = await query
                .Skip((pagina - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return ResultadoPaginado<DetalleMovimientosPorCuentum>.CrearPaginado(listaDatos, pagina, tamanoPagina, cantidadRegistros);
        }

        public PrepagoClientePrp? ConsultarCuentaPrepago(string NumeroDocumento, string IdTipoDocumento, short TipoPrepago, short Estadoprepago)
        {
            PrepagoClientePrp? resultado = _db.PrepagoClientePrps
                            .Include(x => x.PpcIdClienteNavigation)
                            .Where(x => x.PpcIdTipoPrepago == TipoPrepago
                            && x.PpcIdClienteNavigation.CppIdTipoDocumento == IdTipoDocumento
                            && x.PpcIdClienteNavigation.CppNumeroDocumento == NumeroDocumento
                            && x.PpcIdEstadoPrepago == Estadoprepago)
                            .FirstOrDefault();

            return resultado;
        }

        /// <summary>
        /// Método que consulta el listado de precios a recargar
        /// </summary>
        /// <returns></returns>
        public List<decimal> ConsultaPreciosRecargaQr()
        {
            return _db.PreciosRecargaQrPrps.OrderBy(x => x.PrpPrecioRecargaQr).Select(x => x.PrpPrecioRecargaQr).ToList();
        }


        /// <summary>
        /// Consulta los valores de transferencia asociados a una lista de solicitudes.
        /// </summary>
        /// <param name="ListaSolicitudes">Lista de identificadores de solicitudes de transferencia.</param>
        /// <returns>Lista de objetos con el identificador de la solicitud y el valor de la transferencia.</returns>
        public List<ResponseValorTransferencia> ConsultarPreciosSolcitudTransferencia(List<string?> ListaSolicitudes)
        {
            return [.. _db.SolicitudTransferenciaPrps.Where(x => ListaSolicitudes.Contains(x.StpIdSolicitudCpx))
                 .Select(x => new ResponseValorTransferencia { IdSolicitudCxP = x.StpIdSolicitudCpx ?? string.Empty, ValorTransferencia = x.StpValor })];
        }

        public async Task<ResponseNumeroBolsillo?> ConsultarNumeroBolsillo(string IdTipoDocumento, string NumeroDocumento, short IdTipoPrepago)
        {
            ResponseNumeroBolsillo? resultado = await _db.DetalleClientes
                                        .Where(x => x.TipoDocumento == IdTipoDocumento
                                                 && x.NumeroDocumento == NumeroDocumento
                                                 && x.IdTipoPrepago == IdTipoPrepago)
                                        .Select(x => new ResponseNumeroBolsillo
                                        {
                                            NumeroBolsillo = x.NumeroBolsillo,
                                        })
                                        .FirstOrDefaultAsync();
            return resultado;
        }

        /// <summary>
        /// Método que consulta los datos de un cliente
        /// </summary>
        /// <param name="DatosCliente">Información de cliente</param>
        /// <returns>Datos del cliete</returns>
        public ClientePrp? ConsultarCliente(string? TipoDocumento, string? NumeroDocumento)
        {
            return _db.ClientePrps
                .Include(x => x.PrepagoClientePrps)
                .FirstOrDefault(x => x.CppIdTipoDocumento == TipoDocumento
                     && x.CppNumeroDocumento == NumeroDocumento);
        }

    }
}
