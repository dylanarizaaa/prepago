using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Entidades.Payzen;

namespace _3.TransaccionesNegocio.Interface
{
    public interface INegocioRecarga
    {
        /// <summary>
        /// Método que se conecta al servicio de credibanco y genera código QR
        /// </summary>
        /// <param name="DatosCodigo"></param>
        /// <returns></returns>
        public Task<RespuestaGeneral<ResponseGeneracionQR>?> GenerarCodigoQRRecarga(RequestGeneracionQR DatosCodigo);

        /// <summary>
        /// Consulta el estado de un código QR y en caso de aprobado genera movimiento
        /// </summary>
        /// <param name="DatosConsultaCodigoQR"></param>
        /// <returns></returns>
        public Task<RespuestaGeneral<ResponseConsultaCodigoQR>?> ConsultaEstadoCodigoQRRecarga(RequestConsultaCodigoQR DatosConsultaCodigoQR);

        /// <summary>
        /// Cancelación código QR transacción
        /// </summary>
        /// <param name="requestConsultaEstadoTransaccion"></param>
        /// <returns></returns>
        public Task<RespuestaGeneral<ResponseCancelarQR>?> CancerlarCodigoQRRecarga(RequestCancelarCodigoQR DatosCodigoQR);

        #region Nequi
        public Task<RespuestaGeneral<ResponseConsultaEstadoRecarga>?> ConsultaEstadoRecarga(RequestConsultaEstadoRecarga DatosConsulta);
        public Task<RespuestaGeneral<ResponseRecargaNequi>> RecargaNequi(RequestRecargaInterpay request);
        public Task<RespuestaMediosDePago<ResponseNotificacionEstado>> ProcesarNotificacionEstado(RequestNotificacionTransaccionMediosDePago notificacion);
        #endregion

        #region Payzen
        public Task<RespuestaGeneral<ResponseRecargaPayzen>> RecargaPayzen(RequestRecargaInterpay request);
        #endregion
		
        public Task InsertarLogMediosDePago(long? IdPrepagoCliente, long? IdMovimiento, short StatusCode, object Request, object? Response, string TipoPeticion);
    }
}
