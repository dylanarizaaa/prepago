using _6.TransaccionesTransversal.Entidades;

namespace _6.TransaccionesTransversal.Interface
{
    public interface ITorreNotificacionService
    {
        /// <summary>
        /// Consulta los mensajes de notificación y su configuración asociados a la aplicación de transacciones.
        /// </summary>
        /// <remarks>
        /// Utilizado para obtener plantillas y metadatos (IdProceso, IdMensaje) necesarios para el envío de notificaciones.
        /// </remarks>
        /// <returns>
        /// Una <see cref="RespuestaGeneral{T}"/> que contiene la lista de <see cref="ResponseMensajesNotificacion"/> con la configuración
        /// de mensajes; puede ser null si la llamada falla o no hay datos.
        /// </returns>
        Task<RespuestaGeneral<List<ResponseMensajesNotificacion>>?> ConsultarDatosCorreoTransacciones();

        /// <summary>
        /// Envía una notificación individual (SMS o correo) al usuario destino.
        /// </summary>
        /// <param name="datos">Objeto con los datos necesarios para el envío (destinatario, parámetros, identificadores de mensaje/proceso, etc.).</param>
        /// <param name="esSms">Indica si el envío debe realizarse por SMS (true) o por correo (false).</param>
        /// <returns>True si el envío fue exitoso; false en caso contrario.</returns>
        Task<bool> EnviarNotificacionIndividual(RequestDatosNotificacionUsuario datos, bool esSms);
    }
}
