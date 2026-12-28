using _6.TransaccionesTransversal.Enumerables;
using System.ComponentModel.DataAnnotations;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestEnvioMensajeTransaccional
    {
        [Required]
        public EnumTipoDocumento TipoDocumento { get; set; }
        [Required]
        public string? NumeroDocumento { get; set; }
        [Required]
        public EnumTipoPrepago TipoPrepago { get; set; }
        [Required]
        public EnumCanalEnvioMensajeTransaccional TipoEnvio { get; set; }
        public EnumTipoProcesoEnvio? TipoProcesoEnvio {  get; set; }
    }
}
