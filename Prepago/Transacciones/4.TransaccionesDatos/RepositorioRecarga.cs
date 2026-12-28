using _2.TransaccionesContratosDatos.ModelosPrepago;
using _4.TransaccionesDatos.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace _4.TransaccionesDatos
{
    public class RepositorioRecarga(PrepagoContext _db) : IRepositorioRecarga
    {
        #region CodigoQR
        /// <summary>
        /// Método que realiza el registro de solicitudes de recarga por código Qr
        /// </summary>
        /// <param name="DatosCodigoQR">Información de la solicitud de recarga</param>
        public void InsertarRegistroCodigoQR(RecargaCodigoQrPrp DatosCodigoQR)
        {
            _db.Add(DatosCodigoQR);
            _db.SaveChanges();
        }

        /// <summary>
        /// Método que realiza la actualización de una solicitud de recarga por código Qr
        /// </summary>
        /// <param name="DatosCodigoQR">Información de la solicitud de recarga</param>
        public void ActualizarRegistroCodigoQR(RecargaCodigoQrPrp DatosCodigoQR)
        {
            RecargaCodigoQrPrp? DatosRegistroRecarga = _db.RecargaCodigoQrPrps.FirstOrDefault(x => x.RcpIdRecargaCodigoQr == DatosCodigoQR.RcpIdRecargaCodigoQr);
            if (DatosRegistroRecarga != null)
            {
                DatosRegistroRecarga.RcpEstado = DatosCodigoQR.RcpEstado;
                _db.SaveChanges();
            }
        }

        /// <summary>
        /// Método que realiza la consulta de un registro de recarga por código Qr
        /// </summary>
        /// <param name="DatosCodigoQR">Datos de consulta</param>
        /// <returns></returns>
        public RecargaCodigoQrPrp? ConsultaRegistroCodigoQR(RequestConsultaCodigoQR DatosCodigoQR)
        {
            return _db.RecargaCodigoQrPrps
                .Include(x => x.RcpIdPrePagoClienteNavigation)
                .ThenInclude(x => x.PpcIdClienteNavigation)
                .FirstOrDefault(x => x.RcpIdGeneracionCodigosQr == DatosCodigoQR.IdGeneracionCodigoQR
                && x.RcpIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppNumeroDocumento == DatosCodigoQR.NumeroDocumento
                && x.RcpIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppIdTipoDocumento == DatosCodigoQR.TipoDocumento.ToString()
                );
        }

        #endregion

        #region Nequi
        public async Task<RecargaInterPayPrp?> ConsultarIdRecargaAsync(long idRecarga)
        {
            return await _db.RecargaInterPayPrps
            .Include(recarga => recarga.RipIdPrePagoClienteNavigation)
            .ThenInclude(prepagoCliente => prepagoCliente.PpcIdClienteNavigation)
            .FirstOrDefaultAsync(recarga => recarga.RipIdRecargaMedioDePago == idRecarga);
        }

        public async Task ProcesarActualizacionCompleta(RecargaInterPayPrp recarga, short nuevoEstado, RequestNotificacionTransaccionMediosDePago notificacion, decimal valorInreso, decimal valorEgreso, short? tiposPayzen, DateTime fechaTransaccion)
        {
            using TransactionScope transaccion = new(TransactionScopeAsyncFlowOption.Enabled);
            await ActualizarDatosRecargaInter(recarga.RipIdRecargaInterPay, nuevoEstado, tiposPayzen, esRechazado: false);
            await ActualizarDatosMovimiento(recarga.RipIdMovimiento, fechaTransaccion, notificacion.NumeroAprobacion, recarga.RipValor, tiposPayzen);
            await ActualizarValoresMovimientoCaja(recarga.RipIdMovimiento, valorInreso, valorEgreso, tiposPayzen);

            await _db.SaveChangesAsync();

            await ActualizarSaldo(recarga.RipIdPrePagoCliente, recarga.RipValor);

            transaccion.Complete();
        }

        public async Task ActualizarDatosRecargaInter(long idRecargaInterPay, short nuevoEstado, short? tiposPayzen, bool esRechazado = true)
        {
            RecargaInterPayPrp? recarga = await _db.RecargaInterPayPrps.FindAsync(idRecargaInterPay);

            if (recarga != null)
            {
                recarga.RipIdEstado = nuevoEstado;
                recarga.RipIdTipoMovimiento = tiposPayzen ?? recarga.RipIdTipoMovimiento;
                if (esRechazado)
                {
                    await _db.SaveChangesAsync();
                }
            }
        }

        private async Task ActualizarDatosMovimiento(long idMovimiento, DateTime fechaTransaccion, string? numeroAprobacion, decimal valor, short? tiposPayzen)
        {
            MovimientoPrp? movimiento = await _db.MovimientoPrps.FirstOrDefaultAsync(m => m.MppIdMovimiento == idMovimiento);
            if (movimiento != null)
            {
                movimiento.MppFecha = fechaTransaccion;
                movimiento.MppNumeroAprobacion = numeroAprobacion;
                movimiento.MppValor = valor;
                movimiento.MppIdTipoMovimiento = tiposPayzen ?? movimiento.MppIdTipoMovimiento;
            }
        }

        private async Task ActualizarValoresMovimientoCaja(long idMovimiento, decimal valorIngreso, decimal valorEgreso, short? tiposPayzen)
        {
            MovimientoCajaInterpayPrp? movimientoCaja = await _db.MovimientoCajaInterpayPrps.FirstOrDefaultAsync(mci => mci.MciIdMovimiento == idMovimiento);

            if (movimientoCaja != null)
            {
                movimientoCaja.MciValorIngreso = valorIngreso;
                movimientoCaja.MciValorEgreso = valorEgreso;
                movimientoCaja.MciIdTipoMovimiento = tiposPayzen ?? movimientoCaja.MciIdTipoMovimiento;
            }
        }

        private async Task ActualizarSaldo(long idPrepagoCliente, decimal valorRecarga)
        {
            await _db.SaldoClientePrps
                .Where(s => s.ScIdPrepagoCliente == idPrepagoCliente)
                .ExecuteUpdateAsync(s => s.SetProperty(
                    x => x.ScSaldo,
                    x => x.ScSaldo + valorRecarga));
        }

        public async Task<ResponseConsultaEstadoRecarga?> ConsultaEstadoRecarga(RequestConsultaEstadoRecarga DataConsulta)
        {
            ResponseConsultaEstadoRecarga? DatosRespuesta = await _db.RecargaInterPayPrps
                .Include(x => x.RipIdPrePagoClienteNavigation)
                .ThenInclude(x => x.PpcIdClienteNavigation)
                .Where(x => x.RipIdMovimiento == DataConsulta.IdMovimiento
                && x.RipIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppIdTipoDocumento == DataConsulta.TipoDocumento.ToString()
                && x.RipIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppNumeroDocumento == DataConsulta.NumeroDocumento
                && x.RipIdPrePagoClienteNavigation.PpcIdTipoPrepago == (short)DataConsulta.TipoPrepago
                )
                .Select(x => new ResponseConsultaEstadoRecarga()
                {
                    IdMovimiento = x.RipIdMovimiento,
                    EstadoRecarga = (EnumEstadoMovimiento)x.RipIdEstado
                }).FirstOrDefaultAsync();

            return DatosRespuesta;
        }
        #endregion

        public async Task InsertarLogMediosDePago(LogMediosDePagoPrp DatosLog)
        {
            await _db.AddAsync(DatosLog);
            await _db.SaveChangesAsync();
        }

        /// Método que permite consultar la cuenta prepago de un cliente
        public string? ConsultarIuc(string? TipoDocumento, string? NumeroDocumento, short IdTipoPrepago)
        {
            string? IUCCuentaPrepago = _db.PrepagoClientePrps
                .Include(x => x.PpcIdClienteNavigation)
                .FirstOrDefault(x => x.PpcIdClienteNavigation.CppIdTipoDocumento == TipoDocumento
                && x.PpcIdClienteNavigation.CppNumeroDocumento == NumeroDocumento
                && x.PpcIdTipoPrepago == IdTipoPrepago)?.PpcIuc;

            return IUCCuentaPrepago;
        }
    }
}
