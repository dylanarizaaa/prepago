using _2.TransaccionesContratosDatos.ModelosPrepago;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;

namespace _4.TransaccionesDatos.Datos.Interface
{
    public interface IRepositorio
    {
        /// <summary>
        /// Método que realiza el registro y activacion de la cuenta prepago
        /// </summary>
        /// <param name="DatosCliente">Datos base del cliente</param>
        /// <param name="DatosClientePrepago">Datos relacionados de la cuenta</param>
        /// <returns></returns>
        public void ActivarCuentaPrepago(ClientePrp DatosCliente, PrepagoClientePrp DatosClientePrepago);

        /// <summary>
        /// Método que consulta los datos de un cliente
        /// </summary>
        /// <param name="DatosCliente">Información de cliente</param>
        /// <returns>Datos del cliete</returns>
        public ClientePrp? ConsultarCliente(string? TipoDocumento, string? NumeroDocumento);

        /// <summary>
        /// Método que realiza la actualizacion de los datos del cliente de la cuenta prepago
        /// </summary>
        /// <param name="DatosCliente">Datos base del cliente</param>
        /// <param name="DatosClientePrepago">Datos relacionados de la cuenta</param>
        /// <returns></returns>
        public long ActualizarCliente(ClientePrp DatosCliente);

        /// <summary>
        /// Método que permite realizar el registro de un movimientoi
        /// </summary>
        /// <param name="DatosMovimiento">Información base del movimiento</param>
        /// <param name="DatosLogMovimiento">Información adicional para registro de log</param>
        /// <returns>Id Del movimiento</returns>
        public long IngresarMovimiento(MovimientoPrp DatosMovimiento);

        /// <summary>
        /// Método que permite realizar el registro de un movimiento a la caja de Interpay
        /// </summary>
        /// <param name="DatosMovimientoCajaInterpay">Información base del movimiento de CajaInterpay</param>
        /// <returns>Id Del movimiento de CajaInterpay</returns>
        long IngresarMovimientoCajaInterpay(MovimientoCajaInterpayPrp DatosMovimientoCajaInterpay);

        /// <summary>
        /// Método que permite realizar el registro de un movimientoi
        /// </summary>
        /// <param name="DatosMovimiento">Información base del movimiento</param>
        /// <param name="DatosMovimientoCajaInterpay">Información base del movimiento de CajaInterpay</param>
        /// <returns>Id Del movimiento</returns>
        public long IngresarMovimientoCompleto(MovimientoPrp DatosMovimiento, MovimientoCajaInterpayPrp DatosMovimientoCajaInterpay, RecargaInterPayPrp? DatosRecarga = null);

        /// <summary>
        /// método que permite consultar la información de un movimiento
        /// </summary>
        /// <param name="IdMovimiento">Id del movimiento</param>
        /// <returns>Infromación del movimiento</returns>
        public MovimientoPrp? ConsultarMovimientoPorId(long IdMovimiento);

        /// <summary>
        /// Método que permite consultar la cuenta prepago de un cliente
        /// </summary>
        /// <param name="IdTipoDocumento"></param>
        /// <param name="NumeroDocumento"></param>
        /// <param name="IdTipoPrepago">Tipo de cuenta al que se realiza movimiento</param>
        /// <returns>Información de la cuenta</returns>
        public long ConsultarIdCuentaPrepago(string? TipoDocumento, string? NumeroDocumento, short IdTipoPrepago);

        /// <summary>
        /// Método de consulta de tipo de movimientos en cache 
        /// </summary>
        /// <returns>Lista de todos los movimientos</returns>
        ICollection<TipoMovimientoPrp> ObtenertiposMovimientos();

        /// <summary>
        /// Método que permite conocer el saldo de una cuenta
        /// </summary>
        /// <param name="IdCuentaPrepago"></param>
        /// <returns>Saldo de la cuenta</returns>
        public decimal ConsultarSaldo(long IdCuentaPrepago);

        /// <summary>
        /// Método que permite conocer si el movimiento ya fue procesado
        /// </summary>
        /// <param name="idCuentaPrepago"></param>
        /// /// <param name="tipoMovimiento"></param>
        /// /// <param name="detallePagoStr"></param>
        /// <returns>IdMovimiento</returns>
        public long ConsultarMovimientoDuplicado(long idCuentaPrepago, short tipoMovimiento, string detallePagoStr);

        /// <summary>
        /// Método que realiza el ingreso de codigos otp
        /// </summary>
        /// <param name="DatosCodigoNuevos">Información del codigo otp</param>
        public void InsertarCodigoOTP(CodigoTransaccionalPrepagoPrp DatosCodigo);

        /// <summary>
        /// Método que realiza la actualización de codigos otp
        /// </summary>
        /// <param name="DatosCodigoNuevos">Información del codigo otp</param>
        public void ActualizarDatosCodigoOTP(CodigoTransaccionalPrepagoPrp DatosCodigoNuevos);

        /// <summary>
        /// Método que permite consultar la información de un cliente y sus datos de codigo otp
        /// </summary>
        /// <param name="IdTipoDocumento">Tipo identificación del cliente</param>
        /// <param name="NumeroDocumento">NUmero de identificación del cliente</param>
        /// <param name="TipoPrepago">Tipo de prepago</param>
        /// <param name="Estadoprepago">Estado de la cuenta prepago</param>
        /// <returns>Objeto con informción de la cuenta</returns>
        public DetalleCliente? ConsultarCuentaPrepago(string? IdTipoDocumento, string? NumeroDocumento, short TipoPrepago, short Estadoprepago);

