using Newtonsoft.Json;

namespace _6.SaldosTransversal.Entidades
{
    public class ResponseLoginExterno
    {
        [JsonProperty("operacionExitosa")]
        public bool OperacionExitosa { get; set; }

        [JsonProperty("mensaje")]
        public string Mensaje { get; set; } = string.Empty;

        [JsonProperty("resultado")]
        public ResultadoLogin Resultado { get; set; } = new();
    }

    public class ResultadoLogin
    {
        [JsonProperty("token")]
        public string Token { get; set; } = string.Empty;

        [JsonProperty("nuevaLlave")]
        public string NuevaLlave { get; set; } = string.Empty;
    }
}
