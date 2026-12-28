using _6.TransaccionesTransversal.Entidades;
using RestSharp;

namespace _3.TransaccionesNegocio.Interface
{
    public interface INegocioNovasoft
    {
        /// <summary>
        /// Método que realiza la solcitud de transferencia a novasoft
        /// </summary>
        /// <param name="DatosSolicitud"></param>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <returns></returns>
        public Task<RestResponse?> SolicitarTransferenciaNovasoft(RequestSolicitarTransaccion? DatosSolicitud, long IdSolicitudTransferencia);

        /// <summary>
        /// Método que permite realizar la consulta del login a novasoft
        /// </summary>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <returns></returns>
        public Task<string?> LoginNovasoft(long IdSolicitudTransferencia);

        /// <summary>
        /// Método que realiza al requets para envio de solicitud de transferencia
        /// </summary>
        /// <param name="DatosSolicitud"></param>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <returns></returns>
        public RequestSolicitudTransferencia ArmarCuerpoRequestNovasoft(RequestSolicitarTransaccion? DatosSolicitud, long IdSolicitudTransferencia);

        /// <summary>
        /// Método que permite almacenar log de los consumos a novasoft
        /// </summary>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <param name="StatusCode"></param>
        /// <param name="Request"></param>
        /// <param name="Response"></param>
        /// <param name="TipoPeticion"></param>
        public void InsertarLogNovasoft(long? IdSolicitudTransferencia, short StatusCode, string Request, string Response, string TipoPeticion);

        /// <summary>
        /// Notificar transaccion de codigo novasoft 
        /// </summary>
        /// <param name="notificacion"></param>
        /// <returns></returns>
        RespuestaGeneral<bool> NotificacionTransaccionNovasoft(RequestNotificacionTransaccion notificacion);

        /// <summary>
        ///  Método que permite realizar el registro de un movimientoi
        /// </summary>
        /// <param name="DatosMovimiento"></param>
        /// <returns></returns>
        Task<RespuestaGeneral<long>> SolicitarTranferencia(RequestSolicitarTransaccion? DatosMovimiento);

        /// <summary>
        /// Notificar transaccion de codigo novasoft 
        /// </summary>
        /// <param name="notificacion"></param>
        /// <returns></returns>
        RespuestaGeneral<List<ResponseNotificacionLoteTransaccionNovasoft>> NotificacionPorLoteTransaccionNovasoft(List<RequestNotificacionTransaccion> Notificacion);

        /// <summary>
        /// Consultar el ID del numero de cuenta que tiene un movimiento En Proceso
        /// </summary>
        /// <param name="notificacion"></param>
        /// <returns></returns>
        RespuestaGeneral<ResponseCuentaBancariaEnProceso> ConsultarCuentaBancariaConMovimientoEnProceso(RequestCuentaBancariaEnProceso Usuario);

        
    }
}
