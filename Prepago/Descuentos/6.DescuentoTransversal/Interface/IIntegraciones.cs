using RestSharp;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico;

namespace _6.DescuentoTransversal.Interface
{
    public interface IIntegraciones
    {
        public Task<T?> SendRequestAsync<T>(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null);

        public Task<RestResponse?> SendRequestAsync(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null);

        public Task<bool> NotificacionCorreoIndividual(RequestDatosNotificacionUsuario datos);
        public Task<RespuestaGeneral<List<ResponseMensajesNotificacion>>?> ConsultarEstructuraCorreo();
        public Task<T> SolicitarTokenKeycloak<T>(Func<string, Task<T>> accionPeticion);
    }
}
