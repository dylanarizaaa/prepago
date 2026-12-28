using Amazon;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using _6.TransaccionesTransversal.Interface;
using Newtonsoft.Json;

namespace _6.TransaccionesTransversal.Utilidades
{
    public class Utilidades(IConfiguration _configuration, IIntegraciones _integraciones, IHttpContextAccessor _httpContextAccessor) : IUtilidades
    {
        private readonly string KeyInt = Base64Decode(Recursos.Llaves.KeyInt);
        private const int keySize = 256;
        private const int ivSize = 128;
        private static readonly int iterations = 1000;

        /// <summary>
        /// Método que permite obtener la hora configurada para colombia.
        /// </summary>
        /// <returns>Hora actual de colombia</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public DateTime ObtenerFechaColombia()
        {
            IConfigurationSection horasRestantes = _configuration.GetRequiredSection("HorasRestantes");

            if (int.TryParse(horasRestantes?.Value, out int horas))
            {
                return DateTime.UtcNow.AddHours(horas);
            }
            else
            {
                return DateTime.UtcNow.AddHours(-5);
            }
        }


        /// <summary>
        /// Método que permite obtener el id de aplicación por el encabezado
        /// </summary>
        /// <returns>Id aplicacion</returns>
        public int ObtenerIdAplicacion()
        {
            try
            {
                IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
                headers.TryGetValue("IdAplicacion", out StringValues IdAplicacion);
                return int.Parse(IdAplicacion.ToString());
            }
            catch (Exception)
            {
                return 0;
            }

        }

        /// <summary>
        /// Método que permite obtener el usuario enviado por el encabezado
        /// </summary>
        /// <returns>Usuario</returns>
        public string ObtenerUsuario()
        {
            try
            {
                IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
                headers.TryGetValue("Usuario", out StringValues Usuario);
                return Usuario.ToString();
            }
            catch (Exception)
            {
                return string.Empty;
            }

        }

        #region Envío de notificaciones
        /// <summary>
        /// Envio de mensajes de texto
        /// </summary>
        /// <param name="mensaje"></param>
        /// <param name="celular"></param>
        /// <returns></returns>
        public async Task EnvioSmsAWSAsync(string? mensaje, string? celular)
        {
            try
            {
                string? awsRegion = _configuration.GetRequiredSection("AWS:Region").Value;
                RegionEndpoint region = RegionEndpoint.GetBySystemName(awsRegion ?? "us-east-1");

                AmazonSimpleNotificationServiceClient snsClient;

#if DEBUG
                string accessKey = Decrypt(_configuration.GetRequiredSection("AWS:Sns:accessKeyAwsParaMensajes").Value!);
                string secretAccessKey = Decrypt(_configuration.GetRequiredSection("AWS:Sns:secretAccessKeyAwsParaMensajes").Value!);

                snsClient = new AmazonSimpleNotificationServiceClient(accessKey, secretAccessKey, region);
#else
                snsClient = new AmazonSimpleNotificationServiceClient(region);
#endif

                PublishRequest publishRequest = new()
                {
                    Message = mensaje,
                    PhoneNumber = "+57" + celular
                };

                await snsClient.PublishAsync(publishRequest);
            }
            catch (Exception Ex)
            {
                Console.WriteLine("Error enviando SMS: " + JsonConvert.SerializeObject(Ex));
                throw;
            }
        }

        /// <summary>
        /// Envio de mensajes de correo electronico
        /// </summary>
        /// <param name="mensajeHtml"></param>
        /// <param name="asunto"></param>
        /// <param name="correoDestinatario"></param>
        /// <returns></returns>
        public async Task EnvioEmailAWSAsync(string? mensajeHtml, string? asunto, string? correoDestinatario)
        {
            /// parametros pendientes
            IConfigurationSection smtpHost = _configuration.GetRequiredSection("smtpHost");
            IConfigurationSection smtpPort = _configuration.GetRequiredSection("smtpPort");

            try
            {
                string correoRemitente = await _integraciones.ObtenerParametroParameterStoreAWS("correoRemitentePrepago");
                string usuarioRemitente = Decrypt(await _integraciones.ObtenerParametroParameterStoreAWS("ususarioCorreoRemitentePrepago"));
                string passowrdRemitente = Decrypt(await _integraciones.ObtenerParametroParameterStoreAWS("passwordCorreoRemitentePrepago"));
                MailMessage correo = new()
                {
                    From = new MailAddress(correoRemitente, "Inter Rapidisimo", Encoding.UTF8)//Correo de salida
                };
                correo.To.Add(correoDestinatario ?? string.Empty);
                correo.Subject = asunto;

                correo.Body = mensajeHtml;
                correo.IsBodyHtml = true;
                correo.Priority = MailPriority.High;
                SmtpClient smtp = new()
                {
                    UseDefaultCredentials = false,
                    Host = smtpHost.Value ?? string.Empty,
                    Port = Convert.ToInt32(smtpPort.Value),
                    Credentials = new NetworkCredential(usuarioRemitente, passowrdRemitente)
                };
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate? certificate, X509Chain? chain, SslPolicyErrors sslPolicyErrors) { return true; };
                smtp.EnableSsl = true;
                await smtp.SendMailAsync(correo);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Obtener Parametro ParameterStoreAWS: " + ex.ToString());
                throw new Exception("Error al Obtener Parametro EnvioEmail");
            }
        }
        #endregion

        #region Seguridad
        private readonly string PDB = Base64Decode(Recursos.Llaves.PDB);
        private readonly string EncryptionKey = Base64Decode(Recursos.Llaves.KeyEncryipt);

        /// <summary>
        /// Metodo Para Descifrar Cadenas con AES128
        /// </summary>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        public string Decrypt(string cipherText)
        {
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                byte[] bytes = Encoding.Default.GetBytes(PDB);
                Rfc2898DeriveBytes pdb = new(EncryptionKey, bytes);
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using MemoryStream ms = new();
                using (CryptoStream cs = new(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.Close();
                }
                cipherText = Encoding.Unicode.GetString(ms.ToArray());
            }
            return cipherText;
        }

        /// <summary>
        /// Codifica en Base 64
        /// </summary>
        /// <param name="base64EncodedData"></param>
        /// <returns></returns>
        private static string Base64Decode(string base64EncodedData)
        {
            byte[] base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return Encoding.UTF8.GetString(base64EncodedBytes);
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
    }
}
