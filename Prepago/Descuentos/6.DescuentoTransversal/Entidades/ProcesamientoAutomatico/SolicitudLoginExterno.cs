using System.Text.Json.Serialization;

namespace _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico
{
    public class SolicitudLoginExterno
    {
        [JsonPropertyName("llave")]
        public string Llave { get; set; } = string.Empty;

        [JsonPropertyName("aplicacion")]
        public string Aplicacion { get; set; } = string.Empty;
    }

}
