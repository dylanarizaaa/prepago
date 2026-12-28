using _6.CajaInterTransversal.Cache;
using _6.CajaInterTransversal.Entidades;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Integracion;
using _6.CajaInterTransversal.Interface;
using Amazon.CloudFront;
using Microsoft.Extensions.Configuration;
using RestSharp;
using System.Security.Cryptography;
using System.Text;
using Method = RestSharp.Method;

namespace _6.CajaInterTransversal.Utilidades
{
    public class Integraciones(IConfiguration _configuration, IAwsParameterStoreService _awsParameterStore, ICajaInterCache _cache, IUtilidades _utilidades) : IIntegraciones
    {
        private readonly RestClient _restClient = new();

        #region EnviarPeticiones

        /// <summary>
        /// Método base que ejecuta una petición HTTP y retorna la respuesta cruda de la integración.
        /// </summary>
        /// <returns>Respuesta original del servidor (RestResponse)</returns>

        public async Task<RestResponse?> SendRequestAsync(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null)
        {
            try
            {
                if (parameters != null)
                {
                    FormUrlEncodedContent query = new(parameters);
                    url += "?" + await query.ReadAsStringAsync();
                }

                Method restMethod = httpMethod == HttpMethod.Post ? Method.Post : Method.Get;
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

                return await _restClient.ExecuteAsync(restRequest);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error ejecutando solicitud HTTP a {url}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Método que ejecuta una petición HTTP, valida su éxito y deserializa la respuesta JSON.
        /// </summary>
        /// <returns>Objeto del tipo solicitado con la información mapeada</returns>
        /// <exception cref="Exception"></exception>
        public async Task<T?> SendRequestAsync<T>(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null)
        {
            RestResponse? response = await SendRequestAsync(httpMethod, url, headers, parameters, content);

            if (response == null)
                return default;

            if (response.StatusCode != System.Net.HttpStatusCode.OK && response.StatusCode != System.Net.HttpStatusCode.NoContent)
            {
                throw new Exception(response.Content);
            }

            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(response.Content ?? string.Empty);
        }

        #endregion

        #region TorreNotificaciones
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
                EsUrl = EsUrlNoImagen(param)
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
                    IdFormaEnvio = 2,
                    IdAplicacion = datos.IdAplicacion,
                    IdProceso = datos.IdProcesoCorreo,
                    IdMensajeSolicitud = datos.IdMensajeCorreo,
                    IdMedioEnvio = 1
                }
            });

            RestResponse? respuesta = await SendRequestAsync(
                HttpMethod.Post,
                urlServicio,
                content: solicitudes
            );

