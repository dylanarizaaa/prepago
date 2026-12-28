using _2.TransaccionesContratosDatos.ModelosPrepago;
using _6.TransaccionesTransversal.Entidades;

namespace _3.TransaccionesNegocio.Negocio.Interface
{
    public interface INegocio
    {
        /// <summary>
        /// Método que realiza el registro y activacion de la cuenta prepago
        /// </summary>
        /// <param name="DatosClientePrepago">Datos relacionados de la cuenta</param>
        /// <returns></returns>
        public RespuestaGeneral<string> ActivarCuentaPrepago(RequestClientePrepago DatosClientePrepago);

        /// <summary>
        /// Método que realiza la actualizacion de la cuenta prepago
        /// </summary>
        /// <param name="DatosClientePrepago">Datos relacionados de la cuenta</param>
        /// <returns></returns>
        public RespuestaGeneral<string> ActualizarClientePrepago(RequestClientePrepago DatosClientePrepago);

        /// <summary>
        /// Método que permite realizar el registro de un movimientoi
        /// </summary>
        /// <param name="DatosMovimiento">Información base del movimiento</param>
        /// <returns>Id Del movimiento</returns>
        public RespuestaGeneral<long> GenerarMovimiento(RequestMovimiento DatosMovimiento, RecargaInterPayPrp? DatosRecarga = null );

        /// <summary>
        /// Método que permite validar si se puede realizar la generación de un movimiento
        /// También permite la validación de un código otp
        /// </summary>
        /// <param name="DatosPagoPrepago">Datos para generar codigo otp y envio de mensajes</param>
        /// <returns></returns>
        public RespuestaGeneral<ResponsePagarPrepago> ValidarGenerarMovimiento(RequestPagarPrepago DatosPagoPrepago);

        /// <summary>
        /// Métrodo que permite realizar las validaciones para la generación de un codigo otp
        /// </summary>
        /// <param name="DatosMovimiento">Datos para generar codigo otp y envio de mensajes</param>
        /// <returns></returns>
        public RespuestaGeneral<ResponseEnvioMensajeTransaccional> GenerarMensajeOTP(RequestEnvioMensajeTransaccional DatosEnvio);

        /// <summary>
        /// Método que mapea el objeto RequestMovimiento
        /// </summary>
        /// <param name="Datos">Método con información del moviminetot</param>
        /// <returns></returns>
        public RequestMovimiento MapearObjetoRequestMovimiento(RequestSolicitarTransaccion Datos);

        /// <summary>
        /// Método que permite realizar la anulación de un pago de guía
        /// </summary>
        /// <param name="DatosAnulacion">Objeto de datos con información de la guia</param>
        /// <returns>Reespuesta de la transacción con número de movimiento</returns>
        public RespuestaGeneral<ResponseAnulacion> GenerarAnulacionGuia(RequestAnulacion DatosAnulacion);

        public RespuestaGeneral<ResponseDevolucionPorCambioDeEstado> GenerarDevolucionPorCambioDeEstado(RequestDevolucionPorCambioDeEstado DatosDevolucion);


        /// <summary>
        /// Marca el registro de un movimiento como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="IdSolicitudCxP">Identificador de la solicitud de cuentas por pagar (CPX).</param>
        public void MarcarRegistroCajaBancoAuxiliar(List<string> ListaIdSolicitudCxP, ulong Estado);

        /// <summary>
        /// Marca el registro de un movimiento como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="IdSolicitudCxP">Identificador de la solicitud de cuentas por pagar (CPX).</param>
        public void MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(List<string> ListaIdSolicitudCxP, ulong Estado);

        public RespuestaGeneral<long> CrearBeneficiario(RequestBeneficiario Beneficiario);
        public RespuestaGeneral<List<ResponseBeneficiario>> ConsultarBeneficiarios(RequestUsuarioInterPay requestUsuarioInterPay);
        public RespuestaGeneral<bool> InactivarBeneficiario(RequestInactivarBeneficiario requestBeneficiario);
        /// <summary>
        /// Método que permite realizar el registro del movimientos y transferencia transversal
        /// </summary>
        /// <param name="DatosMovimiento">Información base del movimiento</param>
        /// <returns>Id Del movimiento</returns>
        public RespuestaGeneral<bool> DatosTransferenciaCorrectos(RequestSolicitarTransaccion DatosTransferencia);
        /// <summary>
        ///  Método que permite realizar el registro de un movimiento entre InterPay
        /// </summary>
        /// <param name="DatosMovimiento"></param>
        /// <returns></returns>
        RespuestaGeneral<long> TranferenciaEntreInterPay(RequestSolicitarTransaccion? DatosMovimiento);

        /// <summary>
        /// Método que permite consultar la información de un cliente por IUC (idBolsillo)
        /// </summary>
        /// <param name="idBolsillo">Código único de identificación de la cuenta prepago (IUC)</param>
        /// <returns>Respuesta con la información del cliente en formato ResponseBeneficiario</returns>
        RespuestaGeneral<List<ResponseBeneficiario>> ConsultarClientePorIdBolsillo(string idBolsillo);
        RespuestaGeneral<long> EditarBeneficiario(RequestBeneficiario beneficiario);
    }
}
