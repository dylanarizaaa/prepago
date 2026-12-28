using _6.SaldosTransversal.Cache;
using _6.SaldosTransversal.Entidades;
using _6.SaldosTransversal.Enumerables;
using _6.SaldosTransversal.Integracion;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RestSharp;
using System.Security.Cryptography;
using System.Text;

namespace _6.SaldosTransversal.Utilidades
{
    public class Utilidades(IAwsParameterStoreService _awsParameterStore, IConfiguration _configuration, ISaldosCache _seguridadCache) : IUtilidades
    {
        private static readonly RestClient _restClient = new();

        #region Seguridad
        private readonly string KeyInt = Base64Decode(Recursos.Llaves.KeyInt);
        private const int keySize = 256;
        private const int ivSize = 128;
        private static readonly int iterations = 1000;

        /// <summary>
        /// Codifica en Base 64
        /// </summary>
        /// <param name="base64EncodedData"></param>
        /// <returns></returns>
        public static string Base64Decode(string base64EncodedData)
        {
            byte[] base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        /// <summary>
        /// Metodo Para Descifrar Cadena Angular CryptoJs
        /// </summary>
        /// <param name="DesencriptarCuentaBancaria"></param>
        /// <returns></returns>

        public string DesencriptarCuentaBancaria(string transitmessage)
        {
            string ValorDesencriptado = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(transitmessage))
                {
                    string hexResult = Base64ToHex(transitmessage);

                    byte[] salt = HexToByteArray(hexResult[..64]);
                    byte[] iv = HexToByteArray(hexResult.Substring(64, 32));
                    byte[] encrypted = HexToByteArray(hexResult[96..]);
                    byte[] key = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(KeyInt), salt, iterations, HashAlgorithmName.SHA256).GetBytes(keySize / 8);

                    using Aes aes = Aes.Create();
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;
                    aes.KeySize = keySize;
                    aes.BlockSize = ivSize;
                    aes.Key = key;
                    aes.IV = iv;

                    using ICryptoTransform decryptor = aes.CreateDecryptor();

                    byte[] decrypted = decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
                    ValorDesencriptado = Encoding.UTF8.GetString(decrypted);
                }
            }
            catch
            {
                ValorDesencriptado = DesencriptarCuentaBancariaSha1(transitmessage);
            }
            return ValorDesencriptado;
        }

        public string DesencriptarCuentaBancariaSha1(string transitmessage)
        {
            string ValorDesencriptado = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(transitmessage))
                {
                    string hexResult = Base64ToHex(transitmessage);

                    byte[] salt = HexToByteArray(hexResult[..64]);
                    byte[] iv = HexToByteArray(hexResult.Substring(64, 32));
                    byte[] encrypted = HexToByteArray(hexResult[96..]);
                    byte[] key = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(KeyInt), salt, iterations).GetBytes(keySize / 8);

                    using Aes aes = Aes.Create();
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;
                    aes.KeySize = keySize;
                    aes.BlockSize = ivSize;
                    aes.Key = key;
                    aes.IV = iv;

                    using ICryptoTransform decryptor = aes.CreateDecryptor();

                    byte[] decrypted = decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
                    ValorDesencriptado = Encoding.UTF8.GetString(decrypted);
                }
            }
            catch
            {
                ValorDesencriptado = transitmessage;
            }
            return ValorDesencriptado;
        }

        private static string ByteArrayToHex(byte[] ba)
        {
            return BitConverter.ToString(ba).Replace("-", "");
        }

        private static byte[] HexToByteArray(string hex)
        {
            hex = hex.Replace("-", "");
            byte[] result = new byte[hex.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return result;
        }

        private static string Base64ToHex(string base64)
        {
            byte[] bytes = Convert.FromBase64String(base64);
            return ByteArrayToHex(bytes);
        }
        #endregion

        #region GenerarTokenKeyCloak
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
        #endregion

        #region Transversal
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

                RestResponse restReponse = await _restClient.ExecuteAsync(restRequest);

                if (restReponse.StatusCode != System.Net.HttpStatusCode.OK && restReponse.StatusCode != System.Net.HttpStatusCode.NoContent)
                {
                    Exception exception = new(restReponse.Content);
                    throw exception;
                }

                T? result = JsonConvert.DeserializeObject<T>(restReponse.Content ?? string.Empty);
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
        #endregion
    }
}
