using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.AspNetCore.Http;
using System.Runtime.InteropServices;

namespace _2.SeguridadNegocio.Interface
{
    public interface INegocio
    {
        /// <summary>
        /// Generar Token
        /// </summary>
        /// <param name="SolicitudToken"></param>
        /// <returns></returns>
        public Task<InitiateAuthResponse> ObtenerToken(TokenSolicitud SolicitudToken);

        /// <summary>
        /// Método que permite generar un código OTP
        /// </summary>
        /// <param name="DatosEnvio"></param>
        /// <returns></returns>
        public Task<RespuestaGeneral<ResponseEnvioMensajeTransaccional>?> EnviarMensajeOTP(RequestEnvioMensajeTransaccional DatosEnvio);

        /// <summary>
        /// Método que permite realizar la validación de un código otp y generación de movimiento de pago prepago
        /// </summary>
        /// <param name="DatosMovimiento">Datos para generar el pago con cuenta prepago</param>
        /// <returns>Objeto con la información de la acción</returns>
        public Task<RespuestaGeneral<ResponsePagarPrepago>?> PagarPrepago(RequestPagarPrepago DatosMovimiento);

        /// <summary>
        /// Notificacion del estado de la transaccion por novasoft
        /// </summary>
        /// <param name="Notificacion"></param>
        /// <returns></returns>
        public Task<RespuestaGeneral<List<ResponseNotificacionLoteTransaccionNovasoft>?>?> NotificacionTransaccionNovasoft(List<RequestNotificacionTransaccion> Notificacion);
            
        /// <summary>
        /// Método que permite consultar si un documento tiene cuenta prepago
        /// </summary>
        /// <param name="TipoDocumento">Tipo documento</param>
        /// <param name="NumeroDocumento">Numero de documento</param>
        /// <param name="TipoPrepago">Tipo de cuenta</param>
        /// <returns></returns>
        public Task<RespuestaGeneral<ResponseCuentaPrepago>?> ConsultarCuentaPrepago(EnumTipoDocumento TipoDocumento, string? NumeroDocumento, EnumTipoPrepago TipoPrepago);

        /// <summary>
        /// Método que permite realizar la anulación de un pago de guía
        /// </summary>
        /// <param name="DatosAnulacion">Objeto de datos con información de la guia</param>
        /// <returns>Reespuesta de la transacción con número de movimiento</returns>
        public Task<RespuestaGeneral<ResponseAnulacion>?> GenerarAnulacionGuia(RequestAnulacion DatosMovimiento);

        /// <summary>
        /// Marca el registro de un movimiento como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="IdSolicitudCxP">Identificador de la solicitud de cuentas por pagar (CPX).</param>
        public Task MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(RequestMarcarRegistroCajaBanco Datos);

        /// <summary>
        /// Consulta los valores de transferencia asociados a una lista de solicitudes.
        /// </summary>
        /// <param name="ListaSolicitudes">Lista de identificadores de solicitudes de transferencia.</param>
        /// <returns>
        /// Un objeto que contiene la lista de valores de transferencia encontrados.
        /// Si no se encuentran datos, la respuesta tendrá la propiedad <c>Error</c> en <c>true</c> y un mensaje descriptivo.
        /// </returns>
        public Task<RespuestaGeneral<List<ResponseValorTransferencia>?>?> ConsultarPreciosSolcitudTransferencia(List<string?> ListaSolicitudes);
    }
}
