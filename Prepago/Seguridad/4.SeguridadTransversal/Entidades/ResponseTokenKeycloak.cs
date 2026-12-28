using Newtonsoft.Json;

namespace _4.SeguridadTransversal.Entidades.Entidades
{
    public class ResponseTokenKeycloak
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonProperty("error")]
        public string? Error { get; set; }
    }
}
