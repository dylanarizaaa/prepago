using _6.DescuentoTransversal.Cache;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Integracion;
using _6.DescuentoTransversal.Interface;
using Microsoft.Extensions.Configuration;
using RestSharp;

namespace _6.DescuentoTransversal.Utilidades
{
    public class Integraciones(IConfiguration _configuration, IUtilidades _utilidades, IAwsParameterStoreService _awsParameterStore, IDescuentosCache _descuentosCache) : IIntegraciones
    {
        public async Task<T?> SendRequestAsync<T>(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null)
        {
            try
            {
                int timeoutGlobalMinutos = _configuration.GetValue<int>("Timeouts:GlobalMinutos");

                RestClientOptions opciones = new()
                {
                    Timeout = TimeSpan.FromMinutes(timeoutGlobalMinutos)
                };

                using RestClient restClient = new(opciones);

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

                RestResponse restReponse = await restClient.ExecuteAsync(restRequest);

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

        public async Task<RestResponse?> SendRequestAsync(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null)
        {
            try
            {

                int timeoutGlobalMinutos = _configuration.GetValue<int>("Timeouts:GlobalMinutos");

                RestClientOptions opciones = new()
                {
                    Timeout = TimeSpan.FromMinutes(timeoutGlobalMinutos)
                };

                using RestClient restClient = new(opciones);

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

        public async Task<RespuestaGeneral<List<ResponseMensajesNotificacion>>?> ConsultarEstructuraCorreo()
        {
            int idAplicacion = Convert.ToInt32(_configuration.GetRequiredSection("ServiciosExternos:IdAplicacionNotificacion").Value);
            string urlServicio = _configuration.GetRequiredSection("ServiciosExternos:UrlNotificacionesCloud").Value + "/ApiObtenerMensajesNotificacion?idAplicacion=" + idAplicacion;

            return await SendRequestAsync<RespuestaGeneral<List<ResponseMensajesNotificacion>>>(HttpMethod.Get, urlServicio);
        }

        public async Task<bool> NotificacionCorreoIndividual(RequestDatosNotificacionUsuario datos)
        {
            string urlServicio = _configuration.GetRequiredSection("ServiciosExternos:UrlNotificacionesCloud").Value + "/ApiEnviarMensajeIndividual";

            List<ParametroMensaje> parametros = [.. datos.Parametros.Select(param => new ParametroMensaje
            {
                Parametro = param,
                EsUrl = param.StartsWith("http")
            })];

            List<RequestApiEnviarMensaje> solicitudes = [];
            solicitudes.Add(new RequestApiEnviarMensaje
            {
                Destinatarios = [datos.Correo],
                ParametrosMensaje = parametros,
                SolicitudNotificacionRequest = new RequestSolicitudNotificacion
                {
                    FechaHoraCreacion = _utilidades.ObtenerFechaColombia(),
                    UsuarioCreacion = _utilidades.ObtenerUsuario(),
                    CorreoDestinatario = datos.Correo,
                    IdentificacionCliente = datos.NombreUsuario,
                    IdFormaEnvio = 1,
                    IdAplicacion = datos.IdAplicacion,
                    IdProceso = datos.IdProcesoCorreo,
                    IdMensajeSolicitud = datos.IdMensajeCorreo,
                    IdMedioEnvio = 1
                }
            });

            if (solicitudes.Count == 0)
                return false;

            RestResponse? respuesta = await SendRequestAsync(
                HttpMethod.Post,
                urlServicio,
                content: solicitudes
            );

            return respuesta != null && respuesta.IsSuccessful;
        }

        public async Task<T> SolicitarTokenKeycloak<T>(Func<string, Task<T>> accionPeticion)
        {
            string token = await GenerarTokenKeycloak(forzarRenovacion: false);

            try
            {
                return await accionPeticion(token);
            }
            catch (Exception ex) when (ex.Message.Contains("\"code\":401") || ex.Message.Contains("No autorizado"))
            {
                Console.WriteLine("[ReintentoToken]: Token expirado (401). Forzando renovación de token...");
                string nuevoToken = await GenerarTokenKeycloak(forzarRenovacion: true);
                return await accionPeticion(nuevoToken);
            }
        }

        private async Task<string> GenerarTokenKeycloak(bool forzarRenovacion = false)
        {
            try
            {
                double horasEnCache = double.Parse(_configuration["ServiciosExternos:HorasProcesamiento"]!);
                string cacheKeyToken = _descuentosCache.CreateKey(EnumLlavesCache.TokenKeycloak, "CuentaEnvios");

                if (forzarRenovacion)
                {
                    _descuentosCache.ClearCache(cacheKeyToken);
                }

                async Task<string> ObtenerTokenDesdeApi()
                {
                    string nombreParametroToken = _configuration["ServiciosExternos:ParametroClienteIdDescuento"] ?? string.Empty;
                    string baseUrlToken = _configuration["ServiciosExternos:UrlObtenerToken"]?.TrimEnd('/') ?? string.Empty;

                    if (string.IsNullOrEmpty(nombreParametroToken) || string.IsNullOrEmpty(baseUrlToken))
                    {
                        throw new Exception($"[GenerarTokenKeycloak]: ERROR VARIABLES ENTORNO. Faltan configuraciones.");
                    }

                    string clientId = await _awsParameterStore.GetParameterCacheAsync(nombreParametroToken);

                    if (string.IsNullOrEmpty(clientId))
                    {
                        throw new Exception($"No se pudo obtener el valor del parámetro {nombreParametroToken} en AWS.");
                    }

                    string urlConsumo = $"{baseUrlToken}/{clientId}";

                    ResponseLoginExterno? respuestaLogin = await SendRequestAsync<ResponseLoginExterno>(
                        HttpMethod.Get,
                        urlConsumo
                    );

                    if (respuestaLogin == null || !string.IsNullOrEmpty(respuestaLogin.Error) || string.IsNullOrEmpty(respuestaLogin.AccessToken))
                    {
                        string mensajeError = respuestaLogin?.Error ?? "Respuesta nula o token vacío desde el servicio de Login.";
                        throw new Exception($"Error en Login Externo: {mensajeError}");
                    }

                    return respuestaLogin.AccessToken;
                }

                return await _descuentosCache.GetOrCreateCachedValueAsync(
                    key: cacheKeyToken,
                    callback: ObtenerTokenDesdeApi!,
                    duration: TimeSpan.FromHours(horasEnCache)
                ) ?? string.Empty;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GenerarTokenKeycloak]: ERROR EN SOLICITUD TOKEN: {ex.Message}");
                throw new Exception($"Falló la generación del token: {ex.Message}", ex); ;
            }
        }
    }
}
 