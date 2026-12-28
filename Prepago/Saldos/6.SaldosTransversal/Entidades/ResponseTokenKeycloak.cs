using Newtonsoft.Json;

namespace _6.SaldosTransversal.Entidades
{
    public class ResponseTokenKeycloak
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonProperty("error")]
        public string? Error { get; set; }
    }
}
