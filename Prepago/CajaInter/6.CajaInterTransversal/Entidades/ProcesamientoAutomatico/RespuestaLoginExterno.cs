using Newtonsoft.Json;

namespace _6.CajaInterTransversal.Entidades.ProcesamientoAutomatico
{
    public class RespuestaLoginExterno
    {
        [JsonProperty("operacionExitosa")]
        public bool OperacionExitosa { get; set; }

        [JsonProperty("mensaje")]
        public string Mensaje { get; set; } = string.Empty;

        [JsonProperty("resultado")]
        public ResultadoLogin Resultado { get; set; } = new();
    }
}
