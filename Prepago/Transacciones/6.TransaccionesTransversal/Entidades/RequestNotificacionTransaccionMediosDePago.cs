using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestNotificacionTransaccionMediosDePago
    {
        [Required]
        [JsonPropertyName("fechaCreacion")]
        public DateTime FechaTransaccion { get; set; }

        [JsonPropertyName("idSolicitudPago")]
        [StringLength(100)]
        public string NumeroAprobacion { get; set; }

        [Required]
        [JsonPropertyName("idEstado")]
        public short IdEstado { get; set; }

        [Required]
        [JsonPropertyName("estado")]
        [StringLength(100)]
        public string Estado { get; set; }

        [Required]
        [JsonPropertyName("idTransaccion")]
        public long IdTransaccion { get; set; }

        public short? TipoMovimiento { get; set; }
    }
}
