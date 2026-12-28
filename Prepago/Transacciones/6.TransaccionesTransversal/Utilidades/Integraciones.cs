using _6.TransaccionesTransversal.Cache;
using _6.TransaccionesTransversal.Interface;
using _6.TransaccionesTransversal.Seguridad;
using Microsoft.Extensions.Configuration;
using RestSharp;

namespace _6.TransaccionesTransversal.Utilidades
{
    public class Integraciones(IConfiguration _configuration, IAwsParameterStoreService _parameterStore, ITransferenciaCache _transferenciaCache) : IIntegraciones
    {
        private readonly TimeSpan minutosCacheParametro = TimeSpan.FromMinutes(720);

        /// <summary>
        /// Consulta parametro de framework
        /// </summary>
        /// <param name="llave"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> ObtenerParametroFramework(string llave)
        {
            Func<string, Task<string?>> solicitudParametroFrameword = ParametroFramework;
            string token = await _transferenciaCache.GetOrCreateCachedValueAsync(llave, solicitudParametroFrameword, minutosCacheParametro) ?? "";
            return token;
        }

        private async Task<string?> ParametroFramework(string llave) {
            string token = string.Empty;
            IConfigurationSection servicioParametroUrl = _configuration.GetRequiredSection("UrlApiController");
            HttpClient client = new();
            HttpRequestMessage request = new(HttpMethod.Get, $"{servicioParametroUrl.Value}api/ParametrosFramework/ConsultarParametrosFramework/{llave}");
            request.Headers.Add("usuario", "admin");
            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            if (response.StatusCode.Equals(System.Net.HttpStatusCode.OK))
            {
                token = response.Content.ReadAsStringAsync().Result.Replace("\"", "");
            }
            return token;
        }

        /// <summary>
        /// Consulta parametro de parameter store AWS
        /// </summary>
        /// <param name="llave"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> ObtenerParametroParameterStoreAWS(string llave)
        {
            try
            {
                Func<string, Task<string?>> solicitudParametroAws = _parameterStore.GetParameterAsync;
                return await _transferenciaCache.GetOrCreateCachedValueAsync(llave, solicitudParametroAws, minutosCacheParametro) ?? "";
            }
            catch (Exception ex) {
                Console.WriteLine("Error Obtener Parametro ParameterStoreAWS: " + ex.ToString());
                throw new Exception("Error obteniendo parametro" + ex.ToString());
            }
        }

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
        public async Task<T?> SendRequestAsync<T>(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null)
        {
            try
            {
                using RestClient restClient = new();

                if (parameters != null)
                {
                    FormUrlEncodedContent query = new(parameters);
                    url += "?" + await query.ReadAsStringAsync();

                }

                Method restMethod = Method.Get;

                if (httpMethod == HttpMethod.Post)
                {
                    restMethod = Method.Post;
                }


                RestRequest restRequest = new(url, restMethod);


                restRequest.AddHeader("Content-Type", "application/json");

                if (headers != null)
                {
                    foreach (KeyValuePair<string, string> header in headers)
                    {
                        restRequest.AddHeader(header.Key, header.Value);
                    }
                }

                if (content != null)
                {
                    restRequest.AddBody(content);
                }

                Console.WriteLine($"consumo medios de pago: {Newtonsoft.Json.JsonConvert.SerializeObject(restRequest)}");

                RestResponse restReponse = await restClient.ExecuteAsync(restRequest);

                Console.WriteLine($"respuesta medios de pago: {Newtonsoft.Json.JsonConvert.SerializeObject(restReponse)}");

                if (restReponse.StatusCode != System.Net.HttpStatusCode.OK && restReponse.StatusCode != System.Net.HttpStatusCode.NoContent)
                {
                    Exception exception = new(restReponse.Content);
                    throw exception;
                }

                T? result = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(restReponse.Content ?? string.Empty);
                return result;
            }
            catch (HttpRequestException ex)
            {
                // Manejar errores de solicitud HTTP
                Console.WriteLine($"Error de solicitud HTTP: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                // Manejar otros errores
                Console.WriteLine($"Error inesperado: {ex.Message}");
                throw;
            }
        }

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
        public async Task<RestResponse?> SendRequestAsync(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null)
        {
            try
            {
                using RestClient restClient = new();
                if (parameters != null)
                {
                    FormUrlEncodedContent query = new(parameters);
                    url += "?" + await query.ReadAsStringAsync();
                }
                Method restMethod = Method.Get;
                if (httpMethod == HttpMethod.Post)
                {
                    restMethod = Method.Post;
                }
                RestRequest restRequest = new(url, restMethod);
                restRequest.AddHeader("Content-Type", "application/json");
                if (headers != null)
                {
                    foreach (KeyValuePair<string, string> header in headers)
                    {
                        restRequest.AddHeader(header.Key, header.Value);
                    }
                }
                if (content != null)
                {
                    restRequest.AddBody(content);
                }
                RestResponse RestReponse = await restClient.ExecuteAsync(restRequest);
                return RestReponse;
            }
            catch (HttpRequestException ex)
            {
                // Manejar errores de solicitud HTTP
                Console.WriteLine($"Error de solicitud HTTP: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                // Manejar otros errores
                Console.WriteLine($"Error inesperado: {ex.Message}");
                throw;
            }
        }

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
        public RestResponse? SendRequest(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null)
        {
            try
            {
                using RestClient restClient = new();
                if (parameters != null)
                {
                    FormUrlEncodedContent query = new(parameters);
                    url += "?" + query.ReadAsStringAsync();
                }
                Method restMethod = Method.Get;
                if (httpMethod == HttpMethod.Post)
                {
                    restMethod = Method.Post;
                }
                RestRequest restRequest = new(url, restMethod);
                restRequest.AddHeader("Content-Type", "application/json");
                if (headers != null)
                {
                    foreach (KeyValuePair<string, string> header in headers)
                    {
                        restRequest.AddHeader(header.Key, header.Value);
                    }
                }
                if (content != null)
                {
                    restRequest.AddBody(content);
                }
                RestResponse RestReponse = restClient.Execute(restRequest);
                return RestReponse;
            }
            catch (HttpRequestException ex)
            {
                // Manejar errores de solicitud HTTP
                Console.WriteLine($"Error de solicitud HTTP: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                // Manejar otros errores
                Console.WriteLine($"Error inesperado: {ex.Message}");
                throw;
            }
        }
    }
}