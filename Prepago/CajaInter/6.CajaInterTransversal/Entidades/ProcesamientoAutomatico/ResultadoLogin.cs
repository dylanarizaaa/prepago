using Newtonsoft.Json;

namespace _6.CajaInterTransversal.Entidades.ProcesamientoAutomatico
{
    public class ResultadoLogin
    {
        [JsonProperty("token")]
        public string Token { get; set; } = string.Empty;

        [JsonProperty("nuevaLlave")]
        public string NuevaLlave { get; set; } = string.Empty;
    }
}