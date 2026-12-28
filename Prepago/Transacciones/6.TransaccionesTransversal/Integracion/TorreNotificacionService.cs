using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Interface;
using Microsoft.Extensions.Configuration;
using RestSharp;

namespace _6.TransaccionesTransversal.Integracion
{
    public class TorreNotificacionService : ITorreNotificacionService
    {
        private readonly IConfiguration _configuration;
        private readonly IIntegraciones _integraciones;
        private readonly IUtilidades _utilidades;

        public TorreNotificacionService(IConfiguration configuration, IIntegraciones integraciones, IUtilidades utilidades)
        {
            _configuration = configuration;
            _integraciones = integraciones;
            _utilidades = utilidades;
        }

        /// <summary>
        /// Envía una notificación individual (SMS o correo) mediante el servicio de notificaciones.
        /// </summary>
        /// <param name="datos">Objeto con destinatario, parámetros y los identificadores de proceso/mensaje necesarios.</param>
        /// <param name="esSms">True para envío por SMS; false para envío por correo.</param>
        /// <returns>True si el envío fue exitoso; false en caso contrario.</returns>
        public async Task<bool> EnviarNotificacionIndividual(RequestDatosNotificacionUsuario datos, bool esSms)
        {
            string urlServicio = $"{_configuration["UrlNotificacionesCloud"]}/ApiEnviarMensajeIndividual";

            RequestApiEnviarMensaje solicitud = new ()
            {
                Destinatarios = [esSms ? datos.Celular : datos.Correo],
                ParametrosMensaje = [.. datos.Parametros.Select(p => new ParametroMensaje { Parametro = p, EsUrl = p.StartsWith("http") })],
                SolicitudNotificacionRequest = new RequestSolicitudNotificacion
                {
                    FechaHoraCreacion = _utilidades.ObtenerFechaColombia(),
                    UsuarioCreacion = _utilidades.ObtenerUsuario(),
                    TelefonoDestinatario = datos.Celular ?? string.Empty,
                    CorreoDestinatario = datos.Correo ?? string.Empty,
                    IdentificacionCliente = datos.NombreUsuario,
                    IdFormaEnvio = 1,
                    IdMedioEnvio = esSms ? 2 : 1,
                    IdAplicacion = datos.IdAplicacion,
                    IdProceso = datos.IdProceso,
                    IdMensajeSolicitud = datos.IdMensaje
                }
            };

            RestResponse? respuesta = await _integraciones.SendRequestAsync(HttpMethod.Post, urlServicio, content: new List<RequestApiEnviarMensaje> { solicitud });
            return respuesta?.IsSuccessful ?? false;
        }

        /// <summary>
        /// Obtiene las plantillas y metadatos (IdProceso, IdMensaje) de los mensajes de notificación
        /// asociados a la aplicación de notificaciones.
        /// </summary>
        /// <returns>Una <see cref="RespuestaGeneral{T}"/> que contiene la lista de <see cref="ResponseMensajesNotificacion"/>; 
        /// puede ser null si la consulta falla o no hay datos.</returns>
        public async Task<RespuestaGeneral<List<ResponseMensajesNotificacion>>?> ConsultarDatosCorreoTransacciones()
        {
            int idAplicacion = Convert.ToInt32(_configuration.GetRequiredSection("IdAplicacionNotificacion").Value);
            string urlServicio = $"{_configuration["UrlNotificacionesCloud"]}/ApiObtenerMensajesNotificacion?idAplicacion={idAplicacion}";
            return await _integraciones.SendRequestAsync<RespuestaGeneral<List<ResponseMensajesNotificacion>>>(HttpMethod.Get, urlServicio);
        }
    }
}
