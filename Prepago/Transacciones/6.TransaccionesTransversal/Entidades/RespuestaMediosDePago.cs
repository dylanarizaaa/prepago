using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RespuestaMediosDePago<T>
    {
        [JsonPropertyName("codigoEstado")]
        public int CodigoEstado { get; set; }

        [JsonPropertyName("respuestaEstado")]
        public bool RespuestaEstado { get; set; }

        [JsonPropertyName("mensaje")]
        public string? Mensaje { get; set; }

        [JsonPropertyName("errores")]
        public object? Errores { get; set; } 

        [JsonPropertyName("valores")]
        public T? Valores { get; set; }
    }
}
