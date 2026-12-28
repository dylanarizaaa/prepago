using System.Text.Json.Serialization;


namespace _6.SaldosTransversal.Entidades
{
    public class RequestLoginExterno
    {
        [JsonPropertyName("llave")]
        public string Llave { get; set; } = string.Empty;

        [JsonPropertyName("aplicacion")]
        public string Aplicacion { get; set; } = string.Empty;
    }
}
