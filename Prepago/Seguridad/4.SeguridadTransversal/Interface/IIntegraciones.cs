using _4.SeguridadTransversal.Entidades.Enumerables;
using Amazon.CognitoIdentityProvider.Model;

namespace _4.SeguridadTransversal.Entidades.Interface
{
    public interface IIntegraciones
    {
        /// <summary>
        /// Método generico que permite el consumo de una api
        /// </summary>
        /// <typeparam name="T">Objeto de cualquier tipo</typeparam>
        /// <param name="httpMethod">Tipo de petición</param>
        /// <param name="url">Url api destino</param>
        /// <param name="headers">Encabezado opcional</param>
        /// <param name="parameters">Parámetros opcional</param>
        /// <param name="content">Contenido</param>
        /// <returns>Objeto de cualquier tipo</returns>
        public Task<T?> SendRequestAsync<T>(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null);

        /// <summary>
        /// Generar Token
        /// </summary>
        /// <param name="SolicitudToken"></param>
        /// <returns></returns>
        public Task<InitiateAuthResponse> ObtenerToken(Entidades.TokenSolicitud SolicitudToken);

        /// <summary>
        /// Método que permite validar el token en cognito
        /// </summary>
        /// <param name="idToken"></param>
        /// <returns></returns>
        public Task<bool> ValidateIdToken(string? idToken);

        public string GetApiUrl(EnumApiEndpoint endpoint, EnumBaseUrlApi baseUrlKey);

        public Task<T> SolicitarTokenKeycloak<T>(Func<string, Task<T>> accionPeticion);
    }
}