        /// <summary>
        /// Método que permite realizar la consulta de parametros prepago
        /// </summary>
        /// <param name="IdParametro"></param>
        /// <returns>Objeto de parametros</returns>
        public string? ConsultaParametro(string? IdParametro);

        #region SolicitudTransferencia
        /// <summary>
        /// Método que permite realizar la solicitud de una solicitud de transferencia
        /// </summary>
        /// <param name="DatosSolicitudTransferencia"></param>
        /// <returns></returns>
        public long InsertarSolicitudTransferencia(SolicitudTransferenciaPrp DatosSolicitudTransferencia);

        /// <summary>
        /// Método que permite realizar la consulta de una solicitud de transferencia
        /// </summary>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <returns></returns>
        public SolicitudTransferenciaPrp? ConsultarSolicitudTransferencia(long IdSolicitudTransferencia);

        /// <summary>
        /// Método que permite actualizar el modelo de solciitud de transferencia
        /// </summary>
        /// <param name="DatosSolicitudTransferencia"></param>
        public long ActualizarSolicitudTransferencia(SolicitudTransferenciaPrp DatosSolicitudTransferencia);

        /// <summary>
        /// Método que permite realizar el log de integración con novasoft
        /// </summary>
        /// <param name="DatosLog"></param>
        public void InsertarLogNovasoft(LogIntegracionNovasoftPrp DatosLog);

        /// <summary>
        /// Consultar la orden de solicitud de recogida 
        /// </summary>
        /// <param name="numeroOrdenCXP"></param>
        /// <returns></returns>
        SolicitudTransferenciaPrp? ConsultarSolicitudRecogidaPorOrden(long numeroOrdenCXP , string codigoCPT);

        /// <summary>
        /// Consultar tipo de documento
        /// </summary>
        /// <param name="mppIdPrePagoCliente">Identificado unico del cliente</param>
        /// <returns></returns>
        Tuple<string, string, string>? ConsultarTipoDocumentoCliente(long mppIdPrePagoCliente);

        /// <summary>
        /// Método generico de actualización
        /// </summary>
        void SaveChanges();

        /// <summary>
        /// Método que permite obtener los datos de la tabla de parámetros
        /// </summary>
        /// <returns></returns>
        public List<ParametrosPrepagoPrp> ConsultarParametros();

        /// <summary>
        /// Método que permite consultar la cuenta bancaria de un usuario con una transferencia en proceso
        /// </summary>
        /// <param name="TipoDocumento"></param>
        /// <returns></returns>
        public SolicitudTransferenciaPrp? ConsultarCuentaBancariaEnProcesoUsuario(long IdPrepagoCliente);
        #endregion

        public ResponseInformacionGuia? ConsultarInfomacionGuia(string NumeroGuia);

        public bool ConsultarGuiaTieneAnulacion(string NumeroGuia);

        public bool ConsultarGuiaTieneDevolucionPorCambioDeEstado(string NumeroGuia);


        /// <summary>
        /// Marca el registro de un movimiento como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="ListaIdSolicitudCxP">Identificador de la solicitud de cuentas por pagar (CPX).</param>
        public void MarcarRegistroCajaBancoAuxiliar(List<string> ListaIdSolicitudCxP, ulong Estado);

        /// <summary>
        /// Marca el registro de un movimiento reverso como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="ListaIdSolicitudCxP">Identificador de la solicitud de cuentas por pagar (CPX).</param>
        public void MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(List<string> ListaIdSolicitudCxP, ulong Estado);

        public long CrearBeneficiario(BeneficiarioPrp Beneficiario);
        public BeneficiarioPrp? ConsultarBeneficiarioPorId(long IdBeneficiario);
        public BeneficiarioPrp? ConsultarBeneficiario(EnumTipoDocumento TipoDocumento, string? NumeroDocumento, EnumTipoPrepago TipoPrepago, long IdBeneficiario);
        public List<BeneficiarioPrp> ListarBeneficiarios(RequestUsuarioInterPay requestUsuarioInterPay);
        /// <summary>
        /// Método que permite consultar la información de un cliente por IUC (idBolsillo)
        /// </summary>
        /// <param name="idBolsillo">Código único de identificación de la cuenta prepago (IUC)</param>
        /// <returns>Objeto con información de la cuenta</returns>
        public DetalleCliente? ConsultarClientePorIdBolsillo(string idBolsillo);
        public BeneficiarioPrp? ConsultarBeneficiarioExistente(long IdPrepagoCliente, EnumTipoDocumento TipoDocumento, string NumeroDocumento, sbyte IdTipoCuentaBancaria, string CodigoEntidad, string NumeroCuentaBanacaria);
        public void InactivarBeneficiario(long IdBeneficiario, string UsuarioModificacion);
        public void ActualizarBeneficiario(BeneficiarioPrp beneficiario, LogBeneficiarioPrp logBeneficiario);
        public void ActualizarUltimaFechaTransferenciaBeneficiario(long IdBeneficiario);
        public PrepagoClientePrp? ConsultarClientePrepago(EnumTipoDocumento IdTipoDocumento, string? NumeroDocumento, EnumTipoPrepago TipoPrepago);
        public void IngresarNumeroAprobacion(long idMovimiento);
    }
}
