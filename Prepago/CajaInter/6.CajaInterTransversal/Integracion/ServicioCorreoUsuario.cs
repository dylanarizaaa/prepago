using _6.CajaInterTransversal.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using RestSharp;
using System.Text.Json;

namespace _6.CajaInterTransversal.Integracion
{
    public class ServicioCorreoUsuario(IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : IServicioCorreoUsuario
    {
        public async Task<string?> ObtenerCorreo()
        {
            string? baseUrl = configuration.GetRequiredSection("ServiciosExternos:UrlServidorSeguridad").Value;
            string? ruta = configuration.GetRequiredSection("ServiciosExternos:ConsultarCorreoUsuarioPorLogin").Value;

            if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(ruta))
            {
                throw new InvalidOperationException("No está configurada la API de seguridad para consultar el correo del usuario.");
            }

            string token = ObtenerIdtoken();
            if (string.IsNullOrWhiteSpace(token))
            {
                Console.WriteLine("No se encontró el Idtoken para consultar el correo del usuario.");
                return null;
            }

            string url = $"{baseUrl.TrimEnd('/')}{ruta}";

            using RestClient client = new();
            RestRequest request = new(url, Method.Post);
            request.AddHeader("Token", token);
            request.AddHeader("accept", "text/plain");
            RestResponse response = await client.ExecuteAsync(request);

            if (!response.IsSuccessful || string.IsNullOrWhiteSpace(response.Content))
            {
                Console.WriteLine($"Error consultando correo del usuario: {response.StatusCode}");
                return null;
            }

            try
            {
                using JsonDocument documento = JsonDocument.Parse(response.Content);
                string? correo = documento.RootElement.GetProperty("Data").GetString()?.Trim().Trim('"');
                return string.IsNullOrWhiteSpace(correo) ? null : correo;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private string ObtenerIdtoken()
        {
            try
            {
                IHeaderDictionary headers = httpContextAccessor.HttpContext!.Request.Headers;
                headers.TryGetValue("Idtoken", out StringValues idToken);
                return idToken.ToString();
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}
