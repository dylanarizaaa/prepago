using _2.TransaccionesContratosDatos.ModelosPrepago;
using _6.TransaccionesTransversal.Entidades;

namespace _4.TransaccionesDatos.Interface
{
    public interface IRepositorioRecarga
    {
        /// <summary>
        /// Método que realiza el registro de solicitudes de recarga por código Qr
        /// </summary>
        /// <param name="DatosCodigoQR">Información de la solicitud de recarga</param>
        public void InsertarRegistroCodigoQR(RecargaCodigoQrPrp DatosCodigoQR);

        /// <summary>
        /// Método que realiza la actualización de una solicitud de recarga por código Qr
        /// </summary>
        /// <param name="DatosCodigoQR">Información de la solicitud de recarga</param>
        public void ActualizarRegistroCodigoQR(RecargaCodigoQrPrp DatosCodigoQR);

        /// <summary>
        /// Método que realiza la consulta de un registro de recarga por código Qr
        /// </summary>
        /// <param name="DatosCodigoQR">Datos de consulta</param>
        /// <returns></returns>
        public RecargaCodigoQrPrp? ConsultaRegistroCodigoQR(RequestConsultaCodigoQR DatosCodigoQR);

        public string? ConsultarIuc(string? TipoDocumento, string? NumeroDocumento, short IdTipoPrepago);

        #region Nequi
        public Task<RecargaInterPayPrp?> ConsultarIdRecargaAsync(long idRecarga);
        public Task ProcesarActualizacionCompleta(RecargaInterPayPrp recarga, short nuevoEstado, RequestNotificacionTransaccionMediosDePago notificacion, decimal valorInreso, decimal valorEgreso, short? tiposPayzen, DateTime fechaTransaccion);
        public Task ActualizarDatosRecargaInter(long idRecargaInterPay, short nuevoEstado, short? tiposPayzen, bool esRechazado = true);
        public Task<ResponseConsultaEstadoRecarga?> ConsultaEstadoRecarga(RequestConsultaEstadoRecarga DataConsulta);
        #endregion
        public Task InsertarLogMediosDePago(LogMediosDePagoPrp DatosLog);

    }
}
