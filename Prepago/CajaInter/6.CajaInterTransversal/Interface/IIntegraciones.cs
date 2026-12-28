using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using RestSharp;

namespace _6.CajaInterTransversal.Interface
{
    public interface IIntegraciones
    {
        public Task<T?> SendRequestAsync<T>(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null);
        public Task<RestResponse?> SendRequestAsync(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null);
        public Task<RespuestaGeneral<List<ResponseMensajesNotificacion>>?> ConsultarEstructuraCorreo();
        public Task<bool> NotificacionCorreoIndividual(RequestDatosNotificacionUsuario datos);
        public Task<T> SolicitarTokenKeycloak<T>(Func<string, Task<T>> accionPeticion);
        public Task<string> GenerarUrlFirmadaCloudFront(string nombreArchivo);


    }
}
