using _4.SeguridadTransversal.Entidades.Cache;
using _4.SeguridadTransversal.Entidades.Diccionario;
using _4.SeguridadTransversal.Entidades.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using _4.SeguridadTransversal.Entidades.Integracion;
using _4.SeguridadTransversal.Entidades.Interface;
using _4.SeguridadTransversal.Entidades.Recursos;
using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using RestSharp;
using System.IdentityModel.Tokens.Jwt;

namespace _4.SeguridadTransversal.Entidades.Utilidades
{
    public class Integraciones(IAwsParameterStoreService _awsParameterStore, IConfiguration _configuration, ISeguridadCache _seguridadCache) : IIntegraciones
    {
        /// <summary>
        /// Método que permite obtener los parametros de cognito para la obtención de token de seguridad
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private Entidades.Keys ObtenerParametrosCognito()
        {
            Entidades.Keys objKeys = new();

            IConfigurationSection configurationCognito = _configuration.GetSection("ParametrosCongnito");
            if (configurationCognito != null)
            {
                objKeys.ClientId = configurationCognito["ClientId"] ?? string.Empty;
                objKeys.SecretClientId = configurationCognito["SecretClientId"] ?? string.Empty;
                objKeys.UserPool = configurationCognito["UserPool"] ?? string.Empty;
                objKeys.KeyAWS = configurationCognito["KeyAWS"] ?? string.Empty;
                objKeys.SecretKeyAWS = configurationCognito["SecretKeyAWS"] ?? string.Empty;
            }
            else
            {
                throw new Exception("No se encontro configuración para el parametro: ParametrosCongnito");
            }
            return objKeys;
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


                if (!string.IsNullOrEmpty(url) && url.Contains("api/Saldos/ConsultarCuentaPrepago"))
                {
                    Console.WriteLine("[CONSUMO ConsultarCuentaPrepago] = " + Newtonsoft.Json.JsonConvert.SerializeObject(restRequest));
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

        /// <summary>
        /// Validar Token
        /// </summary>
        /// <param name="idToken"></param>
        /// <returns></returns>
        public async Task<bool> ValidateIdToken(string? idToken)
        {
            Entidades.Keys objKeys = ObtenerParametrosCognito();
            IConfigurationManager<OpenIdConnectConfiguration> _configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>($"https://cognito-idp.{RegionEndpoint.USEast1.SystemName}.amazonaws.com/{objKeys.UserPool}/.well-known/openid-configuration", new OpenIdConnectConfigurationRetriever());

            JwtSecurityTokenHandler tokenHandler = new();
            OpenIdConnectConfiguration configuration = await _configurationManager.GetConfigurationAsync(default);
            TokenValidationParameters validationParameters = new()
            {
                ValidAudience = objKeys.ClientId,
                ValidIssuer = $"https://cognito-idp.{RegionEndpoint.USEast1.SystemName}.amazonaws.com/{objKeys.UserPool}",
                IssuerSigningKeys = configuration.SigningKeys,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(5)
            };

            try
            {
                tokenHandler.ValidateToken(idToken, validationParameters, out _);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Generar Token
        /// </summary>
        /// <param name="SolicitudToken"></param>
        /// <returns></returns>
        public async Task<InitiateAuthResponse> ObtenerToken(Entidades.TokenSolicitud SolicitudToken)
        {
            try
            {
                Entidades.Keys objKeys = ObtenerParametrosCognito();
                AmazonCognitoIdentityProviderClient _client = new(objKeys.KeyAWS, objKeys.SecretKeyAWS, Amazon.RegionEndpoint.USEast1);

                Encripcion encripcion = new();
                string usuarioDesEncriptado = encripcion.Decrypt(SolicitudToken.Usuario ?? string.Empty);
                string paswordDesencriptado = encripcion.Decrypt(SolicitudToken.Password ?? string.Empty);
                string user = usuarioDesEncriptado;
                string password = paswordDesencriptado;
                string hash = Encripcion.GetSecretHash(user, objKeys.ClientId ?? string.Empty, objKeys.SecretClientId ?? string.Empty);
                InitiateAuthRequest initiateAuthRequest = new()
                {
                    AuthFlow = AuthFlowType.USER_PASSWORD_AUTH,
                    ClientId = objKeys.ClientId
                };
                initiateAuthRequest.AuthParameters.Add(RecursosAplicacion.USERNAME, user);
                initiateAuthRequest.AuthParameters.Add(RecursosAplicacion.PASSWORD, password);
                initiateAuthRequest.AuthParameters.Add(RecursosAplicacion.SECRET_HASH, hash);
                return await _client.InitiateAuthAsync(initiateAuthRequest);
            }
            catch (Exception ex)
            {

                Console.WriteLine("***************Error de ECS (Integracion)***************");
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(ex));
                
                throw new Exception("Error obteniedo Token", ex);
            }
        }

        public string GetApiUrl(EnumApiEndpoint endpoint, EnumBaseUrlApi baseUrlKey)
        {
            string baseUrl = _configuration.GetRequiredSection(baseUrlKey.ToString()).Value;
            if (ApiRoutes.Routes.TryGetValue(endpoint, out string? relativePath))
            {
                return $"{baseUrl}{relativePath}";
            }
            throw new KeyNotFoundException($"No se encontró la ruta para el endpoint: {endpoint}");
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

        /// <summary>
        /// Método que permite generar token Keycloack y permite hacer el consumo al api de prepago
        /// </summary>
        /// <returns>Objeto con llave y token</returns>
        private async Task<string> GenerarTokenKeycloak(bool forzarRenovacion = false)
        {
            try
            {
                double horasEnCache = double.Parse(_configuration["ServiciosExternos:HorasProcesamiento"]!);

                string cacheKeyToken = _seguridadCache.CreateKey(EnumLlavesCache.TokenKeycloak, "Prepago");

                if (forzarRenovacion)
                {
                    _seguridadCache.ClearCache(cacheKeyToken);
                }

                async Task<string> ObtenerTokenDesdeApi()
                {
                    string nombreParametroToken = _configuration["ServiciosExternos:ParametroClienteId"] ?? string.Empty;
                    string baseUrlToken = _configuration["ServiciosExternos:UrlObtenerToken"]?.TrimEnd('/') ?? string.Empty;

                    if (string.IsNullOrEmpty(nombreParametroToken) || string.IsNullOrEmpty(baseUrlToken))
                    {
                        throw new Exception($"[GenerarTokenAsync]: ERROR VARIABLES ENTORNO. Faltan configuraciones de Token.");
                    }

                    string clientId = await _awsParameterStore.GetParameterCacheAsync(nombreParametroToken);

                    if (string.IsNullOrEmpty(clientId))
                    {
                        throw new Exception($"No se pudo obtener el valor del parámetro {nombreParametroToken} en AWS o Caché.");
                    }

                    string urlConsumo = $"{baseUrlToken}/{clientId}";

                    ResponseTokenKeycloak? respuestaLogin = await SendRequestAsync<ResponseTokenKeycloak>(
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

                return await _seguridadCache.GetOrCreateCachedValueAsync(
                    key: cacheKeyToken,
                    callback: ObtenerTokenDesdeApi!,
                    duration: TimeSpan.FromHours(horasEnCache)
                ) ?? string.Empty;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GenerarTokenAsync]: ERROR EN SOLICITUD TOKEN KEYCLOACK: {ex.Message}");
                throw new Exception($"Falló la generación del token: {ex.Message}", ex);
            }
        }
    }
}
