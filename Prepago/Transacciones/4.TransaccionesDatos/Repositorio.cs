using _2.TransaccionesContratosDatos.ModelosPrepago;
using _4.TransaccionesDatos.Datos.Interface;
using _6.TransaccionesTransversal.Cache;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using _6.TransaccionesTransversal.Interface;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Transactions;

namespace _4.TransaccionesDatos.Datos
{
    public class Repositorio(PrepagoContext _db, ITransferenciaCache _utilidadesCache, IUtilidades _utilidades) : IRepositorio
    {
        /// <summary>
        /// Método que realiza el registro y activacion de la cuenta prepago
        /// </summary>
        /// <param name="DatosCliente">Datos base del cliente</param>
        /// <param name="DatosClientePrepago">Datos relacionados de la cuenta</param>
        /// <returns></returns>
        public void ActivarCuentaPrepago(ClientePrp DatosCliente, PrepagoClientePrp DatosClientePrepago)
        {
            using TransactionScope transactionScope = new();
            DatosClientePrepago.PpcIdCliente = CrearCliente(DatosCliente, _utilidades.ObtenerFechaColombia());

            DatosClientePrepago.PpcIdPrepagoCliente = InsertarCuentaPrepago(DatosClientePrepago);

            PrepagoClientePrp? InfoPrepagocLiente = new();
            InsertarLogCuentaPrepago(InfoPrepagocLiente, DatosClientePrepago, DatosClientePrepago.PpcIdPrepagoCliente, _utilidades.ObtenerFechaColombia(), DatosCliente.CppUsuarioCreacion);

            CrearSaldoInicial(DatosClientePrepago.PpcIdPrepagoCliente, DatosClientePrepago.PpcIdCliente, DatosClientePrepago.PpcIdTipoPrepago);

            transactionScope.Complete();
        }