            return respuesta != null && respuesta.IsSuccessful;
        }

        private readonly string[] ExtensionesImagen =
        [
            ".png", ".jpg", ".jpeg", ".gif", ".webp", ".bmp", ".svg"
        ];

        private bool EsUrlNoImagen(string valor)
        {
            if (!Uri.TryCreate(valor, UriKind.Absolute, out var uri))
                return false;

            bool esHttp = uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
            if (!esHttp)
                return false;

            string ruta = uri.AbsolutePath;
            bool esImagen = ExtensionesImagen.Any(ext =>
                ruta.EndsWith(ext, StringComparison.OrdinalIgnoreCase));

            return !esImagen;
        }

        #endregion

        #region Keycloak
        public async Task<T> SolicitarTokenKeycloak<T>(Func<string, Task<T>> accionPeticion)
        {
            string token = await GenerarTokenKeycloak(forzarRenovacion: false);

            try
            {
                return await accionPeticion(token);
            }
            catch (Exception ex) when (ex.Message.Contains("401") || ex.Message.Contains("No autorizado"))
            {
                Console.WriteLine("[ReintentoToken]: Token expirado (401). Forzando renovación de token...");
                string nuevoToken = await GenerarTokenKeycloak(forzarRenovacion: true);
                return await accionPeticion(nuevoToken);
            }
        }
        private async Task<string> GenerarTokenKeycloak(bool forzarRenovacion = false)
        {
            double horasEnCache = double.Parse(_configuration["ServiciosExternos:HorasProcesamiento"]!);
            string cacheKeyToken = _cache.CreateKey(EnumLlavesCache.TokenKeycloak, "Prepago");

            if (forzarRenovacion)
            {
                _cache.ClearCache(cacheKeyToken);
            }

            async Task<string> ObtenerTokenDesdeApi()
            {
                string nombreParametroToken = _configuration["ServiciosExternos:ParametroClienteIdDescuento"] ?? string.Empty;
                string baseUrlToken = _configuration["ServiciosExternos:UrlObtenerToken"]?.TrimEnd('/') ?? string.Empty;

                if (string.IsNullOrEmpty(nombreParametroToken) || string.IsNullOrEmpty(baseUrlToken))
                {
                    throw new Exception($"[GenerarTokenDescuento]: ERROR VARIABLES ENTORNO. Faltan configuraciones.");
                }

                string clientId = await _awsParameterStore.GetParameterCacheAsync(nombreParametroToken);

                if (string.IsNullOrEmpty(clientId))
                {
                    throw new Exception($"No se pudo obtener el valor del parámetro {nombreParametroToken} en AWS.");
                }

                string urlConsumo = $"{baseUrlToken}/{clientId}";

                ResponseTokenKeycloak? respuestaLogin = await SendRequestAsync<ResponseTokenKeycloak>(
                    HttpMethod.Get,
                    urlConsumo
                );

                if (respuestaLogin == null || !string.IsNullOrEmpty(respuestaLogin.Error) || string.IsNullOrEmpty(respuestaLogin.AccessToken))
                {
                    string mensajeError = respuestaLogin?.Error ?? "Respuesta nula o token vacío desde el servicio de Login.";
                    throw new Exception($"Error en Login Externo Descuento: {mensajeError}");
                }

                return respuestaLogin.AccessToken;
            }

            return await _cache.GetOrCreateCachedValueAsync(
                key: cacheKeyToken,
                callback: ObtenerTokenDesdeApi!,
                duration: TimeSpan.FromHours(horasEnCache)
            ) ?? string.Empty;
        }
        #endregion

        #region FirmadoCloudFront
        public async Task<string> GenerarUrlFirmadaCloudFront(string nombreArchivo)
        {
            string rutaBase = _configuration["CloudFrontFirmado:RutaBaseParameterStore"] ?? string.Empty;
            string rutaPrivateKey = _configuration["CloudFrontFirmado:RutaParameterStorePrivateKey"] ?? string.Empty;
            string rutaKeyPairId = _configuration["CloudFrontFirmado:RutaParameterStoreKeyPairId"] ?? string.Empty;
            string rutaDomainUrl = _configuration["CloudFrontFirmado:RutaParameterStoreDomainUrl"] ?? string.Empty;

            Dictionary<string, string> awsParameters = await _awsParameterStore.GetParametersByPathCache(rutaBase);

            awsParameters.TryGetValue(rutaPrivateKey, out string? privateKeyPemTemp);
            awsParameters.TryGetValue(rutaDomainUrl, out string? domainUrlTemp);
            awsParameters.TryGetValue(rutaKeyPairId, out string? keyPairIdTemp);

            string privateKeyPem = FormatearLlavePem(privateKeyPemTemp ?? string.Empty);
            string domainUrl = domainUrlTemp ?? string.Empty;
            string keyPairId = keyPairIdTemp ?? string.Empty;

            if (string.IsNullOrEmpty(privateKeyPem) || string.IsNullOrEmpty(domainUrl) || string.IsNullOrEmpty(keyPairId))
            {
                throw new Exception("Faltan parámetros requeridos de CloudFront en el Parameter Store.");
            }

            string resourceUrl = $"{domainUrl.TrimEnd('/')}/{nombreArchivo}";
            string horasString = _configuration["CloudFrontFirmado:HorasExpiracion"] ?? string.Empty;

            if (!double.TryParse(horasString, out double horasExpiracion))
            {
                throw new FormatException("Error de configuración: El valor de 'CloudFrontFirmado:HorasExpiracion' en el appsettings está vacío o no es un número válido.");
            }

            DateTime fechaExpiracion = DateTime.UtcNow.AddHours(horasExpiracion);

            string urlFirmadaFinal = FirmarUrlConSdk(resourceUrl, privateKeyPem, keyPairId, fechaExpiracion);

            return urlFirmadaFinal;
        }

        private static string FormatearLlavePem(string llaveCruda)
        {
            string llave = llaveCruda.Replace("\\n", "\n").Replace("\\r", "").Trim();

            if (llave.Contains("BEGIN PRIVATE KEY") && !llave.Contains("BEGIN RSA PRIVATE KEY"))
            {
                string base64 = llave
                    .Replace("-----BEGIN PRIVATE KEY-----", "")
                    .Replace("-----END PRIVATE KEY-----", "")
                    .Replace("\n", "")
                    .Replace("\r", "")
                    .Replace(" ", "");

                byte[] pkcs8Bytes = Convert.FromBase64String(base64);

                using RSA rsa = RSA.Create();
                rsa.ImportPkcs8PrivateKey(pkcs8Bytes, out _);
                byte[] pkcs1Bytes = rsa.ExportRSAPrivateKey();
                string base64Pkcs1 = Convert.ToBase64String(pkcs1Bytes, Base64FormattingOptions.InsertLineBreaks);

                return $"-----BEGIN RSA PRIVATE KEY-----\n{base64Pkcs1}\n-----END RSA PRIVATE KEY-----";
            }

            if (llave.Contains("BEGIN RSA PRIVATE KEY") && !llave.Contains('\n'))
            {
                llave = llave
                    .Replace("-----BEGIN RSA PRIVATE KEY-----", "-----BEGIN RSA PRIVATE KEY-----\n")
                    .Replace("-----END RSA PRIVATE KEY-----", "\n-----END RSA PRIVATE KEY-----");

                string[] lineas = llave.Split('\n');
                if (lineas.Length >= 3)
                {
                    lineas[1] = lineas[1].Replace(" ", "");
                    llave = string.Join("\n", lineas);
                }
            }

            return llave;
        }

        private static string FirmarUrlConSdk(string resourceUrl, string privateKeyPem, string keyPairId, DateTime fechaExpiracion)
        {
            using StringReader privateKeyReader = new(privateKeyPem);

            return AmazonCloudFrontUrlSigner.GetCannedSignedURL(
                resourceUrl,
                privateKeyReader,
                keyPairId,
                fechaExpiracion
            );
        }
        #endregion
    }
}
