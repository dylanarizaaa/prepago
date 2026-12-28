using Newtonsoft.Json;

namespace _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico
{
    public class ResponseLoginExterno
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonProperty("error")]
        public string? Error { get; set; }
    }
}