        /// <summary>
        /// Método que premite la creación de un cliente
        /// </summary>
        /// <param name="DatosCliente">Información de cliente</param>
        /// <param name="Fecha">Fecha para colombia</param>
        /// <returns>Id de registro almacenado</returns>
        private long CrearCliente(ClientePrp DatosCliente, DateTime Fecha)
        {
            ClientePrp? cliente = _db.ClientePrps
                .FirstOrDefault(x => x.CppIdTipoDocumento == DatosCliente.CppIdTipoDocumento
                && x.CppNumeroDocumento == DatosCliente.CppNumeroDocumento);

            if (cliente == null)
            {
                DatosCliente.CppFechaCreacion = Fecha;
                _db.Add(DatosCliente);
                _db.SaveChanges();
                return DatosCliente.CppIdCliente;
            }
            else
            {
                return cliente.CppIdCliente;
            }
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

        /// <summary>
        /// Método que premite la actualizacion de un cliente
        /// </summary>
        /// <param name="DatosCliente">Información de cliente</param>
        /// <param name="Fecha">Fecha para colombia</param>
        /// <returns>Id de registro almacenado</returns>
        public long ActualizarCliente(ClientePrp DatosCliente)
        {
            _db.SaveChanges();
            return DatosCliente.CppIdCliente;
        }

        /// <summary>
        /// Método que permite insertar la cuenta prepago
        /// </summary>
        /// <param name="DatosClientePrepago">Datos de la nueva cuenta</param>
        /// <returns>Id de registro almacenado</returns>
        private long InsertarCuentaPrepago(PrepagoClientePrp DatosClientePrepago)
        {
            _db.Add(DatosClientePrepago);
            _db.SaveChanges();

            return DatosClientePrepago.PpcIdPrepagoCliente;
        }

        /// <summary>
        /// Método que permite insertar el saldo de la cuenta prepago al momento de su creación, este inicia en 0 por regla de negocio
        /// </summary>
        /// <param name="idPrepagoCliente">Id de la cuenta</param>
        /// <param name="idCliente">Id del cliente</param>
        /// <param name="idTipoPrepago">Id tipo prepago</param>
        private void CrearSaldoInicial(long idPrepagoCliente, long idCliente, short idTipoPrepago)
        {
            SaldoClientePrp SaldoInicial = new()
            {
                ScIdPrepagoCliente = idPrepagoCliente,
                ScIdCliente = idCliente,
                ScIdTipoPrepago = idTipoPrepago,
                ScSaldo = 0
            };

            _db.SaldoClientePrps.Add(SaldoInicial);
            _db.SaveChanges();
        }

        /// <summary>
        /// Método que permite la creación del log de Cuenta Prepago
        /// </summary>
        /// <param name="DatosClientePrepago">Información nueva de la cuenta prepago</param>
        /// <param name="IdPrepagoCliente">Id de la cuenta prepago nueva o modificada</param>
        /// <param name="Fecha">Fecha para colombia</param>
        /// <param name="Usuario">Usuario que realiza la acción para cuenta prepago</param>
        private void InsertarLogCuentaPrepago(PrepagoClientePrp? DatosClientePrepagoAnterior, PrepagoClientePrp DatosClientePrepagoNuevo, long IdPrepagoCliente, DateTime Fecha, string Usuario)
        {
            LogPrepagoClientePrp LogCuentaPrepago = new()
            {
                LppcIdPrepagoCliente = IdPrepagoCliente,
                LppcIdTipoPrepagoValorOriginal = DatosClientePrepagoAnterior?.PpcIdTipoPrepago,
                LppcIdTipoPrepagoValorNuevo = DatosClientePrepagoNuevo.PpcIdTipoPrepago,
                LppcIdEstadoPrepagoValorOriginal = DatosClientePrepagoAnterior?.PpcIdEstadoPrepago,
                LppcIdEstadoPrepagoValorNuevo = DatosClientePrepagoNuevo.PpcIdTipoPrepago,
                LppcFecha = Fecha,
                LppcUsuarioRegistro = Usuario
            };

            _db.Add(LogCuentaPrepago);
            _db.SaveChanges();
        }

        /// <summary>
        /// Método que permite realizar el registro de un movimientoi
        /// </summary>
        /// <param name="DatosMovimiento">Información base del movimiento</param>
        /// <returns>Id Del movimiento</returns>
        public long IngresarMovimiento(MovimientoPrp DatosMovimiento)
        {   
            _db.Add(DatosMovimiento);
            _db.SaveChanges();
            return DatosMovimiento.MppIdMovimiento;
        }

        /// <summary>
        /// Método que permite realizar el registro de un movimiento a la caja de Interpay
        /// </summary>
        /// <param name="DatosMovimientoCajaInterpay">Información base del movimiento de CajaInterpay</param>
        /// <returns>Id Del movimiento de CajaInterpay</returns>
        public long IngresarMovimientoCajaInterpay(MovimientoCajaInterpayPrp DatosMovimientoCajaInterpay)
        {
            _db.Add(DatosMovimientoCajaInterpay);
            _db.SaveChanges();
            return DatosMovimientoCajaInterpay.MciIdMovimiento;
        }

        /// <summary>
        /// Método que permite realizar el registro de un movimiento en la tabla de movimiento y Caja Interpay
        /// </summary>
        /// <param name="DatosMovimiento">Información base del movimiento</param>
        /// <param name="DatosMovimientoCajaInterpay">Información base del movimiento de CajaInterpay</param>
        /// <returns>Id Del movimiento</returns>
        public long IngresarMovimientoCompleto(MovimientoPrp DatosMovimiento, MovimientoCajaInterpayPrp DatosMovimientoCajaInterpay, RecargaInterPayPrp? DatosRecarga = null)
        {
            using TransactionScope TransScope = new();

            long IdMovimiento = IngresarMovimiento(DatosMovimiento);
            DatosMovimientoCajaInterpay.MciIdMovimiento = IdMovimiento;
            IngresarMovimientoCajaInterpay(DatosMovimientoCajaInterpay);
            
            if (DatosRecarga != null)
            {
                DatosRecarga.RipIdMovimiento = IdMovimiento;
                _db.RecargaInterPayPrps.Add(DatosRecarga);
                _db.SaveChanges();
            }

            _db.SaldoClientePrps
                .Where(s => s.ScIdPrepagoCliente == DatosMovimiento.MppIdPrePagoCliente)
                .ExecuteUpdate(s => s.SetProperty(
                    x => x.ScSaldo,
                    x => x.ScSaldo + DatosMovimiento.MppValor));

            TransScope.Complete();
            return IdMovimiento;
        }

        /// <summary>
        /// método que permite consultar la información de un movimiento
        /// </summary>
        /// <param name="IdMovimiento">Id del movimiento</param>
        /// <returns>Infromación del movimiento</returns>
        public MovimientoPrp? ConsultarMovimientoPorId(long IdMovimiento)
        {
            return _db.MovimientoPrps.FirstOrDefault(x => x.MppIdMovimiento == IdMovimiento);
        }

        /// <summary>
        /// Método que permite consultar la cuenta prepago de un cliente
        /// </summary>
        /// <param name="IdTipoDocumento"></param>
        /// <param name="NumeroDocumento"></param>
        /// <param name="IdTipoPrepago">Tipo de cuenta al que se realiza movimiento</param>
        /// <returns>Información de la cuenta</returns>
        public long ConsultarIdCuentaPrepago(string? TipoDocumento, string? NumeroDocumento, short IdTipoPrepago)
        {
            long IdCuentaPrepago = _db.DetalleClientes
                .Where(x => x.IdTipoPrepago == IdTipoPrepago
                && x.NumeroDocumento == NumeroDocumento
                && x.TipoDocumento == TipoDocumento)
                .Select(x => x.IdPrePagoCliente).FirstOrDefault();

            return IdCuentaPrepago;
        }

        /// <summary>
        /// Método de consulta de tipo de movimientos en cache 
        /// </summary>
        /// <returns>Lista de todos los movimientos</returns>
        public ICollection<TipoMovimientoPrp> ObtenertiposMovimientos()
        {
            ICollection<TipoMovimientoPrp>? tipoMovimientos = _utilidadesCache.GetCache<List<TipoMovimientoPrp>>(nameof(TipoMovimientoPrp));
            if (tipoMovimientos == null)
            {
                tipoMovimientos = [.. _db.TipoMovimientoPrps.Include(x => x.TmppIdTipoMovimientoContableNavigation)];
                _utilidadesCache.SetCache(nameof(TipoMovimientoPrp), tipoMovimientos, null);
            }
            return tipoMovimientos;
        }

        /// <summary>
        /// Método que permite conocer el saldo de una cuenta
        /// </summary>
        /// <param name="IdCuentaPrepago"></param>
        /// <returns>Saldo de la cuenta</returns>
        public decimal ConsultarSaldo(long IdCuentaPrepago)
        {
            decimal Saldo = _db.SaldoClientePrps
                            .Where(x => x.ScIdPrepagoCliente == IdCuentaPrepago)
                            .Select(x => x.ScSaldo)
                            .FirstOrDefault();
            return Saldo;
        }

        public long ConsultarMovimientoDuplicado(long idCuentaPrepago, short tipoMovimiento, string detallePagoStr)
        {
            return _db.MovimientoPrps
                .AsNoTracking()
                .Where(x => x.MppIdPrePagoCliente == idCuentaPrepago
                         && x.MppIdTipoMovimiento == tipoMovimiento
                         && x.MppDetallePago == detallePagoStr)
                .Select(x => x.MppIdMovimiento)
                .FirstOrDefault();
        }

        #region Seguridad codigos OTP

        /// <summary>
        /// Método que realiza el ingreso de codigos otp
        /// </summary>
        /// <param name="DatosCodigoNuevos">Información del codigo otp</param>
        public void InsertarCodigoOTP(CodigoTransaccionalPrepagoPrp DatosCodigo)
        {
            _db.Add(DatosCodigo);
            _db.SaveChanges();
        }

        /// <summary>
        /// Método que realiza la actualización de codigos otp
        /// </summary>
        /// <param name="DatosCodigoNuevos">Información del codigo otp</param>
        public void ActualizarDatosCodigoOTP(CodigoTransaccionalPrepagoPrp DatosCodigoNuevos)
        {
            CodigoTransaccionalPrepagoPrp? DatosCodigo = _db.CodigoTransaccionalPrepagoPrps.FirstOrDefault(x => x.CtpIdPrePagoCliente == DatosCodigoNuevos.CtpIdPrePagoCliente);
            if (DatosCodigo != null)
            {
                DatosCodigo.CtpCodigoConfirmacionTransaccional = DatosCodigoNuevos.CtpCodigoConfirmacionTransaccional;
                DatosCodigo.CtpCodigoConfirmacionValidado = DatosCodigoNuevos.CtpCodigoConfirmacionValidado;
                DatosCodigo.CtpFechaGeneracionCodigoTransaccional = DatosCodigoNuevos.CtpFechaGeneracionCodigoTransaccional;
                DatosCodigo.CtpEnviosCodigosTransaccionalesBloqueado = DatosCodigoNuevos.CtpEnviosCodigosTransaccionalesBloqueado;
                DatosCodigo.CtpIntentosFallidosCodigoTransaccional = DatosCodigoNuevos.CtpIntentosFallidosCodigoTransaccional;
                DatosCodigo.CtpCantidadCodigosTransaccionalesEnviados = DatosCodigoNuevos.CtpCantidadCodigosTransaccionalesEnviados;
                DatosCodigo.CtpUsuarioCreacion = DatosCodigoNuevos.CtpUsuarioCreacion;
                DatosCodigo.CtpIdAplicacion = DatosCodigoNuevos.CtpIdAplicacion;
                _db.SaveChanges();
            }
        }

        /// <summary>
        /// Método que permite consultar la información de un cliente y sus datos de codigo otp
        /// </summary>
        /// <param name="IdTipoDocumento">Tipo identificación del cliente</param>
        /// <param name="NumeroDocumento">NUmero de identificación del cliente</param>
        /// <param name="TipoPrepago">Tipo de prepago</param>
        /// <param name="Estadoprepago">Estado de la cuenta prepago</param>
        /// <returns>Objeto con informción de la cuenta</returns>
        public DetalleCliente? ConsultarCuentaPrepago(string? IdTipoDocumento, string? NumeroDocumento, short TipoPrepago, short Estadoprepago)
        {
            DetalleCliente? resultado = _db.DetalleClientes
                            .Where(x => x.IdTipoPrepago == TipoPrepago
                            && x.TipoDocumento == IdTipoDocumento
                            && x.NumeroDocumento == NumeroDocumento
                            && x.EstadoPrepago == Estadoprepago)
                            .FirstOrDefault();
            return resultado;
        }

        public ResponseInformacionGuia? ConsultarInfomacionGuia(string NumeroGuia)
        {
            ResponseInformacionGuia? responseInformacionGuia;

            if (string.IsNullOrWhiteSpace(NumeroGuia))
                return null;

            MovimientoPrp? movimiento = _db.MovimientoPrps.Include(x => x.MppIdPrePagoClienteNavigation).ThenInclude(x => x.PpcIdClienteNavigation)
                .OrderByDescending(x => x.MppIdMovimiento)
                .FirstOrDefault(x => !string.IsNullOrEmpty(x.MppDetallePago) && x.MppDetallePago.Contains(NumeroGuia)
                && (x.MppIdTipoMovimiento == (short)EnumTipoMovimiento.PagoGuiaAPP
                || x.MppIdTipoMovimiento == (short)EnumTipoMovimiento.PagoGuiaPOS));

            if (movimiento?.MppDetallePago == null)
                return null;

            var listaDetallesPago = JsonConvert.DeserializeObject<List<DetallePago>>(movimiento.MppDetallePago);
            if (listaDetallesPago == null || listaDetallesPago.Count == 0)
                return null;

            var detallePago = listaDetallesPago.FirstOrDefault(x => x.T == NumeroGuia);
            if (detallePago == null || string.IsNullOrWhiteSpace(detallePago.V))
                return null;

            responseInformacionGuia = new()
            {
                Guia = NumeroGuia,
                Valor = decimal.TryParse(detallePago.V, out var valorGuia) ? valorGuia : 0,
                NumeroDocumento = movimiento.MppIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppNumeroDocumento,
                TipoDocumento = movimiento.MppIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppIdTipoDocumento,
                TipoPrepago = movimiento.MppIdPrePagoClienteNavigation.PpcIdTipoPrepago,
                IdPrepagoCliente = movimiento.MppIdPrePagoCliente
            };

            return responseInformacionGuia;
        }

        public bool ConsultarGuiaTieneAnulacion(string NumeroGuia)
        {
            MovimientoPrp? movimientoAnulacion = _db.MovimientoPrps
                .OrderByDescending(x => x.MppIdMovimiento)
                .FirstOrDefault(x => !string.IsNullOrEmpty(x.MppDetallePago) && x.MppDetallePago.Contains(NumeroGuia)
                && (x.MppIdTipoMovimiento == (short)EnumTipoMovimiento.DevolucionGuiaAnulada));

            return movimientoAnulacion != null;
        }

        public bool ConsultarGuiaTieneDevolucionPorCambioDeEstado(string NumeroGuia)
        {
            MovimientoPrp? movimientoDevolucion = _db.MovimientoPrps
                .OrderByDescending(x => x.MppIdMovimiento)
                .FirstOrDefault(x => !string.IsNullOrEmpty(x.MppDetallePago) && x.MppDetallePago.Contains(NumeroGuia)
                && (x.MppIdTipoMovimiento == (short)EnumTipoMovimiento.DescuentoPorCambioEstado));

            return movimientoDevolucion != null;
        }
        #endregion

        #region Códigos QR

        #endregion

        /// <summary>
        /// Método que permite realizar la consulta de parametros prepago
        /// </summary>
        /// <param name="IdParametro"></param>
        /// <returns>Objeto de parametros</returns>
        public string? ConsultaParametro(string? IdParametro)
        {
            return _db.ParametrosPrepagoPrps.FirstOrDefault(x => x.PprIdParametro == IdParametro)?.PprValorParametro;
        }

        #region SolicitudTransferencia
        /// <summary>
        /// Método que permite realizar la solicitud de una solicitud de transferencia
        /// </summary>
        /// <param name="DatosSolicitudTransferencia"></param>
        /// <returns></returns>
        public long InsertarSolicitudTransferencia(SolicitudTransferenciaPrp DatosSolicitudTransferencia)
        {
            _db.Add(DatosSolicitudTransferencia);
            _db.SaveChanges();
            return DatosSolicitudTransferencia.StpIdSolicitudTransferencia;
        }

        /// <summary>
        /// Método que permite realizar la consulta de una solicitud de transferencia
        /// </summary>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <returns></returns>
        public SolicitudTransferenciaPrp? ConsultarSolicitudTransferencia(long IdSolicitudTransferencia)
        {
            return _db.SolicitudTransferenciaPrps.FirstOrDefault(x => x.StpIdSolicitudTransferencia == IdSolicitudTransferencia);
        }

        /// <summary>
        /// Método que permite actualizar el modelo de solciitud de transferencia
        /// </summary>
        /// <param name="DatosSolicitudTransferencia"></param>
        public long ActualizarSolicitudTransferencia(SolicitudTransferenciaPrp DatosSolicitudTransferencia)
        {
            _db.SaveChanges();
            return DatosSolicitudTransferencia.StpIdSolicitudTransferencia;
        }

        /// <summary>
        /// Método que permite realizar el log de integración con novasoft
        /// </summary>
        /// <param name="DatosLog"></param>
        public void InsertarLogNovasoft(LogIntegracionNovasoftPrp DatosLog)
        {
            _db.Add(DatosLog);
            _db.SaveChanges();
        }

        /// <summary>
        /// Consultar la orden de solicitud de recogida 
        /// </summary>
        /// <param name="numeroOrdenCXP"></param>
        /// <returns></returns>
        public SolicitudTransferenciaPrp? ConsultarSolicitudRecogidaPorOrden(long numeroOrdenCXP, string codigoCPT)
        {
            return _db.SolicitudTransferenciaPrps.FirstOrDefault(x => x.StpIdSolicitudCpx == codigoCPT && x.StpIdSolicitudTransferencia == numeroOrdenCXP);
        }

        /// <summary>
        /// Consultar tipo de documento
        /// </summary>
        /// <param name="mppIdPrePagoCliente">Identificado unico del cliente</param>
        /// <returns></returns>
        public Tuple<string, string, string>? ConsultarTipoDocumentoCliente(long mppIdPrePagoCliente)
        {
            Tuple<string, string, string>? result = _db.PrepagoClientePrps
           .Include(x => x.PpcIdClienteNavigation)
               .Where(x => x.PpcIdClienteNavigation.CppIdCliente == x.PpcIdCliente && x.PpcIdPrepagoCliente == mppIdPrePagoCliente && x.PpcIdTipoPrepago == (short)EnumTipoPrepago.PortalClientes)
               .Select(x => Tuple.Create(x.PpcIuc, x.PpcIdClienteNavigation.CppNumeroDocumento, x.PpcIdClienteNavigation.CppIdTipoDocumento)).FirstOrDefault();
            return result;
        }

        /// <summary>
        /// Método generico de actualización
        /// </summary>
        public void SaveChanges()
        {
            _db.SaveChanges();
        }

        /// <summary>
        /// Método que permite obtener los datos de la tabla de parámetros
        /// </summary>
        /// <returns></returns>
        public List<ParametrosPrepagoPrp> ConsultarParametros()
        {
            return [.. _db.ParametrosPrepagoPrps];
        }


        /// <summary>
        /// Método que permite obtener los datos de la tabla de parámetros
        /// </summary>
        /// <returns></returns>
        public SolicitudTransferenciaPrp ConsultarCuentaBancariaEnProcesoUsuario(long IdPrepagoCliente)
        {
            return _db.SolicitudTransferenciaPrps
                .Where(x => x.StpIdPrePagoCliente == IdPrepagoCliente
                    && x.StpIdEstadoMovimiento == (int)EnumEstadoMovimiento.EnProceso
                    && x.StpIdEstadoMovimiento == (int)EnumEstadoMovimiento.EnProceso
                    && x.StpIdMovimiento > 0
                )
                .FirstOrDefault();
        }


        /// <summary>
        /// Marca el registro de un movimiento como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="ListaIdSolicitudCxP">Identificador de la solicitud de cuentas por pagar (CPX).</param>
        public void MarcarRegistroCajaBancoAuxiliar(List<string> ListaIdSolicitudCxP, ulong Estado)
        {
            List<MovimientoPrp> LstMovimientos = [.. (from st in _db.SolicitudTransferenciaPrps
                              where ListaIdSolicitudCxP.Contains(st.StpIdSolicitudCpx ?? string.Empty)
                              join mv in _db.MovimientoPrps on st.StpIdMovimiento equals mv.MppIdMovimiento
                              select mv)];

            if (LstMovimientos != null && LstMovimientos.Count != 0)
            {
                foreach (var item in LstMovimientos)
                {
                    item.MppReportadoAcajaBanco = Estado;
                }
                _db.SaveChanges();
            }
        }

        /// <summary>
        /// Marca el registro de un movimiento como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="ListaIdSolicitudCxP">Identificador de la solicitud de cuentas por pagar (CPX).</param>
        public void MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(List<string> ListaIdSolicitudCxP, ulong Estado)
        {
            List<MovimientoPrp> LstMovimientos = [.. (from st in _db.SolicitudTransferenciaPrps
                              where ListaIdSolicitudCxP.Contains(st.StpIdSolicitudCpx ?? string.Empty)
                              join mv in _db.MovimientoPrps on st.StpIdMovimiento equals mv.MppIdMovimientoReverso
                              select mv)];

            if (LstMovimientos != null && LstMovimientos.Count != 0)
            {
                foreach (var item in LstMovimientos)
                {
                    item.MppReportadoAcajaBanco = Estado;
                }
                _db.SaveChanges();
            }
        }

        public long CrearBeneficiario(BeneficiarioPrp Beneficiario)
        {
            _db.BeneficiarioPrps.Add(Beneficiario);
            _db.SaveChanges();
            return Beneficiario.BppIdBeneficiario;
        }

        public BeneficiarioPrp? ConsultarBeneficiario(EnumTipoDocumento TipoDocumento, string? NumeroDocumento, EnumTipoPrepago TipoPrepago, long IdBeneficiario)
        {
            return _db.BeneficiarioPrps
                .Include(b => b.PpcIdPrepagoClienteNavigation)
                .ThenInclude(x => x.PpcIdClienteNavigation)
                .Include(x => x.BppCodigoEntidadNavigation)
                .Include(x => x.IdTipoCuentaBancariaNavigation)
                .FirstOrDefault(b => b.PpcIdPrepagoClienteNavigation.PpcIdClienteNavigation.CppIdTipoDocumento == TipoDocumento.ToString()
                && b.PpcIdPrepagoClienteNavigation.PpcIdClienteNavigation.CppNumeroDocumento == NumeroDocumento
                && b.PpcIdPrepagoClienteNavigation.PpcIdTipoPrepago == (short)TipoPrepago
                && b.BppIdBeneficiario == IdBeneficiario);
        }

        public BeneficiarioPrp? ConsultarBeneficiarioPorId(long IdBeneficiario)
        {
            return _db.BeneficiarioPrps
                .Include(x => x.BppCodigoEntidadNavigation)
                .Include(x=>x.IdTipoCuentaBancariaNavigation)
                .FirstOrDefault(b => b.BppIdBeneficiario == IdBeneficiario);
        }
        /// <summary>
        /// Este metodo permite consultar un beneficiario con los mismos datos para evitar duplicados
        /// </summary>
        /// <param name="IdPrepagoCliente"></param>
        /// <param name="TipoDocumento"></param>
        /// <param name="NumeroDocumento"></param>
        /// <param name="CodigoEntidad"></param>
        /// <returns></returns>
        public BeneficiarioPrp? ConsultarBeneficiarioExistente(long IdPrepagoCliente, EnumTipoDocumento TipoDocumento, string NumeroDocumento, sbyte IdTipoCuentaBancaria, string CodigoEntidad, string NumeroCuentaBanacaria)
        {
            return _db.BeneficiarioPrps.FirstOrDefault(beneficiario =>
                beneficiario.PpcIdPrepagoCliente == IdPrepagoCliente &&
                beneficiario.TdppIdTipoDocumento == TipoDocumento.ToString() &&
                beneficiario.BppNumeroDocumento == NumeroDocumento &&
                beneficiario.BppCodigoEntidad == CodigoEntidad.ToString() &&
                beneficiario.IdTipoCuentaBancaria == IdTipoCuentaBancaria &&
                beneficiario.BppNumeroCuentaBancaria == NumeroCuentaBanacaria &&
                beneficiario.BppEstado == 1
            );
        }

        public List<BeneficiarioPrp> ListarBeneficiarios(RequestUsuarioInterPay requestUsuarioInterPay)
        {
            return [.. _db.BeneficiarioPrps
                .Include(b => b.PpcIdPrepagoClienteNavigation)
                .ThenInclude(x=>x.PpcIdClienteNavigation)
                .Include(b => b.BppCodigoEntidadNavigation)
                .Include(b => b.IdTipoCuentaBancariaNavigation)
                .Where(b => b.PpcIdPrepagoClienteNavigation.PpcIdClienteNavigation.CppIdTipoDocumento == requestUsuarioInterPay.TipoDocumento.ToString()
                && b.PpcIdPrepagoClienteNavigation.PpcIdClienteNavigation.CppNumeroDocumento == requestUsuarioInterPay.NumeroDocumento
                && b.PpcIdPrepagoClienteNavigation.PpcIdTipoPrepago ==  (short)requestUsuarioInterPay.TipoPrepago
                && b.BppEstado == 1)
                .OrderByDescending(b => b.BppFechaUltimaTransferencia)
                .ThenByDescending(b => b.BppFechaCreacion)];
        }

        public void InactivarBeneficiario(long IdBeneficiario, string UsuarioModificacion)
        {
            _db.BeneficiarioPrps
                .Where(x => x.BppIdBeneficiario == IdBeneficiario)
                .ExecuteUpdate(updates => updates
                    .SetProperty(ben => ben.BppEstado, 0)
                    .SetProperty(ben => ben.BppFechaModificacion, DateTime.Now)
                    .SetProperty(ben => ben.BppUsuarioModificacion, UsuarioModificacion)
                );
            _db.SaveChanges();
        }

        public void ActualizarBeneficiario(BeneficiarioPrp beneficiario, LogBeneficiarioPrp logBeneficiario)
        {
            _db.BeneficiarioPrps.Update(beneficiario);
            _db.LogBeneficiarioPrps.Add(logBeneficiario);
            _db.SaveChanges();
        }
    
        
        public void ActualizarUltimaFechaTransferenciaBeneficiario(long idBeneficiario)
        {
            _db.BeneficiarioPrps
                .Where(x => x.BppIdBeneficiario == idBeneficiario)
                .ExecuteUpdate(updates => updates
                    .SetProperty(ben => ben.BppFechaUltimaTransferencia, DateTime.Now)
                );
            _db.SaveChanges();
        }        

        public PrepagoClientePrp? ConsultarClientePrepago(EnumTipoDocumento IdTipoDocumento, string? NumeroDocumento, EnumTipoPrepago TipoPrepago)
        {
            PrepagoClientePrp? resultado = _db.PrepagoClientePrps
                 .Include(x => x.PpcIdClienteNavigation)
                 .Where(x => x.PpcIdTipoPrepago == (short)TipoPrepago
                  && x.PpcIdClienteNavigation.CppIdTipoDocumento == IdTipoDocumento.ToString()
                  && x.PpcIdClienteNavigation.CppNumeroDocumento == NumeroDocumento
                  && x.PpcIdEstadoPrepago == 1)
                 .FirstOrDefault();
            return resultado;
        }

        #endregion

        #region TransferenciaEntreInterPay
        public DetalleCliente? ConsultarClientePorIdBolsillo(string idBolsillo)
        {
            PrepagoClientePrp? prepagoCliente = _db.PrepagoClientePrps
                    .Where(x => x.PpcIuc == idBolsillo
                             && x.PpcIdEstadoPrepago == (short)EnumEstadoPrepago.Activo)
                    .FirstOrDefault();

            if (prepagoCliente == null)
            {
                return null;
            }
            DetalleCliente? resultado = _db.DetalleClientes
                            .Where(x => x.IdPrePagoCliente == prepagoCliente.PpcIdPrepagoCliente)
                            .FirstOrDefault();
            return resultado;
        }
        public void IngresarNumeroAprobacion(long idMovimiento) 
        {
            MovimientoPrp? movimientoOrigenCreado = ConsultarMovimientoPorId(idMovimiento);
            if (movimientoOrigenCreado != null)
            {
                movimientoOrigenCreado.MppNumeroAprobacion = idMovimiento.ToString();
                SaveChanges();
            }
        }
        #endregion
    }
}
